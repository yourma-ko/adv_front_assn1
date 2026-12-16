using BrillouinRecommendation.Data;
using BrillouinRecommendation.Models;
using MongoDB.Driver;

namespace BrillouinRecommendation.Services;

public sealed record RatingPoint(string UserId, string MethodId, double Rating, DateTime CreatedAt);
public sealed record RecommendationEvidence(string MethodId, string Name, int YourRating,
    double Similarity, double Influence, int SharedResearchers);
public sealed record RecommendationItem(string MethodId, string Name, string Category, double Score, string Reason,
    bool IsPersonalized, int CommunityRatings, IReadOnlyList<RecommendationEvidence> BasedOn);
public sealed record RecommendationResponse(string Algorithm, bool ModelCacheHit, int TrainingRatings,
    int CatalogMethods, DateTime GeneratedAt, IReadOnlyList<RecommendationItem> Items,
    string Mode, int YourRatedMethods, int AvailableMethods, int PersonalizedCount, int FallbackCount);

// The same model builder is used by the application and the performance experiment.
public sealed class CollaborativeModel
{
    public Dictionary<string, Dictionary<string, double>> Users { get; } = new();
    public Dictionary<string, double> Averages { get; } = new();
    public Dictionary<(string, string), double> Similarities { get; } = new();
    public int RatingCount { get; private set; }

    public static CollaborativeModel Build(IEnumerable<RatingPoint> source)
    {
        var model = new CollaborativeModel();
        var ratings = source.GroupBy(x => (x.UserId, x.MethodId))
            .Select(g => g.OrderByDescending(x => x.CreatedAt).First()).ToList();
        model.RatingCount = ratings.Count;
        foreach (var group in ratings.GroupBy(x => x.UserId))
            model.Users[group.Key] = group.ToDictionary(x => x.MethodId, x => x.Rating);
        foreach (var group in ratings.GroupBy(x => x.MethodId))
            model.Averages[group.Key] = group.Average(x => x.Rating);

        var norms = ratings.GroupBy(x => x.MethodId)
            .ToDictionary(g => g.Key, g => Math.Sqrt(g.Sum(x => x.Rating * x.Rating)));
        var dots = new Dictionary<(string, string), double>();
        foreach (var user in model.Users.Values)
        {
            var values = user.OrderBy(x => x.Key, StringComparer.Ordinal).ToArray();
            for (var i = 0; i < values.Length; i++)
                for (var j = i + 1; j < values.Length; j++)
                {
                    var key = (values[i].Key, values[j].Key);
                    dots[key] = dots.GetValueOrDefault(key) + values[i].Value * values[j].Value;
                }
        }
        foreach (var (pair, dot) in dots)
            model.Similarities[pair] = dot / (norms[pair.Item1] * norms[pair.Item2]);
        return model;
    }

    public double Similarity(string a, string b)
    {
        var pair = string.CompareOrdinal(a, b) < 0 ? (a, b) : (b, a);
        return Similarities.GetValueOrDefault(pair);
    }

    public List<(string Id, double Score, bool Collaborative)> Rank(
        string userId, IEnumerable<string> candidates, ISet<string> excluded, int limit)
    {
        var own = Users.GetValueOrDefault(userId) ?? new Dictionary<string, double>();
        var output = new List<(string Id, double Score, bool Collaborative)>();
        foreach (var candidate in candidates.Where(id => !excluded.Contains(id)))
        {
            double numerator = 0, denominator = 0;
            foreach (var (ratedId, rating) in own)
            {
                var similarity = Similarity(candidate, ratedId);
                numerator += similarity * rating;
                denominator += Math.Abs(similarity);
            }
            var collaborative = denominator > 0;
            var score = collaborative ? numerator / denominator : Averages.GetValueOrDefault(candidate, 0);
            output.Add((candidate, score, collaborative));
        }
        return output.OrderByDescending(x => x.Collaborative).ThenByDescending(x => x.Score)
            .ThenBy(x => x.Id, StringComparer.Ordinal).Take(limit).ToList();
    }
}

public sealed class RecommendationService(MongoDbContext context)
{
    private sealed record Snapshot(CollaborativeModel Model, List<ProcessingMethod> Methods, DateTime ExpiresAt);
    private Snapshot? snapshot;
    private readonly SemaphoreSlim gate = new(1, 1);
    private int version;
    public void Invalidate() { Interlocked.Increment(ref version); Volatile.Write(ref snapshot, null); }

    public async Task<RecommendationResponse> GetAsync(string userId, int limit, CancellationToken cancellationToken)
    {
        var state = Volatile.Read(ref snapshot);
        var hit = state is not null && state.ExpiresAt > DateTime.UtcNow;
        if (!hit)
        {
            await gate.WaitAsync(cancellationToken);
            try
            {
                state = Volatile.Read(ref snapshot);
                if (state is null || state.ExpiresAt <= DateTime.UtcNow)
                {
                    var currentVersion = Volatile.Read(ref version);
                    var ratings = await context.Interactions
                        .Find(x => x.Action == InteractionAction.Rating && x.Rating >= 1 && x.Rating <= 5)
                        .ToListAsync(cancellationToken);
                    var methods = await context.ProcessingMethods.Find(Builders<ProcessingMethod>.Filter.Empty)
                        .ToListAsync(cancellationToken);
                    state = new Snapshot(CollaborativeModel.Build(ratings.Select(x =>
                        new RatingPoint(x.UserId, x.MethodId, x.Rating!.Value, x.CreatedAt))), methods,
                        DateTime.UtcNow.AddSeconds(60));
                    if (currentVersion == Volatile.Read(ref version)) Volatile.Write(ref snapshot, state);
                }
            }
            finally { gate.Release(); }
        }
        var history = await context.Interactions.Find(x => x.UserId == userId)
            .Project(x => x.MethodId).ToListAsync(cancellationToken);
        var excluded = history.ToHashSet(StringComparer.Ordinal);
        var byId = state!.Methods.ToDictionary(x => x.Id);
        var ranked = state.Model.Rank(userId, byId.Keys, excluded, limit);
        var ownRatings = state.Model.Users.GetValueOrDefault(userId) ?? new Dictionary<string, double>();
        var items = ranked.Select(x =>
        {
            var neighbors = ownRatings.Where(r => byId.ContainsKey(r.Key))
                .Select(r => (Id: r.Key, Rating: r.Value, Similarity: state.Model.Similarity(x.Id, r.Key)))
                .Where(r => r.Similarity > 0).OrderByDescending(r => r.Similarity)
                .ThenBy(r => r.Id, StringComparer.Ordinal).ToList();
            var totalWeight = neighbors.Sum(r => Math.Abs(r.Similarity));
            var evidence = neighbors.Take(3).Select(r => new RecommendationEvidence(
                r.Id, byId[r.Id].Name, (int)r.Rating, Math.Round(r.Similarity, 4),
                Math.Round(r.Similarity / totalWeight, 4), state.Model.Users.Values.Count(
                    ratings => ratings.ContainsKey(x.Id) && ratings.ContainsKey(r.Id)))).ToList();
            var reason = evidence.Count > 0
                ? $"Uses your {evidence[0].YourRating}/5 rating of {evidence[0].Name} and shared researcher rating patterns."
                : ownRatings.Count == 0
                    ? "Community average: rate some methods to get personal recommendations."
                    : "Community average: not enough overlapping ratings for a personal prediction.";
            return new RecommendationItem(x.Id, byId[x.Id].Name, byId[x.Id].Category,
                Math.Round(x.Score, 3), reason, x.Collaborative,
                state.Model.Users.Values.Count(ratings => ratings.ContainsKey(x.Id)), evidence);
        }).ToList();
        var personal = items.Count(x => x.IsPersonalized);
        var mode = items.Count == 0 ? "complete" : ownRatings.Count == 0 ? "cold-start"
            : personal == items.Count ? "personalized" : personal > 0 ? "mixed" : "community";
        return new RecommendationResponse("Item-based collaborative filtering with cosine similarity", hit,
            state.Model.RatingCount, state.Methods.Count, DateTime.UtcNow, items, mode,
            ownRatings.Keys.Count(byId.ContainsKey), byId.Keys.Count(id => !excluded.Contains(id)),
            personal, items.Count - personal);
    }
}

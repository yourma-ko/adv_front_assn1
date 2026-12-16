using System.Security.Cryptography;
using System.Text;
using BrillouinRecommendation.Models;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace BrillouinRecommendation.Data;

// Idempotent fixtures for this assignment. Restarts never replace user changes.
internal sealed class DemoInitializer(MongoDbContext db, IServiceScopeFactory scopes) : IHostedService
{
    private static string StableId(string key) =>
        Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("lab-v1/" + key)))[..24].ToLowerInvariant();

    private static readonly int[][] Scores =
    [
        [4, 0, 5, 0, 3, 0, 0, 0, 0],
        [5, 3, 5, 5, 2, 0, 5, 0, 3],
        [4, 0, 5, 5, 3, 3, 4, 0, 0],
        [2, 4, 0, 0, 5, 4, 0, 5, 4],
        [4, 4, 4, 5, 2, 0, 4, 0, 0],
        [3, 4, 0, 2, 4, 4, 0, 4, 5],
        [5, 0, 4, 4, 0, 4, 5, 3, 0]
    ];

    public async Task StartAsync(CancellationToken ct)
    {
        using var scope = scopes.CreateScope();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher<User>>();
        ProcessingMethod[] methods = [
            .. Catalog.Build(),
            new() { Name = "Total Variation", Category = "denoising", SupportedDimensions = [2, 3],
                SupportedNoiseTypes = ["gaussian"], Tags = ["variational", "edges"],
                Description = "Reduces noise by penalizing large total variation while retaining edges." },
            new() { Name = "Adaptive Histogram Equalization", Category = "enhancement",
                SupportedDimensions = [2], Tags = ["local", "contrast"],
                Description = "Adjusts local contrast in small image regions." },
            new() { Name = "Wiener Deconvolution", Category = "reconstruction",
                SupportedDimensions = [2, 3], SupportedNoiseTypes = ["gaussian"], Tags = ["deblur"],
                Description = "Balances blur correction against noise amplification." }
        ];
        foreach (var method in methods)
        {
            method.Id = StableId(method.Name);
            method.NameNormalized = method.Name.ToUpperInvariant();
            if (!await db.ProcessingMethods.Find(x => x.Id == method.Id).AnyAsync(ct))
                await db.ProcessingMethods.InsertOneAsync(method, cancellationToken: ct);
        }

        for (var i = 0; i < Scores.Length; i++)
        {
            var email = i == 0 ? "demo@lab.test" : $"peer{i}@lab.test";
            var user = new User { Id = StableId(email), Email = email, EmailNormalized = email.ToUpperInvariant(),
                DisplayName = i == 0 ? "Demo Researcher" : $"Researcher {i}",
                ResearchArea = "Brillouin microscopy" };
            if (!await db.Users.Find(x => x.Id == user.Id).AnyAsync(ct))
            {
                var password = i == 0 ? "Research!2026" : Convert.ToHexString(RandomNumberGenerator.GetBytes(32));
                user.PasswordHash = hasher.HashPassword(user, password);
                await db.Users.InsertOneAsync(user, cancellationToken: ct);
            }
            for (var j = 0; j < methods.Length; j++)
            {
                if (Scores[i][j] == 0) continue;
                var id = StableId($"{email}/{methods[j].Id}");
                if (await db.Interactions.Find(x => x.Id == id).AnyAsync(ct)) continue;
                await db.Interactions.InsertOneAsync(new Interaction
                {
                    Id = id, UserId = user.Id, MethodId = methods[j].Id,
                    Action = InteractionAction.Rating, Rating = Scores[i][j],
                    CreatedAt = DateTime.UtcNow.AddDays(j - methods.Length)
                }, cancellationToken: ct);
            }
        }
    }

    public Task StopAsync(CancellationToken ct) => Task.CompletedTask;
}

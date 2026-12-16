using Microsoft.AspNetCore.DataProtection;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Serialization;
using BrillouinRecommendation.Data;
using BrillouinRecommendation.Extensions;
using BrillouinRecommendation.Models;
using BrillouinRecommendation.Services;
using BrillouinRecommendation.Settings;
using MongoDB.Driver;

var builder = WebApplication.CreateBuilder(args);
var mongo = builder.Configuration.GetRequiredSection("MongoDb").Get<MongoDbSettings>()!;
var localDemo = builder.Environment.IsDevelopment()
    && mongo.ConnectionString == "mongodb://127.0.0.1:27183"
    && mongo.DatabaseName == "BrillouinLab_Assignment1";

if (localDemo)
{
    builder.Services.AddDataProtection().PersistKeysToFileSystem(
        new DirectoryInfo(Path.Combine(builder.Environment.ContentRootPath, ".local", "keys")));
    // Only the isolated local demo can use a new, in-memory signing key on each run.
    builder.Configuration["Jwt:SigningKey"] = Convert.ToBase64String(RandomNumberGenerator.GetBytes(48));
    builder.WebHost.UseUrls("http://127.0.0.1:5187");
}

builder.Services.AddControllers().AddJsonOptions(options =>
    options.JsonSerializerOptions.Converters.Add(
        new JsonStringEnumConverter<InteractionAction>(JsonNamingPolicy.CamelCase, allowIntegerValues: false)));
builder.Services.AddApplicationAuthentication(builder.Configuration);
builder.Services.AddSingleton<IMongoClient>(_ =>
{
    var settings = MongoClientSettings.FromConnectionString(mongo.ConnectionString);
    settings.ServerSelectionTimeout = TimeSpan.FromSeconds(8);
    return new MongoClient(settings);
});
builder.Services.AddSingleton(sp => sp.GetRequiredService<IMongoClient>().GetDatabase(mongo.DatabaseName));
builder.Services.AddSingleton<MongoDbContext>();
builder.Services.AddSingleton<RecommendationService>();
builder.Services.AddScoped<MethodService>();
builder.Services.AddScoped<InteractionService>();
builder.Services.AddHostedService<IndexInitializer>();
if (localDemo) builder.Services.AddHostedService<DemoInitializer>();

var app = builder.Build();
if (!localDemo) app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();

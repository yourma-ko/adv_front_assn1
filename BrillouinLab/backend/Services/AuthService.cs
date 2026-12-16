using BrillouinRecommendation.Data;
using BrillouinRecommendation.DTOs.Auth;
using BrillouinRecommendation.Models;
using Microsoft.AspNetCore.Identity;
using MongoDB.Driver;

namespace BrillouinRecommendation.Services;

public sealed class AuthService(
    MongoDbContext context,
    IPasswordHasher<User> passwordHasher,
    JwtTokenService tokenService)
{
    public async Task<User?> RegisterAsync(RegisterRequest request, CancellationToken cancellationToken)
    {
        var email = request.Email.Trim();
        var emailNormalized = email.ToUpperInvariant();

        var exists = await context.Users.Find(storedUser => storedUser.EmailNormalized == emailNormalized)
            .AnyAsync(cancellationToken);

        if (exists)
        {
            return null;
        }

        var user = new User
        {
            Email = email,
            EmailNormalized = emailNormalized,
            DisplayName = request.DisplayName.Trim(),
            ResearchArea = request.ResearchArea?.Trim() ?? string.Empty,
            Role = "Researcher",
            CreatedAt = DateTime.UtcNow
        };
        user.PasswordHash = passwordHasher.HashPassword(user, request.Password);

        try
        {
            await context.Users.InsertOneAsync(user, cancellationToken: cancellationToken);
        }
        catch (MongoWriteException exception) when (
            exception.WriteError.Category == ServerErrorCategory.DuplicateKey)
        {
            // The unique index also handles concurrent registrations of the same email.
            return null;
        }

        return user;
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken)
    {
        var emailNormalized = request.Email.Trim().ToUpperInvariant();
        var user = await context.Users.Find(storedUser => storedUser.EmailNormalized == emailNormalized)
            .FirstOrDefaultAsync(cancellationToken);

        if (user is null)
        {
            return null;
        }

        var verification = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, request.Password);
        if (verification == PasswordVerificationResult.Failed)
        {
            return null;
        }

        if (verification == PasswordVerificationResult.SuccessRehashNeeded)
        {
            var previousHash = user.PasswordHash;
            var newHash = passwordHasher.HashPassword(user, request.Password);
            await context.Users.UpdateOneAsync(
                storedUser => storedUser.Id == user.Id && storedUser.PasswordHash == previousHash,
                Builders<User>.Update.Set(storedUser => storedUser.PasswordHash, newHash),
                cancellationToken: cancellationToken);
        }

        return tokenService.CreateToken(user);
    }
}

using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BrillouinRecommendation.Services;
using BrillouinRecommendation.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;
using MongoDB.Driver;

namespace BrillouinRecommendation.Controllers;

[ApiController]
[Route("api/recommendations")]
[Authorize]
public sealed class RecommendationsController(RecommendationService recommendations, MongoDbContext context) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(RecommendationResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<RecommendationResponse>> Get(
        CancellationToken cancellationToken, [FromQuery, Range(1, 20)] int limit = 5)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!ObjectId.TryParse(userId, out _) ||
            !await context.Users.Find(x => x.Id == userId).AnyAsync(cancellationToken)) return Unauthorized();
        return Ok(await recommendations.GetAsync(userId!, limit, cancellationToken));
    }
}

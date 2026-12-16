using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BrillouinRecommendation.DTOs.Users;
using BrillouinRecommendation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace BrillouinRecommendation.Controllers;

[ApiController]
[Route("api/users")]
[Authorize]
public sealed class UsersController(UserService userService) : ControllerBase
{
    [HttpGet("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> GetMe(CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!ObjectId.TryParse(userId, out _))
        {
            return Unauthorized();
        }

        var user = await userService.GetByIdAsync(userId!, cancellationToken);
        if (user is null)
        {
            return Problem(title: "User profile was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(UserResponse.FromUser(user));
    }

    [HttpPut("me")]
    [ProducesResponseType(typeof(UserResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserResponse>> UpdateMe(
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var userId = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        if (!ObjectId.TryParse(userId, out _))
        {
            return Unauthorized();
        }

        var user = await userService.UpdateProfileAsync(userId!, request, cancellationToken);
        if (user is null)
        {
            return Problem(title: "User profile was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(UserResponse.FromUser(user));
    }
}

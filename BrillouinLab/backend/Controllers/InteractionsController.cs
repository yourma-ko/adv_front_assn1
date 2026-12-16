using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using BrillouinRecommendation.DTOs.Interactions;
using BrillouinRecommendation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace BrillouinRecommendation.Controllers;

[ApiController]
[Route("api/interactions")]
[Authorize]
public sealed class InteractionsController(InteractionService interactionService) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(InteractionResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InteractionResponse>> Create(
        CreateInteractionRequest request,
        CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null)
        {
            return Unauthorized();
        }

        var result = await interactionService.CreateAsync(userId, request, cancellationToken);
        if (result.Status == InteractionCreationStatus.UserNotFound)
        {
            return Unauthorized();
        }
        if (result.Status == InteractionCreationStatus.MethodNotFound)
        {
            return Problem(title: "Processing method was not found.", statusCode: StatusCodes.Status404NotFound);
        }
        if (result.Status == InteractionCreationStatus.ImageNotFound)
        {
            return Problem(title: "Image was not found in your account.", statusCode: StatusCodes.Status404NotFound);
        }

        var interaction = result.Interaction!;
        return CreatedAtAction(nameof(GetById), new { id = interaction.Id }, InteractionResponse.FromInteraction(interaction));
    }

    [HttpGet("me")]
    [ProducesResponseType(typeof(PagedInteractionsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<PagedInteractionsResponse>> GetMyHistory(
        CancellationToken cancellationToken,
        [FromQuery, Range(1, 1000000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        var userId = CurrentUserId();
        if (userId is null || !await interactionService.UserExistsAsync(userId, cancellationToken))
        {
            return Unauthorized();
        }

        return Ok(await interactionService.GetHistoryAsync(userId, page, pageSize, cancellationToken));
    }

    [HttpGet("ratings/me")]
    [ProducesResponseType(typeof(MyRatingsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public async Task<ActionResult<MyRatingsResponse>> GetMyRatings(CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null || !await interactionService.UserExistsAsync(userId, cancellationToken))
            return Unauthorized();
        return Ok(await interactionService.GetRatingsAsync(userId, cancellationToken));
    }

    [HttpGet("{id}")]
    [ProducesResponseType(typeof(InteractionResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<InteractionResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        var userId = CurrentUserId();
        if (userId is null || !await interactionService.UserExistsAsync(userId, cancellationToken))
        {
            return Unauthorized();
        }
        if (!ObjectId.TryParse(id, out _))
        {
            return Problem(title: "Interaction id must be a valid MongoDB ObjectId.", statusCode: StatusCodes.Status400BadRequest);
        }

        var interaction = await interactionService.GetByIdAsync(userId, id, cancellationToken);
        if (interaction is null)
        {
            return Problem(title: "Interaction was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(InteractionResponse.FromInteraction(interaction));
    }

    private string? CurrentUserId()
    {
        var id = User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        return ObjectId.TryParse(id, out _) ? id : null;
    }
}

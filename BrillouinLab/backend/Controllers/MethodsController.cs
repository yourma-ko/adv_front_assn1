using System.ComponentModel.DataAnnotations;
using BrillouinRecommendation.DTOs.Methods;
using BrillouinRecommendation.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using MongoDB.Bson;

namespace BrillouinRecommendation.Controllers;

[ApiController]
[Route("api/methods")]
public sealed class MethodsController(MethodService methodService) : ControllerBase
{
    [HttpGet]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedMethodsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedMethodsResponse>> GetAll(
        CancellationToken cancellationToken,
        [FromQuery, Range(1, 1000000)] int page = 1,
        [FromQuery, Range(1, 100)] int pageSize = 20)
    {
        return Ok(await methodService.GetAllAsync(page, pageSize, cancellationToken));
    }

    [HttpGet("search")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(PagedMethodsResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<PagedMethodsResponse>> Search(
        [FromQuery] SearchMethodsRequest request,
        CancellationToken cancellationToken)
    {
        return Ok(await methodService.SearchAsync(request, cancellationToken));
    }

    [HttpGet("{id}")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(MethodResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MethodResponse>> GetById(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return Problem(title: "Method id must be a valid MongoDB ObjectId.", statusCode: StatusCodes.Status400BadRequest);
        }

        var method = await methodService.GetByIdAsync(id, cancellationToken);
        if (method is null)
        {
            return Problem(title: "Processing method was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(MethodResponse.FromMethod(method));
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(MethodResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<ActionResult<MethodResponse>> Create(
        SaveMethodRequest request,
        CancellationToken cancellationToken)
    {
        var method = await methodService.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = method.Id }, MethodResponse.FromMethod(method));
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(typeof(MethodResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<MethodResponse>> Update(
        string id,
        SaveMethodRequest request,
        CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return Problem(title: "Method id must be a valid MongoDB ObjectId.", statusCode: StatusCodes.Status400BadRequest);
        }

        var method = await methodService.UpdateAsync(id, request, cancellationToken);
        if (method is null)
        {
            return Problem(title: "Processing method was not found.", statusCode: StatusCodes.Status404NotFound);
        }

        return Ok(MethodResponse.FromMethod(method));
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(string id, CancellationToken cancellationToken)
    {
        if (!ObjectId.TryParse(id, out _))
        {
            return Problem(title: "Method id must be a valid MongoDB ObjectId.", statusCode: StatusCodes.Status400BadRequest);
        }

        var result = await methodService.DeleteAsync(id, cancellationToken);
        return result switch
        {
            DeleteMethodResult.Deleted => NoContent(),
            DeleteMethodResult.NotFound => Problem(title: "Processing method was not found.", statusCode: StatusCodes.Status404NotFound),
            _ => Problem(
                title: "The method is referenced by user interactions and cannot be deleted.",
                statusCode: StatusCodes.Status409Conflict)
        };
    }
}

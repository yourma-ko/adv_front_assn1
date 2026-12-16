using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;

namespace BrillouinRecommendation.DTOs.Methods;

public sealed class SearchMethodsRequest
{
    [FromQuery(Name = "q")]
    [StringLength(200)]
    public string? Query { get; set; }

    [FromQuery(Name = "category")]
    [StringLength(50)]
    [RegularExpression("(?i)^(denoising|enhancement|reconstruction)$",
        ErrorMessage = "Category must be denoising, enhancement, or reconstruction.")]
    public string? Category { get; set; }

    [FromQuery(Name = "tag")]
    [StringLength(50)]
    public string? Tag { get; set; }

    [FromQuery(Name = "dimension")]
    [Range(2, 3)]
    public int? Dimension { get; set; }

    [FromQuery(Name = "noiseType")]
    [StringLength(100)]
    public string? NoiseType { get; set; }

    [FromQuery(Name = "page")]
    [Range(1, 1000000)]
    public int Page { get; set; } = 1;

    [FromQuery(Name = "pageSize")]
    [Range(1, 100)]
    public int PageSize { get; set; } = 20;
}

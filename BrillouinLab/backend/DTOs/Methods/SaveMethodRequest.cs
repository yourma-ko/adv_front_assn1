using System.ComponentModel.DataAnnotations;

namespace BrillouinRecommendation.DTOs.Methods;

public sealed class SaveMethodRequest : IValidatableObject
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(5000)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    [RegularExpression("(?i)^(denoising|enhancement|reconstruction)$",
        ErrorMessage = "Category must be denoising, enhancement, or reconstruction.")]
    public string Category { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public List<string> Tags { get; set; } = [];

    [Required]
    [MinLength(1)]
    [MaxLength(2)]
    public List<int> SupportedDimensions { get; set; } = [];

    [Required]
    [MaxLength(20)]
    public List<string> SupportedNoiseTypes { get; set; } = [];

    [Required]
    public Dictionary<string, string> Parameters { get; set; } = [];

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Tags is not null && Tags.Any(tag => string.IsNullOrWhiteSpace(tag) || tag.Length > 50))
        {
            yield return new ValidationResult("Each tag must contain 1 to 50 characters.", new[] { nameof(Tags) });
        }

        if (SupportedDimensions is not null && SupportedDimensions.Any(dimension => dimension is not (2 or 3)))
        {
            yield return new ValidationResult("Supported dimensions can only contain 2 and 3.", new[] { nameof(SupportedDimensions) });
        }

        if (SupportedNoiseTypes is not null &&
            SupportedNoiseTypes.Any(noiseType => string.IsNullOrWhiteSpace(noiseType) || noiseType.Length > 100))
        {
            yield return new ValidationResult("Each noise type must contain 1 to 100 characters.", new[] { nameof(SupportedNoiseTypes) });
        }

        if (Parameters is not null)
        {
            if (Parameters.Count > 30)
            {
                yield return new ValidationResult("A method can contain at most 30 parameters.", new[] { nameof(Parameters) });
            }

            if (Parameters.Any(parameter =>
                    string.IsNullOrWhiteSpace(parameter.Key) || parameter.Key.Length > 50 ||
                    parameter.Key.Contains('.') || parameter.Key.Contains('$') || parameter.Key.Contains('\0') ||
                    parameter.Value is null || parameter.Value.Length > 500))
            {
                yield return new ValidationResult(
                    "Parameter names must contain 1 to 50 characters without '.', '$', or null characters. Values must be strings of at most 500 characters.",
                    new[] { nameof(Parameters) });
            }
        }
    }
}

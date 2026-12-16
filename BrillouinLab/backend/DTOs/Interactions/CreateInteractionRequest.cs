using System.ComponentModel.DataAnnotations;
using BrillouinRecommendation.Models;

namespace BrillouinRecommendation.DTOs.Interactions;

public sealed class CreateInteractionRequest : IValidatableObject
{
    [Required]
    [RegularExpression("^[a-fA-F0-9]{24}$", ErrorMessage = "MethodId must be a valid MongoDB ObjectId.")]
    public string MethodId { get; set; } = string.Empty;

    [RegularExpression("^[a-fA-F0-9]{24}$", ErrorMessage = "ImageId must be a valid MongoDB ObjectId.")]
    public string? ImageId { get; set; }

    [Required]
    [EnumDataType(typeof(InteractionAction))]
    public InteractionAction? Action { get; set; }

    [Range(1, 5)]
    public int? Rating { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (Action == InteractionAction.Rating && !Rating.HasValue)
        {
            yield return new ValidationResult(
                "A rating action requires a rating from 1 to 5.", new[] { nameof(Rating) });
        }

        if (Action.HasValue && Action != InteractionAction.Rating && Rating.HasValue)
        {
            yield return new ValidationResult(
                "Only a rating action can contain a rating value.", new[] { nameof(Rating) });
        }
    }
}

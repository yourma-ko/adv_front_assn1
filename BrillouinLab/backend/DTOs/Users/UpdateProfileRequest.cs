using System.ComponentModel.DataAnnotations;

namespace BrillouinRecommendation.DTOs.Users;

public sealed class UpdateProfileRequest
{
    [Required]
    [StringLength(100)]
    public string DisplayName { get; set; } = string.Empty;

    [StringLength(500)]
    public string ResearchArea { get; set; } = string.Empty;
}

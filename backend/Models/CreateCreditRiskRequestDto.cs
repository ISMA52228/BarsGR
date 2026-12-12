using System.ComponentModel.DataAnnotations;

namespace BarsGR.Api.Models;

public class CreateCreditRiskRequestDto
{
    [Required]
    [StringLength(80, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CreditProductId { get; set; }

    [Required]
    [StringLength(500, MinimumLength = 10)]
    public string Description { get; set; } = string.Empty;
}

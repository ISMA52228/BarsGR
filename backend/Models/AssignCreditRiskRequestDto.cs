using System.ComponentModel.DataAnnotations;

namespace BarsGR.Api.Models;

public class AssignCreditRiskRequestDto
{
    [Required]
    [Range(1, int.MaxValue)]
    public int AssigneeId { get; set; }
}

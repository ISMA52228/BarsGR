using System.ComponentModel.DataAnnotations;

namespace BarsGR.Api.Models;

public class ChangeCreditRiskRequestStatusDto
{
    [Required]
    [RegularExpression("^(New|InProgress|Closed|Cancelled)$")]
    public string Status { get; set; } = string.Empty;
}

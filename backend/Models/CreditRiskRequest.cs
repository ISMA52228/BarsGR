namespace BarsGR.Api.Models;

public class CreditRiskRequest
{
    public int Id { get; set; }
    public string Number { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CreditProductId { get; set; }
    public string Status { get; set; } = "New";
    public DateTime CreatedAt { get; set; }
    public int CreatedByUserId { get; set; }
    public int? AssigneeId { get; set; }

    public CreditProduct CreditProduct { get; set; } = null!;
    public User CreatedByUser { get; set; } = null!;
    public User? Assignee { get; set; }
}

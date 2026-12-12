namespace BarsGR.Api.Models;

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;

    public ICollection<CreditRiskRequest> CreatedRequests { get; set; } = new List<CreditRiskRequest>();
    public ICollection<CreditRiskRequest> AssignedRequests { get; set; } = new List<CreditRiskRequest>();
}

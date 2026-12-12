namespace BarsGR.Api.Models;

public class CreditProduct
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    public ICollection<CreditRiskRequest> Requests { get; set; } = new List<CreditRiskRequest>();
}

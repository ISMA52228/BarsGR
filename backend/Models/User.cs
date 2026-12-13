namespace BarsGR.Api.Models;

public static class AppRoles
{
    public const string CreditManager = "CreditManager";
    public const string CreditAnalyst = "CreditAnalyst";
    public const string DepartmentHead = "DepartmentHead";
}

public class User
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string Role { get; set; } = AppRoles.CreditAnalyst;
    public string PasswordHash { get; set; } = string.Empty;

    public ICollection<CreditRiskRequest> CreatedRequests { get; set; } = new List<CreditRiskRequest>();
    public ICollection<CreditRiskRequest> AssignedRequests { get; set; } = new List<CreditRiskRequest>();
}

using System.ComponentModel.DataAnnotations;

namespace BarsGR.Api.Auth;

public class LoginRequest
{
    [Required, StringLength(80, MinimumLength = 3)]
    public string Login { get; set; } = string.Empty;

    [Required, StringLength(100, MinimumLength = 8)]
    public string Password { get; set; } = string.Empty;
}

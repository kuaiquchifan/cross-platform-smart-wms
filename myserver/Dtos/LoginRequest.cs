using System.ComponentModel.DataAnnotations;

namespace myserver.Dtos;

public class LoginRequest
{
    [Required, StringLength(100, MinimumLength = 1)]
    public string UserName { get; init; } = string.Empty;

    [Required, StringLength(200, MinimumLength = 1)]
    public string Password { get; init; } = string.Empty;
}
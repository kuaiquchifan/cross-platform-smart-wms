using System.ComponentModel.DataAnnotations;

namespace myserver.Dtos;

public class RegisterRequest
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string UserName { get; set; } = string.Empty;

    [Required]
    [StringLength(200, MinimumLength = 6)]
    public string Password { get; set; } = string.Empty;
}
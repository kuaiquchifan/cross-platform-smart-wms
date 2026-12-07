namespace myclient.Dtos;

public class LoginResult
{
    public string? AccessToken { get; set; }
    public string? UserName { get; init; }
    public string? DisplayName { get; init; }
}
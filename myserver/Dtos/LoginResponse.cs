namespace myserver.Dtos;
public class LoginResponse
{
    public LoginResponse(
        string accessToken,
        DateTimeOffset expiresAt,
        string userName,
        string displayName)
    {
        AccessToken = accessToken;
        ExpiresAt = expiresAt;
        UserName = userName;
        DisplayName = displayName;
    }

    public string AccessToken { get; }
    public DateTimeOffset ExpiresAt { get; }
    public string UserName { get; }
    public string DisplayName { get; }
}
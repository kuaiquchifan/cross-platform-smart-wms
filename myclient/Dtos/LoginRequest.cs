namespace myclient.Dtos;

public class LoginRequest
{
    public LoginRequest(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }

    public string UserName { get; }
    public string Password { get; }
}
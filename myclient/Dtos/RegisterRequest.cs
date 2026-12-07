namespace myclient.Dtos;

public class RegisterRequest
{
    public RegisterRequest(string userName, string password)
    {
        UserName = userName;
        Password = password;
    }

    public string UserName { get; }
    public string Password { get; }
}
namespace myserver.Dtos;

public class RegisterResponse
{
    public RegisterResponse(bool succeeded)
    {
        Succeeded = succeeded;
    }

    public bool Succeeded { get; }
}
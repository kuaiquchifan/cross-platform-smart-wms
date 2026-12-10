namespace myserver.Dtos;

public class UserProfileResponse
{
    public UserProfileResponse(
        string userName,
        string displayName,
        string? email,
        string? phoneNumber)
    {
        UserName = userName;
        DisplayName = displayName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public string UserName { get; }
    public string DisplayName { get; }
    public string? Email { get; }
    public string? PhoneNumber { get; }
}
namespace myclient.Dtos;

public class UserProfile
{
    public string UserName { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class UpdateProfileRequest
{
    public UpdateProfileRequest(
        string displayName,
        string? email,
        string? phoneNumber)
    {
        DisplayName = displayName;
        Email = email;
        PhoneNumber = phoneNumber;
    }

    public string DisplayName { get; set; }
    public string? Email { get; set; }
    public string? PhoneNumber { get; set; }
}

public class ChangePasswordRequest
{
    public ChangePasswordRequest(
        string currentPassword,
        string newPassword)
    {
        CurrentPassword = currentPassword;
        NewPassword = newPassword;
    }

    public string CurrentPassword { get; set; }
    public string NewPassword { get; set; }
}
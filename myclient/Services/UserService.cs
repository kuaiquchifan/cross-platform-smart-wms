using myclient.Dtos;

namespace myclient.Services;
public class UserService
{
    private readonly IApiService _apiService;

    public UserService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public Task<UserProfile?> GetProfileAsync() =>
        _apiService.GetAsync<UserProfile>("api/users/profile");

    public Task<UserProfile?> UpdateProfileAsync(
        string displayName,
        string? email,
        string? phoneNumber) =>
        _apiService.PutAsync<UpdateProfileRequest, UserProfile>(
            "api/users/profile",
            new(displayName, email, phoneNumber));

    public Task ChangePasswordAsync(
        string currentPassword,
        string newPassword) =>
        _apiService.PutAsync(
            "api/users/password",
            new ChangePasswordRequest(
                currentPassword,
                newPassword));
}
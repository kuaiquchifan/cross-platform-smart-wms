public interface IAuthService
{
    Task<bool> LoginAsync(string userName, string password);
    Task<bool> RegisterAsync(string userName, string password);
    Task LogoutAsync();
    Task<string?> GetAccessTokenAsync();
}
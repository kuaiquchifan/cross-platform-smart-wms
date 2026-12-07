using System.Net.Http.Json;
using myclient.Dtos;
using System.Net.Http.Headers;
namespace myclient.Services;

// 这个文件负责实现IApiService的接口
public class ApiService : IApiService
{
    private readonly HttpClient _httpClient;

    private readonly ILocalStorageService _localStorage;

    public ApiService(
        HttpClient httpClient,
        ILocalStorageService localStorage)
    {
        _httpClient = httpClient;
        _localStorage = localStorage;
    }

    public async Task<T?> GetAsync<T>(
    string path,
    CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(
            HttpMethod.Get,
            path);

        AddAuthorization(request);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<T>(
            cancellationToken: cancellationToken);
    }

    public async Task<TResponse?> PostAsync<TRequest, TResponse>(
        string path,
        TRequest value,
        CancellationToken cancellationToken = default)
    {
        using var response = await _httpClient.PostAsJsonAsync(
            path,
            value,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(
            cancellationToken: cancellationToken);
    }

    public async Task<TResponse?> PutAsync<TRequest, TResponse>(
    string path,
    TRequest value,
    CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, path)
        {
            Content = JsonContent.Create(value)
        };

        AddAuthorization(request);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();

        return await response.Content.ReadFromJsonAsync<TResponse>(
            cancellationToken: cancellationToken);
    }

    public async Task PutAsync<TRequest>(
        string path,
        TRequest value,
        CancellationToken cancellationToken = default)
    {
        using var request = new HttpRequestMessage(HttpMethod.Put, path)
        {
            Content = JsonContent.Create(value)
        };

        AddAuthorization(request);

        using var response = await _httpClient.SendAsync(
            request,
            cancellationToken);

        response.EnsureSuccessStatusCode();
    }
    private void AddAuthorization(HttpRequestMessage request)
    {
        var accessToken = _localStorage.Get("access_token");
        if (!string.IsNullOrWhiteSpace(accessToken))
        {
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);
        }
    }
}

public class AuthService : IAuthService
{
    private const string AccessTokenKey = "access_token";

    private readonly IApiService _apiService;
    private readonly ILocalStorageService _localStorage;

    public AuthService(
        IApiService apiService,
        ILocalStorageService localStorage)
    {
        _apiService = apiService;
        _localStorage = localStorage;
    }

    public async Task<bool> LoginAsync(
        string userName,
        string password)
    {
        var result = await _apiService
            .PostAsync<LoginRequest, LoginResult>(
                "api/auth/login",
                new LoginRequest(userName, password));

        if (string.IsNullOrWhiteSpace(result?.AccessToken))
            return false;


        // _localStorage.Set(AccessTokenKey, result.AccessToken);
        _localStorage.Set("access_token", result.AccessToken);
        _localStorage.Set("user_name", result.UserName ?? userName);
        _localStorage.Set("display_name", result.DisplayName ?? result.UserName ?? userName);

        return true;
    }

    public async Task<bool> RegisterAsync(
        string userName,
        string password)
    {
        var result = await _apiService.PostAsync<
            RegisterRequest,
            RegisterResult>(
            "api/auth/register",
            new RegisterRequest(userName, password));

        return result?.Succeeded == true;
    }


    public Task LogoutAsync()
    {
        // _localStorage.Remove(AccessTokenKey);
        _localStorage.Remove("access_token");
        _localStorage.Remove("user_name");
        _localStorage.Remove("display_name");
        return Task.CompletedTask;
    }

    public Task<string?> GetAccessTokenAsync()
    {
        return Task.FromResult(
            _localStorage.Get(AccessTokenKey));
    }
}
using Prism.Commands;
using Prism.Mvvm;
using myclient.Services;
namespace myclient.ViewModels;

public class UserProfileViewModel : BindableBase
{
    private readonly UserService _userService;
    private string _userName = string.Empty;
    private string _displayName = string.Empty;
    private string _phoneNumber = string.Empty;
    private string _email = string.Empty;
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _statusMessage = string.Empty;
    

    public string UserName
    {
        get => _userName;
        set => SetProperty(ref _userName, value);
    }

    public string DisplayName
    {
        get => _displayName;
        set => SetProperty(ref _displayName, value);
    }

    public string PhoneNumber
    {
        get => _phoneNumber;
        set => SetProperty(ref _phoneNumber, value);
    }

    public string Email
    {
        get => _email;
        set => SetProperty(ref _email, value);
    }

    public string CurrentPassword
    {
        get => _currentPassword;
        set => SetProperty(ref _currentPassword, value);
    }

    public string NewPassword
    {
        get => _newPassword;
        set => SetProperty(ref _newPassword, value);
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set => SetProperty(ref _confirmPassword, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public DelegateCommand SaveProfileCommand { get; }
    public DelegateCommand ChangePasswordCommand { get; }

    public UserProfileViewModel(UserService userService)
    {
        _userService = userService;
        SaveProfileCommand =
            new DelegateCommand(async () => await SaveProfileAsync());

        ChangePasswordCommand =
            new DelegateCommand(
                async () => await ChangePasswordAsync(),
                CanChangePassword)
                .ObservesProperty(() => CurrentPassword)
                .ObservesProperty(() => NewPassword)
                .ObservesProperty(() => ConfirmPassword);
    }

    private bool CanChangePassword() =>
        !string.IsNullOrWhiteSpace(CurrentPassword) &&
        !string.IsNullOrWhiteSpace(NewPassword) &&
        NewPassword == ConfirmPassword;

    private async Task SaveProfileAsync()
    {
        try
        {
            var profile = await _userService.UpdateProfileAsync(
                DisplayName,
                Email,
                PhoneNumber);

            if (profile is null)
            {
                StatusMessage = "服务器没有返回保存结果";
                return;
            }

            UserName = profile.UserName;
            DisplayName = profile.DisplayName;
            Email = profile.Email ?? string.Empty;
            PhoneNumber = profile.PhoneNumber ?? string.Empty;
            StatusMessage = "个人信息保存成功";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = $"保存失败：{ex.Message}";
        }
    }

    private async Task ChangePasswordAsync()
    {
        try
        {
            await _userService.ChangePasswordAsync(
                CurrentPassword,
                NewPassword);

            CurrentPassword = string.Empty;
            NewPassword = string.Empty;
            ConfirmPassword = string.Empty;

            StatusMessage = "密码修改成功";
        }
        catch (HttpRequestException ex)
        {
            StatusMessage = $"密码修改失败：{ex.Message}";
        }
    }

    public async Task LoadAsync()
    {
        try
        {
            var profile = await _userService.GetProfileAsync();

            if (profile is null)
            {
                StatusMessage = "没有读取到用户资料";
                return;
            }

            UserName = profile.UserName;
            DisplayName = profile.DisplayName;
            Email = profile.Email ?? string.Empty;
            PhoneNumber = profile.PhoneNumber ?? string.Empty;
            StatusMessage = string.Empty;
        }
        catch (HttpRequestException ex)
        {
            StatusMessage =
                $"用户资料加载失败：{ex.Message}";
        }
        catch (TaskCanceledException)
        {
            StatusMessage = "加载用户资料超时";
        }
    }
}
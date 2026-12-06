using myclient.Services;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;

namespace myclient.ViewModels;

public class RegisterViewModel : BindableBase, INavigatedAware
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _confirmPassword = string.Empty;
    private string _errorMessage = string.Empty;
    private bool _isBusy;

    public string Title => "注册";

    public string UserName
    {
        get => _userName;
        set
        {
            if (SetProperty(ref _userName, value) &&
                !string.IsNullOrWhiteSpace(ErrorMessage))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string Password
    {
        get => _password;
        set
        {
            if (SetProperty(ref _password, value) &&
                !string.IsNullOrWhiteSpace(ErrorMessage))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string ConfirmPassword
    {
        get => _confirmPassword;
        set
        {
            if (SetProperty(ref _confirmPassword, value) &&
                !string.IsNullOrWhiteSpace(ErrorMessage))
            {
                ErrorMessage = string.Empty;
            }
        }
    }

    public string ErrorMessage
    {
        get => _errorMessage;
        set
        {
            if (SetProperty(ref _errorMessage, value))
            {
                RaisePropertyChanged(nameof(HasError));
            }
        }
    }

    public bool HasError => !string.IsNullOrWhiteSpace(ErrorMessage);

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RegisterCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand RegisterCommand { get; }
    public DelegateCommand NavigateToLoginCommand { get; }
    public DelegateCommand GoBackCommand { get; }

    public RegisterViewModel(
        IAuthService authService,
        INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;

        RegisterCommand = new DelegateCommand(
            async () => await RegisterAsync(),
            () => !IsBusy);

        NavigateToLoginCommand =
            new DelegateCommand(async () =>
                await _navigationService.NavigateAsync("LoginPage"));

        GoBackCommand =
            new DelegateCommand(async () =>
                await _navigationService.GoBackAsync());
    }

    public void OnNavigatedTo(INavigationParameters parameters)
    {
    }

    public void OnNavigatedFrom(INavigationParameters parameters)
    {
    }

    private async Task RegisterAsync()
    {
        if (UserName.Trim().Length < 3)
        {
            ErrorMessage = "用户名至少需要 3 个字符";
            return;
        }

        if (Password.Length < 6)
        {
            ErrorMessage = "密码至少需要 6 个字符";
            return;
        }

        if (!string.Equals(
                Password,
                ConfirmPassword,
                StringComparison.Ordinal))
        {
            ErrorMessage = "两次输入的密码不一致";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            var result = await _authService.RegisterAsync(
                UserName.Trim(),
                Password);

            if (!result)
            {
                ErrorMessage = "注册失败，用户名可能已经被使用";
                return;
            }

            var parameters = new NavigationParameters
            {
                { "UserName", UserName.Trim() },
                { "RegistrationSucceeded", true }
            };

            await _navigationService.NavigateAsync(
                "LoginPage",
                parameters);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"注册失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }
}
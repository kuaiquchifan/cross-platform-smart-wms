using myclient.Services;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;

namespace myclient.ViewModels;

public class LoginViewModel : BindableBase, INavigatedAware
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;

    private string _userName = string.Empty;
    private string _password = string.Empty;
    private string _errorMessage = string.Empty;
    private string _successMessage = string.Empty;
    private bool _isBusy;

    public string Title => "登录";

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
    public string SuccessMessage
    {
        get => _successMessage;
        set
        {
            if (SetProperty(ref _successMessage, value))
            {
                RaisePropertyChanged(nameof(HasSuccess));
            }
        }
    }

    public bool HasSuccess =>
        !string.IsNullOrWhiteSpace(SuccessMessage);

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                LoginCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public DelegateCommand LoginCommand { get; }
    public DelegateCommand NavigateToRegisterCommand { get; }
    public DelegateCommand GoBackCommand { get; }

    public LoginViewModel(
        IAuthService authService,
        INavigationService navigationService)
    {
        _authService = authService;
        _navigationService = navigationService;

        LoginCommand = new DelegateCommand(
            async () => await LoginAsync(),
            () => !IsBusy);

        NavigateToRegisterCommand =
            new DelegateCommand(async () =>
                await _navigationService.NavigateAsync("RegisterPage"));

        GoBackCommand =
            new DelegateCommand(async () =>
                await _navigationService.GoBackAsync());
    }

    public void OnNavigatedTo(INavigationParameters parameters)
    {
        if (parameters.TryGetValue<string>(
                "UserName",
                out var userName))
        {
            UserName = userName;
        }

        if (parameters.TryGetValue<bool>(
                "RegistrationSucceeded",
                out var registrationSucceeded)
            && registrationSucceeded)
        {
            SuccessMessage = "注册成功，请使用新账户登录";
        }
    }

    public void OnNavigatedFrom(INavigationParameters parameters)
    {
    }

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(UserName))
        {
            ErrorMessage = "请输入用户名";
            return;
        }

        if (string.IsNullOrWhiteSpace(Password))
        {
            ErrorMessage = "请输入密码";
            return;
        }

        try
        {
            IsBusy = true;
            ErrorMessage = string.Empty;

            var result = await _authService.LoginAsync(
                UserName.Trim(),
                Password);

            if (!result)
            {
                ErrorMessage = "用户名或密码错误";
                return;
            }

            await _navigationService.NavigateAsync("UserDashboardPage");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"登录失败：{ex.Message}";
        }
        finally
        {
            IsBusy = false;
        }
    }

}
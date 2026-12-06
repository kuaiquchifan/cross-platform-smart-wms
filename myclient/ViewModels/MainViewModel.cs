using Prism.Commands;
using Prism.Navigation;

namespace myclient.ViewModels;

public class MainViewModel : INavigationAware
{
    private readonly INavigationService _navigationService;

    public string Title => "Smart WMS";

    public DelegateCommand NavigateToLoginCommand { get; }
    public DelegateCommand NavigateToRegisterCommand { get; }

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;

        NavigateToLoginCommand =
            new DelegateCommand(NavigateToLogin);

        NavigateToRegisterCommand =
            new DelegateCommand(NavigateToRegister);
    }

    public void OnNavigatedTo(INavigationParameters parameters)
    {
    }

    public void OnNavigatedFrom(INavigationParameters parameters)
    {
    }

    private async void NavigateToLogin()
    {
        await _navigationService.NavigateAsync("LoginPage");
    }

    private async void NavigateToRegister()
    {
        await _navigationService.NavigateAsync("RegisterPage");
    }
}
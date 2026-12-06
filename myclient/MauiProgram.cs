using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Prism;
using Prism.Ioc;
using Prism.Navigation;
using Syncfusion.Maui.Toolkit.Hosting;
using myclient.Services;
using myclient.ViewModels;
using myclient.Views;

namespace myclient;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureSyncfusionToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            })
            .UsePrism(prism =>
            {
                prism
                    .ConfigureServices(services =>
                    {
                        services.AddHttpClient<IApiService, ApiService>(client =>
                        {
                            client.BaseAddress =
                                new Uri("http://localhost:5041/");
                            client.Timeout = TimeSpan.FromSeconds(30);
                        });

                        services.AddSingleton<IAuthService, AuthService>();
                        services.AddSingleton<
                            ILocalStorageService,
                            LocalStorageService>();
                        services.AddSingleton<IDeviceService, DeviceService>();
                        services.AddSingleton<
                            IWarehouseService,
                            WarehouseService>();
                    })
                    .RegisterTypes(container =>
                    {
                        container.RegisterForNavigation<MainPage, MainViewModel>();
                        container.RegisterForNavigation<LoginPage, LoginViewModel>();
                        container.RegisterForNavigation<RegisterPage, RegisterViewModel>();
                        container.RegisterForNavigation<UserDashboardPage,UserDashboardViewModel>();

                        // ContentView 只需要注册 ViewModel。
                        container.Register<UserProfileViewModel>();
                        container.Register<RealTimeInventoryViewModel>();
                        container.Register<InboundOperationViewModel>();
                        container.Register<OutboundOperationViewModel>();
                        container.Register<BasicDataViewModel>();
                        container.Register<ReportCenterViewModel>();
                        container.Register<MessageCenterViewModel>();
                        container.Register<UserService>();
                    })
                    .OnInitialized(container =>
                    {
                        var navigationService =
                            container.Resolve<INavigationService>();

                        navigationService
                            .CreateBuilder()
                            .AddSegment<MainPage>()
                            .NavigateAsync();
                    });
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}
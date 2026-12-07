using myclient.Models;
using myclient.Services;
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;

namespace myclient.ViewModels;

public class UserDashboardViewModel :
    BindableBase,
    INavigatedAware
{
    private readonly IAuthService _authService;
    private readonly INavigationService _navigationService;
    private readonly ILocalStorageService _localStorage;
    
    private bool _isRealTimeInventoryPageVisible = true;
    private bool _isInboundOperationPageVisible;
    private bool _isOutboundOperationPageVisible;
    private bool _isBasicDataPageVisible;
    private bool _isReportCenterPageVisible;
    private bool _isMessageCenterVisible;
    private bool _isUserProfilePageVisible;

    private string _selectedModule = "库存管理";

    private string _userName = "用户";

    public string UserName
    {
        get => _userName;
        private set
        {
            if (SetProperty(ref _userName, value))
            {
                RaisePropertyChanged(nameof(UserInitial));
            }
        }
    }

    public string UserInitial =>
    string.IsNullOrWhiteSpace(UserName)
        ? "?"
        : UserName[..1];

    public RealTimeInventoryViewModel InventoryViewModel { get; }
    public InboundOperationViewModel InboundOperationViewModel { get; }
    public OutboundOperationViewModel OutboundOperationViewModel { get; }
    public BasicDataViewModel BasicDataViewModel { get; }
    public ReportCenterViewModel ReportCenterViewModel { get; }
    public MessageCenterViewModel MessageCenterViewModel { get; }
    public UserProfileViewModel ProfileViewModel { get; }


    public bool IsRealTimeInventoryPageVisible
    {
        get => _isRealTimeInventoryPageVisible;
        private set =>
            SetProperty(ref _isRealTimeInventoryPageVisible, value);
    }

    public bool IsInboundOperationPageVisible
    {
        get => _isInboundOperationPageVisible;
        private set =>
            SetProperty(ref _isInboundOperationPageVisible, value);
    }

    public bool IsOutboundOperationPageVisible
    {
        get => _isOutboundOperationPageVisible;
        private set =>
            SetProperty(ref _isOutboundOperationPageVisible, value);
    }
    public bool IsBasicDataPageVisible
    {
        get => _isBasicDataPageVisible;
        private set =>
            SetProperty(ref _isBasicDataPageVisible, value);
    }

    public bool IsReportCenterPageVisible
    {
        get => _isReportCenterPageVisible;
        private set =>
            SetProperty(ref _isReportCenterPageVisible, value);
    }

    public bool IsMessageCenterVisible
    {
        get => _isMessageCenterVisible;
        private set =>
            SetProperty(ref _isMessageCenterVisible, value);
    }

    public bool IsUserProfilePageVisible
    {
        get => _isUserProfilePageVisible;
        private set =>
            SetProperty(ref _isUserProfilePageVisible, value);
    }
    public bool IsWelcomeVisible =>
        !IsRealTimeInventoryPageVisible &&
        !IsInboundOperationPageVisible &&
        !IsOutboundOperationPageVisible &&
        !IsBasicDataPageVisible &&
        !IsReportCenterPageVisible &&
        !IsMessageCenterVisible&&
        !IsUserProfilePageVisible;


    public string SelectedModule
    {
        get => _selectedModule;
        private set =>
            SetProperty(ref _selectedModule, value);
    }

    public IReadOnlyList<MenuItemModel> MenuItems { get; }

    public DelegateCommand<MenuItemModel> SelectMenuCommand { get; }
    public DelegateCommand LogoutCommand { get; }
    public DelegateCommand ShowProfileCommand { get; }
    
    public UserDashboardViewModel(
        IAuthService authService,
        INavigationService navigationService,
        ILocalStorageService localStorage,
        RealTimeInventoryViewModel inventoryViewModel,
        InboundOperationViewModel inboundOperationViewModel,
        OutboundOperationViewModel outboundOperationViewModel,
        BasicDataViewModel basicDataViewModel,
        ReportCenterViewModel reportCenterViewModel,
        MessageCenterViewModel messageCenterViewModel,
        UserProfileViewModel profileViewModel)
    {
        _authService = authService;
        _navigationService = navigationService;
        _localStorage = localStorage;

        InventoryViewModel = inventoryViewModel;
        InboundOperationViewModel = inboundOperationViewModel;
        OutboundOperationViewModel = outboundOperationViewModel;
        BasicDataViewModel = basicDataViewModel;
        ReportCenterViewModel = reportCenterViewModel;
        MessageCenterViewModel = messageCenterViewModel;
        ProfileViewModel = profileViewModel;
        SelectMenuCommand =
            new DelegateCommand<MenuItemModel>(SelectMenu);

        LogoutCommand =
            new DelegateCommand(async () => await LogoutAsync());
        // ShowProfileCommand =
        //     new DelegateCommand(ShowProfile);
        ShowProfileCommand = new DelegateCommand(async () => await ShowProfileAsync());
        MenuItems =
        [
            new()
            {
                Title = "实时库存",
                Icon = "库存",
                NavigateCommand = SelectMenuCommand,
                IsSelected = true
            },
            new()
            {
                Title = "入库作业",
                Icon = "入库",
                NavigateCommand = SelectMenuCommand
            },
            new()
            {
                Title = "出库作业",
                Icon = "出库",
                NavigateCommand = SelectMenuCommand
            },
            new()
            {
                Title = "基础资料",
                Icon = "基础",
                NavigateCommand = SelectMenuCommand
            },
            new()
            {
                Title = "报表中心",
                Icon = "报表",
                NavigateCommand = SelectMenuCommand
            },
            new()
            {
                Title = "消息中心",
                Icon = "消息",
                NavigateCommand = SelectMenuCommand
            }
        ];
    }

    public void OnNavigatedTo(INavigationParameters parameters)
    {
        UserName =
            _localStorage.Get("display_name")
            ?? _localStorage.Get("user_name")
            ?? "用户";
    }

    public void OnNavigatedFrom(INavigationParameters parameters)
    {
    }

    private async Task ShowProfileAsync()
    {
        foreach (var item in MenuItems)
        {
            item.IsSelected = false;
        }

        IsRealTimeInventoryPageVisible = false;
        IsInboundOperationPageVisible = false;
        IsOutboundOperationPageVisible = false;
        IsBasicDataPageVisible = false;
        IsReportCenterPageVisible = false;
        IsMessageCenterVisible = false;
        IsUserProfilePageVisible = true;

        RaisePropertyChanged(nameof(IsWelcomeVisible));

        await ProfileViewModel.LoadAsync();
    }

    private void SelectMenu(MenuItemModel? menuItem)
    {
        if (menuItem is null)
        {
            return;
        }

        // 原有菜单选中逻辑
        IsUserProfilePageVisible = false;

        foreach (var item in MenuItems)
        {
            item.IsSelected = ReferenceEquals(item, menuItem);
        }

        SelectedModule = menuItem.Title;
        IsRealTimeInventoryPageVisible = menuItem.Title == "实时库存";
        IsInboundOperationPageVisible = menuItem.Title == "入库作业";
        IsOutboundOperationPageVisible = menuItem.Title == "出库作业";
        IsBasicDataPageVisible = menuItem.Title == "基础资料";
        IsReportCenterPageVisible = menuItem.Title == "报表中心";
        IsMessageCenterVisible = menuItem.Title == "消息中心";
        RaisePropertyChanged(nameof(IsWelcomeVisible));
    }

    private async Task LogoutAsync()
    {
        await _authService.LogoutAsync();
        await _navigationService.NavigateAsync("/MainPage");
    }
}
using Prism.Commands;
using Prism.Mvvm;
using Prism.Navigation;
using myclient.Services;

namespace myclient.ViewModels;

public class RealTimeInventoryViewModel : BindableBase, INavigatedAware
{
    private readonly IWarehouseService _warehouseService;

    private bool _isBusy;
    private int _totalInventory;
    private int _pendingInbound;
    private int _pendingOutbound;
    private int _lowStockCount;
    private string _statusMessage = "等待加载数据";

    private int _availableInventory;
    private int _reservedInventory;
    private int _skuCount;
    private int _batchSerialCount;
    private int _countingTaskCount;
    private int _transferTaskCount;


    

    public bool IsBusy
    {
        get => _isBusy;
        set
        {
            if (SetProperty(ref _isBusy, value))
                RaisePropertyChanged(nameof(IsNotBusy));
        }
    }

    public bool IsNotBusy => !IsBusy;

    public int TotalInventory
    {
        get => _totalInventory;
        set => SetProperty(ref _totalInventory, value);
    }

    public int PendingInbound
    {
        get => _pendingInbound;
        set => SetProperty(ref _pendingInbound, value);
    }

    public int PendingOutbound
    {
        get => _pendingOutbound;
        set => SetProperty(ref _pendingOutbound, value);
    }

    public int LowStockCount
    {
        get => _lowStockCount;
        set => SetProperty(ref _lowStockCount, value);
    }

    public string StatusMessage
    {
        get => _statusMessage;
        set => SetProperty(ref _statusMessage, value);
    }

    public int AvailableInventory
    {
        get => _availableInventory;
        set
        {
            if (SetProperty(ref _availableInventory, value))
                RaiseInventoryProgressChanged();
        }
    }

    public int ReservedInventory
    {
        get => _reservedInventory;
        set
        {
            if (SetProperty(ref _reservedInventory, value))
                RaiseInventoryProgressChanged();
        }
    }

    public int SkuCount
    {
        get => _skuCount;
        set => SetProperty(ref _skuCount, value);
    }

    public int BatchSerialCount
    {
        get => _batchSerialCount;
        set => SetProperty(ref _batchSerialCount, value);
    }

    public int CountingTaskCount
    {
        get => _countingTaskCount;
        set => SetProperty(ref _countingTaskCount, value);
    }

    public int TransferTaskCount
    {
        get => _transferTaskCount;
        set => SetProperty(ref _transferTaskCount, value);
    }


    private int InventoryProgressMaximum =>
        Math.Max(
            1,
            Math.Max(
                AvailableInventory,
                Math.Max(ReservedInventory, PendingInbound)));

    public double AvailableInventoryProgress =>
        (double)AvailableInventory / InventoryProgressMaximum;

    public double ReservedInventoryProgress =>
        (double)ReservedInventory / InventoryProgressMaximum;

    public double PendingInboundProgress =>
        (double)PendingInbound / InventoryProgressMaximum;

    private void RaiseInventoryProgressChanged()
    {
        RaisePropertyChanged(nameof(AvailableInventoryProgress));
        RaisePropertyChanged(nameof(ReservedInventoryProgress));
        RaisePropertyChanged(nameof(PendingInboundProgress));
    }

    public DelegateCommand RefreshCommand { get; }

    public RealTimeInventoryViewModel(IWarehouseService warehouseService)
    {
        _warehouseService = warehouseService;

        RefreshCommand = new DelegateCommand(
            async () => await LoadAsync(),
            () => IsNotBusy);
        
        LoadDemoData();
    }

    private void LoadDemoData()
    {
        TotalInventory = 12850;
        AvailableInventory = 10620;
        ReservedInventory = 1670;
        PendingInbound = 360;
        PendingOutbound = 200;

        LowStockCount = 8;
        SkuCount = 328;
        BatchSerialCount = 1260;
        CountingTaskCount = 4;
        TransferTaskCount = 6;

        StatusMessage =
            $"演示数据 · 更新于 {DateTime.Now:HH:mm:ss}";
    }
    public async void OnNavigatedTo(INavigationParameters parameters)
    {
        await LoadAsync();
    }

    public void OnNavigatedFrom(INavigationParameters parameters)
    {
    }

    private async Task LoadAsync()
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            RefreshCommand.RaiseCanExecuteChanged();

            var dashboard =
                await _warehouseService.GetDashboardAsync();

            var hasRealData =
                dashboard.TotalInventory > 0 ||
                dashboard.PendingInbound > 0 ||
                dashboard.PendingOutbound > 0 ||
                dashboard.LowStockCount > 0;

            if (!hasRealData)
            {
                LoadDemoData();
                return;
            }

            TotalInventory = dashboard.TotalInventory;
            AvailableInventory = dashboard.AvailableInventory;
            ReservedInventory = dashboard.ReservedInventory;
            PendingInbound = dashboard.PendingInbound;
            PendingOutbound = dashboard.PendingOutbound;
            LowStockCount = dashboard.LowStockCount;
            SkuCount = dashboard.SkuCount;
            BatchSerialCount = dashboard.BatchSerialCount;
            CountingTaskCount = dashboard.CountingTaskCount;
            TransferTaskCount = dashboard.TransferTaskCount;

            StatusMessage =
                $"最后更新：{DateTime.Now:yyyy-MM-dd HH:mm:ss}";
        }
        catch (Exception)
        {
            LoadDemoData();
        }
        finally
        {
            IsBusy = false;
            RefreshCommand.RaiseCanExecuteChanged();
        }
    }
}
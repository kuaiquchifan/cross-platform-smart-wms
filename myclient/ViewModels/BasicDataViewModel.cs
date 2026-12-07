using Prism.Commands;
using Prism.Mvvm;

namespace myclient.ViewModels;

public class BasicDataViewModel : BindableBase
{
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    private int _warehouseCount = 4;
    private int _zoneCount = 18;
    private int _shelfCount = 126;
    private int _locationCount = 2480;
    private int _usedLocationCount = 1986;
    private int _materialCount = 1256;
    private int _supplierCount = 86;
    private int _customerCount = 238;

    public bool IsBusy
    {
        get => _isBusy;
        private set
        {
            if (SetProperty(ref _isBusy, value))
            {
                RaisePropertyChanged(nameof(IsNotBusy));
                RefreshCommand.RaiseCanExecuteChanged();
            }
        }
    }

    public bool IsNotBusy => !IsBusy;

    public string StatusMessage
    {
        get => _statusMessage;
        private set => SetProperty(ref _statusMessage, value);
    }

    public int WarehouseCount
    {
        get => _warehouseCount;
        private set => SetProperty(ref _warehouseCount, value);
    }

    public int ZoneCount
    {
        get => _zoneCount;
        private set => SetProperty(ref _zoneCount, value);
    }

    public int ShelfCount
    {
        get => _shelfCount;
        private set => SetProperty(ref _shelfCount, value);
    }

    public int LocationCount
    {
        get => _locationCount;
        private set
        {
            if (SetProperty(ref _locationCount, value))
            {
                RaiseLocationPropertiesChanged();
            }
        }
    }

    public int UsedLocationCount
    {
        get => _usedLocationCount;
        private set
        {
            if (SetProperty(ref _usedLocationCount, value))
            {
                RaiseLocationPropertiesChanged();
            }
        }
    }

    public int AvailableLocationCount =>
        Math.Max(0, LocationCount - UsedLocationCount);

    public int MaterialCount
    {
        get => _materialCount;
        private set => SetProperty(ref _materialCount, value);
    }

    public int SupplierCount
    {
        get => _supplierCount;
        private set => SetProperty(ref _supplierCount, value);
    }

    public int CustomerCount
    {
        get => _customerCount;
        private set => SetProperty(ref _customerCount, value);
    }

    public double LocationUsageProgress =>
        LocationCount <= 0
            ? 0
            : (double)UsedLocationCount / LocationCount;

    public double LocationUsagePercent =>
        LocationUsageProgress * 100;

    public IReadOnlyList<LocationOverviewItem> LocationOverviews
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<BasicDataRecentItem> RecentItems
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<StorageStatusItem> StorageStatusItems
    {
        get;
        private set;
    } = [];

    public DelegateCommand RefreshCommand { get; }

    public BasicDataViewModel()
    {
        RefreshCommand = new DelegateCommand(
            async () => await RefreshAsync(),
            () => IsNotBusy);

        LoadDemoData();
    }

    private async Task RefreshAsync()
    {
        if (IsBusy)
        {
            return;
        }

        IsBusy = true;

        try
        {
            await Task.Delay(400);
            LoadDemoData();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void LoadDemoData()
    {
        WarehouseCount = 4;
        ZoneCount = 18;
        ShelfCount = 126;
        LocationCount = 2480;
        UsedLocationCount = 1986;
        MaterialCount = 1256;
        SupplierCount = 86;
        CustomerCount = 238;

        LocationOverviews =
        [
            new("一号主仓", "原料区", 720, 586),
            new("一号主仓", "成品区", 620, 528),
            new("二号仓库", "包装区", 480, 354),
            new("三号仓库", "退货区", 360, 286),
            new("立体仓库", "高架区", 300, 232)
        ];

        RecentItems =
        [
            new("M-100286", "工业控制主板", "物料档案", "电子原料", "已启用"),
            new("S-001028", "华新电子有限公司", "供应商", "原材料供应", "已启用"),
            new("C-002318", "南方智能装备", "客户", "重点客户", "已启用"),
            new("A01-B02-L03", "A01库区二层", "库位资料", "普通存储", "使用中"),
            new("WH-004", "立体仓库", "仓库资料", "自动化仓库", "已启用")
        ];

        StorageStatusItems =
        [
            new("满库位", 126, "#D13438"),
            new("已占用", 1180, "#1976D2"),
            new("部分占用", 680, "#F9A825"),
            new("空闲库位", 494, "#2E7D32")
        ];

        StatusMessage =
            $"演示数据 · 更新于 {DateTime.Now:HH:mm:ss}";

        RaisePropertyChanged(nameof(LocationOverviews));
        RaisePropertyChanged(nameof(RecentItems));
        RaisePropertyChanged(nameof(StorageStatusItems));
    }

    private void RaiseLocationPropertiesChanged()
    {
        RaisePropertyChanged(nameof(AvailableLocationCount));
        RaisePropertyChanged(nameof(LocationUsageProgress));
        RaisePropertyChanged(nameof(LocationUsagePercent));
    }
}

public record LocationOverviewItem(
    string Warehouse,
    string Zone,
    int TotalCount,
    int UsedCount)
{
    public int AvailableCount => TotalCount - UsedCount;

    public double UsageProgress =>
        TotalCount <= 0
            ? 0
            : (double)UsedCount / TotalCount;

    public double UsagePercent => UsageProgress * 100;
}

public record BasicDataRecentItem(
    string Code,
    string Name,
    string DataType,
    string Category,
    string Status);

public record StorageStatusItem(
    string Status,
    int Count,
    string ColorHex);
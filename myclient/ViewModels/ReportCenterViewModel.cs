using Prism.Commands;
using Prism.Mvvm;

namespace myclient.ViewModels;

public class ReportCenterViewModel : BindableBase
{
    private bool _isBusy;
    private string _statusMessage = string.Empty;
    private string _searchText = string.Empty;
    private DateTime _startDate = DateTime.Today.AddDays(-7);
    private DateTime _endDate = DateTime.Today;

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

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                RefreshFilteredRows();
            }
        }
    }

    public DateTime StartDate
    {
        get => _startDate;
        set => SetProperty(ref _startDate, value);
    }

    public DateTime EndDate
    {
        get => _endDate;
        set => SetProperty(ref _endDate, value);
    }

    public int InboundCount { get; private set; }
    public int OutboundCount { get; private set; }
    public int InventoryTurnoverRate { get; private set; }
    public int CountingDifferenceCount { get; private set; }
    public int OperationLogCount { get; private set; }
    public int WarningCount { get; private set; }

    public IReadOnlyList<InventoryFlowTrendItem> TrendItems
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<TurnoverStatisticItem> TurnoverItems
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<WarningStatisticItem> WarningItems
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<CountingDifferenceItem> CountingDifferenceItems
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<OperationLogItem> OperationLogs
    {
        get;
        private set;
    } = [];

    public IReadOnlyList<OperationLogItem> FilteredOperationLogs
    {
        get;
        private set;
    } = [];

    public DelegateCommand RefreshCommand { get; }

    public ReportCenterViewModel()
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
        InboundCount = 1258;
        OutboundCount = 1086;
        InventoryTurnoverRate = 32;
        CountingDifferenceCount = 16;
        OperationLogCount = 286;
        WarningCount = 24;

        TrendItems =
        [
            new("12-01", 186, 142),
            new("12-02", 224, 178),
            new("12-03", 168, 156),
            new("12-04", 246, 214),
            new("12-05", 192, 185),
            new("12-06", 138, 126),
            new("12-07", 104, 85)
        ];

        TurnoverItems =
        [
            new("电子原料", 42),
            new("包装材料", 36),
            new("成品", 31),
            new("设备配件", 24)
        ];

        WarningItems =
        [
            new("库存不足", 9, "#D13438"),
            new("库存积压", 5, "#F9A825"),
            new("临期物料", 6, "#EF6C00"),
            new("库位异常", 4, "#6D5BD0")
        ];

        CountingDifferenceItems =
        [
            new("M-100286", "工业控制主板", 120, 118, -2, "李伟"),
            new("M-100372", "包装纸箱", 560, 566, 6, "王芳"),
            new("M-100518", "不锈钢螺栓", 890, 884, -6, "张强"),
            new("M-100624", "温度传感器", 76, 78, 2, "赵敏"),
            new("M-100731", "工业润滑油", 42, 41, -1, "李伟")
        ];

        OperationLogs =
        [
            new("2026-12-03 15:48", "管理员", "采购入库", "完成采购单 PO-2026120801 入库"),
            new("2026-12-03 15:32", "王芳", "扫码复核", "复核销售出库单 SO-2026120792"),
            new("2026-12-03 15:12", "张强", "库存盘点", "完成 A01 库区盘点任务"),
            new("2026-12-03 14:56", "李伟", "库位调整", "调整库位 A01-B02-L03 库存"),
            new("2026-12-03 14:21", "赵敏", "物料维护", "更新工业传感器物料档案"),
            new("2026-12-03 13:48", "管理员", "预警处理", "处理包装材料库存预警")
        ];

        StatusMessage =
            $"统计区间 {StartDate:yyyy-MM-dd} 至 {EndDate:yyyy-MM-dd} · 更新于 {DateTime.Now:HH:mm:ss}";

        RaisePropertyChanged(nameof(InboundCount));
        RaisePropertyChanged(nameof(OutboundCount));
        RaisePropertyChanged(nameof(InventoryTurnoverRate));
        RaisePropertyChanged(nameof(CountingDifferenceCount));
        RaisePropertyChanged(nameof(OperationLogCount));
        RaisePropertyChanged(nameof(WarningCount));
        RaisePropertyChanged(nameof(TrendItems));
        RaisePropertyChanged(nameof(TurnoverItems));
        RaisePropertyChanged(nameof(WarningItems));
        RaisePropertyChanged(nameof(CountingDifferenceItems));
        RaisePropertyChanged(nameof(OperationLogs));

        RefreshFilteredRows();
    }

    private void RefreshFilteredRows()
    {
        var keyword = SearchText?.Trim();

        FilteredOperationLogs = string.IsNullOrWhiteSpace(keyword)
            ? OperationLogs
            : OperationLogs
                .Where(item =>
                    item.Operator.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||
                    item.Operation.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase) ||
                    item.Description.Contains(
                        keyword,
                        StringComparison.OrdinalIgnoreCase))
                .ToList();

        RaisePropertyChanged(nameof(FilteredOperationLogs));
    }
}

public record InventoryFlowTrendItem(
    string Date,
    int Inbound,
    int Outbound)
{
    public double InboundHeight => Math.Max(10, Inbound * 0.55);
    public double OutboundHeight => Math.Max(10, Outbound * 0.55);
}

public record TurnoverStatisticItem(
    string Category,
    int Rate)
{
    public double Progress => Math.Max(0, Math.Min(1, Rate / 50d));
}

public record WarningStatisticItem(
    string WarningType,
    int Count,
    string ColorHex)
{
    public double Progress => Math.Max(0, Math.Min(1, Count / 10d));
}

public record CountingDifferenceItem(
    string MaterialCode,
    string MaterialName,
    int BookQuantity,
    int ActualQuantity,
    int Difference,
    string Operator);

public record OperationLogItem(
    string OperationTime,
    string Operator,
    string Operation,
    string Description);
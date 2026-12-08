using Prism.Commands;
using Prism.Mvvm;

namespace myclient.ViewModels;

public class OutboundOperationViewModel : BindableBase
{
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    private int _salesOutboundCount;
    private int _productionMaterialCount;
    private int _transferOutboundCount;
    private int _otherOutboundCount;
    private int _pickingTaskCount;
    private int _optimizedRouteCount;
    private int _scanReviewCount;

    private int _waitingPickingCount;
    private int _waitingReviewCount;
    private int _completedCount;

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

    public int SalesOutboundCount
    {
        get => _salesOutboundCount;
        private set => SetProperty(ref _salesOutboundCount, value);
    }

    public int ProductionMaterialCount
    {
        get => _productionMaterialCount;
        private set => SetProperty(ref _productionMaterialCount, value);
    }

    public int TransferOutboundCount
    {
        get => _transferOutboundCount;
        private set => SetProperty(ref _transferOutboundCount, value);
    }

    public int OtherOutboundCount
    {
        get => _otherOutboundCount;
        private set => SetProperty(ref _otherOutboundCount, value);
    }

    public int PickingTaskCount
    {
        get => _pickingTaskCount;
        private set => SetProperty(ref _pickingTaskCount, value);
    }

    public int OptimizedRouteCount
    {
        get => _optimizedRouteCount;
        private set => SetProperty(ref _optimizedRouteCount, value);
    }

    public int ScanReviewCount
    {
        get => _scanReviewCount;
        private set => SetProperty(ref _scanReviewCount, value);
    }

    public int WaitingPickingCount
    {
        get => _waitingPickingCount;
        private set => SetProperty(ref _waitingPickingCount, value);
    }

    public int WaitingReviewCount
    {
        get => _waitingReviewCount;
        private set => SetProperty(ref _waitingReviewCount, value);
    }

    public int CompletedCount
    {
        get => _completedCount;
        private set => SetProperty(ref _completedCount, value);
    }

    public int TotalOutboundCount =>
        SalesOutboundCount +
        ProductionMaterialCount +
        TransferOutboundCount +
        OtherOutboundCount;

    public int TotalTaskCount =>
        WaitingPickingCount +
        WaitingReviewCount +
        CompletedCount;

    public double SalesOutboundProgress =>
        ToProgress(SalesOutboundCount, TypeMaximum);

    public double ProductionMaterialProgress =>
        ToProgress(ProductionMaterialCount, TypeMaximum);

    public double TransferOutboundProgress =>
        ToProgress(TransferOutboundCount, TypeMaximum);

    public double OtherOutboundProgress =>
        ToProgress(OtherOutboundCount, TypeMaximum);

    public double WaitingPickingProgress =>
        ToProgress(WaitingPickingCount, TaskMaximum);

    public double WaitingReviewProgress =>
        ToProgress(WaitingReviewCount, TaskMaximum);

    public double CompletedProgress =>
        ToProgress(CompletedCount, TaskMaximum);

    public IReadOnlyList<OutboundTrendItem> TrendItems
    {
        get;
        private set;
    } = Array.Empty<OutboundTrendItem>();

    public DelegateCommand RefreshCommand { get; }

    private int TypeMaximum =>
        Math.Max(
            1,
            Math.Max(
                SalesOutboundCount,
                Math.Max(
                    ProductionMaterialCount,
                    Math.Max(
                        TransferOutboundCount,
                        OtherOutboundCount))));

    private int TaskMaximum =>
        Math.Max(
            1,
            Math.Max(
                WaitingPickingCount,
                Math.Max(
                    WaitingReviewCount,
                    CompletedCount)));

    public OutboundOperationViewModel()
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
        SalesOutboundCount = 168;
        ProductionMaterialCount = 96;
        TransferOutboundCount = 42;
        OtherOutboundCount = 18;

        PickingTaskCount = 54;
        OptimizedRouteCount = 36;
        ScanReviewCount = 286;

        WaitingPickingCount = 54;
        WaitingReviewCount = 28;
        CompletedCount = 242;

        TrendItems =
        [
            new("08:00", 36),
            new("10:00", 68),
            new("12:00", 49),
            new("14:00", 92),
            new("16:00", 114),
            new("18:00", 76)
        ];

        StatusMessage =
            $"演示数据 · 更新于 {DateTime.Now:HH:mm:ss}";

        RaisePropertyChanged(nameof(TotalOutboundCount));
        RaisePropertyChanged(nameof(TotalTaskCount));
        RaisePropertyChanged(nameof(TrendItems));

        RaisePropertyChanged(nameof(SalesOutboundProgress));
        RaisePropertyChanged(nameof(ProductionMaterialProgress));
        RaisePropertyChanged(nameof(TransferOutboundProgress));
        RaisePropertyChanged(nameof(OtherOutboundProgress));

        RaisePropertyChanged(nameof(WaitingPickingProgress));
        RaisePropertyChanged(nameof(WaitingReviewProgress));
        RaisePropertyChanged(nameof(CompletedProgress));
    }

    private static double ToProgress(int value, int maximum)
    {
        return maximum <= 0
            ? 0
            : (double)value / maximum;
    }
}

public record OutboundTrendItem(string Time, int Count)
{
    public double BarHeight => Math.Max(12, Count * 1.1);
}
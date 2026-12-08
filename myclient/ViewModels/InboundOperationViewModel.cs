using Prism.Commands;
using Prism.Mvvm;

namespace myclient.ViewModels;

public class InboundOperationViewModel : BindableBase
{
    private bool _isBusy;
    private string _statusMessage = string.Empty;

    private int _purchaseInboundCount;
    private int _productionInboundCount;
    private int _returnInboundCount;
    private int _otherInboundCount;
    private int _shelvingCount;
    private int _scanInboundCount;

    private int _waitingInspectionCount;
    private int _waitingShelvingCount;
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

    public int PurchaseInboundCount
    {
        get => _purchaseInboundCount;
        private set => SetProperty(ref _purchaseInboundCount, value);
    }

    public int ProductionInboundCount
    {
        get => _productionInboundCount;
        private set => SetProperty(ref _productionInboundCount, value);
    }

    public int ReturnInboundCount
    {
        get => _returnInboundCount;
        private set => SetProperty(ref _returnInboundCount, value);
    }

    public int OtherInboundCount
    {
        get => _otherInboundCount;
        private set => SetProperty(ref _otherInboundCount, value);
    }

    public int ShelvingCount
    {
        get => _shelvingCount;
        private set => SetProperty(ref _shelvingCount, value);
    }

    public int ScanInboundCount
    {
        get => _scanInboundCount;
        private set => SetProperty(ref _scanInboundCount, value);
    }

    public int WaitingInspectionCount
    {
        get => _waitingInspectionCount;
        private set => SetProperty(ref _waitingInspectionCount, value);
    }

    public int WaitingShelvingCount
    {
        get => _waitingShelvingCount;
        private set => SetProperty(ref _waitingShelvingCount, value);
    }

    public int CompletedCount
    {
        get => _completedCount;
        private set => SetProperty(ref _completedCount, value);
    }

    public int TotalInboundCount =>
        PurchaseInboundCount +
        ProductionInboundCount +
        ReturnInboundCount +
        OtherInboundCount;

    public int TotalTaskCount =>
        WaitingInspectionCount +
        WaitingShelvingCount +
        CompletedCount;

    public double PurchaseInboundProgress =>
        ToProgress(PurchaseInboundCount, TypeMaximum);

    public double ProductionInboundProgress =>
        ToProgress(ProductionInboundCount, TypeMaximum);

    public double ReturnInboundProgress =>
        ToProgress(ReturnInboundCount, TypeMaximum);

    public double OtherInboundProgress =>
        ToProgress(OtherInboundCount, TypeMaximum);

    public double WaitingInspectionProgress =>
        ToProgress(WaitingInspectionCount, TaskMaximum);

    public double WaitingShelvingProgress =>
        ToProgress(WaitingShelvingCount, TaskMaximum);

    public double CompletedProgress =>
        ToProgress(CompletedCount, TaskMaximum);

    public IReadOnlyList<InboundTrendItem> TrendItems { get; private set; } =
        Array.Empty<InboundTrendItem>();

    public DelegateCommand RefreshCommand { get; }

    private int TypeMaximum =>
        Math.Max(
            1,
            Math.Max(
                PurchaseInboundCount,
                Math.Max(
                    ProductionInboundCount,
                    Math.Max(ReturnInboundCount, OtherInboundCount))));

    private int TaskMaximum =>
        Math.Max(
            1,
            Math.Max(
                WaitingInspectionCount,
                Math.Max(WaitingShelvingCount, CompletedCount)));

    public InboundOperationViewModel()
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
        PurchaseInboundCount = 186;
        ProductionInboundCount = 128;
        ReturnInboundCount = 42;
        OtherInboundCount = 24;
        ShelvingCount = 68;
        ScanInboundCount = 312;

        WaitingInspectionCount = 32;
        WaitingShelvingCount = 68;
        CompletedCount = 280;

        TrendItems =
        [
            new("08:00", 42),
            new("10:00", 76),
            new("12:00", 58),
            new("14:00", 112),
            new("16:00", 93),
            new("18:00", 132)
        ];

        StatusMessage =
            $"演示数据 · 更新于 {DateTime.Now:HH:mm:ss}";

        RaisePropertyChanged(nameof(TrendItems));
        RaisePropertyChanged(nameof(TotalInboundCount));
        RaisePropertyChanged(nameof(TotalTaskCount));

        RaisePropertyChanged(nameof(PurchaseInboundProgress));
        RaisePropertyChanged(nameof(ProductionInboundProgress));
        RaisePropertyChanged(nameof(ReturnInboundProgress));
        RaisePropertyChanged(nameof(OtherInboundProgress));

        RaisePropertyChanged(nameof(WaitingInspectionProgress));
        RaisePropertyChanged(nameof(WaitingShelvingProgress));
        RaisePropertyChanged(nameof(CompletedProgress));
    }

    private static double ToProgress(int value, int maximum)
    {
        return maximum <= 0
            ? 0
            : (double)value / maximum;
    }
}

public record InboundTrendItem(string Time, int Count)
{
    public double BarHeight => Math.Max(12, Count * 1.1);
}
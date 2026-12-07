public interface IWarehouseService
{
    Task<WarehouseDashboard> GetDashboardAsync(
        CancellationToken cancellationToken = default);
}

public class WarehouseDashboard
{
    public int TotalInventory { get; init; }
    public int PendingInbound { get; init; }
    public int PendingOutbound { get; init; }
    public int LowStockCount { get; init; }

    public int AvailableInventory { get; init; }
    public int ReservedInventory { get; init; }
    public int SkuCount { get; init; }
    public int BatchSerialCount { get; init; }
    public int CountingTaskCount { get; init; }
    public int TransferTaskCount { get; init; }
}
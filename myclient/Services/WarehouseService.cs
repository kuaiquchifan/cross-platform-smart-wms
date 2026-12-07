namespace myclient.Services;


public class WarehouseService : IWarehouseService
{
    private readonly IApiService _apiService;

    public WarehouseService(IApiService apiService)
    {
        _apiService = apiService;
    }

    public async Task<WarehouseDashboard> GetDashboardAsync(
        CancellationToken cancellationToken = default)
    {
        return await _apiService
            .GetAsync<WarehouseDashboard>(
                "api/warehouse/dashboard",
                cancellationToken)
            ?? new WarehouseDashboard();
    }
}
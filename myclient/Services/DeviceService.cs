namespace myclient.Services;

public class DeviceService : IDeviceService
{
    public string DeviceName => DeviceInfo.Current.Name;

    public string PlatformName =>
        DeviceInfo.Current.Platform.ToString();

    public Task<string?> ScanBarcodeAsync()
    {
        return Task.FromResult<string?>(null);
    }
}

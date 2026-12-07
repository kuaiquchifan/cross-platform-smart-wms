public interface IDeviceService
{
    string DeviceName { get; }
    string PlatformName { get; }
    Task<string?> ScanBarcodeAsync();
}
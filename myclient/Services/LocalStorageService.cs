namespace myclient.Services;

public class LocalStorageService : ILocalStorageService
{
    public string? Get(string key)
    {
        return Preferences.Default.Get<string?>(key, null);
    }

    public void Set(string key, string value)
    {
        Preferences.Default.Set(key, value);
    }

    public void Remove(string key)
    {
        Preferences.Default.Remove(key);
    }
}
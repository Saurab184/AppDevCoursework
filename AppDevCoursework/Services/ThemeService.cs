using Microsoft.JSInterop;

namespace AppDevCoursework.Services;

public sealed class ThemeService
{
    private const string StorageKey = "app_theme";
    public const string LightTheme = "light";
    public const string DarkTheme = "dark";

    public string CurrentTheme { get; private set; }

    public bool IsDark => CurrentTheme == DarkTheme;

    public event Action? ThemeChanged;

    public ThemeService()
    {
        var saved = Preferences.Default.Get(StorageKey, LightTheme);
        CurrentTheme = saved == DarkTheme ? DarkTheme : LightTheme;
    }

    public async Task InitializeAsync(IJSRuntime js)
    {
        try
        {
            await js.InvokeVoidAsync("gradewellTheme.set", CurrentTheme);
        }
        catch
        {
            // Ignore transient JS interop errors during early startup/teardown.
        }
    }

    public async Task ToggleAsync(IJSRuntime js)
    {
        CurrentTheme = IsDark ? LightTheme : DarkTheme;
        Preferences.Default.Set(StorageKey, CurrentTheme);
        ThemeChanged?.Invoke();

        try
        {
            await js.InvokeVoidAsync("gradewellTheme.set", CurrentTheme);
        }
        catch
        {
            // Preferences already persisted the choice.
        }
    }
}

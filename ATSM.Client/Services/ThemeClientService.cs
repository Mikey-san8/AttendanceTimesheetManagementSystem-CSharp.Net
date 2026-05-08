using Microsoft.JSInterop;

namespace ATSM.Client.Services
{
    public class ThemeClientService(IJSRuntime jsRuntime)
    {
        private string? _currentTheme;

        public event Action? OnThemeChanged;

        public async Task InitializeAsync()
        {
            // Try to load saved theme from localStorage
            var savedTheme = await jsRuntime.InvokeAsync<string>("localStorage.getItem", "theme");
            if (!string.IsNullOrEmpty(savedTheme) && (savedTheme == "dark" || savedTheme == "light"))
            {
                _currentTheme = savedTheme;
            }
            else
            {
                // Fallback to system preference
                _currentTheme = await GetSystemThemeAsync();
            }
            await ApplyThemeAsync(_currentTheme);
        }

        public async Task ToggleThemeAsync()
        {
            var newTheme = _currentTheme == "dark" ? "light" : "dark";
            await SetThemeAsync(newTheme);
        }

        public async Task SetThemeAsync(string theme)
        {
            if (theme != "dark" && theme != "light")
                throw new ArgumentException("Theme must be 'dark' or 'light'");

            if (_currentTheme == theme) return;

            _currentTheme = theme;
            await ApplyThemeAsync(theme);
            await jsRuntime.InvokeVoidAsync("localStorage.setItem", "theme", theme);
            OnThemeChanged?.Invoke();
        }

        public string GetCurrentTheme() => _currentTheme ?? "light";

        private async Task ApplyThemeAsync(string theme)
        {
            // Apply CSS class to the document root element
            await jsRuntime.InvokeVoidAsync("eval", $@"
                document.documentElement.classList.remove('dark', 'light');
                document.documentElement.classList.add('{theme}');
            ");
        }

        private async Task<string> GetSystemThemeAsync()
        {
            // Use JS to detect prefers-color-scheme
            return await jsRuntime.InvokeAsync<string>("eval", @"
                window.matchMedia('(prefers-color-scheme: dark)').matches ? 'dark' : 'light'
            ");
        }
    }
}
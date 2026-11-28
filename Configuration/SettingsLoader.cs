using System;
using System.IO;
using System.Text.Json;

namespace HubLink.Configuration;

public static class SettingsLoader
{
    public static AppSettings Load()
    {
        var path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        if (!File.Exists(path))
            return new AppSettings();

        try
        {
            var json = File.ReadAllText(path);
            var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
            return JsonSerializer.Deserialize<AppSettings>(json, options) ?? new AppSettings();
        }
        catch (Exception)
        {
            // Unreadable settings file: fall back to safe defaults.
            return new AppSettings();
        }
    }
}

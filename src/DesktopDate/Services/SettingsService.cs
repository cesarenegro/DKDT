using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using DesktopDate.Models;
using DesktopDate.Utilities;

namespace DesktopDate.Services;

public sealed class SettingsService
{
    private readonly LoggingService _loggingService;
    private readonly JsonSerializerOptions _serializerOptions;
    private readonly string _appDataDirectory;

    public SettingsService(LoggingService loggingService, string? baseDirectory = null)
    {
        _loggingService = loggingService;
        _appDataDirectory = baseDirectory ?? Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "DesktopDate");
        _serializerOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true,
            Converters = { new JsonStringEnumConverter() },
        };
    }

    public string SettingsPath => Path.Combine(_appDataDirectory, "settings.json");

    public string BackupPath => Path.Combine(_appDataDirectory, "settings.backup.json");

    public AppSettings Load()
    {
        Directory.CreateDirectory(_appDataDirectory);
        if (!File.Exists(SettingsPath))
        {
            var defaults = Normalize(new AppSettings());
            Save(defaults);
            return defaults;
        }

        try
        {
            var loaded = Deserialize(File.ReadAllText(SettingsPath));
            return Normalize(loaded);
        }
        catch (Exception exception)
        {
            _loggingService.Error("Settings load failed. Attempting recovery.", exception);
            PreserveInvalidSettings();
            return RecoverFromBackupOrDefaults();
        }
    }

    public void Save(AppSettings settings)
    {
        Directory.CreateDirectory(_appDataDirectory);
        var normalized = Normalize(settings.Clone());
        var json = JsonSerializer.Serialize(normalized, _serializerOptions);
        var tempPath = $"{SettingsPath}.tmp";
        File.WriteAllText(tempPath, json);

        _ = Deserialize(File.ReadAllText(tempPath));

        if (File.Exists(SettingsPath))
        {
            File.Copy(SettingsPath, BackupPath, true);
        }

        if (File.Exists(SettingsPath))
        {
            File.Replace(tempPath, SettingsPath, null, true);
        }
        else
        {
            File.Move(tempPath, SettingsPath);
        }

        foreach (var file in Directory.GetFiles(_appDataDirectory, "*.tmp"))
        {
            File.Delete(file);
        }
    }

    public AppSettings Normalize(AppSettings settings)
    {
        settings.SchemaVersion = 1;
        settings.ShowDay = settings.ShowDay || (!settings.ShowDate && !settings.ShowTime);
        settings.CultureName = NormalizeCultureName(settings.CultureName, settings.LanguageMode);
        settings.DayFormat = string.IsNullOrWhiteSpace(settings.DayFormat) ? "dddd" : settings.DayFormat.Trim();
        settings.DateFormat = string.IsNullOrWhiteSpace(settings.DateFormat) ? "dd MMMM yyyy" : settings.DateFormat.Trim();
        settings.TimeFormat24Hour = string.IsNullOrWhiteSpace(settings.TimeFormat24Hour) ? "HH:mm" : settings.TimeFormat24Hour.Trim();
        settings.TimeFormat12Hour = string.IsNullOrWhiteSpace(settings.TimeFormat12Hour) ? "h:mm tt" : settings.TimeFormat12Hour.Trim();
        settings.FontFamily = string.IsNullOrWhiteSpace(settings.FontFamily) ? "Segoe UI" : settings.FontFamily.Trim();
        settings.FontWeightName = string.IsNullOrWhiteSpace(settings.FontWeightName) ? "SemiBold" : settings.FontWeightName.Trim();
        settings.ForegroundHex = ColorParser.NormalizeHex(settings.ForegroundHex, "#FFFFFFFF");
        settings.PanelBackgroundHex = ColorParser.NormalizeHex(settings.PanelBackgroundHex, "#66000000");
        settings.WidgetOpacity = Clamp(settings.WidgetOpacity, 0.1, 1.0, 1.0);
        settings.PanelOpacity = Clamp(settings.PanelOpacity, 0.0, 1.0, 1.0);
        settings.ShadowOpacity = Clamp(settings.ShadowOpacity, 0.0, 1.0, 0.5);
        settings.DayFontSize = Clamp(settings.DayFontSize, 8, 144, 24);
        settings.DateFontSize = Clamp(settings.DateFontSize, 8, 192, 40);
        settings.TimeFontSize = Clamp(settings.TimeFontSize, 8, 144, 24);
        settings.PanelCornerRadius = Clamp(settings.PanelCornerRadius, 0, 64, 12);
        settings.PanelPadding = Clamp(settings.PanelPadding, 0, 64, 16);
        settings.PositionX = double.IsFinite(settings.PositionX) ? settings.PositionX : 64;
        settings.PositionY = double.IsFinite(settings.PositionY) ? settings.PositionY : 64;
        settings.HorizontalAnchor = NormalizeChoice(settings.HorizontalAnchor, "Left", "Left", "Center", "Right");
        settings.VerticalAnchor = NormalizeChoice(settings.VerticalAnchor, "Top", "Top", "Center", "Bottom");
        settings.TextAlignment = NormalizeChoice(settings.TextAlignment, "Left", "Left", "Center", "Right");
        settings.LineSpacing = Clamp(settings.LineSpacing, -16, 32, 0);
        settings.DpiScale = Clamp(settings.DpiScale, 0.5, 4.0, 1.0);
        settings.LanguageMode = NormalizeChoice(settings.LanguageMode, "System", "System", "English", "Italian");
        settings.HostMode = Enum.IsDefined(settings.HostMode) ? settings.HostMode : DesktopHostMode.StandardOverlay;
        return settings;
    }

    private AppSettings RecoverFromBackupOrDefaults()
    {
        try
        {
            if (File.Exists(BackupPath))
            {
                var recovered = Normalize(Deserialize(File.ReadAllText(BackupPath)));
                Save(recovered);
                return recovered;
            }
        }
        catch (Exception exception)
        {
            _loggingService.Error("Backup settings recovery failed.", exception);
        }

        var defaults = Normalize(new AppSettings());
        Save(defaults);
        return defaults;
    }

    private void PreserveInvalidSettings()
    {
        try
        {
            if (File.Exists(SettingsPath))
            {
                var invalidCopy = Path.Combine(_appDataDirectory, $"settings.invalid.{DateTime.Now:yyyyMMdd-HHmmss}.json");
                File.Move(SettingsPath, invalidCopy, true);
            }
        }
        catch (Exception exception)
        {
            _loggingService.Error("Failed to preserve invalid settings file.", exception);
        }
    }

    private AppSettings Deserialize(string contents)
    {
        return JsonSerializer.Deserialize<AppSettings>(contents, _serializerOptions) ?? new AppSettings();
    }

    private static double Clamp(double value, double min, double max, double fallback)
    {
        return !double.IsFinite(value) ? fallback : Math.Min(max, Math.Max(min, value));
    }

    private static string NormalizeChoice(string? value, string fallback, params string[] allowed)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return fallback;
        }

        var match = allowed.FirstOrDefault(item => string.Equals(item, value.Trim(), StringComparison.OrdinalIgnoreCase));
        return match ?? fallback;
    }

    private static string NormalizeCultureName(string? cultureName, string languageMode)
    {
        if (string.Equals(languageMode, "English", StringComparison.OrdinalIgnoreCase))
        {
            return "en-US";
        }

        if (string.Equals(languageMode, "Italian", StringComparison.OrdinalIgnoreCase))
        {
            return "it-IT";
        }

        if (string.IsNullOrWhiteSpace(cultureName))
        {
            return CultureInfo.CurrentCulture.Name;
        }

        try
        {
            _ = CultureInfo.GetCultureInfo(cultureName);
            return cultureName;
        }
        catch (CultureNotFoundException)
        {
            return CultureInfo.CurrentCulture.Name;
        }
    }
}

using System.Text.Json.Serialization;

namespace DesktopDate.Models;

public sealed class AppSettings
{
    public int SchemaVersion { get; set; } = 1;
    public bool ShowDay { get; set; } = true;
    public bool ShowDate { get; set; } = true;
    public bool ShowTime { get; set; } = true;
    public bool ShowSeconds { get; set; }
    public bool Use24HourTime { get; set; } = true;
    public string CultureName { get; set; } = string.Empty;
    public string DayFormat { get; set; } = "dddd";
    public string DateFormat { get; set; } = "dd MMMM yyyy";
    public string TimeFormat24Hour { get; set; } = "HH:mm";
    public string TimeFormat12Hour { get; set; } = "h:mm tt";
    public string FontFamily { get; set; } = "Segoe UI";
    public double DayFontSize { get; set; } = 24;
    public double DateFontSize { get; set; } = 40;
    public double TimeFontSize { get; set; } = 24;
    public string FontWeightName { get; set; } = "SemiBold";
    public string ForegroundHex { get; set; } = "#FFFFFFFF";
    public double WidgetOpacity { get; set; } = 1.0;
    public bool ShadowEnabled { get; set; } = true;
    public double ShadowOpacity { get; set; } = 0.5;
    public bool PanelEnabled { get; set; }
    public string PanelBackgroundHex { get; set; } = "#66000000";
    public double PanelOpacity { get; set; } = 1.0;
    public double PanelCornerRadius { get; set; } = 12;
    public double PanelPadding { get; set; } = 16;
    public string MonitorDeviceName { get; set; } = string.Empty;
    public double PositionX { get; set; } = 64;
    public double PositionY { get; set; } = 64;
    public string HorizontalAnchor { get; set; } = "Left";
    public string VerticalAnchor { get; set; } = "Top";
    public bool IsLocked { get; set; } = true;
    public bool StartWithWindows { get; set; }
    public bool LaunchHidden { get; set; }
    public bool IsVisible { get; set; } = true;
    public bool UppercaseWeekday { get; set; } = true;
    public string LanguageMode { get; set; } = "System";
    public string DateFormatPreset { get; set; } = "dd MMMM yyyy";
    public string TimeFormatPreset { get; set; } = "Auto";
    public string TextAlignment { get; set; } = "Left";
    public double LineSpacing { get; set; } = 0;
    public double DpiScale { get; set; } = 1.0;

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public DesktopHostMode HostMode { get; set; } = DesktopHostMode.StandardOverlay;

    public AppSettings Clone()
    {
        return (AppSettings)MemberwiseClone();
    }
}

using System.Collections.ObjectModel;
using System.Globalization;
using System.Windows.Media;
using DesktopDate.Models;
using DesktopDate.Utilities;

namespace DesktopDate.ViewModels;

public sealed class SettingsViewModel : BindableBase
{
    private AppSettings _settings;

    public SettingsViewModel(AppSettings settings, IEnumerable<string> monitorNames)
    {
        _settings = settings.Clone();
        MonitorNames = new ObservableCollection<string>(monitorNames);
        FontNames = new ObservableCollection<string>(Fonts.SystemFontFamilies.Select(family => family.Source).OrderBy(name => name));
    }

    public event EventHandler<AppSettings>? SettingsChanged;

    public ObservableCollection<string> MonitorNames { get; }
    public ObservableCollection<string> FontNames { get; }

    public bool ShowDay { get => _settings.ShowDay; set => SetAndNotify(() => _settings.ShowDay = value); }
    public bool ShowDate { get => _settings.ShowDate; set => SetAndNotify(() => _settings.ShowDate = value); }
    public bool ShowTime { get => _settings.ShowTime; set => SetAndNotify(() => _settings.ShowTime = value); }
    public bool ShowSeconds { get => _settings.ShowSeconds; set => SetAndNotify(() => _settings.ShowSeconds = value); }
    public bool Use24HourTime { get => _settings.Use24HourTime; set => SetAndNotify(() => _settings.Use24HourTime = value); }
    public bool StartWithWindows { get => _settings.StartWithWindows; set => SetAndNotify(() => _settings.StartWithWindows = value); }
    public bool LaunchHidden { get => _settings.LaunchHidden; set => SetAndNotify(() => _settings.LaunchHidden = value); }
    public string LanguageMode { get => _settings.LanguageMode; set => SetAndNotify(() => _settings.LanguageMode = value); }
    public string FontFamilyName { get => _settings.FontFamily; set => SetAndNotify(() => _settings.FontFamily = value); }
    public double DayFontSize { get => _settings.DayFontSize; set => SetAndNotify(() => _settings.DayFontSize = value); }
    public double DateFontSize { get => _settings.DateFontSize; set => SetAndNotify(() => _settings.DateFontSize = value); }
    public double TimeFontSize { get => _settings.TimeFontSize; set => SetAndNotify(() => _settings.TimeFontSize = value); }
    public string FontWeightName { get => _settings.FontWeightName; set => SetAndNotify(() => _settings.FontWeightName = value); }
    public string ForegroundHex { get => _settings.ForegroundHex; set => SetAndNotify(() => _settings.ForegroundHex = value); }
    public double WidgetOpacity { get => _settings.WidgetOpacity; set => SetAndNotify(() => _settings.WidgetOpacity = value); }
    public bool ShadowEnabled { get => _settings.ShadowEnabled; set => SetAndNotify(() => _settings.ShadowEnabled = value); }
    public double ShadowOpacity { get => _settings.ShadowOpacity; set => SetAndNotify(() => _settings.ShadowOpacity = value); }
    public bool PanelEnabled { get => _settings.PanelEnabled; set => SetAndNotify(() => _settings.PanelEnabled = value); }
    public string PanelBackgroundHex { get => _settings.PanelBackgroundHex; set => SetAndNotify(() => _settings.PanelBackgroundHex = value); }
    public double PanelOpacity { get => _settings.PanelOpacity; set => SetAndNotify(() => _settings.PanelOpacity = value); }
    public double PanelCornerRadius { get => _settings.PanelCornerRadius; set => SetAndNotify(() => _settings.PanelCornerRadius = value); }
    public double PanelPadding { get => _settings.PanelPadding; set => SetAndNotify(() => _settings.PanelPadding = value); }
    public string TextAlignment { get => _settings.TextAlignment; set => SetAndNotify(() => _settings.TextAlignment = value); }
    public double LineSpacing { get => _settings.LineSpacing; set => SetAndNotify(() => _settings.LineSpacing = value); }
    public bool UppercaseWeekday { get => _settings.UppercaseWeekday; set => SetAndNotify(() => _settings.UppercaseWeekday = value); }
    public string MonitorDeviceName { get => _settings.MonitorDeviceName; set => SetAndNotify(() => _settings.MonitorDeviceName = value); }
    public string HorizontalAnchor { get => _settings.HorizontalAnchor; set => SetAndNotify(() => _settings.HorizontalAnchor = value); }
    public string VerticalAnchor { get => _settings.VerticalAnchor; set => SetAndNotify(() => _settings.VerticalAnchor = value); }
    public double PositionX { get => _settings.PositionX; set => SetAndNotify(() => _settings.PositionX = value); }
    public double PositionY { get => _settings.PositionY; set => SetAndNotify(() => _settings.PositionY = value); }

    public string PreviewText
    {
        get
        {
            var cultureName = LanguageMode switch
            {
                "English" => "en-US",
                "Italian" => "it-IT",
                _ => CultureInfo.CurrentCulture.Name,
            };

            var culture = CultureInfo.GetCultureInfo(cultureName);
            var now = DateTime.Now;
            var lines = new List<string>();
            if (ShowDay)
            {
                var day = now.ToString("dddd", culture);
                lines.Add(UppercaseWeekday ? day.ToUpper(culture) : day);
            }

            if (ShowDate)
            {
                lines.Add(now.ToString("dd MMMM yyyy", culture).ToUpper(culture));
            }

            if (ShowTime)
            {
                lines.Add(now.ToString(ShowSeconds
                    ? (Use24HourTime ? "HH:mm:ss" : "h:mm:ss tt")
                    : (Use24HourTime ? "HH:mm" : "h:mm tt"), culture));
            }

            return string.Join(Environment.NewLine, lines);
        }
    }

    public AppSettings BuildSettings() => _settings.Clone();

    public void Replace(AppSettings settings)
    {
        _settings = settings.Clone();
        foreach (var propertyName in GetType().GetProperties().Select(property => property.Name))
        {
            RaisePropertyChanged(propertyName);
        }

        SettingsChanged?.Invoke(this, BuildSettings());
    }

    private void SetAndNotify(Action setter, [System.Runtime.CompilerServices.CallerMemberName] string? propertyName = null)
    {
        setter();
        RaisePropertyChanged(propertyName);
        RaisePropertyChanged(nameof(PreviewText));
        SettingsChanged?.Invoke(this, BuildSettings());
    }
}

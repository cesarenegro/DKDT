using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Effects;
using DesktopDate.Models;
using DesktopDate.Utilities;

namespace DesktopDate.ViewModels;

public sealed class WidgetViewModel : BindableBase
{
    private AppSettings _settings;
    private DateTime _currentTime;
    private string _dayText = string.Empty;
    private string _dateText = string.Empty;
    private string _timeText = string.Empty;
    private bool _isEditMode;

    public WidgetViewModel(AppSettings settings)
    {
        _settings = settings.Clone();
        _currentTime = DateTime.Now;
        RefreshDisplay();
    }

    public string DayText
    {
        get => _dayText;
        private set => SetProperty(ref _dayText, value);
    }

    public string DateText
    {
        get => _dateText;
        private set => SetProperty(ref _dateText, value);
    }

    public string TimeText
    {
        get => _timeText;
        private set => SetProperty(ref _timeText, value);
    }

    public Visibility DayVisibility => _settings.ShowDay ? Visibility.Visible : Visibility.Collapsed;
    public Visibility DateVisibility => _settings.ShowDate ? Visibility.Visible : Visibility.Collapsed;
    public Visibility TimeVisibility => _settings.ShowTime ? Visibility.Visible : Visibility.Collapsed;
    public System.Windows.Media.Brush ForegroundBrush => ColorParser.TryParseBrush(_settings.ForegroundHex, out var brush) ? brush : System.Windows.Media.Brushes.White;

    public System.Windows.Media.Brush PanelBrush
    {
        get
        {
            if (!_settings.PanelEnabled)
            {
                return System.Windows.Media.Brushes.Transparent;
            }

            if (ColorParser.TryParseBrush(_settings.PanelBackgroundHex, out var brush))
            {
                var clone = brush.Clone();
                clone.Opacity = _settings.PanelOpacity;
                clone.Freeze();
                return clone;
            }

            return System.Windows.Media.Brushes.Transparent;
        }
    }

    public FontWeight FontWeight => (FontWeight)new FontWeightConverter().ConvertFromString(_settings.FontWeightName)!;
    public string FontFamilyName => _settings.FontFamily;
    public double DayFontSize => _settings.DayFontSize;
    public double DateFontSize => _settings.DateFontSize;
    public double TimeFontSize => _settings.TimeFontSize;
    public double WidgetOpacity => _settings.WidgetOpacity;
    public Thickness ContentPadding => new(_settings.PanelPadding);
    public CornerRadius PanelCornerRadius => new(_settings.PanelCornerRadius);
    public Thickness EditOutlineThickness => _isEditMode ? new Thickness(1) : new Thickness(0);
    public System.Windows.Media.Brush EditOutlineBrush => _isEditMode ? System.Windows.Media.Brushes.White : System.Windows.Media.Brushes.Transparent;
    public Thickness DayMargin => new(0, 0, 0, _settings.LineSpacing);
    public Thickness DateMargin => new(0, 0, 0, _settings.LineSpacing);
    public TextAlignment TextAlignment => _settings.TextAlignment switch
    {
        "Center" => TextAlignment.Center,
        "Right" => TextAlignment.Right,
        _ => TextAlignment.Left,
    };

    public Effect? ShadowEffect => _settings.ShadowEnabled
        ? new DropShadowEffect
        {
            ShadowDepth = 2,
            BlurRadius = 4,
            Color = Colors.Black,
            Opacity = _settings.ShadowOpacity,
        }
        : null;

    public void ApplySettings(AppSettings settings)
    {
        _settings = settings.Clone();
        RefreshDisplay();
        RaiseAllVisualProperties();
    }

    public void UpdateTime(DateTime currentTime)
    {
        _currentTime = currentTime;
        RefreshDisplay();
    }

    public void SetEditMode(bool isEditMode)
    {
        _isEditMode = isEditMode;
        RaisePropertyChanged(nameof(EditOutlineThickness));
        RaisePropertyChanged(nameof(EditOutlineBrush));
    }

    private void RefreshDisplay()
    {
        var culture = ResolveCulture();
        DayText = _settings.ShowDay
            ? Format(_currentTime, _settings.DayFormat, culture, _settings.UppercaseWeekday)
            : string.Empty;
        DateText = _settings.ShowDate
            ? Format(_currentTime, _settings.DateFormat, culture, false).ToUpper(culture)
            : string.Empty;
        var timeFormat = _settings.ShowSeconds
            ? (_settings.Use24HourTime ? "HH:mm:ss" : "h:mm:ss tt")
            : (_settings.Use24HourTime ? _settings.TimeFormat24Hour : _settings.TimeFormat12Hour);
        TimeText = _settings.ShowTime ? _currentTime.ToString(timeFormat, culture) : string.Empty;
    }

    private CultureInfo ResolveCulture()
    {
        return CultureInfo.GetCultureInfo(string.IsNullOrWhiteSpace(_settings.CultureName)
            ? CultureInfo.CurrentCulture.Name
            : _settings.CultureName);
    }

    private static string Format(DateTime value, string format, CultureInfo culture, bool uppercase)
    {
        var text = value.ToString(format, culture);
        return uppercase ? text.ToUpper(culture) : text;
    }

    private void RaiseAllVisualProperties()
    {
        RaisePropertyChanged(nameof(DayVisibility));
        RaisePropertyChanged(nameof(DateVisibility));
        RaisePropertyChanged(nameof(TimeVisibility));
        RaisePropertyChanged(nameof(ForegroundBrush));
        RaisePropertyChanged(nameof(PanelBrush));
        RaisePropertyChanged(nameof(FontWeight));
        RaisePropertyChanged(nameof(FontFamilyName));
        RaisePropertyChanged(nameof(DayFontSize));
        RaisePropertyChanged(nameof(DateFontSize));
        RaisePropertyChanged(nameof(TimeFontSize));
        RaisePropertyChanged(nameof(WidgetOpacity));
        RaisePropertyChanged(nameof(ContentPadding));
        RaisePropertyChanged(nameof(PanelCornerRadius));
        RaisePropertyChanged(nameof(DayMargin));
        RaisePropertyChanged(nameof(DateMargin));
        RaisePropertyChanged(nameof(TextAlignment));
        RaisePropertyChanged(nameof(ShadowEffect));
        RefreshDisplay();
    }
}

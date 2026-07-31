using System.Windows.Media;

namespace DesktopDate.Utilities;

public static class ColorParser
{
    public static string NormalizeHex(string? value, string fallback)
    {
        return TryParseBrush(value, out _) ? value!.Trim() : fallback;
    }

    public static bool TryParseBrush(string? value, out SolidColorBrush brush)
    {
        brush = new SolidColorBrush(Colors.White);
        if (string.IsNullOrWhiteSpace(value))
        {
            return false;
        }

        try
        {
            if (System.Windows.Media.ColorConverter.ConvertFromString(value.Trim()) is System.Windows.Media.Color color)
            {
                brush = new SolidColorBrush(color);
                brush.Freeze();
                return true;
            }
        }
        catch (FormatException)
        {
        }

        return false;
    }
}

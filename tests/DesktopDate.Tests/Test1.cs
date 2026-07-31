using DesktopDate.Models;
using DesktopDate.Services;

namespace DesktopDate.Tests;

[TestClass]
public sealed class SettingsServiceTests
{
    [TestMethod]
    public void Normalize_ClampsInvalidValues_AndPreservesDefaults()
    {
        var tempRoot = Path.Combine(Path.GetTempPath(), "DesktopDate.Tests");
        var service = new SettingsService(new LoggingService(tempRoot), tempRoot);
        var settings = new AppSettings
        {
            WidgetOpacity = 10,
            DayFontSize = -1,
            HorizontalAnchor = "Invalid",
            VerticalAnchor = "Invalid",
            ForegroundHex = "bad",
            CultureName = "bad-culture",
        };

        var normalized = service.Normalize(settings);

        Assert.AreEqual(1.0, normalized.WidgetOpacity);
        Assert.AreEqual(8, normalized.DayFontSize);
        Assert.AreEqual("Left", normalized.HorizontalAnchor);
        Assert.AreEqual("Top", normalized.VerticalAnchor);
        Assert.AreEqual("#FFFFFFFF", normalized.ForegroundHex);
        Assert.AreEqual(System.Globalization.CultureInfo.CurrentCulture.Name, normalized.CultureName);
    }

    [TestMethod]
    public void AppSettings_Clone_ReturnsIndependentCopy()
    {
        var settings = new AppSettings { PositionX = 10, PositionY = 20 };
        var clone = settings.Clone();
        clone.PositionX = 50;

        Assert.AreEqual(10, settings.PositionX);
        Assert.AreEqual(50, clone.PositionX);
        Assert.AreEqual(20, clone.PositionY);
    }
}

namespace DesktopDate.Models;

public sealed class MonitorInfo
{
    public required string DeviceName { get; init; }

    public required string DisplayName { get; init; }

    public required double DpiScale { get; init; }

    public required double LogicalLeft { get; init; }

    public required double LogicalTop { get; init; }

    public required double LogicalWidth { get; init; }

    public required double LogicalHeight { get; init; }

    public required double WorkingAreaLeft { get; init; }

    public required double WorkingAreaTop { get; init; }

    public required double WorkingAreaWidth { get; init; }

    public required double WorkingAreaHeight { get; init; }
}

namespace DesktopDate.Utilities;

public static class Guard
{
    public static T NotNull<T>(T? value, string paramName)
        where T : class
    {
        return value ?? throw new ArgumentNullException(paramName);
    }
}

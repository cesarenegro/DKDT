namespace DesktopDate.Models;

public sealed class OperationResult
{
    public static OperationResult Success(string? message = null) => new(true, message);

    public static OperationResult Failure(string message) => new(false, message);

    private OperationResult(bool succeeded, string? message)
    {
        Succeeded = succeeded;
        Message = message ?? string.Empty;
    }

    public bool Succeeded { get; }

    public string Message { get; }
}

using System.IO.Pipes;
using System.Text;

namespace DesktopDate.Services;

public sealed class SingleInstanceService : IDisposable
{
    private const string MutexName = "DesktopDate.SingleInstance";
    private const string PipeName = "DesktopDate.SingleInstance.Pipe";
    private readonly LoggingService _loggingService;
    private Mutex? _mutex;
    private CancellationTokenSource? _cancellationTokenSource;
    private Task? _serverTask;

    public SingleInstanceService(LoggingService loggingService)
    {
        _loggingService = loggingService;
    }

    public event EventHandler? ActivationRequested;

    public bool TryAcquirePrimaryInstance()
    {
        _mutex = new Mutex(true, MutexName, out var createdNew);
        if (!createdNew)
        {
            return false;
        }

        _cancellationTokenSource = new CancellationTokenSource();
        _serverTask = Task.Run(() => RunPipeServerAsync(_cancellationTokenSource.Token));
        return true;
    }

    public void SignalPrimaryInstance()
    {
        try
        {
            using var client = new NamedPipeClientStream(".", PipeName, PipeDirection.Out);
            client.Connect(1000);
            var payload = Encoding.UTF8.GetBytes("SHOW_SETTINGS");
            client.Write(payload, 0, payload.Length);
            client.Flush();
        }
        catch (Exception exception)
        {
            _loggingService.Error("Failed to signal the primary instance.", exception);
        }
    }

    public void Dispose()
    {
        _cancellationTokenSource?.Cancel();
        _serverTask?.Wait(TimeSpan.FromSeconds(2));
        _cancellationTokenSource?.Dispose();
        _mutex?.Dispose();
    }

    private async Task RunPipeServerAsync(CancellationToken cancellationToken)
    {
        while (!cancellationToken.IsCancellationRequested)
        {
            try
            {
                using var server = new NamedPipeServerStream(PipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);
                await server.WaitForConnectionAsync(cancellationToken);
                var buffer = new byte[128];
                _ = await server.ReadAsync(buffer, cancellationToken);
                ActivationRequested?.Invoke(this, EventArgs.Empty);
            }
            catch (OperationCanceledException)
            {
                return;
            }
            catch (Exception exception)
            {
                _loggingService.Error("Single-instance server failed.", exception);
                await Task.Delay(1000, cancellationToken);
            }
        }
    }
}

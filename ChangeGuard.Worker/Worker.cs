namespace ChangeGuard.Worker;
public sealed class Worker(ILogger<Worker> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("ChangeGuard worker started.");
        await Task.Delay(Timeout.Infinite, stoppingToken);
    }
}

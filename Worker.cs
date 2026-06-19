namespace Onyx.Service.ScheduleWorker
{
    public class Worker(ILogger<Worker> logger, ScheduleManager manager) : BackgroundService
    {
        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                if (logger.IsEnabled(LogLevel.Information))
                {
                    logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
                }
                await manager.AddWeeklySchedules();

                await Task.Delay(TimeSpan.FromDays(7), stoppingToken);
            }
        }
    }
}

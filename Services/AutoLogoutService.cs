namespace InternTrack.Services
{
    public class AutoLogoutService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;

        public AutoLogoutService(IServiceScopeFactory scopeFactory)
        {
            _scopeFactory = scopeFactory;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _scopeFactory.CreateScope();

                    var attendanceService = scope.ServiceProvider
                        .GetRequiredService<IAttendanceService>();

                    await attendanceService.CloseExpiredSessionsAsync();
                }
                catch (Exception)
                {
                    // If the database is not ready, try again next time
                }

                await Task.Delay(TimeSpan.FromMinutes(10), stoppingToken);
            }
        }
    }
}
//source: https://learn.microsoft.com/en-us/dotnet/core/extensions/timer-service
//When you need finite control beyond the provided BackgroundService, 
// you can implement your own IHostedService. 
// The IHostedService interface is the basis for all long running services in .NET. 

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class Worker_IHostedService : IHostedService
//public class Worker(IHostApplicationLifetime hostApplicationLifetime,
//ILogger<Worker> logger) : BackgroundService // IHostedService
{

  private readonly ILogger _logger;
  private readonly IHostApplicationLifetime _appLifetime;
  private Timer? _timer;
  private int _executionCount = 0;

  public Worker_IHostedService(ILogger<Worker_IHostedService> logger,
        IHostApplicationLifetime appLifetime,
        IConfiguration configuration)
  {
    _logger = logger;
    _logger.LogInformation("Hello from constructor Worker_IHostedService");
    _appLifetime = appLifetime;
    appLifetime.ApplicationStarted.Register(OnStarted);
    appLifetime.ApplicationStopping.Register(OnStopping);
    appLifetime.ApplicationStopped.Register(OnStopped);

    _timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));


    _logger.LogInformation($"Sample config setting: {configuration["Position:Title"]}");

    // foreach (var key in configuration.AsEnumerable())
    // {
    //   _logger.LogInformation($"{key.Key} {key.Value}");
    // }
  }


  Task IHostedService.StartAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StartAsync has been called.");

    return Task.CompletedTask;
  }

  private void OnStarted()
  {
    _logger.LogInformation("OnStarted has been called.");
  }

  private void OnStopping()
  {
    _logger.LogInformation("OnStopping has been called.");
  }

  Task IHostedService.StopAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StopAsync has been called.");

    _timer?.Change(Timeout.Infinite, 0);

    return Task.CompletedTask;
  }
  private void OnStopped()
  {
    _logger.LogInformation("OnStopped has been called.");
  }

  private void DoWork(object? state)
  {
    int count = Interlocked.Increment(ref _executionCount);

    _logger.LogInformation(
        "{Service} is working, execution count: {Count:#,0}",
        "Worker_IHostedService",
        count);
  }

  public async ValueTask DisposeAsync()
  {
    _logger.LogInformation($"{nameof(DisposeAsync)}"); //TODO Is it save to call the logger from DisposeAsync?
    if (_timer is IAsyncDisposable timer)
    {
      await timer.DisposeAsync();
    }

    _timer = null;
  }



}
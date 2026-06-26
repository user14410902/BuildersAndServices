//from duckduckgo: 
// IHostedLifecycleService is an interface in .NET that extends the IHostedService
//  interface, providing more control over the application lifecycle with additional 
// events for starting and stopping services.
//  It is particularly useful for applications that require precise resource
//  management and initialization sequences, such as microservices or background services

//ref: https://medium.com/codenx/asp-net-core-with-hosted-service-lifecycle-events-35c902252427

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class Worker_IHostedLifecycleService : IHostedLifecycleService
//public class Worker(IHostApplicationLifetime hostApplicationLifetime,
//ILogger<Worker> logger) : BackgroundService // IHostedService
{

  private readonly ILogger _logger;
  private readonly IHostApplicationLifetime _appLifetime;
  private int _executionCount = 0;
  private Task? _executingTask;
  private CancellationTokenSource _stoppingCts = new CancellationTokenSource();


  public Worker_IHostedLifecycleService(ILogger<Worker_IHostedService> logger,
        IHostApplicationLifetime appLifetime,
        IConfiguration configuration)
  {
    _logger = logger;
    _appLifetime = appLifetime;
    appLifetime.ApplicationStarted.Register(OnStarted);
    appLifetime.ApplicationStopping.Register(OnStopping);
    appLifetime.ApplicationStopped.Register(OnStopped);

    _executingTask = null;

    _logger.LogInformation($"Sample config setting: {configuration["Position:Title"]}");

    // foreach (var key in configuration.AsEnumerable())
    // {
    //   _logger.LogInformation($"{key.Key} {key.Value}");
    // }
  }

  public Task StartAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Worker_IHostedLifecycleService StartAsync has been called.");
    _executingTask = ExecuteAsync(_stoppingCts.Token);

    return Task.CompletedTask;
  }
  public Task StartedAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StartedAsync has been called.");
    return Task.CompletedTask;
  }
  public Task StartingAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StartingAsync has been called.");
    return Task.CompletedTask;
  }

  public async Task StopAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Worker_IHostedLifecycleService StopAsync has been called.");
    _stoppingCts.Cancel();
    if (_executingTask != null)
    {
      await Task.WhenAny(_executingTask, Task.Delay(Timeout.Infinite, cancellationToken));
    }

    await Task.CompletedTask;
  }
  public Task StoppedAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StoppedAsync has been called.");

    return Task.CompletedTask;
  }
  public Task StoppingAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("StoppingAsync has been called.");

    return Task.CompletedTask;
  }

  private void OnStarted()
  {
    _logger.LogInformation("AppLifeTime OnStarted has been called.");
  }
  private void OnStopping()
  {
    _logger.LogInformation("AppLifeTime OnStopping has been called.");
  }
  private void OnStopped()
  {
    _logger.LogInformation("AppLifeTime OnStopped has been called.");
  }

  protected async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    while (!stoppingToken.IsCancellationRequested)
    {
      await DoWork();
    }
  }

  private async Task DoWork()
  {
    int count = Interlocked.Increment(ref _executionCount);

    _logger.LogInformation(
        "{IHostedLifecycleService} is working, execution count: {Count:#,0}",
        "Worker_IHostedLifecycleService",
        count);

    await Task.Delay(1000);

  }

  public async ValueTask DisposeAsync()
  {
    _logger.LogInformation($"{nameof(DisposeAsync)}"); //TODO Is it save to call the logger from DisposeAsync?
  }


}
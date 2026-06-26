// documentation: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/host/hosted-services?view=aspnetcore-10.0&tabs=visual-studio#backgroundservice-base-class
// BackgroundService is a base class for implementing a long running IHostedService.

using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

public class Worker_BackgroundService : BackgroundService
//public class Worker(IHostApplicationLifetime hostApplicationLifetime,
//ILogger<Worker> logger) : BackgroundService // IHostedService
{

  private readonly ILogger _logger;
  private readonly IHostApplicationLifetime _appLifetime;
  private Timer? _timer = null;
  private int executionCount = 0;
  private Task? _executeTask;

  public Worker_BackgroundService(ILogger<Worker_BackgroundService> logger,
        IHostApplicationLifetime appLifetime,
        IConfiguration configuration)
  {
    _logger = logger;
    _appLifetime = appLifetime;
    appLifetime.ApplicationStarted.Register(OnStarted);
    appLifetime.ApplicationStopping.Register(OnStopping);
    appLifetime.ApplicationStopped.Register(OnStopped);

    _logger.LogInformation($"Sample config setting: {configuration["Position:Title"]}");

    // foreach (var key in configuration.AsEnumerable())
    // {
    //   _logger.LogInformation($"{key.Key} {key.Value}");
    // }

    _executeTask = null;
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


  public override async Task StartAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Worker started.");

    //Alternative 1
    //_timer = new Timer(DoWork, null, TimeSpan.Zero, TimeSpan.FromSeconds(5));

    //Alternative 2
    //await base.StartAsync(cancellationToken);

    //Alternative 3
    _executeTask = ExecuteAsync(cancellationToken); //call manually because StartAsync overriden and not calling base.StartAsync
    if (_executeTask.IsCompleted)
    {
      await _executeTask;
    }
    await Task.CompletedTask;
  }

  public override Task StopAsync(CancellationToken cancellationToken)
  {
    _logger.LogInformation("Worker stopped.");
    return Task.CompletedTask;
  }


  private void DoWork(object? state)
  {
    var count = Interlocked.Increment(ref executionCount);

    _logger.LogInformation(
        "Timed Hosted Service is working. Count: {Count}", count);
  }

  protected override async Task ExecuteAsync(CancellationToken stoppingToken)
  {
    while (!stoppingToken.IsCancellationRequested)
    {
      _logger.LogInformation("Worker running at: {time}", DateTimeOffset.Now);
      await Task.Delay(1_000, stoppingToken);
    }

    // -------------------------------------
    //Alternative: just execute a task and then stop
    // TODO: implement single execution logic here.
    // _logger.LogInformation(
    //     "Worker running at: {Time}", DateTimeOffset.Now);

    // await Task.Delay(1_000, stoppingToken);

    // When completed, the entire app host will stop.

    _appLifetime.StopApplication();
  }

  public override void Dispose()
  {
    _logger.LogInformation("Dispose");
    _timer?.Dispose();
    base.Dispose();
  }
}
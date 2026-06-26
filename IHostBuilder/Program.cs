//IHostBuilder vs IHostApplicationBuilder
//https://stackoverflow.com/questions/75229793/host-createdefaultbuilder-vs-host-createapplicationbuilder-in-net-platform-exte

//Source: https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host?tabs=hostbuilder

// See https://aka.ms/new-console-template for more information
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

Console.WriteLine("IHostBuilder");

var builder = Host.CreateDefaultBuilder(args); //This is old. Use CreateApplicationBuilder

builder.ConfigureServices(services =>
{
  //services.AddHostedService<Worker_BackgroundService>();
  //services.AddHostedService<Worker_IHostedService>();
  services.AddHostedService<Worker_IHostedLifecycleService>();
});

IHost host = builder.Build();
host.Run();




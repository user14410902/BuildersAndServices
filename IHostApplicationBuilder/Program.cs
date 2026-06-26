//Source: https://learn.microsoft.com/en-us/dotnet/core/extensions/generic-host?tabs=hostbuilder
// See https://aka.ms/new-console-template for more information

using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

const string Worker_BackgroundService = "Worker_BackgroundService";
const string Worker_IHostedService = "Worker_IHostedService";
const string Worker_IHostedLifecycleService = "Worker_IHostedLifecycleService";

Console.WriteLine("Starting an IHostApplicationBuilder");

string serviceTypeName = Worker_BackgroundService;
if (args.Length == 1)
{
  serviceTypeName = args[0]; //var args = Environment.GetCommandLineArgs()
}
Console.WriteLine($"{serviceTypeName}");


HostApplicationBuilder builder = Host.CreateApplicationBuilder(args);

if (serviceTypeName == Worker_BackgroundService)
{
  builder.Services.AddHostedService<Worker_BackgroundService>();

}
else if (serviceTypeName == Worker_IHostedService)
{
  builder.Services.AddHostedService<Worker_IHostedService>();

}
else if (serviceTypeName == Worker_IHostedLifecycleService)
{
  builder.Services.AddHostedService<Worker_IHostedLifecycleService>();
}
else
{
  throw new Exception($"Unknown service type name {serviceTypeName}");
}

IHost host = builder.Build();
host.Run();


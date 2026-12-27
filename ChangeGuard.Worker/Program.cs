using ChangeGuard.Service;
using ChangeGuard.Worker;
var builder = Host.CreateApplicationBuilder(args);
builder.Services.AddChangeGuardServices();
builder.Services.AddHostedService<Worker>();
await builder.Build().RunAsync();

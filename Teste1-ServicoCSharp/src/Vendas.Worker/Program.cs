using Vendas.Integration;

var builder = Host.CreateApplicationBuilder(args);

builder.Services.AddWindowsService(options =>
{
    options.ServiceName = "Vendas.SyncService";
});

builder.Services.AddHostedService<Worker>();

builder.Services.AddVendasIntegration(builder.Configuration);

var host = builder.Build();
await host.RunAsync();

using Microsoft.Extensions.Options;
using Vendas.Integration.Options;
using Vendas.Integration.Services;

public sealed class Worker : BackgroundService
{
    private readonly ILogger<Worker> _logger;
    private readonly IServiceScopeFactory _scopeFactory;
    private readonly IOptions<SyncOptions> _options;

    public Worker(
        ILogger<Worker> logger,
        IServiceScopeFactory scopeFactory,
        IOptions<SyncOptions> options)
    {
        _logger = logger;
        _scopeFactory = scopeFactory;
        _options = options;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        var opt = _options.Value;

        _logger.LogInformation("Serviço iniciado | Intervalo={s}s | MaxBatch={b}",
            opt.IntervalSeconds, opt.MaxBatchSize);

        using var timer = new PeriodicTimer(TimeSpan.FromSeconds(opt.IntervalSeconds));

        while (await timer.WaitForNextTickAsync(stoppingToken))
        {
            try
            {
                using var scope = _scopeFactory.CreateScope();
                var sync = scope.ServiceProvider.GetRequiredService<IVendasSyncService>();

                var result = await sync.RunOnceAsync(stoppingToken);

                _logger.LogInformation(
                    "Ciclo finalizado: Recebidos={r} Synced={s} Falhas={f}",
                    result.Received, result.Synced, result.Failed);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Erro no ciclo (serviço continuará rodando).");
            }
        }
    }
}

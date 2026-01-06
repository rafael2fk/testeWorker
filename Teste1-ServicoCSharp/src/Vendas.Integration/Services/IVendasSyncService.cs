namespace Vendas.Integration.Services;

public interface IVendasSyncService
{
    Task<SyncCycleResult> RunOnceAsync(CancellationToken ct);
}

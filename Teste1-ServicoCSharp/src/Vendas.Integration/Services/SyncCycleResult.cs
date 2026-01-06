namespace Vendas.Integration.Services;

public sealed record SyncCycleResult(int Received, int Synced, int Failed);

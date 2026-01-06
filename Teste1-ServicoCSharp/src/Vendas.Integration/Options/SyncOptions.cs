namespace Vendas.Integration.Options;

public sealed class SyncOptions
{
    public int IntervalSeconds { get; init; } = 30;
    public int MaxBatchSize { get; init; } = 200;
}

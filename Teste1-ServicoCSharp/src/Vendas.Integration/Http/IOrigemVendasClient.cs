using Vendas.Integration.Http.Dtos;

namespace Vendas.Integration.Http;

public interface IOrigemVendasClient
{
    Task<IReadOnlyList<OrigemPedidoDto>> BuscarPedidosAsync(int maxBatchSize, CancellationToken ct);
}

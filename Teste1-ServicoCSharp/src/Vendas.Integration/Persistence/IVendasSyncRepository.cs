using Vendas.Integration.Persistence.Entities;

namespace Vendas.Integration.Persistence;

public interface IVendasSyncRepository
{
    Task UpsertCapaAsync(PedidoCapaEntity capa, CancellationToken ct);
    Task UpsertItensAsync(int codigoPedido, IReadOnlyList<PedidoItemEntity> itens, CancellationToken ct);
}

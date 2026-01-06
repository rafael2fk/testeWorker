using Microsoft.EntityFrameworkCore;
using Vendas.Integration.Persistence.Entities;

namespace Vendas.Integration.Persistence;

public sealed class VendasSyncRepository : IVendasSyncRepository
{
    private readonly VendasDbContext _db;

    public VendasSyncRepository(VendasDbContext db) => _db = db;

    public async Task UpsertCapaAsync(PedidoCapaEntity capa, CancellationToken ct)
    {
        var existing = await _db.pedidos_capa
            .FirstOrDefaultAsync(x => x.codigo_pedido == capa.codigo_pedido, ct);

        if (existing is null)
            _db.pedidos_capa.Add(capa);
        else
        {
            existing.cliente = capa.cliente;
            existing.status = capa.status;
            existing.valor_total = capa.valor_total;
        }

        await _db.SaveChangesAsync(ct);
    }

    public async Task UpsertItensAsync(int codigoPedido, IReadOnlyList<PedidoItemEntity> itens, CancellationToken ct)
    {
        foreach (var item in itens)
        {
            item.codigo_pedido = codigoPedido;

            var existing = await _db.pedidos_itens.FirstOrDefaultAsync(x =>
                x.codigo_pedido == codigoPedido &&
                x.codigo_produto == item.codigo_produto, ct);

            if (existing is null)
                _db.pedidos_itens.Add(item);
            else
            {
                existing.codigo_item = item.codigo_item;
                existing.nome_produto = item.nome_produto;
                existing.qtde_produto = item.qtde_produto;
                existing.valor_un = item.valor_un;
                existing.valor_total = item.valor_total;
            }
        }

        await _db.SaveChangesAsync(ct);
    }
}

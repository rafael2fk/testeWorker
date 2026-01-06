using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Vendas.Integration.Http;
using Vendas.Integration.Http.Dtos;
using Vendas.Integration.Options;
using Vendas.Integration.Persistence;
using Vendas.Integration.Persistence.Entities;

namespace Vendas.Integration.Services;

public sealed class VendasSyncService : IVendasSyncService
{
    private readonly IOrigemVendasClient _origem;
    private readonly IDestinoVendasClient _destino;
    private readonly IVendasSyncRepository _repo;
    private readonly IOptions<SyncOptions> _opt;
    private readonly ILogger<VendasSyncService> _logger;

    public VendasSyncService(
        IOrigemVendasClient origem,
        IDestinoVendasClient destino,
        IVendasSyncRepository repo,
        IOptions<SyncOptions> opt,
        ILogger<VendasSyncService> logger)
    {
        _origem = origem;
        _destino = destino;
        _repo = repo;
        _opt = opt;
        _logger = logger;
    }

    public async Task<SyncCycleResult> RunOnceAsync(CancellationToken ct)
    {
        var maxBatch = _opt.Value.MaxBatchSize;

        var pedidos = await _origem.BuscarPedidosAsync(maxBatch, ct);

        var received = pedidos.Count;
        var synced = 0;
        var failed = 0;

        foreach (var p in pedidos)
        {
            ct.ThrowIfCancellationRequested();

            try
            {
                await _repo.UpsertCapaAsync(new PedidoCapaEntity
                {
                    codigo_pedido = p.codigo_pedido,
                    cliente = p.cliente,
                    status = p.status,
                    valor_total = p.valor_total
                }, ct);

                await _repo.UpsertItensAsync(p.codigo_pedido,
                    p.itens.Select(i => new PedidoItemEntity
                    {
                        codigo_pedido = p.codigo_pedido,
                        codigo_item = i.codigo_item,
                        codigo_produto = i.codigo_produto,
                        nome_produto = i.nome_produto,
                        qtde_produto = i.qtde_produto,
                        valor_un = i.valor_un,
                        valor_total = i.valor_total
                    }).ToList(),
                    ct);

                var capaDestino = new DestinoVendaCapaDto
                {
                    codigo_pedido = p.codigo_pedido,
                    cliente = p.cliente,
                    status = p.status,
                    valor_total = p.valor_total
                };

                var existeCapa = await _destino.ExisteCapaAsync(p.codigo_pedido, ct);
                if (!existeCapa) await _destino.CriarCapaAsync(capaDestino, ct);
                else await _destino.AtualizarCapaAsync(p.codigo_pedido, capaDestino, ct);

                foreach (var item in p.itens)
                {
                    var itemDestino = new DestinoVendaItemDto
                    {
                        codigo_pedido = p.codigo_pedido,
                        codigo_item = item.codigo_item,
                        codigo_produto = item.codigo_produto,
                        nome_produto = item.nome_produto,
                        qtde_produto = item.qtde_produto,
                        valor_un = item.valor_un,
                        valor_total = item.valor_total
                    };

                    var existeItem = await _destino.ExisteItemAsync(p.codigo_pedido, item.codigo_produto, ct);
                    if (!existeItem) await _destino.CriarItemAsync(itemDestino, ct);
                    else await _destino.AtualizarItemAsync(p.codigo_pedido, item.codigo_produto, itemDestino, ct);
                }

                synced++;
            }
            catch (Exception ex)
            {
                failed++;
                _logger.LogError(ex, "Falha ao sincronizar pedido {codigo_pedido}", p.codigo_pedido);
            }
        }

        return new SyncCycleResult(received, synced, failed);
    }
}

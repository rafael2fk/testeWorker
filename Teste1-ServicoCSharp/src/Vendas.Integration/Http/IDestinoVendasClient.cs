using Vendas.Integration.Http.Dtos;

namespace Vendas.Integration.Http;

public interface IDestinoVendasClient
{
    Task<bool> ExisteCapaAsync(int codigoPedido, CancellationToken ct);
    Task CriarCapaAsync(DestinoVendaCapaDto dto, CancellationToken ct);
    Task AtualizarCapaAsync(int codigoPedido, DestinoVendaCapaDto dto, CancellationToken ct);

    Task<bool> ExisteItemAsync(int codigoPedido, string codigoProduto, CancellationToken ct);
    Task CriarItemAsync(DestinoVendaItemDto dto, CancellationToken ct);
    Task AtualizarItemAsync(int codigoPedido, string codigoProduto, DestinoVendaItemDto dto, CancellationToken ct);
}

using System.Net;
using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Vendas.Integration.Http.Dtos;

namespace Vendas.Integration.Http;

public sealed class DestinoVendasClient : IDestinoVendasClient
{
    private readonly HttpClient _http;
    private readonly ILogger<DestinoVendasClient> _logger;

    public DestinoVendasClient(HttpClient http, ILogger<DestinoVendasClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<bool> ExisteCapaAsync(int codigoPedido, CancellationToken ct)
    {
        var url = $"/webhook/VendaCapa?codigo_pedido={codigoPedido}";
        using var resp = await _http.GetAsync(url, ct);

        if (resp.StatusCode == HttpStatusCode.NotFound) return false;

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou GET {url}. Status={status}. Body={body}",
                url, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }

        return true;
    }

    public async Task CriarCapaAsync(DestinoVendaCapaDto dto, CancellationToken ct)
    {
        var url = "/webhook/VendaCapa";
        using var resp = await _http.PostAsJsonAsync(url, dto, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou POST {url}. Pedido={pedido}. Status={status}. Body={body}",
                url, dto.codigo_pedido, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }
    }

    public async Task AtualizarCapaAsync(int codigoPedido, DestinoVendaCapaDto dto, CancellationToken ct)
    {
        var url = $"/webhook/VendaCapa?codigo_pedido={codigoPedido}";
        using var resp = await _http.PutAsJsonAsync(url, dto, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou PUT {url}. Pedido={pedido}. Status={status}. Body={body}",
                url, codigoPedido, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }
    }

    public async Task<bool> ExisteItemAsync(int codigoPedido, string codigoProduto, CancellationToken ct)
    {
        var url = $"/webhook/VendaItem?codigo_pedido={codigoPedido}&codigo_produto={Uri.EscapeDataString(codigoProduto)}";
        using var resp = await _http.GetAsync(url, ct);

        if (resp.StatusCode == HttpStatusCode.NotFound) return false;

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou GET {url}. Status={status}. Body={body}",
                url, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }

        return true;
    }

    public async Task CriarItemAsync(DestinoVendaItemDto dto, CancellationToken ct)
    {
        var url = "/webhook/VendaItem";
        using var resp = await _http.PostAsJsonAsync(url, dto, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou POST {url}. Pedido={pedido} Prod={prod}. Status={status}. Body={body}",
                url, dto.codigo_pedido, dto.codigo_produto, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }
    }

    public async Task AtualizarItemAsync(int codigoPedido, string codigoProduto, DestinoVendaItemDto dto, CancellationToken ct)
    {
        var url = $"/webhook/VendaItem?codigo_pedido={codigoPedido}&codigo_produto={Uri.EscapeDataString(codigoProduto)}";
        using var resp = await _http.PutAsJsonAsync(url, dto, ct);

        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("DESTINO falhou PUT {url}. Pedido={pedido} Prod={prod}. Status={status}. Body={body}",
                url, codigoPedido, codigoProduto, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }
    }
}

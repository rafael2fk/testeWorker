using System.Net.Http.Json;
using Microsoft.Extensions.Logging;
using Vendas.Integration.Http.Dtos;

namespace Vendas.Integration.Http;

public sealed class OrigemVendasClient : IOrigemVendasClient
{
    private readonly HttpClient _http;
    private readonly ILogger<OrigemVendasClient> _logger;

    public OrigemVendasClient(HttpClient http, ILogger<OrigemVendasClient> logger)
    {
        _http = http;
        _logger = logger;
    }

    public async Task<IReadOnlyList<OrigemPedidoDto>> BuscarPedidosAsync(int maxBatchSize, CancellationToken ct)
    {
        var url = "/webhook/vendas";

        using var resp = await _http.GetAsync(url, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await resp.Content.ReadAsStringAsync(ct);
            _logger.LogError("ORIGEM falhou GET {url}. Status={status}. Body={body}",
                url, (int)resp.StatusCode, body);

            resp.EnsureSuccessStatusCode();
        }

        var pedidos = await resp.Content.ReadFromJsonAsync<List<OrigemPedidoDto>>(cancellationToken: ct);
        return pedidos ?? [];
    }
}

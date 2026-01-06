namespace Vendas.Integration.Http.Dtos;

public sealed class OrigemPedidoDto
{
    public int codigo_pedido { get; set; }
    public string? cliente { get; set; }
    public string? status { get; set; }
    public decimal? valor_total { get; set; }

    public List<OrigemPedidoItemDto> itens { get; set; } = new();
}

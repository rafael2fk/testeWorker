namespace Vendas.Integration.Persistence.Entities;

public sealed class PedidoCapaEntity
{
    public int codigo_pedido { get; set; }     
    public string? cliente { get; set; }       
    public string? status { get; set; }        
    public decimal? valor_total { get; set; }  

    public List<PedidoItemEntity> Itens { get; set; } = new();
}


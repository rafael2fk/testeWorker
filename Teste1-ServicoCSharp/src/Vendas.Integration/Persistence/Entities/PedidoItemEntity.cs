namespace Vendas.Integration.Persistence.Entities;

public sealed class PedidoItemEntity
{
    public int codigo_pedido { get; set; }          
    public int codigo_item { get; set; }             
    public string codigo_produto { get; set; } = ""; 
    public string? nome_produto { get; set; }        
    public decimal? qtde_produto { get; set; }       
    public decimal? valor_un { get; set; }           
    public decimal? valor_total { get; set; }        

    public PedidoCapaEntity? Capa { get; set; }
}


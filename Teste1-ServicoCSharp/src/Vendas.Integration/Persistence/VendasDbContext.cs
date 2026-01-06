using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Vendas.Integration.Persistence.Entities;

namespace Vendas.Integration.Persistence;

public sealed class VendasDbContext : DbContext
{
    private readonly IConfiguration _configuration;

    public VendasDbContext(
        DbContextOptions<VendasDbContext> options,
        IConfiguration configuration)
        : base(options)
    {
        _configuration = configuration;
    }

    public DbSet<PedidoCapaEntity> pedidos_capa => Set<PedidoCapaEntity>();
    public DbSet<PedidoItemEntity> pedidos_itens => Set<PedidoItemEntity>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var schema = _configuration.GetValue<string>("Database:Schema") ?? "public";
        modelBuilder.HasDefaultSchema(schema);

        modelBuilder.Entity<PedidoCapaEntity>(b =>
        {
            b.ToTable("pedidos_capa");
            b.HasKey(x => x.codigo_pedido);
        });

        modelBuilder.Entity<PedidoItemEntity>(b =>
        {
            b.ToTable("pedidos_itens");
            b.HasKey(x => new { x.codigo_pedido, x.codigo_produto });
        });
    }
}

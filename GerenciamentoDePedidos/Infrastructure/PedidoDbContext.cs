using GerenciamentoDePedidos.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDePedidos.Infrastructure;

public class PedidoDbContext(DbContextOptions<PedidoDbContext> options) : DbContext(options)
{
    public DbSet<Pedido> Pedidos => Set<Pedido>();
    public DbSet<ItemPedido> ItensPedido => Set<ItemPedido>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Pedido>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.ClienteNome).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Status).HasConversion<string>();
            entity.Ignore(p => p.ValorTotal);

            entity.HasMany(p => p.Itens)
                  .WithOne()
                  .HasForeignKey(i => i.PedidoId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<ItemPedido>(entity =>
        {
            entity.HasKey(i => i.Id);
            entity.Property(i => i.ProdutoNome).IsRequired().HasMaxLength(200);
            entity.Ignore(i => i.Subtotal);
        });
    }
}

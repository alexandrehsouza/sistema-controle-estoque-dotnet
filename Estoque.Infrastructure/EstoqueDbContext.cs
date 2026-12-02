using Estoque.Domain.Entities;
using Microsoft.EntityFrameworkCore;
namespace Estoque.Infrastructure;
public class EstoqueDbContext(DbContextOptions<EstoqueDbContext> options) : DbContext(options)
{
 public DbSet<Categoria> Categorias => Set<Categoria>();
 public DbSet<Produto> Produtos => Set<Produto>();
 protected override void OnModelCreating(ModelBuilder modelBuilder)
 {
  modelBuilder.Entity<Categoria>().Property(c => c.DataCadastro).HasColumnType("date");
  modelBuilder.Entity<Produto>().Property(p => p.Preco).HasPrecision(12,2);
  modelBuilder.Entity<Produto>().HasOne(p => p.Categoria).WithMany(c => c.Produtos).HasForeignKey(p => p.CategoriaId).OnDelete(DeleteBehavior.Restrict);
 }
}

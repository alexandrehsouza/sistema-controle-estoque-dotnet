using Estoque.Domain.Entities;
using Estoque.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
namespace Estoque.Infrastructure;
public abstract class Repository<T>(EstoqueDbContext db) : IRepository<T> where T : class
{
 protected EstoqueDbContext Db => db;
 protected virtual IQueryable<T> Query => db.Set<T>().AsNoTracking();
 public Task<List<T>> ListarAsync() => Query.ToListAsync();
 public Task<T?> BuscarAsync(int id) => db.Set<T>().FindAsync(id).AsTask();
 public async Task AdicionarAsync(T entidade) { db.Set<T>().Add(entidade); await db.SaveChangesAsync(); }
 public async Task AtualizarAsync(T entidade) { db.Set<T>().Update(entidade); await db.SaveChangesAsync(); }
 public async Task ExcluirAsync(T entidade) { db.Set<T>().Remove(entidade); await db.SaveChangesAsync(); }
}
public class CategoriaRepository(EstoqueDbContext db) : Repository<Categoria>(db), ICategoriaRepository
{
 public Task<bool> TemProdutosAsync(int id) => Db.Produtos.AnyAsync(p => p.CategoriaId == id);
 protected override IQueryable<Categoria> Query => base.Query.OrderBy(c => c.Nome);
}
public class ProdutoRepository(EstoqueDbContext db) : Repository<Produto>(db), IProdutoRepository
{
 protected override IQueryable<Produto> Query => base.Query.Include(p => p.Categoria).OrderBy(p => p.Nome);
}

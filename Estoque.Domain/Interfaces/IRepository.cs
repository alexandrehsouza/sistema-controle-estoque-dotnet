using Estoque.Domain.Entities;
namespace Estoque.Domain.Interfaces;
public interface IRepository<T> where T : class
{
 Task<List<T>> ListarAsync();
 Task<T?> BuscarAsync(int id);
 Task AdicionarAsync(T entidade);
 Task AtualizarAsync(T entidade);
 Task ExcluirAsync(T entidade);
}
public interface ICategoriaRepository : IRepository<Categoria> { Task<bool> TemProdutosAsync(int id); }
public interface IProdutoRepository : IRepository<Produto> { }

using Estoque.Domain;
using Estoque.Domain.Entities;
using Estoque.Domain.Interfaces;
namespace Estoque.Application;
public class CategoriaService(ICategoriaRepository repo)
{
 public Task<List<Categoria>> ListarAsync() => repo.ListarAsync();
 public async Task<Categoria> BuscarAsync(int id) => await repo.BuscarAsync(id) ?? throw new NotFoundException("Categoria não encontrada.");
 private static void Validar(Categoria c)
 {
  if (string.IsNullOrWhiteSpace(c.Nome) || c.Nome.Length > 100) throw new BusinessException("Informe um nome de até 100 caracteres.");
  if (c.Descricao?.Length > 250) throw new BusinessException("A descrição deve ter até 250 caracteres.");
  if (c.DataCadastro == default || c.DataCadastro.Date > DateTime.Today) throw new BusinessException("Informe uma data válida, que não esteja no futuro.");
  c.Nome = c.Nome.Trim();
 }
 public async Task<Categoria> CriarAsync(Categoria c) { Validar(c); c.Id=0; await repo.AdicionarAsync(c); return c; }
 public async Task AtualizarAsync(int id, Categoria dados) { Validar(dados); var c=await BuscarAsync(id); c.Nome=dados.Nome; c.Descricao=dados.Descricao; c.DataCadastro=dados.DataCadastro; await repo.AtualizarAsync(c); }
 public async Task ExcluirAsync(int id) { var c=await BuscarAsync(id); if(await repo.TemProdutosAsync(id)) throw new BusinessException("Não é possível excluir uma categoria com produtos vinculados."); await repo.ExcluirAsync(c); }
}
public class ProdutoService(IProdutoRepository repo, ICategoriaRepository categorias)
{
 public Task<List<Produto>> ListarAsync() => repo.ListarAsync();
 public async Task<Produto> BuscarAsync(int id) => await repo.BuscarAsync(id) ?? throw new NotFoundException("Produto não encontrado.");
 private async Task ValidarAsync(Produto p)
 {
  if(string.IsNullOrWhiteSpace(p.Nome) || p.Nome.Length > 100) throw new BusinessException("Informe um nome de até 100 caracteres.");
  if(p.Preco < 0 || p.Preco > 9999999999.99m || decimal.Round(p.Preco,2) != p.Preco) throw new BusinessException("O preço deve ser não negativo, com até duas casas decimais e dentro do limite permitido.");
  if(p.Quantidade < 0) throw new BusinessException("A quantidade não pode ser negativa.");
  if(p.CategoriaId <= 0 || await categorias.BuscarAsync(p.CategoriaId) is null) throw new BusinessException("Selecione uma categoria existente.");
  p.Nome=p.Nome.Trim();
 }
 public async Task<Produto> CriarAsync(Produto p) { await ValidarAsync(p); p.Id=0; await repo.AdicionarAsync(p); return p; }
 public async Task AtualizarAsync(int id, Produto dados) { var p=await BuscarAsync(id); await ValidarAsync(dados); p.Nome=dados.Nome; p.Preco=dados.Preco; p.Quantidade=dados.Quantidade; p.CategoriaId=dados.CategoriaId; await repo.AtualizarAsync(p); }
 public async Task ExcluirAsync(int id) { await repo.ExcluirAsync(await BuscarAsync(id)); }
}

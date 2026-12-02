using System.ComponentModel.DataAnnotations;
using Estoque.Domain.Entities;
namespace Estoque.Web.Models;
public class ProdutoDto
{
 [Required(ErrorMessage = "Informe o nome."), StringLength(100, ErrorMessage = "O nome deve ter até 100 caracteres.")] public string Nome { get; set; } = "";
 [Required(ErrorMessage = "Informe o preço.")] public decimal? Preco { get; set; }
 [Required(ErrorMessage = "Informe a quantidade.")] public int? Quantidade { get; set; }
 [Required(ErrorMessage = "Selecione uma categoria.")] public int? CategoriaId { get; set; }
 public Produto ToEntity() => new() { Nome=Nome, Preco=Preco!.Value, Quantidade=Quantidade!.Value, CategoriaId=CategoriaId!.Value };
}

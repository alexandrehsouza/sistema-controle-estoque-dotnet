using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Estoque.Domain.Entities;
public class Produto
{
 public int Id { get; set; }
 [Required(ErrorMessage="Informe o nome."), StringLength(100)] public string Nome { get; set; } = "";
 public decimal Preco { get; set; }
 public int Quantidade { get; set; }
 [Display(Name="Categoria")] public int CategoriaId { get; set; }
 [JsonIgnore] public Categoria? Categoria { get; set; }
}

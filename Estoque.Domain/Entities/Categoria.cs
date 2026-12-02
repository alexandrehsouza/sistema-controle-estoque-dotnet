using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace Estoque.Domain.Entities;
public class Categoria
{
 public int Id { get; set; }
 [Required(ErrorMessage="Informe o nome."), StringLength(100, ErrorMessage="O nome deve ter até 100 caracteres.")] public string Nome { get; set; } = "";
 [StringLength(250, ErrorMessage="A descrição deve ter até 250 caracteres.")] public string? Descricao { get; set; }
 [DataType(DataType.Date)] public DateTime DataCadastro { get; set; }
 [JsonIgnore] public ICollection<Produto> Produtos { get; set; } = new List<Produto>();
}

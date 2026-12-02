using Microsoft.AspNetCore.Mvc;
using Estoque.Application;
namespace Estoque.Web.Controllers;
public class HomeController(CategoriaService categorias, ProdutoService produtos) : Controller
{
 public async Task<IActionResult> Index() { var lista=await produtos.ListarAsync(); ViewBag.TotalCategorias=(await categorias.ListarAsync()).Count; ViewBag.TotalProdutos=lista.Count; ViewBag.TotalUnidades=lista.Sum(p=>(long)p.Quantidade); ViewBag.ValorEstoque=lista.Sum(p=>p.Preco*p.Quantidade); return View(lista); }
 public IActionResult Erro() => View();
}

using Estoque.Application;
using Estoque.Domain;
using Estoque.Domain.Entities;
using Estoque.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Estoque.Web.Controllers;
public class ProdutosController(ProdutoService service, CategoriaService categorias) : Controller
{
 private async Task CarregarCategorias(int? id = null) { var lista = await categorias.ListarAsync();
  ViewBag.Categorias = new Microsoft.AspNetCore.Mvc.Rendering.SelectList(lista, "Id", "Nome", id);
  ViewBag.SemCategorias = lista.Count == 0; }
 public async Task<IActionResult> Index() => View(await service.ListarAsync());
 public async Task<IActionResult> Criar() { await CarregarCategorias(); return View(new Produto()); }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Criar(ProdutoDto dados)
 {
  if(ModelState.IsValid) { try { await service.CriarAsync(dados.ToEntity()); TempData["Sucesso"]="Cadastro realizado."; return RedirectToAction(nameof(Index)); } catch(BusinessException ex) { ModelState.AddModelError("",ex.Message); } catch(DbUpdateException) { ModelState.AddModelError("","Não foi possível salvar o registro."); } }
  await CarregarCategorias(dados.CategoriaId); return View(new Produto { CategoriaId = dados.CategoriaId.GetValueOrDefault() });
 }
 public async Task<IActionResult> Editar(int id) { try { var dados=await service.BuscarAsync(id); await CarregarCategorias(dados.CategoriaId); return View(dados); } catch(NotFoundException) { return NotFound(); } }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Editar(int id, ProdutoDto dados)
 {
  if(ModelState.IsValid) { try { await service.AtualizarAsync(id,dados.ToEntity()); TempData["Sucesso"]="Registro atualizado."; return RedirectToAction(nameof(Index)); } catch(NotFoundException) { return NotFound(); } catch(BusinessException ex) { ModelState.AddModelError("",ex.Message); } catch(DbUpdateException) { ModelState.AddModelError("","Não foi possível atualizar o registro."); } }
  await CarregarCategorias(dados.CategoriaId); return View(new Produto { Id = id, CategoriaId = dados.CategoriaId.GetValueOrDefault() });
 }
 public async Task<IActionResult> Excluir(int id) { try { return View(await service.BuscarAsync(id)); } catch(NotFoundException) { return NotFound(); } }
 [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
 public async Task<IActionResult> ExcluirConfirmado(int id)
 {
  try { await service.ExcluirAsync(id); TempData["Sucesso"]="Registro excluído."; } catch(NotFoundException) { return NotFound(); } catch(BusinessException ex) { TempData["Erro"]=ex.Message; } catch(DbUpdateException) { TempData["Erro"]="Não foi possível excluir o registro. Verifique os vínculos."; }
  return RedirectToAction(nameof(Index));
 }
}

using Estoque.Application;
using Estoque.Domain;
using Estoque.Domain.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Estoque.Web.Controllers;
public class CategoriasController(CategoriaService service) : Controller
{

 public async Task<IActionResult> Index() => View(await service.ListarAsync());
 public IActionResult Criar() {  return View(new Categoria { DataCadastro = DateTime.Today }); }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Criar([Bind("Nome,Descricao,DataCadastro")] Categoria dados)
 {
  if(ModelState.IsValid) { try { await service.CriarAsync(dados); TempData["Sucesso"]="Cadastro realizado."; return RedirectToAction(nameof(Index)); } catch(BusinessException ex) { ModelState.AddModelError("",ex.Message); } catch(DbUpdateException) { ModelState.AddModelError("","Não foi possível salvar o registro."); } }
   return View(dados);
 }
 public async Task<IActionResult> Editar(int id) { try { var dados=await service.BuscarAsync(id);  return View(dados); } catch(NotFoundException) { return NotFound(); } }
 [HttpPost, ValidateAntiForgeryToken]
 public async Task<IActionResult> Editar(int id, [Bind("Nome,Descricao,DataCadastro")] Categoria dados)
 {
  dados.Id=id;
  if(ModelState.IsValid) { try { await service.AtualizarAsync(id,dados); TempData["Sucesso"]="Registro atualizado."; return RedirectToAction(nameof(Index)); } catch(NotFoundException) { return NotFound(); } catch(BusinessException ex) { ModelState.AddModelError("",ex.Message); } catch(DbUpdateException) { ModelState.AddModelError("","Não foi possível atualizar o registro."); } }
   return View(dados);
 }
 public async Task<IActionResult> Excluir(int id) { try { return View(await service.BuscarAsync(id)); } catch(NotFoundException) { return NotFound(); } }
 [HttpPost, ActionName("Excluir"), ValidateAntiForgeryToken]
 public async Task<IActionResult> ExcluirConfirmado(int id)
 {
  try { await service.ExcluirAsync(id); TempData["Sucesso"]="Registro excluído."; } catch(NotFoundException) { return NotFound(); } catch(BusinessException ex) { TempData["Erro"]=ex.Message; } catch(DbUpdateException) { TempData["Erro"]="Não foi possível excluir o registro. Verifique os vínculos."; }
  return RedirectToAction(nameof(Index));
 }
}

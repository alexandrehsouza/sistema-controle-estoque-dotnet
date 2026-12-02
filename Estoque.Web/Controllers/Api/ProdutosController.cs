using Estoque.Application;
using Estoque.Domain;
using Estoque.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
namespace Estoque.Web.Controllers.Api;
[ApiController]
[Route("api/[controller]")]
public class ProdutosController(ProdutoService service) : ControllerBase
{
 [HttpGet] public async Task<IActionResult> Get() => Ok(await service.ListarAsync());
 [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id) { try { return Ok(await service.BuscarAsync(id)); } catch(NotFoundException ex) { return NotFound(new { mensagem=ex.Message }); } }
 [HttpPost] public async Task<IActionResult> Post(ProdutoDto dto) { try { var p=await service.CriarAsync(dto.ToEntity()); return CreatedAtAction(nameof(GetById), new {id=p.Id}, p); } catch(BusinessException ex) { return BadRequest(new {mensagem=ex.Message}); } catch(DbUpdateException) { return BadRequest(new {mensagem="Não foi possível salvar o produto."}); } }
 [HttpPut("{id:int}")] public async Task<IActionResult> Put(int id, ProdutoDto dto) { try { await service.AtualizarAsync(id,dto.ToEntity()); return Ok(await service.BuscarAsync(id)); } catch(NotFoundException ex) { return NotFound(new {mensagem=ex.Message}); } catch(BusinessException ex) { return BadRequest(new {mensagem=ex.Message}); } catch(DbUpdateException) { return BadRequest(new {mensagem="Não foi possível atualizar o produto."}); } }
 [HttpDelete("{id:int}")] public async Task<IActionResult> Delete(int id) { try { await service.ExcluirAsync(id); return Ok(new {mensagem="Produto excluído."}); } catch(NotFoundException ex) { return NotFound(new {mensagem=ex.Message}); } catch(DbUpdateException) { return BadRequest(new {mensagem="Não foi possível excluir o produto."}); } }
}

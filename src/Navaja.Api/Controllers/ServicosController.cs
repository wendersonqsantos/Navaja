
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Navaja.Api.Dtos;
using Navaja.Domain;
using Navaja.Infrastructure;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Navaja.Api.Controllers;

[ApiController]
[Route("api/servicos")]
public class ServicosController : ControllerBase
{
    private readonly NavajaDbContext _db;

    public ServicosController(NavajaDbContext db) => _db = db;

    [HttpGet]
    public async Task<ActionResult<List<ServicoResponse>>> Listar(
        [FromQuery] Guid barbeariaId)
    {
        if (barbeariaId == Guid.Empty)
            return BadRequest("Informe uma barbearia válida.");

        var barbeariaExiste = await _db.Barbearias
            .AnyAsync(b => b.Id == barbeariaId);

        if (!barbeariaExiste)
            return NotFound("Barbearia não encontrada.");

        var servicos = await _db.Servicos
            .AsNoTracking()
            .Where(s => s.BarbeariaId == barbeariaId && s.Ativo)
            .OrderBy(s => s.Nome)
            .Select(s => ParaResponse(s))
            .ToListAsync();

        return Ok(servicos);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServicoResponse>> Obter(Guid id)
    {
        var servico = await _db.Servicos
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return servico is null ? NotFound() : Ok(ParaResponse(servico));
    }

    [HttpPost]
    public async Task<ActionResult<ServicoResponse>> Criar(
        [FromBody] ServicoRequest request)
    {
        var barbeariaExiste = await _db.Barbearias
            .AnyAsync(b => b.Id == request.BarbeariaId);

        if (!barbeariaExiste)
            return BadRequest("Barbearia não encontrada.");

        var servico = new Servico(
            nome: request.Nome,
            preco: request.Preco,
            duracaoMinutos: request.DuracaoMinutos,
            barbeariaId: request.BarbeariaId
        );

        _db.Servicos.Add(servico);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Obter),
            new { id = servico.Id },
            ParaResponse(servico));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] ServicoRequest request)
    {
        var servico = await _db.Servicos.FindAsync(id);

        if (servico is null)
            return NotFound();

        if (servico.BarbeariaId != request.BarbeariaId)
            return BadRequest("Não é permitido alterar a barbearia do serviço.");

        servico.AlterarNome(request.Nome);
        servico.AlterarPreco(request.Preco);
        servico.AlterarDuracao(request.DuracaoMinutos);

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Desativa em vez de excluir, preservando o histórico.
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Desativar(Guid id)
    {
        var servico = await _db.Servicos.FindAsync(id);

        if (servico is null)
            return NotFound();

        servico.Desativar();

        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static ServicoResponse ParaResponse(Servico s) => new()
    {
        Id = s.Id,
        Nome = s.Nome,
        Preco = s.Preco,
        DuracaoMinutos = s.DuracaoMinutos,
        Ativo = s.Ativo
    };
}

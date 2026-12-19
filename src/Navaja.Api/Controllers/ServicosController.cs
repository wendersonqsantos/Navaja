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
    public async Task<ActionResult<List<ServicoResponse>>> Listar()
    {
        var servicos = await _db.Servicos
            .AsNoTracking()
            .Where(s => s.Ativo)
            .OrderBy(s => s.Nome)
            .Select(s => ParaResponse(s))
            .ToListAsync();

        return servicos;
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<ServicoResponse>> Obter(Guid id)
    {
        var servico = await _db.Servicos.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        return servico is null ? NotFound() : ParaResponse(servico);
    }

    [HttpPost]
    public async Task<ActionResult<ServicoResponse>> Criar(ServicoRequest request)
    {
        var servico = new Servico(
    nome: request.Nome,
    preco: request.Preco,
    duracaoMinutos: request.DuracaoMinutos
);

        _db.Servicos.Add(servico);
        await _db.SaveChangesAsync();

        return CreatedAtAction(nameof(Obter), new { id = servico.Id }, ParaResponse(servico));
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(Guid id, ServicoRequest request)
    {
        var servico = await _db.Servicos.FindAsync(id);

        if (servico is null)
            return NotFound();

        servico.AlterarNome(request.Nome);
        servico.AlterarPreco(request.Preco);
        servico.AlterarDuracao(request.DuracaoMinutos);

        await _db.SaveChangesAsync();

        return NoContent();
    }

    // Desativa em vez de apagar, para não quebrar agendamentos antigos.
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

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
[Route("api/barbearias")]
public class BarbeariasController : ControllerBase
{
    private readonly NavajaDbContext _db;

    public BarbeariasController(NavajaDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<List<BarbeariaResponse>>> Listar()
    {
        var barbearias = await _db.Barbearias
            .AsNoTracking()
            .OrderBy(b => b.Nome)
            .Select(b => ParaResponse(b))
            .ToListAsync();

        return Ok(barbearias);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<BarbeariaResponse>> Obter(Guid id)
    {
        var barbearia = await _db.Barbearias
            .AsNoTracking()
            .FirstOrDefaultAsync(b => b.Id == id);

        if (barbearia is null)
            return NotFound();

        return Ok(ParaResponse(barbearia));
    }

    [HttpPost]
    public async Task<ActionResult<BarbeariaResponse>> Criar(
        [FromBody] BarbeariaRequest request)
    {
        var barbearia = new Barbearia(
            request.Nome,
            request.PrazoCancelamentoHoras,
            request.ValidadeCreditoDias
        );

        _db.Barbearias.Add(barbearia);

        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Obter),
            new { id = barbearia.Id },
            ParaResponse(barbearia)
        );
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Atualizar(
        Guid id,
        [FromBody] BarbeariaRequest request)
    {
        var barbearia = await _db.Barbearias.FindAsync(id);

        if (barbearia is null)
            return NotFound();

        barbearia.AlterarNome(request.Nome);
        barbearia.AlterarPrazoCancelamento(
            request.PrazoCancelamentoHoras);
        barbearia.AlterarValidadeCredito(
            request.ValidadeCreditoDias);

        await _db.SaveChangesAsync();

        return NoContent();
    }

    private static BarbeariaResponse ParaResponse(Barbearia b) => new()
    {
        Id = b.Id,
        Nome = b.Nome,
        PrazoCancelamentoHoras = b.PrazoCancelamentoHoras,
        ValidadeCreditoDias = b.ValidadeCreditoDias
    };
}


using System;
using System.ComponentModel.DataAnnotations;

namespace Navaja.Api.Dtos;

public class ServicoRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Nome { get; init; } = string.Empty;

    [Range(0.01, 100000)]
    public decimal Preco { get; init; }

    [Range(5, 480)]
    public int DuracaoMinutos { get; init; }

    [Required]
    public Guid BarbeariaId { get; init; }
}

public class ServicoResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public decimal Preco { get; init; }
    public int DuracaoMinutos { get; init; }
    public bool Ativo { get; init; }
}

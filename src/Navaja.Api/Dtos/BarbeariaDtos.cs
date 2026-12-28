
using System;
using System.ComponentModel.DataAnnotations;

namespace Navaja.Api.Dtos;

public class BarbeariaRequest
{
    [Required, StringLength(100, MinimumLength = 2)]
    public string Nome { get; init; } = string.Empty;

    [Range(0, 720)]
    public int PrazoCancelamentoHoras { get; init; } = 24;

    [Range(1, 3650)]
    public int ValidadeCreditoDias { get; init; } = 60;
}

public class BarbeariaResponse
{
    public Guid Id { get; init; }
    public string Nome { get; init; } = string.Empty;
    public int PrazoCancelamentoHoras { get; init; }
    public int ValidadeCreditoDias { get; init; }
}

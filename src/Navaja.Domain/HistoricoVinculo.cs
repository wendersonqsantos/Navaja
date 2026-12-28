using System;


namespace Navaja.Domain;

public enum TipoEventoVinculo
{
    Inativacao,
    Reativacao
}

public class HistoricoVinculo
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid VinculoId { get; private set; }

    public Vinculo Vinculo { get; private set; } = null!;

    public TipoEventoVinculo TipoEvento { get; private set; }

    public DateTime DataEvento { get; private set; }

    public string? Motivo { get; private set; }

    private HistoricoVinculo() { }

    private HistoricoVinculo(
        Vinculo vinculo,
        TipoEventoVinculo tipoEvento,
        string? motivo)
    {
        ArgumentNullException.ThrowIfNull(vinculo);

        Vinculo = vinculo;
        VinculoId = vinculo.Id;
        TipoEvento = tipoEvento;
        DataEvento = DateTime.UtcNow;
        Motivo = motivo;
    }

    internal static HistoricoVinculo CriarInativacao(
        Vinculo vinculo,
        string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException(
                "O motivo da inativação é obrigatório.");

        return new HistoricoVinculo(
            vinculo,
            TipoEventoVinculo.Inativacao,
            motivo.Trim());
    }

    internal static HistoricoVinculo CriarReativacao(
        Vinculo vinculo)
    {
        return new HistoricoVinculo(
            vinculo,
            TipoEventoVinculo.Reativacao,
            null);
    }
}


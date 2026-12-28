using System;

namespace Navaja.Domain;

public class BloqueioHorario
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid BarbeariaId { get; private set; }
    public Barbearia Barbearia { get; private set; } = null!;

    public Guid? BarbeiroId { get; private set; }
    public Barbeiro? Barbeiro { get; private set; }

    public DateTime Inicio { get; private set; }
    public DateTime Fim { get; private set; }

    public string Motivo { get; private set; } = string.Empty;

    public DateTime CriadoEm { get; private set; } = DateTime.UtcNow;

    public bool Ativo { get; private set; } = true;

    private BloqueioHorario() { }

    // Bloqueio geral da barbearia
    public BloqueioHorario(
        Barbearia barbearia,
        DateTime inicio,
        DateTime fim,
        string motivo)
    {
        ArgumentNullException.ThrowIfNull(barbearia);

        ValidarPeriodo(inicio, fim);
        ValidarMotivo(motivo);

        Barbearia = barbearia;
        BarbeariaId = barbearia.Id;

        Inicio = inicio;
        Fim = fim;
        Motivo = motivo.Trim();
    }

    // Bloqueio individual do barbeiro

    public BloqueioHorario(
        Barbearia barbearia,
        Barbeiro barbeiro,
        DateTime inicio,
        DateTime fim,
        string motivo)
    {
        ArgumentNullException.ThrowIfNull(barbearia);
        ArgumentNullException.ThrowIfNull(barbeiro);

        if (barbeiro.BarbeariaId != barbearia.Id)
            throw new InvalidOperationException(
                "O barbeiro não pertence à barbearia informada.");

        ValidarPeriodo(inicio, fim);
        ValidarMotivo(motivo);

        Barbearia = barbearia;
        BarbeariaId = barbearia.Id;

        Barbeiro = barbeiro;
        BarbeiroId = barbeiro.Id;

        Inicio = inicio;
        Fim = fim;
        Motivo = motivo.Trim();
    }

    public void Desativar()
    {
        if (!Ativo)
            throw new InvalidOperationException(
                "O bloqueio já está inativo.");

        Ativo = false;
    }

    public void Reativar()
    {
        if (Ativo)
            throw new InvalidOperationException(
                "O bloqueio já está ativo.");

        Ativo = true;
    }

    private static void ValidarPeriodo(
        DateTime inicio,
        DateTime fim)
    {
        if (inicio.Kind != DateTimeKind.Utc ||
            fim.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "As datas devem estar em UTC.");

        if (inicio >= fim)
            throw new ArgumentException(
                "O início deve ser anterior ao fim.");
    }

    private static void ValidarMotivo(string motivo)
    {
        if (string.IsNullOrWhiteSpace(motivo))
            throw new ArgumentException(
                "O motivo do bloqueio é obrigatório.");

        if (motivo.Trim().Length > 200)
            throw new ArgumentException(
                "O motivo deve ter no máximo 200 caracteres.");
    }
}

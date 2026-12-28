

namespace Navaja.Domain;

public class BarbeiroServico
{
    public Guid BarbeiroId { get; private set; }

    public Barbeiro Barbeiro { get; private set; } = null!;

    public Guid ServicoId { get; private set; }

    public Servico Servico { get; private set; } = null!;

    private BarbeiroServico() { }

    public BarbeiroServico(Barbeiro barbeiro, Servico servico)
    {
        if (barbeiro is null)
            throw new ArgumentNullException(nameof(barbeiro));

        if (servico is null)
            throw new ArgumentNullException(nameof(servico));

        if (!barbeiro.Ativo)
            throw new InvalidOperationException(
                "Não é possível associar serviços a um barbeiro inativo.");

        if (!servico.Ativo)
            throw new InvalidOperationException(
                "Não é possível associar um serviço inativo.");

        if (barbeiro.BarbeariaId != servico.BarbeariaId)
            throw new InvalidOperationException(
                "O barbeiro e o serviço devem pertencer à mesma barbearia.");

        BarbeiroId = barbeiro.Id;
        Barbeiro = barbeiro;

        ServicoId = servico.Id;
        Servico = servico;
    }
}


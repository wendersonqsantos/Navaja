
namespace Navaja.Domain;

public class Agendamento
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid VinculoId { get; private set; }
    public Vinculo Vinculo { get; private set; } = null!;

    public Guid BarbeiroId { get; private set; }
    public Barbeiro Barbeiro { get; private set; } = null!;

    public Guid ServicoId { get; private set; }
    public Servico Servico { get; private set; } = null!;

    public DateTime Inicio { get; private set; }
    public DateTime Fim { get; private set; }

    public decimal ValorTotal { get; private set; }

    public StatusAgendamento Status { get; private set; }
        = StatusAgendamento.Pendente;

    public DateTime CriadoEm { get; private set; }
        = DateTime.UtcNow;

    public List<Pagamento> Pagamentos { get; private set; } = [];

    private Agendamento() { }


    public Agendamento(
        Vinculo vinculo,
        Barbeiro barbeiro,
        Servico servico,
        DateTime inicio)
    {
        // Validação do vínculo
        if (vinculo is null)
            throw new ArgumentNullException(nameof(vinculo));

        if (vinculo.Id == Guid.Empty)
            throw new ArgumentException("Vínculo inválido.");

        if (!vinculo.Ativo)
            throw new InvalidOperationException(
                "Não é possível agendar com um vínculo inativo.");

        // Validação do barbeiro
        if (barbeiro is null)
            throw new ArgumentNullException(nameof(barbeiro));

        if (barbeiro.Id == Guid.Empty)
            throw new ArgumentException("Barbeiro inválido.");

        if (!barbeiro.Ativo)
            throw new InvalidOperationException(
                "Não é possível agendar com um barbeiro inativo.");

        // Validação do serviço
        if (servico is null)
            throw new ArgumentNullException(nameof(servico));

        if (servico.Id == Guid.Empty)
            throw new ArgumentException("Serviço inválido.");

        if (!servico.Ativo)
            throw new InvalidOperationException(
                "Não é possível agendar um serviço inativo.");

        if (servico.DuracaoMinutos <= 0)
            throw new ArgumentException(
                "A duração do serviço deve ser maior que zero.");

        if (servico.Preco < 0)
            throw new ArgumentException(
                "O preço do serviço não pode ser negativo.");

        // Validação da barbearia
        if (barbeiro.BarbeariaId != vinculo.BarbeariaId)
            throw new InvalidOperationException(
                "O barbeiro não pertence à barbearia do vínculo.");

        if (servico.BarbeariaId != vinculo.BarbeariaId)
            throw new InvalidOperationException(
                "O serviço não pertence à barbearia do vínculo.");

        // Validação da data
        if (inicio.Kind != DateTimeKind.Utc)
            throw new ArgumentException(
                "A data de início deve estar em UTC.");

        if (inicio <= DateTime.UtcNow)
            throw new ArgumentException(
                "O agendamento deve ser realizado para uma data futura.");

        // Atribuição das propriedades
        VinculoId = vinculo.Id;
        Vinculo = vinculo;

        BarbeiroId = barbeiro.Id;
        Barbeiro = barbeiro;

        ServicoId = servico.Id;
        Servico = servico;

        Inicio = inicio;
        Fim = inicio.AddMinutes(servico.DuracaoMinutos);

        ValorTotal = servico.Preco;
    }


    public void Confirmar()
    {
        if (Status != StatusAgendamento.Pendente)
            throw new InvalidOperationException(
                "Somente agendamentos pendentes podem ser confirmados.");

        Status = StatusAgendamento.Confirmado;
    }

    public void Cancelar()
    {
        if (Status == StatusAgendamento.Cancelado)
            throw new InvalidOperationException(
                "O agendamento já está cancelado.");

        if (Status == StatusAgendamento.Concluido)
            throw new InvalidOperationException(
                "Não é possível cancelar um agendamento concluído.");

        if (Status == StatusAgendamento.NaoCompareceu)
            throw new InvalidOperationException(
                "Não é possível cancelar um agendamento com não comparecimento registrado.");

        Status = StatusAgendamento.Cancelado;
    }

    public void MarcarComoConcluido()
    {
        if (Status != StatusAgendamento.Confirmado)
            throw new InvalidOperationException(
                "Somente agendamentos confirmados podem ser concluídos.");

        Status = StatusAgendamento.Concluido;
    }

    public void MarcarComoNaoCompareceu()
    {
        if (Status != StatusAgendamento.Confirmado)
            throw new InvalidOperationException(
                "Somente agendamentos confirmados podem ser marcados como não comparecimento.");

        Status = StatusAgendamento.NaoCompareceu;
    }
}

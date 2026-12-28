
namespace Navaja.Domain;

public class Barbearia
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Nome { get; private set; } = string.Empty;

    public int PrazoCancelamentoHoras { get; private set; } = 24;

    public int ValidadeCreditoDias { get; private set; } = 60;
    public List<Barbeiro> Barbeiros { get; private set; } = [];

    public List<Servico> Servicos { get; private set; } = [];

    private Barbearia() { }

    public Barbearia(
        string nome,
        int prazoCancelamentoHoras = 24,
        int validadeCreditoDias = 60)
    {
        AlterarNome(nome);
        AlterarPrazoCancelamento(prazoCancelamentoHoras);
        AlterarValidadeCredito(validadeCreditoDias);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome da barbearia é obrigatório.");

        Nome = nome.Trim();
    }

    public void AlterarPrazoCancelamento(int horas)
    {
        if (horas < 0)
            throw new ArgumentException(
                "O prazo de cancelamento não pode ser negativo.");

        PrazoCancelamentoHoras = horas;
    }

    public void AlterarValidadeCredito(int dias)
    {
        if (dias <= 0)
            throw new ArgumentException(
                "A validade do crédito deve ser maior que zero.");

        ValidadeCreditoDias = dias;
    }
}

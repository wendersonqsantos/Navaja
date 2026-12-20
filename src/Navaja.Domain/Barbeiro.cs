
namespace Navaja.Domain;

public class Barbeiro
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Nome { get; private set; } = string.Empty;

    public string? Telefone { get; private set; }

    public bool Ativo { get; private set; } = true;

    public List<BarbeiroServico> Servicos { get; private set; } = [];

    public List<HorarioTrabalho> Horarios { get; private set; } = [];

    private Barbeiro() { }

    public Barbeiro(string nome, string? telefone = null)
    {
        AlterarNome(nome);
        AlterarTelefone(telefone);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome do barbeiro é obrigatório.");

        Nome = nome.Trim();
    }

    public void AlterarTelefone(string? telefone)
    {
        Telefone = string.IsNullOrWhiteSpace(telefone)
            ? null
            : telefone.Trim();
    }

    public void Ativar()
    {
        Ativo = true;
    }

    public void Desativar()
    {
        Ativo = false;
    }
}

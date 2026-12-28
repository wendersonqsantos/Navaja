
namespace Navaja.Domain;

public class Barbeiro
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Nome { get; private set; } = string.Empty;

    public string? Telefone { get; private set; }

    public bool Ativo { get; private set; } = true;

    public List<BarbeiroServico> Servicos { get; private set; } = [];

    public List<HorarioTrabalho> Horarios { get; private set; } = [];
    public Guid BarbeariaId { get; private set; }

    public Barbearia Barbearia { get; private set; } = null!;


    private Barbeiro() { }

    public Barbeiro(
     string nome,
     Guid barbeariaId,
     string? telefone = null)
    {
        if (barbeariaId == Guid.Empty)
            throw new ArgumentException("A barbearia é obrigatória.");

        BarbeariaId = barbeariaId;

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

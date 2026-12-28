
namespace Navaja.Domain;

public class Servico
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Nome { get; private set; } = string.Empty;

    public string? Descricao { get; private set; }

    public decimal Preco { get; private set; }

    public int DuracaoMinutos { get; private set; }

    public bool Ativo { get; private set; } = true;

    public List<BarbeiroServico> Barbeiros { get; private set; } = [];
    public Guid BarbeariaId { get; private set; }

    public Barbearia Barbearia { get; private set; } = null!;

    private Servico() { }

    public Servico(
    string nome,
    decimal preco,
    int duracaoMinutos,
    Guid barbeariaId,
    string? descricao = null)
    {
        if (barbeariaId == Guid.Empty)
            throw new ArgumentException("A barbearia é obrigatória.");

        BarbeariaId = barbeariaId;

        AlterarNome(nome);
        AlterarPreco(preco);
        AlterarDuracao(duracaoMinutos);

        Descricao = string.IsNullOrWhiteSpace(descricao)
            ? null
            : descricao.Trim();
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome do serviço é obrigatório.");

        Nome = nome.Trim();
    }

    public void AlterarPreco(decimal preco)
    {
        if (preco < 0)
            throw new ArgumentException(
                "O preço não pode ser negativo.");

        Preco = preco;
    }

    public void AlterarDuracao(int duracaoMinutos)
    {
        if (duracaoMinutos <= 0)
            throw new ArgumentException(
                "A duração deve ser maior que zero.");

        DuracaoMinutos = duracaoMinutos;
    }

    public void AlterarDescricao(string? descricao)
    {
        Descricao = string.IsNullOrWhiteSpace(descricao)
            ? null
            : descricao.Trim();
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

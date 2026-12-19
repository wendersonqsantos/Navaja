
namespace Navaja.Domain;

public class Cliente
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public string Nome { get; private set; } = string.Empty;

    public string Telefone { get; private set; } = string.Empty;

    public string? Email { get; private set; }

    public bool Ativo { get; private set; } = true;

    public bool TelefoneVerificado { get; private set; }
    public int VersaoTelefone { get; private set; }

    private Cliente() { }

    public Cliente(string nome, string telefone, string? email = null)
    {
        AlterarNome(nome);
        AlterarTelefone(telefone);
        AlterarEmail(email);
    }

    public void AlterarNome(string nome)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException(
                "O nome do cliente é obrigatório.");

        Nome = nome.Trim();
    }


    public void AlterarTelefone(string telefone)
    {
        if (string.IsNullOrWhiteSpace(telefone))
            throw new ArgumentException(
                "O telefone do cliente é obrigatório.");

        string numero = new string(
            telefone.Where(char.IsDigit).ToArray());

        if (numero.StartsWith("55") && numero.Length == 13)
            numero = numero[2..];

        if (numero.Length != 10 && numero.Length != 11)
            throw new ArgumentException(
                "O telefone deve possuir DDD e número válido.");

        string ddd = numero[..2];
        string linha = numero[2..];

        if (ddd[0] == '0')
            throw new ArgumentException("DDD inválido.");

        if (linha.Length == 9 && linha[0] != '9')
            throw new ArgumentException("Celular inválido.");

        if (linha.Length == 8 &&
            (linha[0] < '2' || linha[0] > '5'))
            throw new ArgumentException("Telefone fixo inválido.");

        if (Telefone != numero)
        {
            Telefone = numero;

            VersaoTelefone = checked(VersaoTelefone + 1);

            TelefoneVerificado = false;
        }
    }
    public void ConfirmarTelefone()
    {
        if (!Ativo)
            throw new InvalidOperationException(
                "Não é possível confirmar o telefone de um cliente inativo.");

        if (TelefoneVerificado)
            throw new InvalidOperationException(
                "O telefone do cliente já está confirmado.");

        if (Telefone.Length != 11)
            throw new InvalidOperationException(
                "Somente números de celular podem ser verificados.");
        TelefoneVerificado = true;
    }

    public void AlterarEmail(string? email)
    {
        if (string.IsNullOrWhiteSpace(email))
        {
            Email = null;
            return;
        }

        email = email.Trim();

        try
        {
            var endereco = new System.Net.Mail.MailAddress(email);

            if (endereco.Address != email)
                throw new ArgumentException();
        }
        catch
        {
            throw new ArgumentException(
                "O e-mail informado é inválido.");
        }

        Email = email;
    }

    public void Ativar()
    {
        Ativo = true;
    }

    public void Desativar()
    {
        Ativo = false;
        TelefoneVerificado = false;
    }
}

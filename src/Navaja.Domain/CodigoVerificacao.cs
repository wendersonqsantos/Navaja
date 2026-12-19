namespace Navaja.Domain;

public class CodigoVerificacao
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid ClienteId { get; private set; }

    public Cliente Cliente { get; private set; } = null!;

    public string Telefone { get; private set; } = string.Empty;

    public int VersaoTelefone { get; private set; }

    public string CodigoHash { get; private set; } = string.Empty;

    public CanalVerificacao Canal { get; private set; }

    public DateTime CriadoEm { get; private set; }

    public DateTime ExpiraEm { get; private set; }

    public DateTime? UltimoEnvioEm { get; private set; }

    public int Tentativas { get; private set; }

    public bool Utilizado { get; private set; }

    public DateTime? UtilizadoEm { get; private set; }

    public bool Invalidado { get; private set; }

    private CodigoVerificacao() { }

    public CodigoVerificacao(
        Cliente cliente,
        string codigoHash,
        CanalVerificacao canal)
    {
        if (cliente is null)
            throw new ArgumentNullException(nameof(cliente));

        if (!cliente.Ativo)
            throw new InvalidOperationException("O cliente está inativo.");

        if (cliente.Telefone.Length != 11)
            throw new InvalidOperationException("A verificação exige um número de celular.");

        if (string.IsNullOrWhiteSpace(codigoHash))
            throw new ArgumentException("O hash do código é obrigatório.");

        if (!Enum.IsDefined(canal))
            throw new ArgumentException("Canal de verificação inválido.");

        ClienteId = cliente.Id;
        Cliente = cliente;
        Telefone = cliente.Telefone;
        VersaoTelefone = cliente.VersaoTelefone;
        CodigoHash = codigoHash;
        Canal = canal;

        CriadoEm = DateTime.UtcNow;
        ExpiraEm = CriadoEm.AddMinutes(5);
        UltimoEnvioEm = CriadoEm;
    }

    public bool EstaExpirado()
    {
        return DateTime.UtcNow >= ExpiraEm;
    }

    public bool AtingiuLimiteTentativas()
    {
        return Tentativas >= 5;
    }

    public bool PodeSerUtilizado()
    {
        return !Utilizado
            && !Invalidado
            && !EstaExpirado()
            && !AtingiuLimiteTentativas();
    }

    public bool PertenceAoTelefoneAtual(Cliente cliente)
    {
        return cliente.Id == ClienteId
            && cliente.Telefone == Telefone
            && cliente.VersaoTelefone == VersaoTelefone;
    }

    public void RegistrarTentativa()
    {
        if (!PodeSerUtilizado())
            throw new InvalidOperationException("O código não pode mais ser utilizado.");

        Tentativas++;
    }

    public void MarcarComoUtilizado()
    {
        if (!PodeSerUtilizado())
            throw new InvalidOperationException("O código não pode mais ser utilizado.");

        Utilizado = true;
        UtilizadoEm = DateTime.UtcNow;
    }

    public void Invalidar()
    {
        Invalidado = true;
    }
}
namespace Navaja.Domain;

public class Pagamento
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid AgendamentoId { get; set; }
    public Agendamento Agendamento { get; set; } = null!;

    public decimal Valor { get; set; }

    public TipoPagamento Tipo { get; set; }
    public MetodoPagamento Metodo { get; set; }

    public StatusPagamento Status { get; set; }
        = StatusPagamento.Pendente;

    public string? MercadoPagoId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}

namespace Navaja.Domain;

public class HorarioTrabalho
{
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid BarbeiroId { get; set; }
    public Barbeiro Barbeiro { get; set; } = null!;

    public DayOfWeek DiaSemana { get; set; }
    public TimeOnly Inicio { get; set; }
    public TimeOnly Fim { get; set; }
}

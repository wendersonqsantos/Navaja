
namespace Navaja.Domain;

public class HorarioTrabalho
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    public Guid BarbeiroId { get; private set; }

    public Barbeiro Barbeiro { get; private set; } = null!;

    public DayOfWeek DiaSemana { get; private set; }

    public TimeOnly Inicio { get; private set; }

    public TimeOnly Fim { get; private set; }

    private HorarioTrabalho() { }

    public HorarioTrabalho(
        Barbeiro barbeiro,
        DayOfWeek diaSemana,
        TimeOnly inicio,
        TimeOnly fim)
    {
        if (barbeiro is null)
            throw new ArgumentNullException(nameof(barbeiro));

        if (!Enum.IsDefined(diaSemana))
            throw new ArgumentException("Dia da semana inválido.");

        if (inicio >= fim)
            throw new ArgumentException(
                "O horário inicial deve ser anterior ao horário final.");

        BarbeiroId = barbeiro.Id;
        Barbeiro = barbeiro;
        DiaSemana = diaSemana;
        Inicio = inicio;
        Fim = fim;
    }

    public void AlterarHorario(
        DayOfWeek diaSemana,
        TimeOnly inicio,
        TimeOnly fim)
    {
        if (!Enum.IsDefined(diaSemana))
            throw new ArgumentException("Dia da semana inválido.");

        if (inicio >= fim)
            throw new ArgumentException(
                "O horário inicial deve ser anterior ao horário final.");

        DiaSemana = diaSemana;
        Inicio = inicio;
        Fim = fim;
    }
}

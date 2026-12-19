using System;
using System.Collections.Generic;
using System.Text;

namespace Navaja.Domain;

public class Servico
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = "";
    public string? Descricao { get; set; }
    public decimal Preco { get; set; }
    public int DuracaoMinutos { get; set; }
    public bool Ativo { get; set; } = true;

    public List<BarbeiroServico> Barbeiros { get; set; } = [];
}

public class Barbeiro
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = "";
    public string? Telefone { get; set; }
    public bool Ativo { get; set; } = true;

    public List<BarbeiroServico> Servicos { get; set; } = [];
    public List<HorarioTrabalho> Horarios { get; set; } = [];
}

public class BarbeiroServico
{
    public Guid BarbeiroId { get; set; }
    public Barbeiro Barbeiro { get; set; } = null!;
    public Guid ServicoId { get; set; }
    public Servico Servico { get; set; } = null!;
}

public class HorarioTrabalho
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid BarbeiroId { get; set; }
    public Barbeiro Barbeiro { get; set; } = null!;
    public DayOfWeek DiaSemana { get; set; }
    public TimeOnly Inicio { get; set; }
    public TimeOnly Fim { get; set; }
}

public class Cliente
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nome { get; set; } = "";
    public string Telefone { get; set; } = "";
    public string? Email { get; set; }
}

public class Agendamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ClienteId { get; set; }
    public Cliente Cliente { get; set; } = null!;
    public Guid BarbeiroId { get; set; }
    public Barbeiro Barbeiro { get; set; } = null!;
    public Guid ServicoId { get; set; }
    public Servico Servico { get; set; } = null!;

    public DateTime Inicio { get; set; }   // sempre em UTC
    public DateTime Fim { get; set; }      // sempre em UTC
    public decimal ValorTotal { get; set; }
    public StatusAgendamento Status { get; set; } = StatusAgendamento.Pendente;
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public List<Pagamento> Pagamentos { get; set; } = [];
}

public class Pagamento
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid AgendamentoId { get; set; }
    public Agendamento Agendamento { get; set; } = null!;

    public decimal Valor { get; set; }
    public TipoPagamento Tipo { get; set; }
    public MetodoPagamento Metodo { get; set; }
    public StatusPagamento Status { get; set; } = StatusPagamento.Pendente;
    public string? MercadoPagoId { get; set; }
    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;
}
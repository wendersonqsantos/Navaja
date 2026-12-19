using System;
using System.Collections.Generic;
using System.Text;

namespace Navaja.Domain;

public enum StatusAgendamento { Pendente, Confirmado, Cancelado, Concluido, NaoCompareceu }

public enum StatusPagamento { Pendente, Aprovado, Recusado, Estornado }

public enum TipoPagamento { Sinal, Total }

public enum MetodoPagamento { Pix, Cartao }

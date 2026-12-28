# Navaja — Modelo de dados

Mapa do modelo de dados do Navaja com todas as decisões de negócio tomadas até aqui. Os diagramas usam Mermaid, que o GitHub renderiza automaticamente.

> **Atualização de 21/12/2026:** entra o **HistoricoVinculo**, desenho de Wenderson já presente no código (commit `8a244fa`), pensado para a inatividade do cliente sem perder o que já se tem. A estrutura atual do código, mesmo fugindo um pouco do desenho inicial, foi pensada para atender demandas futuras; esta versão registra as relações novas sem mudar as regras já decididas.

## Decisões de modelagem

| Tema | Decisão |
|---|---|
| Cliente | Global, único no sistema, independente da barbearia. |
| Identidade | Telefone verificado por WhatsApp (API oficial). |
| E-mail | Canal secundário verificado, também usado na recuperação e na troca de número. |
| Login externo | Google primeiro; Apple em fase posterior. A ligação é pelo identificador do provedor, não pelo e-mail. |
| CPF | Fora do modelo. Se o Mercado Pago pedir, ele coleta no formulário dele. |
| Barbearia | Dona de barbeiros, serviços, horários e agendamentos. |
| Vínculo | Relação cliente-barbearia; guarda o histórico daquela barbearia. O agendamento aponta para o vínculo, não para o cliente. |
| Histórico do vínculo | O `HistoricoVinculo` preserva o histórico do vínculo durante a inatividade do cliente — visitas, fidelidade e crédito não se perdem se ele ficar um tempo sem frequentar a barbearia e depois voltar. |
| Barbeiro | Pertence a uma única barbearia, por enquanto. |
| Serviço e preço | Cardápio próprio de cada barbearia, sem catálogo compartilhado. |
| Sinal | Cobrado por agendamento (Mercado Pago, Pix e cartão). |
| Horário fixo | Recorrência semanal; o sistema gera agendamentos reais para as próximas semanas. |
| Cancelamento | Prazo de 24 horas, configurável por barbearia. |
| Cancelamento fora do prazo | A barbearia mantém o sinal, que vira crédito do cliente para o próximo agendamento. |
| Validade do crédito | 60 dias, configurável por barbearia. |
| Fidelidade | Por quantidade de serviços: todos contam carimbo, e o brinde é o corte simples. |
| Uso do brinde | Vale o preço do corte simples; em outro serviço, o cliente paga a diferença. |

## Regras que o modelo sustenta

- Nunca há dois agendamentos no mesmo horário para o mesmo barbeiro.
- Só se agenda com cliente, barbeiro e serviço ativos, e com serviço vinculado ao barbeiro.
- Serviço e barbeiro são desativados, nunca apagados, para não quebrar o histórico.
- O carimbo de fidelidade só é lançado quando o agendamento é concluído, e nunca mais de um por agendamento.
- Saldo de crédito e de fidelidade é a soma dos movimentos (registro imutável), nunca um número editado à mão.
- Ao usar crédito, o sistema consome primeiro o que vence antes.
- Cada barbearia enxerga somente os vínculos dela. O cliente enxerga tudo na sua carteira.
- Cliente inativo não perde o que já tem: o histórico do vínculo (visitas, fidelidade e crédito) fica preservado no `HistoricoVinculo` durante a inatividade.

## 1. Cliente global e acesso

```mermaid
erDiagram
  CLIENTE ||--o{ LOGIN_EXTERNO : possui
  CLIENTE ||--o{ CODIGO_VERIFICACAO : recebe
  CLIENTE ||--o{ VINCULO : tem
  BARBEARIA ||--o{ VINCULO : atende
  VINCULO ||--o{ HISTORICO_VINCULO : preserva
  CLIENTE {
    guid id PK
    string telefone UK
    string email UK
    bool email_verificado
    string nome
  }
  LOGIN_EXTERNO {
    guid id PK
    guid cliente_id FK
    string provedor
    string id_externo
  }
  CODIGO_VERIFICACAO {
    guid id PK
    guid cliente_id FK
    string canal
    datetime expira_em
  }
  VINCULO {
    guid id PK
    guid cliente_id FK
    guid barbearia_id FK
    string preferencias
  }
  HISTORICO_VINCULO {
    guid id PK
    guid vinculo_id FK
    string estado
    datetime inicio_inatividade
    datetime fim_inatividade
    string resumo_preservado
  }
  BARBEARIA {
    guid id PK
    guid nome
    int prazo_cancelamento_horas
    int validade_credito_dias
  }
```

Observações:

- `telefone` e `email` são únicos no sistema inteiro.
- O par (`cliente_id`, `barbearia_id`) é único em `VINCULO`.
- `provedor` + `id_externo` são únicos em `LOGIN_EXTERNO`.
- Visitas e serviços usados do vínculo são calculados a partir dos agendamentos, não guardados.
- `HISTORICO_VINCULO` é desenho de Wenderson para a inatividade do cliente: quando o vínculo fica inativo, o histórico daquele relacionamento fica preservado (visitas, fidelidade e crédito), para o cliente não perder o que já tem se voltar. Campos mínimos propostos: `vinculo_id`, `estado` do vínculo no período, `inicio_inatividade`/`fim_inatividade` e `resumo_preservado` do que foi mantido. O que conta como inatividade, quando o registro é criado e o formato exato do resumo ficam **a definir por Wenderson**.

## 2. Operação da barbearia e agenda

```mermaid
erDiagram
  BARBEARIA ||--o{ BARBEIRO : emprega
  BARBEARIA ||--o{ SERVICO : oferece
  BARBEIRO ||--o{ BARBEIRO_SERVICO : atende
  SERVICO ||--o{ BARBEIRO_SERVICO : vinculado
  BARBEIRO ||--o{ HORARIO_TRABALHO : define
  BARBEIRO ||--o{ BLOQUEIO_HORARIO : bloqueia
  VINCULO ||--o{ RECORRENCIA : combina
  RECORRENCIA ||--o{ AGENDAMENTO : gera
  VINCULO ||--o{ AGENDAMENTO : realiza
  BARBEIRO ||--o{ AGENDAMENTO : recebe
  SERVICO ||--o{ AGENDAMENTO : contratado
  AGENDAMENTO ||--o{ PAGAMENTO : gera
  BARBEARIA {
    guid id PK
    string nome
  }
  BARBEIRO {
    guid id PK
    guid barbearia_id FK
    string nome
    bool ativo
  }
  SERVICO {
    guid id PK
    guid barbearia_id FK
    string nome
    decimal preco
    int duracao_min
    bool ativo
  }
  BARBEIRO_SERVICO {
    guid barbeiro_id FK
    guid servico_id FK
  }
  HORARIO_TRABALHO {
    guid id PK
    guid barbeiro_id FK
    int dia_semana
    time inicio
    time fim
  }
  BLOQUEIO_HORARIO {
    guid id PK
    guid barbeiro_id FK
    datetime inicio
    datetime fim
    string motivo
  }
  VINCULO {
    guid id PK
    guid cliente_id FK
    guid barbearia_id FK
  }
  RECORRENCIA {
    guid id PK
    guid vinculo_id FK
    guid barbeiro_id FK
    guid servico_id FK
    int dia_semana
    time hora
    date inicio_vigencia
    date fim_vigencia
    bool ativa
  }
  AGENDAMENTO {
    guid id PK
    guid vinculo_id FK
    guid barbeiro_id FK
    guid servico_id FK
    guid recorrencia_id FK
    datetime inicio
    string status
  }
  PAGAMENTO {
    guid id PK
    guid agendamento_id FK
    decimal valor
    string status
  }
```

Observações:

- `status` do agendamento: aguardando pagamento, confirmado, concluído, cancelado, falta.
- `recorrencia_id` é opcional: só agendamentos de horário fixo o preenchem.
- A agenda do barbeiro bloqueia conflitos considerando `HORARIO_TRABALHO`, `BLOQUEIO_HORARIO` e os agendamentos existentes, com a duração do serviço.
- Um job diário repõe os agendamentos de cada recorrência para uma janela de algumas semanas à frente.

## 3. Fidelidade e crédito

```mermaid
erDiagram
  BARBEARIA ||--o{ REGRA_FIDELIDADE : define
  SERVICO ||--o{ REGRA_FIDELIDADE : premia
  VINCULO ||--|| CARTAO_FIDELIDADE : possui
  CARTAO_FIDELIDADE ||--o{ MOVIMENTO_FIDELIDADE : registra
  AGENDAMENTO ||--o{ MOVIMENTO_FIDELIDADE : gera
  VINCULO ||--o{ MOVIMENTO_CREDITO : acumula
  AGENDAMENTO ||--o{ MOVIMENTO_CREDITO : origina
  AGENDAMENTO ||--o{ MOVIMENTO_CREDITO : consome
  REGRA_FIDELIDADE {
    guid id PK
    guid barbearia_id FK
    int servicos_necessarios
    guid servico_premio_id FK
    bool ativa
  }
  CARTAO_FIDELIDADE {
    guid id PK
    guid vinculo_id FK
    int carimbos
    int brindes_disponiveis
  }
  MOVIMENTO_FIDELIDADE {
    guid id PK
    guid cartao_id FK
    guid agendamento_id FK
    string tipo
    datetime criado_em
  }
  MOVIMENTO_CREDITO {
    guid id PK
    guid vinculo_id FK
    string tipo
    decimal valor
    guid agendamento_origem_id FK
    guid agendamento_uso_id FK
    datetime expira_em
  }
  BARBEARIA {
    guid id PK
  }
  SERVICO {
    guid id PK
  }
  VINCULO {
    guid id PK
  }
  AGENDAMENTO {
    guid id PK
  }
```

Observações:

- `MOVIMENTO_FIDELIDADE.tipo`: carimbo ou resgate. Só pode existir um movimento do tipo carimbo por `agendamento_id` (restrição de unicidade).
- Ao completar `servicos_necessarios` carimbos, o cartão ganha um brinde e os carimbos zeram.
- `MOVIMENTO_CREDITO.tipo`: entrada ou uso. A entrada nasce de um cancelamento fora do prazo ou de uma falta (`agendamento_origem_id`) e expira 60 dias depois. O uso fica ligado ao agendamento que consumiu o crédito (`agendamento_uso_id`).
- Crédito vencido deixa de contar no saldo, mas o movimento permanece para histórico.
- Fidelidade e crédito valem somente na barbearia onde foram gerados.

## Carteira do cliente

A carteira não é uma tabela: é uma consulta que reúne, para um cliente, todos os seus vínculos com:

- cartão de fidelidade de cada barbearia;
- histórico de agendamentos;
- histórico de pagamentos;
- saldo de crédito de cada barbearia.

## Situação em relação ao código

Atualizado em 21/12/2026, após o commit `8a244fa` (“Implementa estrutura de barbearias, vínculos e bloqueios de horário”). A estrutura desse commit foi pensada para atender demandas futuras, mesmo onde foge um pouco do desenho inicial; divergências entre código e documento são registradas aqui como decisão, e o documento é que se atualiza.

| Situação | Entidades |
|---|---|
| Já existem | Servico, Barbeiro, BarbeiroServico, HorarioTrabalho, Cliente, Agendamento, Pagamento, CodigoVerificacao, CanalVerificacao |
| Implementada no commit `8a244fa` | Barbearia — nome obrigatório, `PrazoCancelamentoHoras = 24` e `ValidadeCreditoDias = 60` configuráveis, com validações no domínio. Ainda sem persistência (DbSet/migration) e sem endpoints |
| Esqueleto no código | Vinculo, BloqueioHorario e HistoricoVinculo — classes criadas na estrutura, ainda sem campos, validações e persistência. O HistoricoVinculo fica: é o desenho para preservar o histórico na inatividade do cliente |
| Ajustar | Cliente (telefone e e-mail únicos, e-mail verificado), Barbeiro e Servico (`BarbeariaId`), Agendamento (`VinculoId`, `RecorrenciaId`) |
| Criar | LoginExterno, Recorrencia, RegraFidelidade, CartaoFidelidade, MovimentoFidelidade, MovimentoCredito |

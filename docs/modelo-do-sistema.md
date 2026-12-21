# Navaja — Modelo do sistema

**Sistema de agendamento, pagamento e fidelidade para barbearias**

Versão 1.1 · Dezembro de 2026

> **Nota da versão 1.1 (21/12/2026):** a estrutura atual do código (commit `8a244fa` — “Implementa estrutura de barbearias, vínculos e bloqueios de horário”), mesmo fugindo um pouco do desenho inicial deste documento, foi pensada para atender demandas futuras. Esta atualização registra essas relações novas sem mudar as regras já decididas. Em especial, entra o **HistoricoVinculo**: se o cliente ficar inativo, o histórico do vínculo com a barbearia — visitas, fidelidade e crédito — é preservado, para nada do que ele já construiu se perder se ele voltar.

## 1. Visão geral

O Navaja é uma plataforma de agendamento online para barbearias. O cliente escolhe o serviço, o barbeiro, o dia e o horário, paga um sinal para garantir a vaga e recebe lembretes. A barbearia ganha uma agenda organizada, menos faltas e um relacionamento mais próximo com quem corta o cabelo ali.

O diferencial do Navaja é o cliente global: ele tem um único cadastro, reconhecido pelo número de WhatsApp, e carrega uma carteira com o histórico e o cartão de fidelidade de cada barbearia que frequenta.

## 2. Problemas que o Navaja resolve

- Agenda feita por mensagem, com horários perdidos ou marcados em duplicidade.
- Clientes que faltam sem avisar e deixam o barbeiro com horário vazio.
- Dificuldade de saber quem são os clientes fiéis e de recompensá-los.
- Cobrança e controle de sinais feitos à mão.
- Cliente com rotina fixa que precisa pedir o mesmo horário toda semana.

## 3. Como funciona para o cliente

## 1. Abre o site da barbearia e vê o cardápio de serviços, com preço e duração.
2. Escolhe o serviço. O sistema mostra só os barbeiros que realizam aquele serviço.

## 3. Escolhe o barbeiro, o dia e um horário livre.
4. Entra com o número de WhatsApp, confirmado por um código. Se já tem cadastro, o sistema reconhece o cliente automaticamente.
5. Paga o sinal por Pix ou cartão. O pagamento é confirmado na hora e o agendamento fica garantido.

## 6. Recebe lembretes por WhatsApp e e-mail antes do horário.

## 7. Se precisar, remarca ou cancela dentro do prazo combinado.

## 4. Como funciona para a barbearia

- Cardápio próprio: cada barbearia cadastra seus serviços, preços e durações. Serviços podem ser desativados sem apagar, preservando o histórico.
- Equipe: cadastro de barbeiros, com os serviços que cada um realiza e seus horários de trabalho.
- Bloqueio de horários: folgas, almoço e imprevistos ficam bloqueados na agenda.
- Painel de agenda: visão por dia e por barbeiro, com o status de cada agendamento.
- Regras configuráveis: prazo de cancelamento, validade do crédito e regra do cartão de fidelidade.
- Histórico dos clientes: a barbearia vê as visitas e preferências de quem frequenta o seu espaço.

## 5. Identidade e acesso do cliente

- Entrada por WhatsApp: o cliente informa o número e confirma com um código recebido no próprio WhatsApp. O número verificado é a identidade dele no sistema.
- E-mail verificado: segundo canal de contato e de recuperação de acesso.
- Login com Google: forma opcional e rápida de confirmar o e-mail. Login com Apple pode ser incluído em uma fase posterior.
- Troca de número: o cliente confirma sua identidade pelo e-mail verificado e valida o novo número por WhatsApp. O histórico é mantido. O número e o e-mail antigos recebem um aviso da alteração.

O sistema não solicita nem armazena CPF.

## 6. Cliente global e carteira

O cliente é cadastrado uma única vez, no sistema inteiro, e não por barbearia. Cada barbearia que ele frequenta cria um vínculo, que guarda o histórico daquele relacionamento: visitas, serviços usados e preferências.

A carteira do cliente reúne, em um só lugar:

- os cartões de fidelidade de cada barbearia;
- o histórico de agendamentos;
- o histórico de pagamentos;
- o saldo de crédito em cada barbearia.

Privacidade entre barbearias: o perfil básico do cliente é compartilhado, mas o histórico não. Cada barbearia enxerga somente o vínculo que tem com o cliente, nunca o que ele fez em outra.

Inatividade sem perda: se o cliente ficar um tempo sem frequentar a barbearia, o vínculo não é apagado nem zerado. O **HistoricoVinculo** preserva o histórico daquele relacionamento durante a inatividade — visitas, cartão de fidelidade e saldo de crédito — para que, se o cliente voltar, ele continue de onde parou. Os detalhes de quando um vínculo é considerado inativo e por quanto tempo o histórico é preservado ficam **a definir por Wenderson**.

## 7. Agenda e regras de agendamento

O sistema garante, de forma automática:

- nunca existem dois agendamentos no mesmo horário para o mesmo barbeiro;
- só aparecem horários dentro do expediente do barbeiro, considerando a duração do serviço;
- só é possível agendar com cliente, barbeiro e serviço ativos;
- só é possível agendar um serviço que aquele barbeiro realmente atende;
- horários bloqueados não ficam disponíveis.

Status do agendamento: aguardando pagamento, confirmado, concluído, cancelado e falta.

## 8. Horário fixo semanal

Para clientes com rotina fixa, o Navaja oferece o horário fixo: o cliente escolhe barbeiro, serviço, dia da semana e hora uma única vez.

- O sistema cria os agendamentos reais das próximas semanas e os repõe automaticamente, então o horário fica reservado e ninguém marca por cima.
- O cliente pode cancelar uma única ocorrência (viagem, imprevisto) ou encerrar o horário fixo.
- Se o barbeiro precisar bloquear um dia que já tem horário fixo, o cliente é avisado e pode remarcar só aquela data.
- A barbearia pode optar por suspender o horário fixo após faltas repetidas.

## 9. Pagamento do sinal

- O sinal é cobrado por agendamento, por Pix ou cartão, pelo Mercado Pago.
- A confirmação do pagamento é automática e muda o agendamento para confirmado.
- Todo pagamento fica registrado e aparece no histórico da carteira do cliente.

## 10. Cancelamento e crédito

| Situação | O que acontece |
| --- | --- |
| Cancelamento com 24 horas ou mais de antecedência | O horário volta a ficar livre para outros clientes. |
| Cancelamento com menos de 24 horas ou falta | A barbearia mantém o sinal, que vira crédito para o cliente. |
| Uso do crédito | É descontado automaticamente no próximo agendamento na mesma barbearia. |
| Validade do crédito | 60 dias. Depois disso, o crédito expira, e o histórico continua registrado. |

O prazo de cancelamento e a validade do crédito são configuráveis por barbearia, com esses valores como padrão. A regra é exibida ao cliente no momento do agendamento.

## 11. Cartão de fidelidade

Cada cliente tem um cartão de fidelidade em cada barbearia que frequenta.

- Como ganha: cada serviço concluído vale um carimbo. Todos os serviços contam.
- Quando ganha: o carimbo entra quando o atendimento é marcado como concluído, nunca na reserva, para não premiar faltas.
- Prêmio: ao completar a quantidade definida pela barbearia (por exemplo, 10 serviços), o cliente ganha um corte simples grátis.
- Uso do prêmio: o brinde vale o preço do corte simples. Se o cliente preferir outro serviço, usa o brinde como desconto e paga a diferença.
- Controle: cada carimbo e cada resgate ficam registrados, ligados ao agendamento que os gerou, e um agendamento nunca gera dois carimbos.

Os carimbos valem somente na barbearia onde foram ganhos.

## 12. Lembretes e comunicação

- Confirmação do agendamento e do pagamento.
- Lembretes antes do horário, por WhatsApp (API oficial) e e-mail.
- Aviso de remarcação ou de bloqueio de agenda.
- Aviso de crédito próximo do vencimento e de brinde de fidelidade disponível.

## 13. Privacidade e segurança

- Dados pessoais tratados conforme a LGPD, com o mínimo necessário: nome, telefone e e-mail.
- Histórico separado por barbearia: uma barbearia nunca vê o histórico de outra.
- Códigos de verificação com validade curta e limite de tentativas.
- Pagamentos processados pelo Mercado Pago: dados de cartão não passam pelo Navaja.
- Avisos ao cliente em caso de troca de número ou de e-mail.

## 14. Modelo de dados (resumo)

| Entidade | Papel |
| --- | --- |
| Cliente | Cadastro global: telefone verificado, e-mail e nome. |
| LoginExterno | Ligação do cliente com login Google (e Apple, no futuro). |
| CodigoVerificacao | Códigos enviados por WhatsApp ou e-mail para confirmar identidade. |
| Barbearia | Dona de barbeiros, serviços, horários, agendamentos e regras. |
| Vinculo | Relação entre cliente e barbearia; guarda o histórico daquele espaço. |
| HistoricoVinculo | Preserva o histórico do vínculo durante a inatividade do cliente, sem perder visitas, fidelidade e crédito já acumulados. |
| Barbeiro | Profissional de uma barbearia. |
| Servico | Item do cardápio, com preço e duração. |
| BarbeiroServico | Quais serviços cada barbeiro realiza. |
| HorarioTrabalho | Expediente semanal de cada barbeiro. |
| Recorrencia | Horário fixo semanal do cliente. |
| Agendamento | Reserva de um serviço com um barbeiro, com status. |
| Pagamento | Sinal pago por agendamento. |
| MovimentoCredito | Entradas e usos de crédito, com validade. |
| RegraFidelidade | Regra do cartão de cada barbearia. |
| CartaoFidelidade | Cartão do cliente em cada barbearia. |
| MovimentoFidelidade | Carimbos ganhos e brindes resgatados. |

## 15. Tecnologia

- Back-end: ASP.NET Core Web API com Entity Framework Core, em C#/.NET.
- Banco de dados: PostgreSQL.
- Front-end: React com TypeScript.
- Pagamento: Mercado Pago, com confirmação automática por webhook.
- Mensagens: WhatsApp (API oficial) e e-mail.
- Infraestrutura: Docker, hospedagem no Render e entrega contínua com GitHub Actions.
- Qualidade: testes automatizados executados a cada alteração do código.

## 16. Planejamento de entregas (proposta)

Fase 1 — Base da agenda
Cardápio de serviços, barbeiros e horários de trabalho, horários livres, agendamento sem conflito e bloqueio de horários.

Fase 2 — Cliente e pagamento
Cliente global com entrada por WhatsApp, e-mail verificado, vínculo com a barbearia, pagamento do sinal pelo Mercado Pago, lembretes e site de agendamento.

Fase 3 — Relacionamento
Carteira do cliente, cartão de fidelidade, horário fixo semanal, cancelamento com crédito e login com Google.

Fase 4 — Crescimento
Painel completo da barbearia, uso por várias barbearias e login com Apple.

A ordem das fases pode ser ajustada conforme a prioridade do cliente.

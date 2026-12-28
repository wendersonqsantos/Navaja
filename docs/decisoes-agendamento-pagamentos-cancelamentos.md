# Navaja — Decisões de Negócio
## Agendamentos, pagamentos e cancelamentos

**Documento de referência para modelagem e implementação**  
**Versão:** 1.0  
**Data:** 27 de dezembro de 2026

> **Critério de leitura:** as regras definidas refletem decisões já tomadas. Os itens pendentes exigem decisão explícita e não devem ser implementados como se estivessem aprovados.

## 1. Objetivo e escopo

Este documento consolida as decisões de negócio tomadas para o fluxo de agendamento do Navaja, incluindo vínculo entre cliente e barbearia, disponibilidade, pagamento, aceite de política, cancelamentos, não comparecimento, reembolsos e créditos excepcionais. Ele deve orientar a modelagem do domínio, os casos de uso da camada Application, a persistência e os testes.

## 2. Conceitos centrais do agendamento

### 2.1 Cliente e vínculo com a barbearia
- Cliente é uma identidade global no sistema; não pertence exclusivamente a uma barbearia.
- Vinculo representa a relação entre um Cliente e uma Barbearia e é a referência central para os dados operacionais e financeiros daquele estabelecimento.
- A combinação ClienteId + BarbeariaId deve ser única: o mesmo cliente não deve ganhar um segundo vínculo para a mesma barbearia.
- Quando um cliente retorna a uma barbearia, o vínculo existente deve ser reativado, preservando seu histórico, em vez de criar outro vínculo.
- Inativar um vínculo não apaga agendamentos, pagamentos, créditos nem histórico.
- Agendamentos e históricos financeiros devem se relacionar ao Vinculo, não diretamente ao Cliente global.
- Créditos pertencem ao vínculo/barbearia de origem e não podem ser transferidos, combinados ou utilizados em outro estabelecimento.

### 2.2 Dados essenciais do agendamento
- O agendamento registra o vínculo do cliente, o barbeiro, o serviço, início, fim, valor total, status e data de criação.
- O valor e a duração aplicados no agendamento devem permanecer preservados como fotografia histórica, mesmo que o preço ou a duração do serviço sejam alterados posteriormente.
- O início e o fim devem representar instantes consistentes em UTC na aplicação e ser persistidos com tipo temporal compatível.
- O agendamento deve manter histórico financeiro e operacional; exclusões físicas não devem apagar registros necessários à auditoria.

## 3. Regras para criação e disponibilidade

Antes de permitir a confirmação de um agendamento, o sistema deve validar, no mínimo:
- Cliente e vínculo existentes e elegíveis para a operação.
- Barbearia, barbeiro e serviço ativos.
- Barbeiro pertencente à mesma barbearia do vínculo e do serviço.
- Associação BarbeiroServico existente e válida no momento do agendamento.
- Data/hora de início válida e futura, conforme regra atual do domínio.
- Duração do serviço e cálculo do horário final.
- Compatibilidade com os horários de trabalho do barbeiro.
- Ausência de bloqueio geral da barbearia ou bloqueio específico do barbeiro no intervalo.
- Ausência de conflito com outro agendamento que ocupe o mesmo período.
- Aceite da versão vigente da política financeira antes do início do pagamento.

> **Responsabilidade:** a entidade Agendamento já valida parte das regras básicas e calcula fim e valor. Disponibilidade, sobreposição, associação atual entre barbeiro e serviço e coordenação do fluxo devem ser garantidas pela camada de aplicação/serviço de domínio e pela persistência, conforme a arquitetura final.

## 4. Horários de trabalho e bloqueios

### 4.1 Horário de trabalho
- HorarioTrabalho representa a jornada semanal recorrente de um barbeiro.
- Um barbeiro pode ter mais de um intervalo no mesmo dia, por exemplo, manhã e tarde.
- Cada intervalo deve começar antes de terminar; inicialmente, um intervalo não atravessa a meia-noite.
- Sobreposição de intervalos do mesmo barbeiro e dia deve ser impedida por validação externa à entidade.

### 4.2 Bloqueio de horário
- BloqueioHorario pode ser geral para a barbearia ou específico para um barbeiro.
- Barbearia é obrigatória; Barbeiro é opcional.
- O intervalo do bloqueio não pode ser oferecido para agendamento.
- A regra para criar/alterar bloqueio quando o barbeiro está inativo e a possibilidade de editar ou cancelar bloqueios existentes ainda precisam ser fechadas, se forem necessárias ao produto.

## 5. Fluxo de aceite e confirmação

1. O cliente seleciona barbearia, serviço, barbeiro e horário.
2. O sistema valida a elegibilidade e a disponibilidade do horário.
3. O sistema apresenta a política financeira vigente, incluindo regras de cancelamento, não comparecimento, retenção e reembolso.
4. O cliente deve aceitar explicitamente a política por checkbox desmarcada por padrão.
5. O aceite é registrado antes de iniciar o pagamento e preservado mesmo se o pagamento falhar.
6. O pagamento é iniciado pelo Mercado Pago.
7. O agendamento só passa a confirmado após a liquidação integral do valor devido.

> **Distinção importante:** aceitar a política não confirma o agendamento. Iniciar o pagamento também não confirma. A confirmação depende da aprovação/liquidação integral.

## 6. Pagamento do agendamento

### 6.1 Regras definidas
- O cliente paga integralmente o serviço no momento do agendamento.
- O provedor de pagamento inicial é Mercado Pago.
- Os meios iniciais aceitos são Pix e cartão.
- Não há pagamento parcial convencional nem sinal como modelo padrão.
- A taxa de reserva de 30% não é uma cobrança adicional nem uma segunda transação: é uma retenção de parte do valor total já pago, aplicável nos cenários definidos de cancelamento tardio ou não comparecimento.
- Se o cliente comparecer, os 100% pagos são destinados ao serviço, sem taxa adicional.
- O sistema deve distinguir valor cobrado, valor pago, valor retido, valor reembolsado e eventual crédito compensatório.
- O identificador do pagamento no Mercado Pago deve ser tratado com idempotência para evitar processamento duplicado.

### 6.2 Crédito excepcional na composição do pagamento
- Crédito não é dinheiro recebido e não deve ser tratado como receita ou saldo fungível.
- Crédito excepcional elegível da mesma barbearia pode ser utilizado para abater o valor de um novo agendamento.
- Quando houver crédito elegível, a regra acordada é utilizar primeiro o crédito disponível e cobrar em dinheiro apenas a diferença, em uma única cobrança monetária.
- Isso não constitui parcelamento nem duas cobranças em dinheiro.
- O cliente deve ser informado do saldo anterior, valor utilizado, saldo restante e valor que ainda deverá pagar.
- A utilização deve ser registrada por crédito/lote, mantendo origem e rastreabilidade.
- A regra de reembolso/restauração da parcela paga com crédito em todos os cenários de cancelamento ainda não está completamente fechada; ver seção 12.

## 7. Política financeira versionada e aceite

- A política financeira é configurável por barbearia.
- A política deve ser versionada; alterações futuras não podem modificar retroativamente o conteúdo aceito.
- O aceite deve preservar a versão e o conteúdo da política, percentuais apresentados, data/hora UTC, cliente, vínculo e agendamento.
- O aceite é explícito e obrigatório; o controle deve iniciar desmarcado.
- O registro de aceite permanece mesmo quando o pagamento falha.
- O aceite não substitui a aprovação do pagamento e não confirma, sozinho, o agendamento.
- O agendamento pode permanecer pendente ou expirar se o pagamento não for concluído; o prazo e o processo de expiração ainda precisam ser definidos.

> **Validação jurídica:** as regras de retenção, reembolso e eventual substituição por crédito devem ser revisadas à luz do Código de Defesa do Consumidor e das normas aplicáveis. Este documento registra decisões de produto, não uma conclusão jurídica sobre sua validade.

## 8. Cancelamentos e não comparecimento

### 8.1 Prazo de cancelamento
- O prazo sem penalidade é de 24 horas antes do início do agendamento.
- O prazo é configurável por barbearia; o valor inicial definido é 24 horas.
- Cancelamento com antecedência igual ou superior a 24 horas está dentro do prazo.
- Cancelamento com antecedência inferior a 24 horas está fora do prazo.
- A versão da política aceita e o registro do agendamento devem preservar a regra aplicável àquela reserva.

### 8.2 Matriz de tratamento financeiro

| Evento | Quando | Tratamento definido |
|---|---|---|
| Cancelamento pelo cliente | Dentro do prazo (≥ 24h) | Reembolso integral de 100%. |
| Cancelamento pelo cliente | Fora do prazo (< 24h) | Retenção de 30% do valor total já pago e reembolso de 70%. |
| Não comparecimento do cliente | Após o horário reservado, conforme apuração | Retenção de 30% e reembolso de 70%. |
| Cancelamento pela barbearia | Dentro do prazo | Reembolso integral de 100%. |
| Cancelamento pela barbearia | Fora do prazo | Reembolso integral de 100% mais crédito compensatório adicional de 30% do valor do serviço. |

- A compensação adicional de 30% quando a barbearia cancela fora do prazo é crédito excepcional, não dinheiro adicional reembolsado.
- Cancelamento pelo cliente, não comparecimento e cancelamento pela barbearia são eventos distintos e devem ter registros/causas distintos.
- O crédito compensatório por cancelamento da barbearia não deve ser confundido com reembolso.
- O prazo configurado e a política aplicada devem ser os vigentes/aceitos para o agendamento, sem alteração retroativa.

## 9. Reembolsos

- Reembolso é o tratamento padrão quando houver valor a devolver.
- Crédito é excepcional e não deve substituir automaticamente o reembolso devido.
- O reembolso deve ser associado à cobrança/pagamento original e manter histórico imutável.
- Cada pagamento poderá ter no máximo uma única operação de reembolso. Ainda está pendente esclarecer se essa operação única poderá ser parcial ou se será sempre integral.
- O sistema deve impedir reembolso duplicado por repetição de webhook, retentativa ou processamento concorrente.
- O estado original do pagamento deve ser preservado; reembolso deve ser representado como operação/registro próprio, sem apagar o histórico da cobrança.
- O comportamento exato de reembolso para pagamento composto por dinheiro e crédito precisa ser definido antes de implementar essa combinação em todos os cenários.

## 10. Créditos excepcionais

### 10.1 Origem e propriedade
- Crédito é excepcional, não o meio padrão de devolução.
- Origens previstas incluem a compensação adicional de 30% quando a barbearia cancela fora do prazo e concessões específicas autorizadas.
- Não gerar crédito automaticamente por cancelamento do cliente ou não comparecimento; nesses casos aplica-se o reembolso de 70% definido na política.
- Crédito pertence ao vínculo/barbearia de origem, nunca ao Cliente global.
- Créditos de barbearias diferentes não podem ser transferidos, combinados ou utilizados entre si.
- Um painel central pode apresentar o extrato de vários estabelecimentos, mas os saldos permanecem segregados.

### 10.2 Validade e avisos
- A validade inicial definida é de 60 dias, configurável por barbearia.
- Cada crédito deve guardar sua própria data de concessão e vencimento.
- Alterar a configuração de validade no futuro não altera créditos já concedidos.
- Deve haver aviso preventivo 15 dias antes do vencimento, individualizado por crédito.
- O sistema deve registrar aviso previsto, tentativas, canal, conteúdo, estado do envio, estado da entrega e data de confirmação quando disponível.
- Mensagem enviada não significa mensagem entregue. O sistema não deve afirmar que o cliente recebeu sem confirmação de entrega.
- O extrato deve mostrar saldo, origem, validade, valores utilizados e histórico de concessões, utilizações, estornos, ajustes e expirações.

### 10.3 Utilização
- A prioridade definida é consumir primeiro o crédito válido mais antigo (FIFO), entre os créditos elegíveis.
- Créditos com condições/origens diferentes devem respeitar suas próprias condições; FIFO não torna elegível um crédito que não poderia ser usado naquele serviço.
- O uso parcial é permitido; o saldo restante mantém o vencimento original, sem reiniciar o prazo.
- O sistema deve registrar exatamente quais créditos/lotes foram consumidos e em que valores.
- Se o crédito for utilizado no agendamento, o valor utilizado deixa de estar disponível para outros agendamentos.
- Em caso de novo não comparecimento, trata-se de uma nova ocorrência e aplica-se a regra de 30%/70%; não se presume restauração automática do crédito consumido.
- Restauração de crédito pode ocorrer nos cenários de cancelamento dentro do prazo ou cancelamento pela barbearia, mas a operacionalização completa depende das regras pendentes da seção 12.

> **Proteção do consumidor:** a expiração de crédito sem confirmação de entrega de aviso foi identificada como ponto de risco. A regra conservadora de suspender ou revisar a expiração quando não houver confirmação foi proposta, mas ainda não foi formalmente aprovada.

## 11. Status e ciclo de vida

- Novo agendamento começa como Pendente.
- Confirmar exige que esteja Pendente.
- Cancelar impede cancelamento quando já está Cancelado, Concluído ou marcado como Não Compareceu.
- Marcar como Concluído exige status Confirmado.
- Marcar como Não Compareceu exige status Confirmado.
- A confirmação financeira depende da liquidação integral; a aplicação deve coordenar o evento do provedor e a transição de status.
- A expiração de agendamentos pendentes ainda não tem prazo/regra final definida.
- O domínio atual não registra, em todos os eventos, autor, motivo e data específica de cancelamento/falta; a necessidade e o formato desses metadados devem ser definidos na modelagem de auditoria.

## 12. Decisões pendentes — não implementar como definitivas

| Assunto | Ponto que precisa de decisão |
|---|---|
| Reembolso único por pagamento | A única operação permitida será sempre integral ou poderá ser parcial? |
| Pagamento composto com crédito | Como tratar separadamente dinheiro e crédito em cancelamento no prazo, fora do prazo, falta e cancelamento pela barbearia? |
| Proporcionalidade 30/70 em composição | Foi proposto um exemplo proporcional entre parcelas de dinheiro e crédito, mas não foi aprovado explicitamente. |
| Crédito sem confirmação de entrega | A expiração deve ser suspensa, prorrogada ou encaminhada para revisão quando o aviso não for confirmado? |
| Expiração de pendentes | Qual prazo e processo expiram um agendamento pendente quando o pagamento não termina? |
| Auditoria dos eventos | Quais dados de autor, motivo, data e origem devem ser obrigatórios em cancelamento, falta, reembolso e ajuste? |
| Bloqueios | Bloqueios podem ser editados/cancelados? Como tratar bloqueios vinculados a barbeiro inativo? |
| Associação barbeiro-serviço | A remoção é física ou deve manter histórico? Como preservar agendamentos existentes? |
| Política e legislação | Revisão jurídica das retenções, reembolsos, créditos e prazos conforme CDC e normas aplicáveis. |
| Elegibilidade de créditos | Definir formalmente as condições de uso por origem, serviço e estabelecimento, além da regra FIFO. |

## 13. Diretrizes de modelagem e persistência

- Não armazenar um saldo único de crédito no Cliente.
- Manter créditos como registros individualizados, com origem, vínculo, valores, datas e histórico de movimentos.
- Representar reembolso como operação/registro próprio associado ao pagamento original.
- Preservar o pagamento original e o histórico financeiro; evitar exclusões em cascata que eliminem evidências financeiras.
- Usar idempotência no processamento de pagamentos, notificações, reembolsos e webhooks.
- Registrar snapshots da política e do aceite para permitir auditoria futura.
- Manter as operações de mudança de estado e seus registros históricos na mesma transação quando precisarem ser atômicos.
- Restrições de integridade do banco devem refletir o domínio, mas não substituem validações de disponibilidade e regras de negócio.
- Antes de criar ou aplicar migrations, comparar entidades, DbContext, migrations, snapshot e banco físico. Não recriar estruturas que já existam.

## 14. Estado atual da implementação (referência técnica)

Na auditoria realizada em 27/12/2026, a entidade Agendamento já utiliza VinculoId no código local e preserva Inicio, Fim e ValorTotal. O DbContext local contém DbSets para Barbearia, Vinculo, HistoricoVinculo e BloqueioHorario, além das demais entidades. Entretanto, o banco físico ainda representa o modelo anterior: Agendamentos contém ClienteId, Barbeiros e Servicos não possuem BarbeariaId e as tabelas Barbearias, Vinculos, HistoricosVinculos e BloqueiosHorario não existem no banco inspecionado. O snapshot e as migrations aplicadas também foram identificados como anteriores ao modelo atual.

> **Estado seguro:** este documento não autoriza alterações no código, no banco, nas migrations ou no repositório. A implementação deve aguardar o fechamento das decisões pendentes e a auditoria técnica completa.

## 15. Próximos passos sugeridos

1. Fechar as decisões pendentes da seção 12, começando pelo reembolso de pagamentos compostos por dinheiro e crédito.
2. Conferir o snapshot local atual e as migrations existentes em relação ao DbContext compartilhado.
3. Concluir a auditoria do modelo relacional e do banco físico.
4. Atualizar a documentação de modelo de dados somente depois de validar as regras.
5. Planejar as mudanças de domínio e Application antes de criar migrations.
6. Criar testes de domínio e de casos de uso para os cenários de agendamento, pagamento, cancelamento, falta e crédito.

---

*Navaja • Documento de decisões de agendamento • 27/12/2026*
*Versão Markdown da referência Word 1.0.*
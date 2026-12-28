<div align="center">

# ✂️ Navaja

**API de agendamento para barbearias**

Cardápio de serviços, escolha de barbeiro, dia e horário, e pagamento por Pix ou cartão.

![CI](https://github.com/wendersonqsantos/Navaja/actions/workflows/ci.yml/badge.svg)
![Status](https://img.shields.io/badge/status-em_desenvolvimento-F59E0B?style=for-the-badge)
![.NET](https://img.shields.io/badge/.NET-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
![C#](https://img.shields.io/badge/C%23-512BD4?style=for-the-badge&logo=csharp&logoColor=white)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-4169E1?style=for-the-badge&logo=postgresql&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-2496ED?style=for-the-badge&logo=docker&logoColor=white)

</div>

---

## 💡 Sobre

O Navaja resolve a rotina de agenda de uma barbearia: o cliente escolhe o serviço, o barbeiro e o horário livre, e confirma o agendamento pagando um sinal. A API já gerencia o cardápio de serviços; agendamento e pagamento estão planejados.

📄 [Modelo do sistema](docs/modelo-do-sistema.md) — visão completa do produto, regras e planejamento de entregas.
🗂️ [Modelo de dados](docs/modelo-de-dados.md) — entidades, diagramas e decisões de modelagem.

## ✨ Funcionalidades

| Funcionalidade | Status |
| --- | :---: |
| Estrutura da solution e banco com Docker | ✅ |
| Modelo de dados e migration inicial | ✅ |
| Cardápio de serviços (CRUD com preço e duração, salvo no PostgreSQL) | ✅ |
| Testes automatizados do CRUD de serviços (xUnit, no CI) | ✅ |
| Documentação interativa da API com Scalar | ✅ |
| Cadastro de barbeiros e horários de trabalho | ⏳ |
| Consulta de horários livres | ⏳ |
| Agendamento com bloqueio de horários ocupados | ⏳ |
| Pagamento do sinal com Mercado Pago (Pix e cartão) | ⏳ |
| Lembretes por WhatsApp e e-mail | ⏳ |
| Remarcação, lista de espera e programa de fidelidade | ⏳ |
| Front-end em React + TypeScript | ⏳ |

✅ pronto · 🚧 em andamento · ⏳ planejado

> O CRUD de serviços já funciona de ponta a ponta e tem **10 testes automatizados com xUnit**: validações de nome vazio, preço negativo e duração zero, e o fluxo de criar, buscar, listar somente ativos, atualizar, desativar e tratar id inexistente. O CI no GitHub Actions roda os testes a cada push e pull request.

## 🧰 Stack

| Camada | Tecnologia |
| --- | --- |
| API | ASP.NET Core Web API |
| Dados | Entity Framework Core + PostgreSQL |
| Pagamento (planejado, sem integração ainda) | Mercado Pago |
| Mensageria (planejado, sem integração ainda) | WhatsApp (API oficial) e e-mail |
| Infra | Docker e GitHub Actions |
| Hospedagem (planejado, sem deploy ainda) | Render |
| Front-end (planejado) | React + TypeScript |

## 🗂️ Estrutura

```text
src/
├── Navaja.Api              endpoints (controllers)
├── Navaja.Domain           entidades e enums
└── Navaja.Infrastructure   EF Core e integrações
tests/
└── Navaja.Tests            testes automatizados do CRUD de serviços (xUnit)
```

## 🧬 Modelo de dados

Diagrama resumido do modelo atual (versão 1.1, com `HistoricoVinculo`). O modelo completo, com fidelidade, crédito e recorrência, está em [docs/modelo-de-dados.md](docs/modelo-de-dados.md). Note que o agendamento aponta para o **vínculo** cliente-barbearia, não direto para o cliente.

```mermaid
erDiagram
    CLIENTE ||--o{ VINCULO : tem
    BARBEARIA ||--o{ VINCULO : atende
    VINCULO ||--o{ HISTORICO_VINCULO : preserva
    BARBEARIA ||--o{ BARBEIRO : emprega
    BARBEARIA ||--o{ SERVICO : oferece
    BARBEIRO ||--o{ BARBEIRO_SERVICO : atende
    SERVICO ||--o{ BARBEIRO_SERVICO : vinculado
    BARBEIRO ||--o{ HORARIO_TRABALHO : define
    BARBEIRO ||--o{ BLOQUEIO_HORARIO : bloqueia
    VINCULO ||--o{ AGENDAMENTO : realiza
    BARBEIRO ||--o{ AGENDAMENTO : recebe
    SERVICO ||--o{ AGENDAMENTO : contratado
    AGENDAMENTO ||--o{ PAGAMENTO : gera
```

## 🚀 Como rodar

**Pré-requisitos:** [.NET SDK](https://dotnet.microsoft.com/download), [Docker Desktop](https://www.docker.com/products/docker-desktop/) e Git.

**1. Clonar**

```bash
git clone https://github.com/wendersonqsantos/Navaja.git
cd Navaja
```

**2. Subir o PostgreSQL** (porta 5433)

```bash
docker compose up -d
```

**3. Configurar a conexão**

Crie `src/Navaja.Api/appsettings.Development.json`:

```json
{
  "ConnectionStrings": {
    "Default": "Host=localhost;Port=5433;Database=navaja;Username=navaja;Password=navaja123"
  }
}
```

**4. Criar as tabelas**

```bash
dotnet ef database update --project src/Navaja.Infrastructure --startup-project src/Navaja.Api
```

**5. Executar**

```bash
dotnet run --project src/Navaja.Api
```

Em desenvolvimento, a documentação interativa com Scalar abre em `/scalar/v1` e o documento OpenAPI fica em `/openapi/v1.json`.

## 🔐 Segurança

Chaves do Mercado Pago, tokens do WhatsApp e senhas de produção **nunca** vão para o repositório. Em desenvolvimento use `dotnet user-secrets`, e em produção, variáveis de ambiente.

## 🗺️ Roadmap

- [x] Estrutura inicial e banco com Docker
- [x] Entidades, DbContext e migration
- [x] CRUD de serviços (funcionando, salvo no PostgreSQL)
- [x] Testes automatizados do CRUD de serviços (10 testes xUnit, rodando no CI)
- [x] Documentação interativa da API com Scalar
- [ ] Barbeiros, serviços atendidos e horários de trabalho
- [ ] Horários livres e agendamento
- [ ] Mercado Pago com webhooks
- [ ] Lembretes por WhatsApp e e-mail
- [ ] Deploy no Render com GitHub Actions
- [ ] Front-end

## 👤 Autor

**Wenderson Santos** · [GitHub](https://github.com/wendersonqsantos)

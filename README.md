# Motor de Transferências

[![Build and Test](https://github.com/nogueira002/motor-transferencias/actions/workflows/ci.yml/badge.svg?branch=dev)](https://github.com/nogueira002/motor-transferencias/actions/workflows/ci.yml)
![Issues](https://img.shields.io/github/issues/nogueira002/motor-transferencias?style=flat-square&label=Issues)
![Pull Requests](https://img.shields.io/github/issues-pr/nogueira002/motor-transferencias?style=flat-square)
![Coverage](https://img.shields.io/badge/coverage-85%25-yellowgreen?style=flat-square)

API REST para gerir contas bancárias e executar transferências entre elas, com regras de negócio como limite diário, aprovação de montantes elevados e bloqueio de contas.

Construída em **.NET 10** com **Arquitetura Hexagonal**, onde as regras de negócio vivem num núcleo que não conhece a base de dados, o HTTP nem o serviço de notificações. Por isso é possível trocar a persistência entre PostgreSQL e memória, ou o canal de notificação entre a consola e email, mudando assim apenas a configuração.

## Funcionalidades

- **Contas:** abrir conta, bloquear/desbloquear, consultar saldo e movimentos, listar contas de um cliente.
- **Transferências:** transferências imediatas; acima de 1 000 € ficam pendentes até serem aprovadas ou rejeitadas pelo backoffice.
- **Beneficiários favoritos:** guardar, listar e remover IBANs frequentes de cada conta.
- **Interface web:** um Portal Cliente e uma Consola Backoffice em HTML/JavaScript, servidos pela própria API.

**Stack:** C# · .NET 10 · ASP.NET Core · Entity Framework Core · PostgreSQL · xUnit · Docker · GitHub Actions

## Arquitetura

O projeto está dividido em quatro camadas. As dependências apontam sempre para dentro: a Apresentação e a Infraestrutura dependem da Aplicação, e a Aplicação depende do Domínio, nunca o contrário.

```mermaid
flowchart TB
    subgraph WEB["Clientes da API"]
        direction LR
        PC["Portal Cliente<br/>cliente.html"]
        CB["Consola Backoffice<br/>admin.html"]
    end

    subgraph API["Apresentação · Api (adapters de entrada)"]
        direction LR
        A1["A1 · TransferenciasController"]
        A2["A2 · ContasController"]
        A9["A9 · BeneficiariosController"]
    end

    subgraph APP["Aplicação · Aplicacao"]
        direction LR
        PE["<b>Ports de entrada</b><br/>P1 IEfetuarTransferencia<br/>P2 IGerirPendentes<br/>P3 IGerirContas<br/>P4 IConsultarContas<br/>P10 IGerirBeneficiarios"]
        UC["<b>Casos de uso</b><br/>EfetuarTransferencia<br/>AprovarTransferencia<br/>RejeitarTransferencia<br/>AbrirConta · BloquearConta<br/>ConsultarSaldoMovimentos …"]
        PS["<b>Ports de saída</b><br/>P5 IContaRepository<br/>P6 ITransferenciaRepository<br/>P7 INotificador<br/>P8 IRelogio<br/>P9 IBeneficiarioRepository"]
        PE --> UC --> PS
    end

    subgraph DOM["Domínio · Dominio"]
        D["Conta · Transferencia · Cliente · Beneficiario<br/>Políticas RN05 / RN06 (Strategy)"]
    end

    subgraph INF["Infraestrutura · Infraestrutura (adapters de saída)"]
        direction LR
        PG["A3 · ContaRepositoryPostgres<br/>A5 · TransferenciaRepositoryPostgres<br/>BeneficiarioRepositoryPostgres"]
        MEM["A4 · ContaRepositoryMemoria<br/>TransferenciaRepositoryMemoria<br/>BeneficiarioRepositoryMemoria"]
        NOT["A6 · NotificadorEmail<br/>A7 · NotificadorConsola"]
        REL["A8 · RelogioSistema"]
    end

    DB[("PostgreSQL")]

    WEB -- HTTP --> API
    API -- chama os ports de entrada --> APP
    APP -- usa --> DOM
    INF -. implementa os ports de saída .-> APP
    INF --> DB
```

| Camada | Projeto | Responsabilidade |
|---|---|---|
| **Domínio** | `MotorTransferencias.Dominio` | Entidades, invariantes e políticas de negócio. Sem dependências de frameworks. |
| **Aplicação** | `MotorTransferencias.Aplicacao` | Casos de uso e ports (interfaces). Orquestra o domínio e define o que precisa do exterior. |
| **Infraestrutura** | `MotorTransferencias.Infraestrutura` | Adapters de saída: PostgreSQL (EF Core), memória, notificações e relógio. |
| **Apresentação** | `MotorTransferencias.Api` | Adapters de entrada (controllers REST), composição das dependências (`Program.cs`) e interface web. |

### Ports e adapters

| Port | Tipo | Adapter(s) |
|---|---|---|
| P1 `IEfetuarTransferencia` | Entrada | A1 `TransferenciasController` |
| P2 `IGerirPendentes` | Entrada | A1 `TransferenciasController` |
| P3 `IGerirContas` | Entrada | A2 `ContasController` |
| P4 `IConsultarContas` | Entrada | A2 `ContasController` |
| P10 `IGerirBeneficiarios` | Entrada | A9 `BeneficiariosController` |
| P5 `IContaRepository` | Saída | A3 `ContaRepositoryPostgres` · A4 `ContaRepositoryMemoria` |
| P6 `ITransferenciaRepository` | Saída | A5 `TransferenciaRepositoryPostgres` · `TransferenciaRepositoryMemoria` |
| P7 `INotificador` | Saída | A6 `NotificadorEmail` · A7 `NotificadorConsola` |
| P8 `IRelogio` | Saída | A8 `RelogioSistema` |
| P9 `IBeneficiarioRepository` | Saída | `BeneficiarioRepositoryPostgres` · `BeneficiarioRepositoryMemoria` |

### Regras de negócio

| Regra | Descrição | Onde está |
|---|---|---|
| RN01 | O valor de uma transferência tem de ser superior a zero. | `Transferencia`, `Conta` |
| RN02 | O saldo de uma conta nunca pode ficar negativo. | `Conta.ValidarDebito` |
| RN03 | A conta de origem tem de ser diferente da conta de destino. | `Transferencia` |
| RN04 | Uma conta bloqueada não pode enviar nem receber transferências. | `Conta.ValidarDebito` / `ValidarCredito` |
| RN05 | Transferências acima de 1 000 € ficam pendentes de aprovação. | `AprovacaoPorMontante` (Strategy) |
| RN06 | Cada conta tem um limite diário de transferências de 5 000 €. | `LimiteDiarioFixo` (Strategy) |

### Fluxo: efetuar uma transferência

```mermaid
sequenceDiagram
    actor C as Cliente
    participant A1 as A1 TransferenciasController
    participant UC as EfetuarTransferencia (P1)
    participant D as Conta / Políticas
    participant R as P5 / P6 Repositórios
    participant N as P7 Notificador

    C->>A1: POST /api/transferencias
    A1->>UC: Executar(origem, destino, valor)
    UC->>R: ObterPorId(origem), ObterPorId(destino)
    UC->>R: TotalTransferidoHoje(origem)
    UC->>D: limite diário (RN06), ValidarDebito, ValidarCredito
    alt valor acima de 1 000 € (RN05)
        UC->>R: Guardar(transferência Pendente)
        UC->>N: Notificar(origem)
        A1-->>C: 202 Accepted
    else
        UC->>D: Debitar(origem), Creditar(destino)
        UC->>R: Guardar(contas e transferência Concluida)
        UC->>N: Notificar(origem e destino)
        A1-->>C: 201 Created
    end
```

Se alguma regra falhar, o domínio lança uma exceção **antes** de qualquer saldo mudar e a API responde `400`. Em PostgreSQL, todo o pedido corre numa única transação (ver [Decisões técnicas](#decisões-técnicas)).

## Como executar

**Requisitos:** [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) e [Docker](https://www.docker.com/).

```bash
# 1. Base de dados (PostgreSQL em localhost:5433)
docker compose up -d

# 2. Ferramentas do projeto (inclui o dotnet-ef)
dotnet tool restore

# 3. Criar as tabelas
dotnet ef database update --project src/MotorTransferencias.Infraestrutura --startup-project src/MotorTransferencias.Api

# 4. Arrancar a API
dotnet run --project src/MotorTransferencias.Api
```

A aplicação fica em **http://localhost:5062**: a página inicial dá acesso ao Portal Cliente e à Consola Backoffice.

Para experimentar **sem Docker**, arranca em memória (os dados perdem-se ao reiniciar):

```bash
Persistencia=Memoria dotnet run --project src/MotorTransferencias.Api
```

## Interface web

Duas páginas simples (HTML + JavaScript, sem frameworks) em `src/MotorTransferencias.Api/wwwroot/`:

| Página | Para quem | O que faz |
|---|---|---|
| `cliente.html` | Portal Cliente | Ver contas, saldo e movimentos, transferir e gerir beneficiários favoritos |
| `admin.html` | Consola Backoffice | Ver todas as contas, abrir conta, bloquear/desbloquear, aprovar ou rejeitar pendentes |

São clientes da API como outro qualquer: só comunicam por HTTP com os controllers e não conhecem o domínio nem a base de dados.

## Testes

| Projeto | O que testa | Base de dados |
|---|---|---|
| `tests/MotorTransferencias.Testes` | Domínio e casos de uso (**114 testes**), com fakes no lugar dos adapters | Não precisa |
| `tests/MotorTransferencias.Testes.Integracao` | Adapters PostgreSQL e transações (**17 testes**) | PostgreSQL (`docker compose up -d`) |

```bash
dotnet test                                   # todos
dotnet test tests/MotorTransferencias.Testes  # só os unitários, sem base de dados
```

Os testes de integração usam uma base de dados própria (`motor_transferencias_testes`), recriada a cada execução, e cada teste é desfeito no fim (rollback). A pipeline de CI ([`.github/workflows/ci.yml`](.github/workflows/ci.yml)) arranca um PostgreSQL e corre os dois projetos em cada push e pull request para `dev`.

O ficheiro [`MotorTransferencias.Api.http`](src/MotorTransferencias.Api/MotorTransferencias.Api.http) tem um cenário completo, pedido a pedido, para correr no VS Code (REST Client) ou no Rider.

## Estrutura do projeto

```text
src/
├── MotorTransferencias.Dominio/
│   ├── Entidades/        Conta, Transferencia, Cliente, Titular, Beneficiario
│   ├── Politicas/        RN05 e RN06 (Strategy)
│   ├── Validacoes/       Validação de IBAN
│   └── Excecoes/         RegraNegocioException
├── MotorTransferencias.Aplicacao/
│   ├── CasosDeUso/       Um caso de uso por classe + serviços que implementam os ports de entrada
│   ├── Ports/Entrada/    P1–P4, P10
│   ├── Ports/Saida/      P5–P9
│   └── Excecoes/         NaoEncontradoException
├── MotorTransferencias.Infraestrutura/
│   ├── Persistencia/     EF Core (PostgreSQL), repositórios em memória e migrations
│   ├── Notificacao/      Consola e email (simulado)
│   └── Tempo/            Relógio do sistema
└── MotorTransferencias.Api/
    ├── Controllers/      Adapters REST
    ├── Dtos/             Pedidos e respostas da API
    ├── Middlewares/      Transação por pedido
    ├── wwwroot/          Portal Cliente e Consola Backoffice
    └── Program.cs        Liga cada port ao seu adapter
tests/
├── MotorTransferencias.Testes/             Unitários (domínio e casos de uso)
└── MotorTransferencias.Testes.Integracao/  Integração (PostgreSQL)
```

## Endpoints

**Transferências** · `TransferenciasController`

| Ação | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| Efetuar transferência | `POST` | `/api/transferencias` | `{ "contaOrigemId", "contaDestinoId", "valor" }` | `201` concluída, ou `202` se ficar pendente |
| Listar pendentes | `GET` | `/api/transferencias/pendentes` | — | `200` com a lista |
| Aprovar | `POST` | `/api/transferencias/{id}/aprovar` | — | `200`, ou `409` se já não for possível aprovar |
| Rejeitar | `POST` | `/api/transferencias/{id}/rejeitar` | — | `204` |

**Contas** · `ContasController`

| Ação | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| Abrir conta | `POST` | `/api/contas` | `{ "nome", "nif", "email", "cc", "iban", "saldoInicial" }` | `200` com a conta criada |
| Listar todas as contas | `GET` | `/api/contas` | — | `200` com a lista |
| Contas de um cliente | `GET` | `/api/contas/cliente/{clienteId}` | — | `200` com a lista |
| Saldo e movimentos | `GET` | `/api/contas/{id}/saldo` | — | `200` com saldo e movimentos |
| Bloquear | `POST` | `/api/contas/{id}/bloquear` | — | `204` |
| Desbloquear | `POST` | `/api/contas/{id}/desbloquear` | — | `204` |

**Beneficiários favoritos** · `BeneficiariosController`

| Ação | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| Adicionar | `POST` | `/api/contas/{contaId}/beneficiarios` | `{ "nome", "iban" }` | `201` com o beneficiário |
| Listar | `GET` | `/api/contas/{contaId}/beneficiarios` | — | `200` com a lista (por nome) |
| Remover | `DELETE` | `/api/contas/{contaId}/beneficiarios/{beneficiarioId}` | — | `204` |

Regras dos beneficiários: nome obrigatório (até 100 caracteres), IBAN válido, não pode ser a própria conta e o mesmo IBAN não se repete na mesma conta.

### Erros

Todas as respostas de erro têm o formato `{ "erro": "..." }`:

| Código | Quando |
|---|---|
| `400 Bad Request` | Uma regra de negócio foi violada (saldo insuficiente, limite diário, conta bloqueada, IBAN repetido…) |
| `404 Not Found` | A conta, a transferência ou o beneficiário não existe |
| `409 Conflict` | A transferência pendente já não pode ser aprovada (o estado mudou desde o pedido) |
| `500 Internal Server Error` | Erro inesperado: devolve `"Erro interno."`, sem expor detalhes |

## Trocar de adapter

Os casos de uso só conhecem os ports. O adapter ligado a cada port é escolhido em `src/MotorTransferencias.Api/appsettings.json`:

```json
"Persistencia": "Postgres",
"Notificacao": "Consola"
```

| Configuração | Valores | Port | Adapter |
|---|---|---|---|
| `Persistencia` | `Postgres` / `Memoria` | P5, P6, P9 | Repositórios PostgreSQL / em memória |
| `Notificacao` | `Consola` / `Email` | P7 | A7 `NotificadorConsola` / A6 `NotificadorEmail` (envio simulado, registado no log) |

Também se pode trocar sem editar ficheiros, por variáveis de ambiente:

```bash
Persistencia=Memoria Notificacao=Email dotnet run --project src/MotorTransferencias.Api
```

O `Program.cs` é o único sítio que sabe qual é o adapter:

```csharp
if (usarMemoria)
    builder.Services.AddSingleton<IContaRepository, ContaRepositoryMemoria>();   // P5 → A4
else
    builder.Services.AddScoped<IContaRepository, ContaRepositoryPostgres>();     // P5 → A3
```

O domínio e os casos de uso não mudam uma única linha entre os modos. Em memória o registo é `AddSingleton`: com `AddScoped`, cada pedido HTTP receberia uma lista nova e vazia.

## Decisões técnicas
- **Atomicidade das transferências.** Em duas camadas no domínio, a `Conta` valida as duas pontas (`ValidarDebito` e `ValidarCredito`) antes de qualquer saldo mudar; em PostgreSQL, cada pedido que altera dados corre numa única transação ([`TransacaoPorPedido`](src/MotorTransferencias.Api/Middlewares/TransacaoPorPedido.cs)), com commit apenas se a resposta for de sucesso. A transação vive na camada exterior, por isso o núcleo não sabe que existe base de dados.
- **Strategy para regras que mudam.** O limite de aprovação (RN05) e o limite diário (RN06) são políticas injetadas (`IPoliticaAprovacao`, `IPoliticaLimiteDiario`); mudar um valor ou a regra não mexe nos casos de uso. As invariantes (RN01–RN04) ficam nas entidades.
- **DTOs de resposta.** Os controllers nunca devolvem entidades do domínio: o domínio pode evoluir sem partir a API, e dados sensíveis do cliente (NIF, CC, email) não saem nas respostas.
- **404 vs 400.** `NaoEncontradoException` é um caso particular de `RegraNegocioException`; o tratador de erros global responde `404` para ela e `400` para as restantes regras.
- **Um cliente, várias contas.** Ao abrir conta, se o NIF já pertencer a um cliente, a conta nova fica associada a ele; o IBAN nunca se repete.
- **Relógio como port (P8).** O tempo é uma dependência externa: nos testes usa-se um relógio fixo, o que torna o limite diário testável de forma determinística.
- **Fakes nos testes unitários, PostgreSQL real nos de integração.** Os unitários correm em milissegundos e sem infraestrutura; os de integração apanham o que um fake esconde (por exemplo, restrições de unicidade da base de dados).
- **Datas em UTC** para evitar problemas de fusos horários.

## Próximos passos
- **Autenticação e autorização:** a API ainda não tem login; o Portal Cliente simula a entrada escolhendo o cliente numa lista. O passo seguinte é JWT com papéis (cliente / backoffice) e o princípio dos quatro olhos na aprovação.
- **Concorrência:** controlo otimista de concorrência no saldo, para que dois pedidos simultâneos sobre a mesma conta nunca o deixem negativo.
- **Idempotência:** cabeçalho `Idempotency-Key` no `POST /api/transferencias`, para que um pedido repetido não transfira duas vezes.
- **Transferir para um beneficiário:** procurar a conta de destino pelo IBAN guardado no favorito.

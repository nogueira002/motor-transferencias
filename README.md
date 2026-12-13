# Motor de Transferências

O **Motor de Transferências** é uma API responsável por gerir e executar operações de transferência entre contas bancárias, aplicando as regras de negócio definidas no projeto.

O projeto foi desenvolvido em **.NET 10**, seguindo os princípios da **Arquitetura Hexagonal**, permitindo separar a lógica de negócio das tecnologias utilizadas e facilitando a manutenção e a substituição de componentes.

## Requisitos

Antes de começar, é necessário ter instalado:

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Docker](https://www.docker.com/)

## Como executar o projeto

Segue os passos abaixo pela ordem indicada:

**1. Iniciar a base de dados**

```bash
docker compose up -d
```

**2. Restaurar as ferramentas do projeto**

```bash
dotnet tool restore
```

Este comando instala as ferramentas necessárias, incluindo o `dotnet-ef`.

**3. Atualizar a base de dados**

```bash
dotnet ef database update --project src/MotorTransferencias.Infraestrutura --startup-project src/MotorTransferencias.Api
```

**4. Iniciar a API**

```bash
dotnet run --project src/MotorTransferencias.Api
```

Depois de iniciar, a API fica disponível em:

http://localhost:5062

## Como testar

O projeto inclui testes automatizados para validar o comportamento e as regras de negócio.

Há dois projetos de testes:

| Projeto | O que testa | Precisa de base de dados? |
|---|---|---|
| `tests/MotorTransferencias.Testes` | Domínio e casos de uso (**113 testes**), com fakes no lugar dos adapters | Não |
| `tests/MotorTransferencias.Testes.Integracao` | Adapters PostgreSQL (A3, A5 e beneficiários) e a transação da RNF03 (**16 testes**) | Sim (`docker compose up -d`) |

```bash
dotnet test                                   # todos (com o PostgreSQL ligado)
dotnet test tests/MotorTransferencias.Testes  # só os unitários, sem base de dados
```

Os testes de integração usam uma base de dados própria (`motor_transferencias_testes`), criada de novo em cada execução, e cada teste é desfeito no fim (rollback), por isso não mexem nos dados de desenvolvimento. A pipeline de CI (`.github/workflows/ci.yml`) arranca um PostgreSQL e corre os dois projetos em cada push para `dev`.

Também está disponível um ficheiro `.http` de demonstração, que permite experimentar os endpoints da API diretamente através de uma ferramenta compatível, como o REST Client do VS Code.

## Portal Cliente e Consola Backoffice

Para demonstrar a API sem ferramentas externas, há duas páginas simples (HTML + JavaScript, sem frameworks) em `src/MotorTransferencias.Api/wwwroot/`, servidas pela própria API. Com a aplicação a correr, abre `http://localhost:5062/`.

| Página | Ator do relatório | O que faz |
|---|---|---|
| `cliente.html` | Portal Cliente | Contas do cliente (UC03), saldo e movimentos (UC02), transferir (UC01) e beneficiários favoritos (extra) |
| `admin.html` | Consola Backoffice | Abrir conta (UC07), bloquear/desbloquear (UC08), aprovar/rejeitar pendentes (UC04–UC06) |

São clientes da API como outro qualquer: só falam com os adapters A1/A2 por HTTP (`fetch`) e não conhecem o domínio nem a base de dados. Limitações assumidas (é uma demonstração):

- **Sem autenticação:** o cliente "entra" escolhendo o seu nome numa lista (simula o login). Num banco real, o Portal só veria as contas do cliente autenticado.
- **Transferências por ID de conta:** a API identifica as contas pelo ID; transferir diretamente para um beneficiário (por IBAN) fica como evolução futura.

## Estrutura do projeto

O projeto está dividido em quatro camadas, seguindo a Arquitetura Hexagonal:

```text
src/
├── MotorTransferencias.Dominio/
│   └── Entidades e regras de negócio (RN01–RN07)
│
├── MotorTransferencias.Aplicacao/
│   └── Casos de uso e ports (P1–P8)
│
├── MotorTransferencias.Infraestrutura/
│   └── Adapters (PostgreSQL, consola e relógio)
│
└── MotorTransferencias.Api/
    └── Controllers REST e configurações (Program.cs)
```

Cada camada tem uma responsabilidade própria:

- **Domínio:** contém as entidades e as regras de negócio.
- **Aplicação:** define os casos de uso e as interfaces (ports) necessárias.
- **Infraestrutura:** implementa os adapters que permitem comunicar com tecnologias externas.
- **API:** disponibiliza os endpoints REST e faz a ligação entre as diferentes camadas.

## Endpoints

A API disponibiliza os seguintes endpoints, correspondentes aos casos de uso do sistema:

**Transferências** – `TransferenciasController` (A1, ports P1 e P2)

| UC | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| UC01 – Efetuar transferência | `POST` | `/api/transferencias` | `{ "contaOrigemId", "contaDestinoId", "valor" }` | `201` com a transferência `Concluida`, ou `202` se ficar `Pendente` (RN05) |
| UC04 – Consultar pendentes | `GET` | `/api/transferencias/pendentes` | — | `200` com a lista (pode vir vazia) |
| UC05 – Aprovar transferência | `POST` | `/api/transferencias/{id}/aprovar` | — | `200`, ou `409` se já não for possível aprovar |
| UC06 – Rejeitar transferência | `POST` | `/api/transferencias/{id}/rejeitar` | — | `204` sem conteúdo |

**Contas** – `ContasController` (A2, ports P3 e P4)

| UC | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| UC07 – Abrir conta | `POST` | `/api/contas` | `{ "nome", "nif", "email", "cc", "iban", "saldoInicial" }` | `200` com a conta criada |
| UC08 – Bloquear conta | `POST` | `/api/contas/{id}/bloquear` | — | `204` sem conteúdo |
| UC08 – Desbloquear conta | `POST` | `/api/contas/{id}/desbloquear` | — | `204` sem conteúdo |
| UC02 – Consultar saldo e movimentos | `GET` | `/api/contas/{id}/saldo` | — | `200` com saldo e movimentos |
| UC03 – Listar contas do cliente | `GET` | `/api/contas/cliente/{clienteId}` | — | `200` com a lista de contas |
| Extra – Listar todas as contas (backoffice) | `GET` | `/api/contas` | — | `200` com a lista de contas |

**Beneficiários favoritos (extra)** – `BeneficiariosController` (port P10). Funcionalidade adicional, fora do âmbito do relatório.

| Ação | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| Adicionar | `POST` | `/api/contas/{contaId}/beneficiarios` | `{ "nome", "iban" }` | `201` com o beneficiário |
| Listar | `GET` | `/api/contas/{contaId}/beneficiarios` | — | `200` com a lista (ordenada por nome) |
| Remover | `DELETE` | `/api/contas/{contaId}/beneficiarios/{beneficiarioId}` | — | `204` sem conteúdo, ou `404` se não existir nesta conta |

Regras: nome obrigatório (até 100 caracteres), IBAN válido, não pode ser a própria conta e o mesmo IBAN não se repete na mesma conta.

**Erros:** a API responde sempre `{ "erro": "..." }`, com o código certo:

- `404 Not Found` – a conta, a transferência ou o beneficiário não existe;
- `400 Bad Request` – uma regra de negócio foi violada (saldo insuficiente, limite diário, conta bloqueada…);
- `409 Conflict` – a pendente já não pode ser aprovada (o estado mudou desde o pedido).

Exemplo:

```json
{ "erro": "Limite diário de transferências excedido." }
```

Qualquer outro erro inesperado devolve `500` com `{ "erro": "Erro interno." }`, sem expor detalhes internos.

## Trocar de adapter (RNF05)

Uma das vantagens da Arquitetura Hexagonal é permitir trocar a implementação de um componente sem alterar a lógica de negócio.

O port P5 (`IContaRepository`) tem dois adapters: **A3** `ContaRepositoryPostgres` (base de dados) e **A4** `ContaRepositoryMemoria` (memória). A escolha é feita na configuração, em `src/MotorTransferencias.Api/appsettings.json`:

```json
"Persistencia": "Postgres"
```

Para usar a memória, muda-se para `"Memoria"`, ou arranca-se a API sem mexer em ficheiros:

```bash
Persistencia=Memoria dotnet run --project src/MotorTransferencias.Api
```

Neste modo não é preciso Docker nem base de dados, e os dados perdem-se ao reiniciar a API. O `Program.cs` liga os ports ao adapter escolhido:

```csharp
// Memória
builder.Services.AddSingleton<IContaRepository, ContaRepositoryMemoria>();   // P5 → A4
// PostgreSQL
builder.Services.AddScoped<IContaRepository, ContaRepositoryPostgres>();     // P5 → A3
```

Notas:
- Em memória o registo é `AddSingleton`: com `AddScoped`, cada pedido HTTP recebia uma lista nova e vazia.
- As transferências acompanham as contas (`TransferenciaRepositoryMemoria`), porque na base de dados cada transferência aponta para uma conta da tabela `contas`.

O domínio e os casos de uso não mudam uma única linha entre os dois modos.

O mesmo acontece com o port P7 (`INotificador`): **A7** `NotificadorConsola` ou **A6** `NotificadorEmail` (envio simulado, registado no log), escolhido em `"Notificacao": "Consola"` ou `"Email"`:

```bash
Persistencia=Memoria Notificacao=Email dotnet run --project src/MotorTransferencias.Api
```

## Decisões e notas técnicas

Ao longo do desenvolvimento foram tomadas algumas decisões para garantir uma melhor organização e facilidade de manutenção:

- **Strategy Pattern:** utilizado nas políticas RN05 e RN06, permitindo separar e gerir diferentes regras de negócio sem complicar os casos de uso.
- **Fakes nos testes:** permitem testar a lógica da aplicação de forma isolada, sem depender de serviços externos ou de uma base de dados real.
- **DTOs de resposta:** os controllers nunca devolvem as entidades do domínio; convertem-nas em `RespostaConta`, `RespostaTransferencia`, `RespostaSaldoMovimentos` e `RespostaBeneficiario`. O domínio pode mudar sem partir a API, e dados sensíveis do cliente (NIF, CC, email) não saem nas respostas.
- **Abrir conta (UC07):** o IBAN não se repete (`400` com mensagem clara) e, se o NIF já for de um cliente, a conta nova fica desse cliente — um cliente pode ter várias contas, e a base de dados nunca tem dois clientes com o mesmo NIF.
- **404 vs 400:** a `NaoEncontradoException` (camada de Aplicação) é um tipo especial de `RegraNegocioException`; o tratador de erros responde `404` para ela e `400` para as restantes regras.
- **Datas em UTC:** as datas são tratadas em UTC para garantir consistência e evitar problemas relacionados com fusos horários.
- **Atomicidade (RNF03):** em duas camadas. No domínio, a `Conta` valida as duas pontas (`ValidarDebito` e `ValidarCredito`) antes de qualquer saldo ser alterado. Na infraestrutura, em PostgreSQL, cada pedido que altera dados corre numa única transação (`Api/Middlewares/TransacaoPorPedido.cs`): ou ficam gravadas as duas contas e a transferência, ou não fica nada. A transação está na ponta de fora, por isso o núcleo não sabe que existe base de dados.

---

Desenvolvido com .NET 10 seguindo os princípios da Arquitetura Hexagonal.
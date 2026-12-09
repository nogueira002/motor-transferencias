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

Para executar todos os testes, basta correr:

```bash
dotnet test
```

Atualmente, existem **84 testes**, que podem ser executados sem necessidade de ter a base de dados ligada, uma vez que utilizam fakes para isolar a lógica testada.

Também está disponível um ficheiro `.http` de demonstração, que permite experimentar os endpoints da API diretamente através de uma ferramenta compatível, como o REST Client do VS Code.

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
| UC01 – Efetuar transferência | `POST` | `/api/transferencias` | `{ "contaOrigemId", "contaDestinoId", "valor" }` | `200` com a transferência (`Concluida` ou `Pendente`) |
| UC04 – Consultar pendentes | `GET` | `/api/transferencias/pendentes` | — | `200` com a lista (pode vir vazia) |
| UC05 – Aprovar transferência | `POST` | `/api/transferencias/{id}/aprovar` | — | `204` sem conteúdo |
| UC06 – Rejeitar transferência | `POST` | `/api/transferencias/{id}/rejeitar` | — | `204` sem conteúdo |

**Contas** – `ContasController` (A2, ports P3 e P4)

| UC | Método | Rota | Corpo (JSON) | Resposta |
|---|---|---|---|---|
| UC07 – Abrir conta | `POST` | `/api/contas` | `{ "nome", "nif", "email", "cc", "iban", "saldoInicial" }` | `200` com a conta criada |
| UC08 – Bloquear conta | `POST` | `/api/contas/{id}/bloquear` | — | `204` sem conteúdo |
| UC08 – Desbloquear conta | `POST` | `/api/contas/{id}/desbloquear` | — | `204` sem conteúdo |
| UC02 – Consultar saldo e movimentos | `GET` | `/api/contas/{id}/saldo` | — | `200` com saldo e movimentos |
| UC03 – Listar contas do cliente | `GET` | `/api/contas/cliente/{clienteId}` | — | `200` com a lista de contas |

**Erros:** quando uma regra de negócio é violada (saldo insuficiente, limite diário, conta bloqueada, conta inexistente…), a API responde `400 Bad Request` com a mensagem:

```json
{ "erro": "Limite diário de transferências excedido." }
```

Qualquer outro erro inesperado devolve `500` com `{ "erro": "Erro interno." }`, sem expor detalhes internos.

## Trocar de adapter (RNF05)

Uma das vantagens da Arquitetura Hexagonal é permitir trocar a implementação de um componente sem alterar a lógica de negócio.

Por exemplo, para substituir o repositório PostgreSQL por uma implementação em memória, basta alterar o registo da dependência no `Program.cs`.

**Implementação atual (PostgreSQL):**

```csharp
builder.Services.AddScoped<IContaRepository, ContaRepositoryPostgres>();
```

**Implementação alternativa (Memória):**

```csharp
builder.Services.AddScoped<IContaRepository, ContaRepositoryMemoria>();
```

Desta forma, a aplicação continua a utilizar a mesma interface, independentemente da implementação escolhida.

## Decisões e notas técnicas

Ao longo do desenvolvimento foram tomadas algumas decisões para garantir uma melhor organização e facilidade de manutenção:

- **Strategy Pattern:** utilizado nas políticas RN05 e RN06, permitindo separar e gerir diferentes regras de negócio sem complicar os casos de uso.
- **Fakes nos testes:** permitem testar a lógica da aplicação de forma isolada, sem depender de serviços externos ou de uma base de dados real.
- **Datas em UTC:** as datas são tratadas em UTC para garantir consistência e evitar problemas relacionados com fusos horários.

---

Desenvolvido com .NET 10 seguindo os princípios da Arquitetura Hexagonal.
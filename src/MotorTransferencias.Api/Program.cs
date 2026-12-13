using Microsoft.AspNetCore.Diagnostics;
using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Api.Middlewares;
using MotorTransferencias.Aplicacao.CasosDeUso;
using MotorTransferencias.Aplicacao.Excecoes;
using MotorTransferencias.Aplicacao.Ports.Entrada;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Excecoes;
using MotorTransferencias.Dominio.Politicas;
using MotorTransferencias.Infraestrutura.Notificacao;
using MotorTransferencias.Infraestrutura.Persistencia;
using MotorTransferencias.Infraestrutura.Tempo;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(
        new System.Text.Json.Serialization.JsonStringEnumConverter()));
builder.Services.AddOpenApi();

// =====================================================================
// LIGAÇÕES: cada port (tomada) recebe o seu adapter (ficha).
// Para trocar de adapter (RNF05) muda-se só a configuração, nunca o domínio nem os casos de uso.
// =====================================================================

// Persistência: "Postgres" (A3 + A5) ou "Memoria" (A4), escolhida em appsettings.json → "Persistencia".
// O domínio e os casos de uso são exatamente os mesmos nos dois casos (RNF05).
var usarMemoria = builder.Configuration["Persistencia"] == "Memoria";

if (usarMemoria)
{
    // Em memória: Singleton, senão cada pedido HTTP recebia uma lista nova e vazia.
    builder.Services.AddSingleton<IContaRepository, ContaRepositoryMemoria>();                 // P5 → A4
    builder.Services.AddSingleton<ITransferenciaRepository, TransferenciaRepositoryMemoria>(); // P6 → memória
    builder.Services.AddSingleton<IBeneficiarioRepository, BeneficiarioRepositoryMemoria>();   // P9 → memória (extra)
}
else
{
    // Base de dados PostgreSQL (dados de ligação em appsettings.Development.json)
    builder.Services.AddDbContext<MotorDbContext>(opcoes =>
        opcoes.UseNpgsql(builder.Configuration.GetConnectionString("MotorDb")));

    builder.Services.AddScoped<IContaRepository, ContaRepositoryPostgres>();                 // P5 → A3
    builder.Services.AddScoped<ITransferenciaRepository, TransferenciaRepositoryPostgres>(); // P6 → A5
    builder.Services.AddScoped<IBeneficiarioRepository, BeneficiarioRepositoryPostgres>();   // P9 → PostgreSQL (extra)
}

// Restantes ports de SAÍDA → adapters
// Notificação: "Consola" (A7) ou "Email" (A6, envio simulado), escolhida em appsettings.json → "Notificacao".
if (builder.Configuration["Notificacao"] == "Email")
    builder.Services.AddSingleton<INotificador, NotificadorEmail>();                      // P7 → A6
else
    builder.Services.AddSingleton<INotificador, NotificadorConsola>();                    // P7 → A7

builder.Services.AddSingleton<IRelogio, RelogioSistema>();                               // P8 → A8

// Políticas do domínio (Strategy): RN05 acima de 1 000 € fica pendente, RN06 limite diário de 5 000 €
builder.Services.AddSingleton<IPoliticaAprovacao>(new AprovacaoPorMontante(1000m));
builder.Services.AddSingleton<IPoliticaLimiteDiario>(new LimiteDiarioFixo(5000m));

// Casos de uso
builder.Services.AddScoped<EfetuarTransferencia>();
builder.Services.AddScoped<ConsultarTransferenciasPendentes>();
builder.Services.AddScoped<AprovarTransferencia>();
builder.Services.AddScoped<RejeitarTransferencia>();
builder.Services.AddScoped<AbrirConta>();
builder.Services.AddScoped<BloquearConta>();
builder.Services.AddScoped<DesbloquearConta>();
builder.Services.AddScoped<ConsultarSaldoMovimentos>();
builder.Services.AddScoped<ListarContasDoCliente>();
builder.Services.AddScoped<ListarContas>();          // extra (Consola Backoffice)
builder.Services.AddScoped<AdicionarBeneficiario>();   // extra
builder.Services.AddScoped<ListarBeneficiarios>();     // extra
builder.Services.AddScoped<RemoverBeneficiario>();     // extra

// Ports de ENTRADA → quem os implementa (os controllers só conhecem estas interfaces)
builder.Services.AddScoped<IEfetuarTransferencia, EfetuarTransferencia>(); // P1
builder.Services.AddScoped<IGerirPendentes, GerirPendentes>();             // P2
builder.Services.AddScoped<IGerirContas, GerirContas>();                   // P3
builder.Services.AddScoped<IConsultarContas, ConsultarContas>();           // P4
builder.Services.AddScoped<IGerirBeneficiarios, GerirBeneficiarios>();   // P10 (extra)

var app = builder.Build();
// Tratador de erros único: não encontrado → 404; regra de negócio violada → 400; outro erro → 500.
app.UseExceptionHandler(errors => errors.Run(async contexto =>
{
    var excecao = contexto.Features.Get<IExceptionHandlerFeature>()?.Error;

    // A ordem importa: NaoEncontradoException também é uma RegraNegocioException, por isso vem primeiro.
    if (excecao is NaoEncontradoException)
    {
        contexto.Response.StatusCode = StatusCodes.Status404NotFound;
        await contexto.Response.WriteAsJsonAsync(new { erro = excecao.Message });
    }
    else if (excecao is RegraNegocioException)
    {
        contexto.Response.StatusCode = StatusCodes.Status400BadRequest;
        await contexto.Response.WriteAsJsonAsync(new {erro = excecao.Message});
    }
    else
    {
        contexto.Response.StatusCode = StatusCodes.Status500InternalServerError;
        await contexto.Response.WriteAsJsonAsync(new {erro = "Erro interno."});
    }
}));

// RNF03: em PostgreSQL, cada pedido que altera dados corre numa transação (ver Middlewares/TransacaoPorPedido.cs).
if (!usarMemoria)
    app.UseMiddleware<TransacaoPorPedido>();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

// Portal Cliente e Consola Backoffice (atores primários do relatório): páginas HTML/JS simples em wwwroot/.
// São clientes da API como outro qualquer — só falam com os adapters A1/A2 por HTTP.
app.UseDefaultFiles();   // "/" abre o index.html
app.UseStaticFiles();
app.UseAuthorization();
app.MapControllers();

app.Run();

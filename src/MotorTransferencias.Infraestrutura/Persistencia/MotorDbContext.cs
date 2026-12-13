using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// O DbContext é a "ponte" entre o C# e o PostgreSQL.
// Cada DbSet é uma tabela; o OnModelCreating explica ao EF o que ele não adivinha sozinho.
// Isto vive na Infraestrutura: o Domínio não sabe que existe base de dados (RNF01).
public class MotorDbContext : DbContext
{
    public MotorDbContext(DbContextOptions<MotorDbContext> options) : base(options) { }

    // As tabelas principais
    public DbSet<Conta> Contas => Set<Conta>();
    public DbSet<Transferencia> Transferencias => Set<Transferencia>();
    public DbSet<Cliente> Clientes => Set<Cliente>();
    public DbSet<Beneficiario> Beneficiarios => Set<Beneficiario>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // ---------- Tabela "contas" ----------
        modelBuilder.Entity<Conta>(conta =>
        {
            conta.ToTable("contas");
            conta.HasKey(c => c.Id);
            conta.Property(c => c.Id).ValueGeneratedNever();       // o Id é criado pelo domínio (Guid.NewGuid)
            conta.Property(c => c.Iban).HasMaxLength(34).IsRequired();
            conta.HasIndex(c => c.Iban).IsUnique();                 // não há dois IBAN iguais
            conta.Property(c => c.Saldo).HasPrecision(18, 2);       // dinheiro: 2 casas decimais
            conta.Property(c => c.Estado).HasConversion<string>();  // guarda "Ativa"/"Bloqueada" em texto

            // A lista de titulares é privada (_titulares). Dizemos ao EF para usar esse campo.
            conta.HasMany(c => c.Titulares)
                 .WithOne()
                 .HasForeignKey("ContaId")
                 .OnDelete(DeleteBehavior.Cascade);
            conta.Navigation(c => c.Titulares)
                 .HasField("_titulares")
                 .UsePropertyAccessMode(PropertyAccessMode.Field);
        });

        // ---------- Tabela "titulares" (ligação Conta <-> Cliente) ----------
        modelBuilder.Entity<Titular>(titular =>
        {
            titular.ToTable("titulares");
            titular.Property<Guid>("ContaId");
            titular.Property<Guid>("ClienteId");
            titular.HasKey("ContaId", "ClienteId");                // um cliente só é titular uma vez por conta
            titular.Property(t => t.Tipo).HasConversion<string>();
            titular.HasOne(t => t.Cliente)
                   .WithMany()
                   .HasForeignKey("ClienteId");
        });

        // ---------- Tabela "clientes" ----------
        modelBuilder.Entity<Cliente>(cliente =>
        {
            cliente.ToTable("clientes");
            cliente.HasKey(c => c.Id);
            cliente.Property(c => c.Id).ValueGeneratedNever();
            cliente.Property(c => c.Nome).HasMaxLength(200).IsRequired();
            cliente.Property(c => c.Nif).HasMaxLength(9).IsRequired();
            cliente.HasIndex(c => c.Nif).IsUnique();
            cliente.Property(c => c.Email).HasMaxLength(200);
            cliente.Property(c => c.Cc).HasMaxLength(20);
        });

        // ---------- Tabela "transferencias" ----------
        modelBuilder.Entity<Transferencia>(transferencia =>
        {
            transferencia.ToTable("transferencias");
            transferencia.HasKey(t => t.Id);
            transferencia.Property(t => t.Id).ValueGeneratedNever();
            transferencia.Property(t => t.Valor).HasPrecision(18, 2);
            transferencia.Property(t => t.Estado).HasConversion<string>();

            // Chaves estrangeiras para a tabela contas (sem navegação no domínio)
            transferencia.HasOne<Conta>().WithMany().HasForeignKey(t => t.ContaOrigemId).OnDelete(DeleteBehavior.Restrict);
            transferencia.HasOne<Conta>().WithMany().HasForeignKey(t => t.ContaDestinoId).OnDelete(DeleteBehavior.Restrict);

            // Índices para as consultas mais usadas (limite diário e movimentos)
            transferencia.HasIndex(t => new { t.ContaOrigemId, t.DataTransferencia });
            transferencia.HasIndex(t => t.ContaDestinoId);
            transferencia.HasIndex(t => t.Estado);
        });

        // ---------- Tabela "beneficiarios" (favoritos de cada conta) ----------
        modelBuilder.Entity<Beneficiario>(beneficiario =>
        {
            beneficiario.ToTable("beneficiarios");

            beneficiario.HasKey(b => b.Id);

            beneficiario.Property(b => b.Id)
                .ValueGeneratedNever();

            beneficiario.Property(b => b.ContaId)
                .IsRequired();

            beneficiario.Property(b => b.Nome)
                .HasMaxLength(Beneficiario.TamanhoMaximoNome)   // o mesmo limite que o domínio valida
                .IsRequired();

            beneficiario.Property(b => b.Iban)
                .HasMaxLength(34)
                .IsRequired();

            // Relação Beneficiario -> Conta
            beneficiario.HasOne<Conta>()
                .WithMany()
                .HasForeignKey(b => b.ContaId)
                .OnDelete(DeleteBehavior.Restrict);

            // O mesmo IBAN não se repete nos favoritos da mesma conta (proteção extra, além do caso de uso).
            // Também acelera a pesquisa por conta, porque o índice começa pelo ContaId.
            beneficiario.HasIndex(b => new { b.ContaId, b.Iban }).IsUnique();
        });
    }
}

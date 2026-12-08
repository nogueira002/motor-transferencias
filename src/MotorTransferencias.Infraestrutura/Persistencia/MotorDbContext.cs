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
    }
}

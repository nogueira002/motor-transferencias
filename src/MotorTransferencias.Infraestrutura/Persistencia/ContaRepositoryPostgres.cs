using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// A3 – Repositório PostgreSQL de contas. Implementa o port P5.
// É a "ficha" a sério: o mesmo contrato que o fake dos testes, mas com base de dados.
public class ContaRepositoryPostgres : IContaRepository
{
    private readonly MotorDbContext _db;

    public ContaRepositoryPostgres(MotorDbContext db)
    {
        _db = db;
    }

    public Conta? ObterPorId(Guid id)
    {
        // SELECT ... FROM contas JOIN titulares JOIN clientes WHERE contas.id = @id
        return _db.Contas
            .Include(c => c.Titulares)
                .ThenInclude(t => t.Cliente)
            .FirstOrDefault(c => c.Id == id);
    }

    public void Guardar(Conta conta)
    {
        // Conta nova (o EF ainda não a conhece) → INSERT.
        // Conta que veio do ObterPorId (o EF já a está a seguir) → UPDATE só do que mudou.
        if (_db.Entry(conta).State == EntityState.Detached)
            _db.Contas.Add(conta);

        _db.SaveChanges();
    }

    public IReadOnlyList<Conta> ListarPorCliente(Guid clienteId)
    {
        // SELECT ... FROM contas JOIN titulares JOIN clientes WHERE clientes.id = @clienteId
        return _db.Contas
            .Include(c => c.Titulares)
                .ThenInclude(t => t.Cliente)
            .Where(c => c.Titulares.Any(t => t.Cliente.Id == clienteId))
            .ToList();
    }

    public IReadOnlyList<Conta> ListarTodas()
    {
        // SELECT ... FROM contas JOIN titulares JOIN clientes ORDER BY data_criacao
        return _db.Contas
            .Include(c => c.Titulares)
                .ThenInclude(t => t.Cliente)
            .OrderBy(c => c.DataCriacao)
            .ToList();
    }

    public bool ExisteIban(string iban)
    {
        // SELECT EXISTS (SELECT 1 FROM contas WHERE iban = @iban)
        return _db.Contas.Any(c => c.Iban == iban);
    }

    public Cliente? ObterClientePorNif(string nif)
    {
        // SELECT ... FROM clientes WHERE nif = @nif
        return _db.Clientes.FirstOrDefault(c => c.Nif == nif);
    }
}

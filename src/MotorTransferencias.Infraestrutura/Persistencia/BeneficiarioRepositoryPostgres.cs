using Microsoft.EntityFrameworkCore;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// Repositório PostgreSQL de beneficiários.
// Implementa o port P9 (IBeneficiarioRepository). Extra: não faz parte do relatório.
public class BeneficiarioRepositoryPostgres : IBeneficiarioRepository
{
    private readonly MotorDbContext _db;

    public BeneficiarioRepositoryPostgres(MotorDbContext db)
    {
        _db = db;
    }

    public Beneficiario? ObterPorId(Guid id)
    {
        // SELECT * FROM beneficiarios WHERE id = @id
        return _db.Beneficiarios
            .FirstOrDefault(b => b.Id == id);
    }

    public void Guardar(Beneficiario beneficiario)
    {
        // Beneficiário novo → INSERT.
        // Beneficiário já acompanhado pelo EF → UPDATE.
        if (_db.Entry(beneficiario).State == EntityState.Detached)
            _db.Beneficiarios.Add(beneficiario);

        _db.SaveChanges();
    }

    public IReadOnlyList<Beneficiario> ListarPorConta(Guid contaId)
    {
        // SELECT * FROM beneficiarios WHERE conta_id = @contaId ORDER BY nome
        return _db.Beneficiarios
            .Where(b => b.ContaId == contaId)
            .OrderBy(b => b.Nome)
            .ToList();
    }

    public void Remover(Beneficiario beneficiario)
    {
        // DELETE FROM beneficiarios WHERE id = @id
        _db.Beneficiarios.Remove(beneficiario);
        _db.SaveChanges();
    }
}

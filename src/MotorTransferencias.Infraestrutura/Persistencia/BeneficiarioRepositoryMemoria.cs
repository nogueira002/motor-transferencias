using System.Collections.Concurrent;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;

namespace MotorTransferencias.Infraestrutura.Persistencia;

// Repositório de beneficiários em memória.
// Implementa o mesmo port P9 que o PostgreSQL. Usado quando "Persistencia" = "Memoria".
// Os dados perdem-se ao reiniciar a API.
public class BeneficiarioRepositoryMemoria : IBeneficiarioRepository
{
    private readonly ConcurrentDictionary<Guid, Beneficiario> _beneficiarios = new();

    public Beneficiario? ObterPorId(Guid id)
    {
        return _beneficiarios.TryGetValue(id, out var beneficiario)
            ? beneficiario
            : null;
    }

    public void Guardar(Beneficiario beneficiario)
    {
        // Se não existe, cria; se já existe, substitui.
        _beneficiarios[beneficiario.Id] = beneficiario;
    }

    public IReadOnlyList<Beneficiario> ListarPorConta(Guid contaId)
    {
        // Procura todos os beneficiários associados à conta.
        return _beneficiarios.Values
            .Where(b => b.ContaId == contaId)
            .OrderBy(b => b.Nome)
            .ToList();
    }

    public void Remover(Beneficiario beneficiario)
    {
        _beneficiarios.TryRemove(beneficiario.Id, out _);
    }
}

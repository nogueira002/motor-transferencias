using System;
using MotorTransferencias.Aplicacao.Ports.Saida;
using MotorTransferencias.Dominio.Entidades;
using MotorTransferencias.Dominio.Enums;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Aplicacao.CasosDeUso;

public class AdicionarBeneficiario 
{
    private readonly IContaRepository _contaRepository;
    private readonly IBeneficiarioRepository _beneficiarioRepository;

    public AdicionarBeneficiario(IContaRepository contaRepository, IBeneficiarioRepository beneficiarioRepository)
    {
        _contaRepository = contaRepository;
        _beneficiarioRepository = beneficiarioRepository;
    }

    public Beneficiario Executar(Guid contaId, string nome, string iban)
    {   
        var conta = _contaRepository.ObterPorId(contaId);
        if (conta is null)
            throw new RegraNegocioException("Conta não encontrada.");
        
        var beneficiario = new Beneficiario(conta.Id, nome, iban);

        _beneficiarioRepository.Guardar(beneficiario);
        
        return beneficiario;
    }
}

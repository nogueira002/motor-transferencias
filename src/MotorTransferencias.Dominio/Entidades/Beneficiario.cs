using System;
using MotorTransferencias.Dominio.Excecoes;

namespace MotorTransferencias.Dominio.Entidades;

public class Beneficiario
{

    public Guid Id { get; private set;}
    public Guid ContaId { get; private set;}
    public string Nome { get; private set;}
    public string Iban { get; private set; }

    private Beneficiario() {}

    public Beneficiario(Guid contaId, string nome, string iban)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new RegraNegocioException("O nome do benificiario é obrigatório.");

        if (!IbanValido(iban))
            throw new RegraNegocioException("O IBAN é inválido.");

        if (contaId == Guid.Empty)
            throw new RegraNegocioException("O numero da conta é inválido.");

        Id = Guid.NewGuid();
        ContaId = contaId;
        Nome = nome;
        Iban = iban;
        
        
    }

    private static bool IbanValido(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            return false;

        iban = iban.Replace(" ", "").ToUpperInvariant();

        if (iban.Length != 25 || !iban.StartsWith("PT"))
            return false;

        if (!iban.Substring(2).All(char.IsDigit))
            return false;

        string reorganizado = iban.Substring(4) + iban.Substring(0, 4);

        string convertido = string.Concat(
            reorganizado.Select(c => {
                if (char.IsLetter(c)){
                    return (c - 'A' + 10).ToString();
                }
                else{
                    return c.ToString();
                }
            }));

        int resto = 0;

        foreach (char digito in convertido)
            resto = (resto * 10 + (digito - '0')) % 97;

        return resto == 1;
    }

}

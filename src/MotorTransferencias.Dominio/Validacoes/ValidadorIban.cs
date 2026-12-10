namespace MotorTransferencias.Dominio.Validacoes;

// Regra do IBAN português num só sítio (antes estava copiada na Conta e no Beneficiario).
// Se um dia a regra mudar, muda-se aqui e as duas entidades ficam certas.
public static class ValidadorIban
{
    // Tira espaços e põe em maiúsculas: "pt50 0002 ..." → "PT500002...".
    public static string Normalizar(string iban)
    {
        return (iban ?? string.Empty).Replace(" ", "").ToUpperInvariant();
    }

    // IBAN PT: 25 caracteres, começa por "PT", resto são dígitos e o mod-97 dá 1.
    public static bool EValido(string iban)
    {
        if (string.IsNullOrWhiteSpace(iban))
            return false;

        iban = Normalizar(iban);

        if (iban.Length != 25 || !iban.StartsWith("PT"))
            return false;

        if (!iban.Substring(2).All(char.IsDigit))
            return false;

        // Passa os 4 primeiros caracteres para o fim e troca letras por números (A=10, B=11, …).
        string reorganizado = iban.Substring(4) + iban.Substring(0, 4);

        string convertido = string.Concat(
            reorganizado.Select(c => char.IsLetter(c) ? (c - 'A' + 10).ToString() : c.ToString()));

        // Resto da divisão por 97, dígito a dígito (o número é grande demais para um int).
        int resto = 0;

        foreach (char digito in convertido)
            resto = (resto * 10 + (digito - '0')) % 97;

        return resto == 1;
    }
}

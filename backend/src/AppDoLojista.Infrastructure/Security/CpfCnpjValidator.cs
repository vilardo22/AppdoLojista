using System.Linq;
using AppDoLojista.Application.Abstractions;

namespace AppDoLojista.Infrastructure.Security;

/// <summary>Valida CPF (11 dígitos) e CNPJ (14 dígitos) pelos dígitos verificadores.</summary>
public class CpfCnpjValidator : ICpfCnpjValidator
{
    public string Normalize(string value) =>
        new string((value ?? string.Empty).Where(char.IsDigit).ToArray());

    public bool IsValid(string value)
    {
        var digits = Normalize(value);
        return digits.Length switch
        {
            11 => IsValidCpf(digits),
            14 => IsValidCnpj(digits),
            _ => false
        };
    }

    private static bool IsValidCpf(string cpf)
    {
        if (cpf.Distinct().Count() == 1) return false; // 00000000000, etc.

        int Check(int len)
        {
            var sum = 0;
            for (var i = 0; i < len; i++)
                sum += (cpf[i] - '0') * (len + 1 - i);
            var rest = sum % 11;
            return rest < 2 ? 0 : 11 - rest;
        }

        return Check(9) == cpf[9] - '0' && Check(10) == cpf[10] - '0';
    }

    private static bool IsValidCnpj(string cnpj)
    {
        if (cnpj.Distinct().Count() == 1) return false;

        int Check(int len)
        {
            int[] weights = len == 12
                ? new[] { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 }
                : new[] { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
            var sum = 0;
            for (var i = 0; i < len; i++)
                sum += (cnpj[i] - '0') * weights[i];
            var rest = sum % 11;
            return rest < 2 ? 0 : 11 - rest;
        }

        return Check(12) == cnpj[12] - '0' && Check(13) == cnpj[13] - '0';
    }
}

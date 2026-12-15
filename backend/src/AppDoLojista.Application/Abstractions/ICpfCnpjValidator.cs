namespace AppDoLojista.Application.Abstractions;

/// <summary>Validação e normalização de CPF/CNPJ (dígitos verificadores oficiais).</summary>
public interface ICpfCnpjValidator
{
    /// <summary>Remove tudo que não é dígito.</summary>
    string Normalize(string value);

    /// <summary>True se for um CPF (11) ou CNPJ (14) válido pelos dígitos verificadores.</summary>
    bool IsValid(string value);
}

namespace argos.Application.Validation;

/// <summary>
/// Regras de validação do telefone
/// </summary>
public static class TelefoneRegras
{
    /// <summary>
    /// Valida se o telefone tem exatamente 11 digitos.
    /// </summary>
    public static string? Validar(string? valor)
    {
        if (string.IsNullOrWhiteSpace(valor))
            return null;

        return valor.Length == 11 && valor.All(char.IsDigit)
            ? null
            : "Telefone inválido.";
    }
}
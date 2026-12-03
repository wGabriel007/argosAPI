namespace argos.Application.Validation;

/// <summary>
/// Validação e normalização do CNPJ
/// </summary>
public static class CnpjRegras
{
    /// <summary>
    /// Validação do CNPJ
    /// </summary>
    public static string? Validar(string? valor)
    {
        var cnpj = Normalizar(valor);

        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1)
            return "CNPJ inválido.";

        int[] pesosPrimeiroDigito = [5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];
        int[] pesosSegundoDigito = [6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2];

        return ValidarDigito(cnpj, pesosPrimeiroDigito, 12)
            && ValidarDigito(cnpj, pesosSegundoDigito, 13)
            ? null
            : "CNPJ inválido.";
    }
    /// <summary>
    /// Normalização do CNPJ
    /// </summary>
    public static string Normalizar(string? valor) =>
        new((valor ?? string.Empty).Where(char.IsDigit).ToArray());

    /// <summary>
    /// Calcula o dígito verificador pelo módulo 11 e compara com o dígito real na posição informada.
    /// </summary>
    private static bool ValidarDigito(string valor, int[] pesos, int posicao)
    {
        var soma = 0;
        for (var indice = 0; indice < posicao; indice++)
            soma += (valor[indice] - '0') * pesos[indice];

        var digito = soma % 11 < 2 ? 0 : 11 - soma % 11;
        return digito == valor[posicao] - '0';
    }
}

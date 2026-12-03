using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace argosAPI.Helpers;

/// <summary>
/// Regras compartilhadas pelas rotas e pela autenticação.
/// </summary>
public static class ApiRules
{
    /// <summary>
    /// Remove pontuação e caracteres não numéricos, retornando apenas os dígitos do CNPJ.
    /// </summary>
    public static string NormalizeCnpj(string value) =>
        new(value.Where(char.IsDigit).ToArray());

    /// <summary>
    /// Valida se um CNPJ é estruturalmente válido checando o tamanho, dígitos repetidos e os dois dígitos verificadores.
    /// </summary>
    public static bool IsValidCnpj(string value)
    {
        var cnpj = NormalizeCnpj(value);
        if (cnpj.Length != 14 || cnpj.Distinct().Count() == 1) return false;

        int[] weights1 = { 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        int[] weights2 = { 6, 5, 4, 3, 2, 9, 8, 7, 6, 5, 4, 3, 2 };
        return Check(cnpj, weights1, 12) && Check(cnpj, weights2, 13);
    }
    /// <summary>
    /// Calcula o dígito verificador pelo módulo 11 com os pesos informados e compara com o dígito na posição indicada.
    /// </summary>
    private static bool Check(string value, int[] weights, int length)
    {
        var sum = 0;
        for (var i = 0; i < length; i++) sum += (value[i] - '0') * weights[i];
        var digit = sum % 11 < 2 ? 0 : 11 - sum % 11;
        return digit == value[length] - '0';
    }
    /// <summary>
    /// Tenta converter um texto de data em DateOnly aceitando formatos específicos e, como plano B, o padrão pt-BR.
    /// </summary>
    public static bool TryDate(string? value, out DateOnly date)
    {
        var normalizedValue = value?.Trim() ?? string.Empty;

        if (DateOnly.TryParseExact(
                normalizedValue,
                [
                    "yyyy-MM-dd",
                    "dd/MM/yyyy",
                    "MM/dd/yyyy",
                    "dd/MM/yy",
                    "MM/dd/yy"
                ],
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out date))
        {
            return true;
        }

        if (DateTime.TryParse(
                normalizedValue,
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.AllowWhiteSpaces,
                out var dateTime))
        {
            date = DateOnly.FromDateTime(dateTime);
            return true;
        }

        date = default;
        return false;
    }
    /// <summary>
    /// Extrai os dígitos do número de processo e, se tiver 22 dígitos, formata no padrão 0000000000.000000/0000-00 caso contrário, retorna vazio.
    /// </summary>
    public static string NormalizeProcess(string? value)
    {
        var digits = new string(
            (value ?? string.Empty)
                .Where(char.IsDigit)
                .ToArray());

        return digits.Length == 22
            ? $"{digits[..10]}.{digits[10..16]}/{digits[16..20]}-{digits[20..22]}"
            : string.Empty;
    }
    /// <summary>
    /// Retorna true se o número de processo for normalizado com sucesso (possuir 22 dígitos válidos).
    /// </summary>
    public static bool IsValidProcess(string? value) =>
        NormalizeProcess(value).Length > 0;

    /// <summary>
    /// Gera o hash SHA-256 de um texto em UTF-8 e retorna a representação hexadecimal em letras minúsculas.
    /// </summary>>
    public static string Sha256(string value)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(value));
        return Convert.ToHexString(bytes).ToLowerInvariant();
    }
    /// <summary>
    /// Retorna a data atual no fuso horário de Brasília (considerando Windows e Linux/macOS) a partir da hora UTC.
    /// </summary>
    public static DateOnly TodayBrasilia()
    {
        var zone = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows() ? "E. South America Standard Time" : "America/Sao_Paulo");
        return DateOnly.FromDateTime(TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zone));
    }
}

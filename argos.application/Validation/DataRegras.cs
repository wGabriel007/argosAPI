using System.Globalization; 

namespace argos.Application.Validation;

/// <summary>
/// Centraliza regras estáticas de conversão e obtenção de datas no padrão do sistema.
/// </summary>
public static class DataRegras
{
    /// <summary>
    /// Tenta converter um texto em DateOnly usando formatos exatos ou o padrão pt-BR.
    /// </summary>
    public static bool TentarConverter(string? valor, out DateOnly data)
    {
        // Remove espaços extras nas pontas; se for nulo, usa string vazia para evitar NullReferenceException.
        var normalizado = valor?.Trim() ?? string.Empty;

        // Tenta casar exatamente com os formatos listados.
        if (DateOnly.TryParseExact(
                normalizado,
                ["yyyy-MM-dd", "dd/MM/yyyy", "MM/dd/yyyy", "dd/MM/yy", "MM/dd/yy"],
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out data))
        {
            return true;
        }

        // Plano B: tenta interpretar datas mais flexíveis no padrão brasileiro (pt-BR), inclusive com horário.
        if (DateTime.TryParse(
                normalizado,
                CultureInfo.GetCultureInfo("pt-BR"),
                DateTimeStyles.AllowWhiteSpaces,
                out var dataHora))
        {
            // Extrai apenas a data (DateOnly), descartando a hora.
            data = DateOnly.FromDateTime(dataHora);
            return true;
        }

        // Se nenhuma conversão deu certo, zera o parâmetro de saída e retorna false.
        data = default;
        return false;
    }

    // Retorna a data atual no fuso horário de Brasília a partir do horário UTC.
    public static DateOnly HojeBrasilia()
    {
        // Seleciona o identificador do fuso conforme o sistema operacional.
        var zona = TimeZoneInfo.FindSystemTimeZoneById(
            OperatingSystem.IsWindows()
                ? "E. South America Standard Time"
                : "America/Sao_Paulo");

        // Converte o instante UTC atual para o fuso de Brasília e retorna apenas a data.
        return DateOnly.FromDateTime(
            TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, zona));
    }
}
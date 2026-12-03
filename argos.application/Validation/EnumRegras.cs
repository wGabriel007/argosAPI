using argos.Domain.Enums;

namespace argos.Application.Validation;

/// <summary>
/// Centraliza validações e conversões de texto para enums do domínio.
/// </summary>
public static class EnumRegras
{
    /// <summary>
    /// Converte o texto em EnumStatusAutarquia e retorna null se válido, ou mensagem de erro se inválido.
    /// </summary>
    public static string? ValidarStatusAutarquia(
        string? valor,
        out EnumStatusAutarquia status)
    {
        // "true" ignora maiúsculas/minúsculas; Enum.IsDefined garante que o valor existe no enum (evita números soltos como "99").
        if (Enum.TryParse(valor, true, out status)
            && Enum.IsDefined(status))
        {
            return null;
        }

        // Em caso de falha, zera o parâmetro de saída e devolve a mensagem de erro.
        status = default;
        return "Status de autarquia inválido.";
    }

    // Converte o texto em EnumTipoCriterio e retorna null se válido, ou mensagem de erro se inválido.
    public static string? ValidarTipoCriterio(
        string? valor,
        out EnumTipoCriterio tipo)
    {
        // Valida tanto o nome (ignorando case) quanto se o valor pertence ao enum definido.
        if (Enum.TryParse(valor, true, out tipo)
            && Enum.IsDefined(tipo))
        {
            return null;
        }

        tipo = default;
        return "Tipo de critério inválido.";
    }

    // Converte o texto em EnumStatusCriterio e retorna null se válido, ou mensagem de erro se inválido.
    public static string? ValidarStatusCriterio(
        string? valor,
        out EnumStatusCriterio status)
    {
        // Garante conversão segura sem estourar exceção quando vier texto vazio, nulo ou fora do enum.
        if (Enum.TryParse(valor, true, out status)
            && Enum.IsDefined(status))
        {
            return null;
        }

        status = default;
        return "Status de critério inválido.";
    }
}
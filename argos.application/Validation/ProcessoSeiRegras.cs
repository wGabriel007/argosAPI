namespace argos.Application.Validation;

/// <summary>
/// Centraliza a validação e a formatação de números de processo SEI (padrão de 22 dígitos).
/// </summary>
public static class ProcessoSeiRegras
{
    // Valida o número do processo; retorna mensagem de erro se não conseguir normalizar, ou null se válido.
    public static string? Validar(string? valor) =>
        Normalizar(valor).Length == 0
            ? "Processo SEI inválido. Use o formato 0000000000.000000/0000-00."
            : null;

    // Extrai apenas os dígitos e formata como 0000000000.000000/0000-00 se houver exatamente 22 dígitos.
    public static string Normalizar(string? valor)
    {
        // Se valor for nulo, usa string vazia; mantém só caracteres numéricos (0-9) e monta a string.
        var digitos = new string(
            (valor ?? string.Empty)
                .Where(char.IsDigit)
                .ToArray());

        // Só formata quando há 22 dígitos; caso contrário, retorna string vazia indicando que não é válido.
        return digitos.Length == 22
            ? $"{digitos[..10]}.{digitos[10..16]}/{digitos[16..20]}-{digitos[20..22]}"
            : string.Empty;
    }
}
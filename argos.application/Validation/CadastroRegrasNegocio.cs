namespace argos.Application.Validation;

/// <summary>
/// Fachada de compatibilidade para as regras de cadastro.
/// As implementações ficam separadas por responsabilidade nos arquivos
/// CnpjRegras, TelefoneRegras, ProcessoSeiRegras e DataRegras.
/// </summary>
public static class CadastroRegrasNegocio
{
    public static string? ValidarCnpj(string? valor) =>
        CnpjRegras.Validar(valor);

    public static string NormalizarCnpj(string? valor) =>
        CnpjRegras.Normalizar(valor);

    public static string? ValidarTelefone(string? valor) =>
        TelefoneRegras.Validar(valor);

    public static string? ValidarProcesso(string? valor) =>
        ProcessoSeiRegras.Validar(valor);

    public static string NormalizarProcesso(string? valor) =>
        ProcessoSeiRegras.Normalizar(valor);

    public static bool TentarConverterData(string? valor, out DateOnly data) =>
        DataRegras.TentarConverter(valor, out data);

    public static DateOnly HojeBrasilia() =>
        DataRegras.HojeBrasilia();
}

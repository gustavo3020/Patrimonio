namespace Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;

/// <summary>
/// Centraliza os endpoints HTTP utilizados pelas operações de operações.
/// </summary>
internal static class OperacaoEndpoints
{
    /// <summary>
    /// Obtém a rota base para as operações de operações.
    /// </summary>
    public const string Base = "api/v1/investimentos/operacoes";
    public static string Listar(int? estrategiaId)
    {
        return estrategiaId.HasValue
            ? $"{Base}?estrategiaId={estrategiaId.Value}"
            : Base;
    }
    public static string Fechar(int operacaoId) => $"{Base}/{operacaoId}/fechar";
}

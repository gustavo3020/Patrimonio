namespace Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;

/// <summary>
/// Centraliza os endpoints HTTP utilizados pelas operações de estratégias.
/// </summary>
internal static class EstrategiaEndpoints
{
    /// <summary>
    /// Obtém a rota base para as operações de estratégias.
    /// </summary>
    public const string Base = "api/v1/investimentos/estrategias";
    public static string OpcoesCriacao() => $"{Base}/opcoes-criacao";
}

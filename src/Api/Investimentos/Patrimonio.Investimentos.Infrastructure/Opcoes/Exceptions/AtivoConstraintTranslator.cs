using Patrimonio.Infrastructure.Exceptions;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Exceptions;

/// <summary>
/// Traduz as violações de constraints do banco de dados relacionadas a ativos
/// para mensagens de erro compreensíveis pela aplicação.
/// </summary>
internal sealed class AtivoConstraintTranslator : IConstraintTranslator
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        // Índices únicos
        ["IX_Ativos_NomeNormalizado"] = "Já existe um ativo com esse nome."
    };

    /// <inheritdoc/>
    public bool TentarTraduzir(string constraintName, out string mensagem)
    {
        return Messages.TryGetValue(constraintName, out mensagem!);
    }
}

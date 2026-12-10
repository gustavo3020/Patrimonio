using Patrimonio.Infrastructure.Exceptions;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Exceptions;

/// <summary>
/// Traduz as violações de constraints do banco de dados relacionadas a estrategias
/// para mensagens de erro compreensíveis pela aplicação.
/// </summary>
internal sealed class EstrategiaConstraintTranslator : IConstraintTranslator
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        // Chaves estrangeiras
        ["FK_Estrategias_Ativos_AtivoId"] = "Não é possível excluir o ativo pois existem estrategias vinculadas.",
    };

    /// <inheritdoc/>
    public bool TentarTraduzir(string constraintName, out string mensagem)
    {
        return Messages.TryGetValue(constraintName, out mensagem!);
    }
}

using Patrimonio.Infrastructure.Exceptions;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Exceptions;

/// <summary>
/// Traduz as violações de constraints do banco de dados relacionadas a lançamentos
/// para mensagens de erro compreensíveis pela aplicação.
/// </summary>
internal sealed class OperacaoConstraintTranslator : IConstraintTranslator
{
    private static readonly Dictionary<string, string> Messages = new()
    {
        // Chaves devem ser adicionadas aqui
    };

    /// <inheritdoc/>
    public bool TentarTraduzir(string constraintName, out string mensagem)
    {
        return Messages.TryGetValue(constraintName, out mensagem!);
    }
}

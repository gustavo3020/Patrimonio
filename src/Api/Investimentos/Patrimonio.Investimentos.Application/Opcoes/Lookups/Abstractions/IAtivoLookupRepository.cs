using Patrimonio.Investimentos.Application.Opcoes.Lookups.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Lookups.Abstractions;

/// <summary>
/// Define as operações de consultas de referência de ativos.
/// </summary>
public interface IAtivoLookupRepository
{
    /// <summary>
    /// Lista as opções de referência disponíveis para ativos.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModels contendo as opções de referência de ativos.</returns>
    Task<IReadOnlyCollection<AtivoOpcaoReadModel>> ListarOpcoesAsync(CancellationToken cancellationToken);
}

using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;

/// <summary>
/// Define as operações de leitura necessárias para operações.
/// </summary>
public interface IOperacaoQueryRepository
{
    /// <summary>
    /// Lista as operações disponíveis.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia cujas operações devem ser recuperadas.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModels contendo os dados das operações.</returns>
    Task<IReadOnlyCollection<OperacaoListaReadModel>> ListarAsync(int? estrategiaId, CancellationToken cancellationToken);

    /// <summary>
    /// Obtém uma operação pelo seu identificador.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModel contendo os dados detalhados da operação.</returns>
    Task<OperacaoDetalheReadModel?> ObterPorIdAsync(int operacaoId, CancellationToken cancellationToken);
}

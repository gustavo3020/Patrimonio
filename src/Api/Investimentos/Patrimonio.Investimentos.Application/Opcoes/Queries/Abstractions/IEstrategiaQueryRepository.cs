using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;

/// <summary>
/// Define as operações de leitura necessárias para estratégias.
/// </summary>
public interface IEstrategiaQueryRepository
{
    /// <summary>
    /// Lista as estratégias disponíveis.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModels contendo os dados das estratégias.</returns>
    Task<IReadOnlyCollection<EstrategiaListaReadModel>> ListarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Obtém uma estratégia pelo seu identificador.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModel contendo os dados detalhados da estratégia.</returns>
    Task<EstrategiaDetalheReadModel?> ObterPorIdAsync(int estrategiaId, CancellationToken cancellationToken);
}

using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;

/// <summary>
/// Define as operações de leitura necessárias para ativos.
/// </summary>
public interface IAtivoQueryRepository
{
    /// <summary>
    /// Lista os ativos disponíveis.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModels contendo os dados dos ativos.</returns>
    Task<IReadOnlyCollection<AtivoListaReadModel>> ListarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Obtém um ativo pelo seu identificador.
    /// </summary>
    /// <param name="ativoId">Identificador do ativo.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>ReadModel contendo os dados detalhados do ativo.</returns>
    Task<AtivoDetalheReadModel?> ObterPorIdAsync(int ativoId, CancellationToken cancellationToken);
}

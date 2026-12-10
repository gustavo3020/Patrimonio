using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de leitura disponíveis para estratégias.
/// </summary>
public interface IEstrategiaQueryService
{
    /// <summary>
    /// Retorna todas as estratégias.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Uma coleção com as estratégias encontradas.</returns>
    Task<IReadOnlyCollection<EstrategiaListaDto>> ListarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Retorna uma estratégia pelo seu identificador.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados da estratégia.</returns>
    Task<EstrategiaDetalheDto> ObterPorIdAsync(int estrategiaId, CancellationToken cancellationToken);
}

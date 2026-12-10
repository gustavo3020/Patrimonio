using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de leitura disponíveis para operações.
/// </summary>
public interface IOperacaoQueryService
{
    /// <summary>
    /// Retorna todas as operações.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia cujas operações devem ser recuperadas.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Uma coleção com as operações encontradas.</returns>
    Task<IReadOnlyCollection<OperacaoListaDto>> ListarAsync(int? estrategiaId, CancellationToken cancellationToken);

    /// <summary>
    /// Retorna uma operação pelo seu identificador.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados da operação.</returns>
    Task<OperacaoDetalheDto> ObterPorIdAsync(int operacaoId, CancellationToken cancellationToken);
}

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
    /// <param name="faturaId">Identificador da fatura cujas operações devem ser recuperadas.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Uma coleção com as operações encontradas.</returns>
    Task<IReadOnlyCollection<OperacaoListaDto>> ListarAsync(int faturaId, CancellationToken cancellationToken);

    /// <summary>
    /// Retorna uma operação pelo seu identificador.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados da operação.</returns>
    Task<OperacaoDetalheDto> ObterPorIdAsync(int operacaoId, CancellationToken cancellationToken);
}

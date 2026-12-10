using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de leitura disponíveis para ativos.
/// </summary>
public interface IAtivoQueryService
{
    /// <summary>
    /// Retorna todos os ativos.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Uma coleção com os ativos encontrados.</returns>
    Task<IReadOnlyCollection<AtivoListaDto>> ListarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Retorna um ativo pelo seu identificador.
    /// </summary>
    /// <param name="ativoId">Identificador do ativo.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados do ativo.</returns>
    Task<AtivoDetalheDto> ObterPorIdAsync(int ativoId, CancellationToken cancellationToken);
}

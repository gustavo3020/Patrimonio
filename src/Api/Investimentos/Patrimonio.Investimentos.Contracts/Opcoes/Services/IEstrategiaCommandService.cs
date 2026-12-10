using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de escrita disponíveis para estratégias.
/// </summary>
public interface IEstrategiaCommandService
{
    /// <summary>
    /// Cria uma nova estratégia.
    /// </summary>
    /// <param name="dto">Dados necessários para a criação da estratégia.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados da estratégia criada.</returns>
    Task<EstrategiaDetalheDto> CriarAsync(EstrategiaCriacaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Altera uma estratégia existente.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia que será alterada.</param>
    /// <param name="dto">Dados da alteração.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task AlterarAsync(int estrategiaId, EstrategiaAlteracaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Exclui uma estratégia existente.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estratégia que será excluída.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task ExcluirAsync(int estrategiaId, CancellationToken cancellationToken);
}

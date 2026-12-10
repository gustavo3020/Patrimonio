using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de escrita disponíveis para ativos.
/// </summary>
public interface IAtivoCommandService
{
    /// <summary>
    /// Cria um novo ativo.
    /// </summary>
    /// <param name="dto">Dados necessários para a criação do ativo.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados do ativo criado.</returns>
    Task<AtivoDetalheDto> CriarAsync(AtivoCriacaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Altera um ativo existente.
    /// </summary>
    /// <param name="ativoId">Identificador do ativo que será alterado.</param>
    /// <param name="dto">Dados da alteração.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task AlterarAsync(int ativoId, AtivoAlteracaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Exclui um ativo existente.
    /// </summary>
    /// <param name="ativoId">Identificador do ativo que será excluído.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task ExcluirAsync(int ativoId, CancellationToken cancellationToken);
}

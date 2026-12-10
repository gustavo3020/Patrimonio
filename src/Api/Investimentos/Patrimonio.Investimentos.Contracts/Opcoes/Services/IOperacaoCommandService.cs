using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Define as operações de escrita disponíveis para operações.
/// </summary>
public interface IOperacaoCommandService
{
    /// <summary>
    /// Cria uma nova operação.
    /// </summary>
    /// <param name="dto">Dados necessários para a criação da operação.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>Os dados detalhados da operação criada.</returns>
    Task<OperacaoDetalheDto> CriarAsync(OperacaoCriacaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Altera uma operação existente.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação que será alterada.</param>
    /// <param name="dto">Dados da alteração.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task AlterarAsync(int operacaoId, OperacaoAlteracaoDto dto, CancellationToken cancellationToken);

    /// <summary>
    /// Exclui uma operação existente.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação que será excluída.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task ExcluirAsync(int operacaoId, CancellationToken cancellationToken);

    /// <summary>
    /// Fecha uma operação existente.
    /// </summary>
    /// <param name="operacaoId">Identificador da operação que será fechada.</param>
    /// <param name="dto">Dados do fechamento.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    Task<OperacaoDetalheDto> FecharAsync(int operacaoId, OperacaoFechamentoDto dto, CancellationToken cancellationToken);
}

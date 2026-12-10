using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Services;

/// <summary>
/// Implementa a obtenção das opções de referência necessárias para a criação de uma estratégia.
/// </summary>
public interface IEstrategiaOpcoesCriacaoService
{
    Task<EstrategiaOpcoesCriacaoDto> ObterOpcoesCriacaoAsync(CancellationToken cancellationToken);
}

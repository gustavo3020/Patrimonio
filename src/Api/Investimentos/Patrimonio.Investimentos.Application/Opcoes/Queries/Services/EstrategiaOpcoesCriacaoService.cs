using Patrimonio.Contracts.Dtos;
using Patrimonio.Investimentos.Application.Opcoes.Lookups.Abstractions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.Services;

/// <summary>
/// Implementa as operações para obtenção das opções necessárias à criação de uma estratégia.
/// </summary>
internal sealed class EstrategiaOpcoesCriacaoService(
    IAtivoLookupRepository ativoLookupRepository) : IEstrategiaOpcoesCriacaoService
{
    /// <inheritdoc/>
    public async Task<EstrategiaOpcoesCriacaoDto> ObterOpcoesCriacaoAsync(CancellationToken cancellationToken)
    {
        var ativos = await ativoLookupRepository.ListarOpcoesAsync(cancellationToken);

        return new EstrategiaOpcoesCriacaoDto
        {
            Ativos = [.. ativos
                .Select(a => new OpcaoDto
                {
                    Id = a.Id,
                    Nome = a.Nome
                })]
        };
    }
}

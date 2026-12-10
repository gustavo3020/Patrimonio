using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa as opções de referência disponíveis para a criação de uma estratégia.
/// </summary>
public sealed record EstrategiaOpcoesCriacaoDto
{
    public required IReadOnlyCollection<OpcaoDto> Ativos { get; init; }
}

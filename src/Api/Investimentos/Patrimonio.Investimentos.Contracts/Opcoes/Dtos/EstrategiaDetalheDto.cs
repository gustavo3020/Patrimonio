using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados detalhados de uma estratégia.
/// </summary>
public sealed record EstrategiaDetalheDto : LeituraDtoBase
{
    public required int AtivoId { get; init; }
    public required DateOnly DataInicio { get; init; }
}

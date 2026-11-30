using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados de uma estratégia retornados em uma listagem.
/// </summary>
public sealed record EstrategiaListaDto : LeituraDtoBase
{
    public required int AtivoId { get; init; }
    public required DateOnly DataInicio { get; init; }
}

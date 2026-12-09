using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados detalhados de uma estratégia.
/// </summary>
public sealed record EstrategiaDetalheDto : LeituraDtoBase
{
    // Dados próprios.
    public required DateOnly DataInicio { get; init; }
    public required string Descricao { get; init; }

    // Relacionamentos.
    public required int AtivoId { get; init; }
    public required string AtivoNome { get; init; }
}

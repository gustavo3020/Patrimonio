namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Define os dados necessários para alterar uma estratégia.
/// </summary>
public sealed record EstrategiaAlteracaoDto
{
    public required int AtivoId { get; init; }
    public required string Descricao { get; init; }
    public required DateOnly DataInicio { get; init; }
}

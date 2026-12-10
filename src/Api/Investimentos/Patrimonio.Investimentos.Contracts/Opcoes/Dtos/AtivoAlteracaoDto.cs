namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Define os dados necessários para alterar um ativo.
/// </summary>
public sealed record AtivoAlteracaoDto
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }
}

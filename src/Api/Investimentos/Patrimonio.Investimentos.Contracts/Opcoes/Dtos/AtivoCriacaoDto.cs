namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Define os dados necessários para criar um ativo.
/// </summary>
public sealed record AtivoCriacaoDto
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }
}

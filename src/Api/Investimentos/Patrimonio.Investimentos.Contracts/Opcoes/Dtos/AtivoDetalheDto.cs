using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados detalhados de um ativo.
/// </summary>
public sealed record AtivoDetalheDto : LeituraDtoBase
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }
}

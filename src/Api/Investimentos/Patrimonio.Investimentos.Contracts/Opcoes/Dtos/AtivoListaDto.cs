using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados de um ativo retornados em uma listagem.
/// </summary>
public sealed record AtivoListaDto : LeituraDtoBase
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }
}

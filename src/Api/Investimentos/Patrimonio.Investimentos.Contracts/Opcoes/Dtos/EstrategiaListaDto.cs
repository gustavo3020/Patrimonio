using Patrimonio.Contracts.Dtos;

namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados de uma estratégia retornados em uma listagem.
/// </summary>
public sealed record EstrategiaListaDto : LeituraDtoBase
{
    public required int AtivoId { get; init; }
    public required string AtivoNome { get; init; }
    public required string Descricao { get; init; }
    public required DateOnly DataInicio { get; init; }

    // Operacional
    public required decimal PremioRecebido { get; init; }
    public required decimal PremioPago { get; init; }
    public required decimal PremioLiquido { get; init; }
    public required decimal PremioRecebidoAberto { get; init; }
    public required decimal ResultadoFechado { get; init; }
    public required int QuantidadeOperacoes { get; init; }
}

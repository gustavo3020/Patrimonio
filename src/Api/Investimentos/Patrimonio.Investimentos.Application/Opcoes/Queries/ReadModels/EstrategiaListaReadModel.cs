using Patrimonio.Application.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

/// <summary>
/// Representa os dados de uma estratégia necessários para uma listagem.
/// </summary>
public sealed record EstrategiaListaReadModel : LeituraReadModelBase
{
    // Dados próprios.
    public required DateOnly DataInicio { get; init; }
    public required string Descricao { get; init; }

    // Relacionamentos.
    public required int AtivoId { get; init; }
    public required string AtivoNome { get; init; }

    // Operacional
    public required decimal PremioRecebido { get; init; }
    public required decimal PremioPago { get; init; }
    public required decimal PremioLiquido { get; init; }
    public required decimal PremioRecebidoAberto { get; init; }
    public required decimal ResultadoFechado { get; init; }
    public required int QuantidadeOperacoes { get; init; }
}

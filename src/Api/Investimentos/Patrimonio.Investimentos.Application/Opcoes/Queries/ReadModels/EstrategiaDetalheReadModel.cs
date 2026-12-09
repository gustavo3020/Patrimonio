using Patrimonio.Application.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

/// <summary>
/// Representa os dados de uma estratégia necessários para sua visualização detalhada.
/// </summary>
public sealed record EstrategiaDetalheReadModel : LeituraReadModelBase
{
    // Dados próprios.
    public required DateOnly DataInicio { get; init; }
    public required string Descricao { get; init; }

    // Relacionamentos.
    public required int AtivoId { get; init; }
    public required string AtivoNome { get; init; }
}

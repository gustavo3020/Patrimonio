using Patrimonio.Application.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

/// <summary>
/// Representa os dados de um ativo necessários para sua visualização detalhada.
/// </summary>
public sealed record AtivoDetalheReadModel : LeituraReadModelBase
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }
}

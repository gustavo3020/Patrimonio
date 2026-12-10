using Patrimonio.Application.ReadModels;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

/// <summary>
/// Representa os dados de um ativo necessários para uma listagem.
/// </summary>
public sealed record AtivoListaReadModel : LeituraReadModelBase
{
    public required string Nome { get; init; }
    public required string Ticker { get; init; }

}

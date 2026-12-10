namespace Patrimonio.Investimentos.Application.Opcoes.Lookups.ReadModels;

/// <summary>
/// Representa os dados de referência de um ativo.
/// </summary>
public sealed record AtivoOpcaoReadModel
{
    public required int Id { get; init; }
    public required string Nome { get; init; }
}

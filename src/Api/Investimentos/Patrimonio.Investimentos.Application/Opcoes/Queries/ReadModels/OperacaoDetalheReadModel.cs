using Patrimonio.Application.ReadModels;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;

/// <summary>
/// Representa os dados de uma operação necessários para sua visualização detalhada.
/// </summary>
public sealed record OperacaoDetalheReadModel : LeituraReadModelBase
{
    // Dados próprios.
    public required DateOnly Data { get; init; }
    public required TipoOpcao TipoOpcao { get; init; }
    public required TipoNegociacao TipoNegociacao { get; init; }
    public required string Opcao { get; init; }
    public required DateOnly Vencimento { get; init; }
    public required decimal Strike { get; init; }
    public required int Quantidade { get; init; }
    public required decimal Preco { get; init; }
    public required decimal Liquidacao { get; init; }
    public required decimal Registro { get; init; }
    public required decimal Emolumentos { get; init; }
    public required decimal Corretagem { get; init; }
    public required decimal Iss { get; init; }
    public required DateOnly? Encerramento { get; init; }
    public required bool? Exercido { get; init; }

    // Relacionamentos.
    public required int EstrategiaId { get; init; }
}

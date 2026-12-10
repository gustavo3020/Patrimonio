namespace Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

/// <summary>
/// Representa os dados necessários para fechar uma operação.
/// </summary>
public sealed record OperacaoFechamentoDto
{
    public required DateOnly DataEncerramento { get; init; }
    public required bool Exercido { get; init; }
    public required decimal Preco { get; init; }
    public required decimal Liquidacao { get; init; }
    public required decimal Registro { get; init; }
    public required decimal Emolumentos { get; init; }
    public required decimal Corretagem { get; init; }
    public required decimal Iss { get; init; }
}

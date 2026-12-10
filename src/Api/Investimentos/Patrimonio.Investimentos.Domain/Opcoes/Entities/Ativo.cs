using Patrimonio.Domain.Entities;
using Patrimonio.Domain.ValueObjects;

namespace Patrimonio.Investimentos.Domain.Opcoes.Entities;

/// <summary>
/// Representa um ativo financeiro, como uma ação, utilizado para registrar investimentos em renda variável.
/// </summary>
public sealed class Ativo : EntidadeBase
{
    private Ativo(
        Nome nome,
        Descricao ticker)
    {
        Nome = nome;
        Ticker = ticker;
    }

    private Ativo()
    {
    }

    public Nome Nome { get; private set; }
    public Descricao Ticker { get; private set; }

    /// <summary>
    /// Cria uma nova instância de Ativo com os dados fornecidos.
    /// </summary>
    /// <param name="nome">O nome do ativo.</param>
    /// <param name="ticker">O ticker do ativo.</param>
    /// <returns>A nova instância de Ativo.</returns>
    public static Ativo Criar(
        Nome nome,
        Descricao ticker)
    {
        return new Ativo(nome, ticker);
    }

    /// <summary>
    /// Altera os dados do ativo com os novos valores fornecidos.
    /// </summary>
    /// <param name="nome">O novo nome do ativo.</param>
    /// <param name="ticker">O novo ticker do ativo.</param>
    public void Alterar(
        Nome nome,
        Descricao ticker)
    {
        Nome = nome;
        Ticker = ticker;
    }
}

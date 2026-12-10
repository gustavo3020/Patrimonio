using Patrimonio.Domain.Entities;
using Patrimonio.Domain.ValueObjects;

namespace Patrimonio.Investimentos.Domain.Opcoes.Entities;

/// <summary>
/// Representa uma estratégia de opções de um ativo.
/// </summary>
public sealed class Estrategia : EntidadeBase
{
    private Estrategia(
        int ativoId,
        Descricao descricao,
        DateOnly dataInicio)
    {
        AtivoId = ativoId;
        Descricao = descricao;
        DataInicio = dataInicio;
    }

    private Estrategia()
    {
    }

    public int AtivoId { get; private set; }
    public Descricao Descricao { get; private set; }
    public DateOnly DataInicio { get; private set; }

    /// <summary>
    /// Cria uma nova instância de Estrategia com os dados fornecidos.
    /// </summary>
    /// <param name="ativoId">O ID do ativo.</param>
    /// <param name="dataInicio">A data de início.</param>
    /// <returns>A instância de Estrategia criada.</returns>
    public static Estrategia Criar(
        int ativoId,
        Descricao descricao,
        DateOnly dataInicio)
    {
        return new Estrategia(ativoId, descricao, dataInicio);
    }

    /// <summary>
    /// Altera os dados da estratégia com os novos valores fornecidos.
    /// </summary>
    /// <param name="ativoId">O ID do ativo.</param>
    /// <param name="descricao">A descrição da estratégia.</param>
    /// <param name="dataInicio">A data de início.</param>
    public void Alterar(
        int ativoId,
        Descricao descricao,
        DateOnly dataInicio)
    {
        AtivoId = ativoId;
        Descricao = descricao;
        DataInicio = dataInicio;
    }
}

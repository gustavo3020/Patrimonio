using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Application.Opcoes.Mappers;

/// <summary>
/// Realiza o mapeamento de ativos para seus respectivos DTOs.
/// </summary>
internal static class AtivoMapper
{
    public static AtivoListaDto Mapear(AtivoListaReadModel ativo)
    {
        return new AtivoListaDto
        {
            Id = ativo.Id,
            Nome = ativo.Nome,
            Ticker = ativo.Ticker,
            DataCriacao = ativo.DataCriacao,
            DataAlteracao = ativo.DataAlteracao
        };
    }

    public static AtivoDetalheDto Mapear(AtivoDetalheReadModel ativo)
    {
        return new AtivoDetalheDto
        {
            Id = ativo.Id,
            Nome = ativo.Nome,
            Ticker = ativo.Ticker,
            DataCriacao = ativo.DataCriacao,
            DataAlteracao = ativo.DataAlteracao
        };
    }
}

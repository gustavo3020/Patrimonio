using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Investimentos.Application.Opcoes.Mappers;

/// <summary>
/// Realiza o mapeamento de estratégias para seus respectivos DTOs.
/// </summary>
internal static class EstrategiaMapper
{
    public static EstrategiaListaDto Mapear(EstrategiaListaReadModel estrategia)
    {
        return new EstrategiaListaDto
        {
            Id = estrategia.Id,
            AtivoId = estrategia.AtivoId,
            AtivoNome = estrategia.AtivoNome,
            Descricao = estrategia.Descricao,
            DataInicio = estrategia.DataInicio,
            PremioRecebido = estrategia.PremioRecebido,
            PremioPago = estrategia.PremioPago,
            PremioLiquido = estrategia.PremioLiquido,
            PremioRecebidoAberto = estrategia.PremioRecebidoAberto,
            ResultadoFechado = estrategia.ResultadoFechado,
            QuantidadeOperacoes = estrategia.QuantidadeOperacoes,
            DataCriacao = estrategia.DataCriacao,
            DataAlteracao = estrategia.DataAlteracao
        };
    }

    public static EstrategiaDetalheDto Mapear(EstrategiaDetalheReadModel estrategia)
    {
        return new EstrategiaDetalheDto
        {
            Id = estrategia.Id,
            AtivoId = estrategia.AtivoId,
            AtivoNome = estrategia.AtivoNome,
            Descricao = estrategia.Descricao,
            DataInicio = estrategia.DataInicio,
            DataCriacao = estrategia.DataCriacao,
            DataAlteracao = estrategia.DataAlteracao
        };
    }
}

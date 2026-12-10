using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Infrastructure.Persistence;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Queries;

/// <summary>
/// Implementa as operações de leitura de estrategias.
/// </summary>
internal sealed class EstrategiaQueryRepository(InvestimentosDbContext context) : IEstrategiaQueryRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<EstrategiaListaReadModel>> ListarAsync(
        CancellationToken cancellationToken)
    {
        return await (
            from estrategia in context.Estrategias

            join ativo in context.Ativos
                on estrategia.AtivoId equals ativo.Id

            select new EstrategiaListaReadModel
            {
                Id = estrategia.Id,

                AtivoId = estrategia.AtivoId,

                AtivoNome = ativo.Ticker.Valor,

                Descricao = estrategia.Descricao.Valor,

                DataInicio = estrategia.DataInicio,

                PremioRecebido = context.Operacoes
                    .Where(o =>
                        o.EstrategiaId == estrategia.Id &&
                        o.TipoNegociacao == TipoNegociacao.Venda)
                    .Select(o =>
                        (decimal?)(
                            (o.Preco.Valor * o.Quantidade)
                            - o.Liquidacao.Valor
                            - o.Registro.Valor
                            - o.Emolumentos.Valor
                            - o.Corretagem.Valor
                            - o.Iss.Valor))
                    .Sum() ?? 0m,

                PremioPago = context.Operacoes
                    .Where(o =>
                        o.EstrategiaId == estrategia.Id &&
                        o.TipoNegociacao == TipoNegociacao.Compra)
                    .Select(o =>
                        (decimal?)(
                            (o.Preco.Valor * o.Quantidade)
                            + o.Liquidacao.Valor
                            + o.Registro.Valor
                            + o.Emolumentos.Valor
                            + o.Corretagem.Valor
                            + o.Iss.Valor))
                    .Sum() ?? 0m,

                PremioLiquido =
                    (
                        context.Operacoes
                            .Where(o =>
                                o.EstrategiaId == estrategia.Id &&
                                o.TipoNegociacao == TipoNegociacao.Venda)
                            .Select(o =>
                                (decimal?)(
                                    (o.Preco.Valor * o.Quantidade)
                                    - o.Liquidacao.Valor
                                    - o.Registro.Valor
                                    - o.Emolumentos.Valor
                                    - o.Corretagem.Valor
                                    - o.Iss.Valor))
                            .Sum() ?? 0m
                    )
                    -
                    (
                        context.Operacoes
                            .Where(o =>
                                o.EstrategiaId == estrategia.Id &&
                                o.TipoNegociacao == TipoNegociacao.Compra)
                            .Select(o =>
                                (decimal?)(
                                    (o.Preco.Valor * o.Quantidade)
                                    + o.Liquidacao.Valor
                                    + o.Registro.Valor
                                    + o.Emolumentos.Valor
                                    + o.Corretagem.Valor
                                    + o.Iss.Valor))
                            .Sum() ?? 0m
                    ),

                PremioRecebidoAberto = context.Operacoes
                    .Where(o =>
                        o.EstrategiaId == estrategia.Id &&
                        o.TipoNegociacao == TipoNegociacao.Venda &&
                        o.Encerramento == null)
                    .Select(o =>
                        (decimal?)(
                            (o.Preco.Valor * o.Quantidade)
                            - o.Liquidacao.Valor
                            - o.Registro.Valor
                            - o.Emolumentos.Valor
                            - o.Corretagem.Valor
                            - o.Iss.Valor))
                    .Sum() ?? 0m,

                ResultadoFechado = context.Operacoes
                    .Where(o =>
                        o.EstrategiaId == estrategia.Id &&
                        o.Encerramento != null)
                    .Select(o =>
                        (decimal?)(
                            o.TipoNegociacao == TipoNegociacao.Venda
                                ? (
                                    (o.Preco.Valor * o.Quantidade)
                                    - o.Liquidacao.Valor
                                    - o.Registro.Valor
                                    - o.Emolumentos.Valor
                                    - o.Corretagem.Valor
                                    - o.Iss.Valor
                                )
                                : -(
                                    (o.Preco.Valor * o.Quantidade)
                                    + o.Liquidacao.Valor
                                    + o.Registro.Valor
                                    + o.Emolumentos.Valor
                                    + o.Corretagem.Valor
                                    + o.Iss.Valor
                                )))
                    .Sum() ?? 0m,

                QuantidadeOperacoes = context.Operacoes
                    .Count(o => o.EstrategiaId == estrategia.Id),

                DataCriacao = estrategia.DataCriacao,

                DataAlteracao = estrategia.DataAlteracao
            })
            .AsNoTracking()
            .OrderByDescending(x => x.DataInicio)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<EstrategiaDetalheReadModel?> ObterPorIdAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        return await (
            from estrategia in context.Estrategias
            join ativo in context.Ativos
                on estrategia.AtivoId equals ativo.Id
            where estrategia.Id == estrategiaId
            select new EstrategiaDetalheReadModel
            {
                Id = estrategia.Id,
                AtivoId = estrategia.AtivoId,
                AtivoNome = ativo.Nome.Valor,
                Descricao = estrategia.Descricao.Valor,
                DataInicio = estrategia.DataInicio,
                DataCriacao = estrategia.DataCriacao,
                DataAlteracao = estrategia.DataAlteracao
            })
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);
    }
}

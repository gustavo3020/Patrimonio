using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Infrastructure.Persistence;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Queries;

/// <summary>
/// Implementa as operações de leitura de operações.
/// </summary>
internal sealed class OperacaoQueryRepository(InvestimentosDbContext context) : IOperacaoQueryRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<OperacaoListaReadModel>> ListarAsync(
        int? estrategiaId,
        CancellationToken cancellationToken)
    {
        var query = context.Operacoes
            .AsNoTracking();

        if (estrategiaId.HasValue)
        {
            query = query.Where(o => o.EstrategiaId == estrategiaId.Value);
        }

        return await query
            .Select(o => new OperacaoListaReadModel
            {
                Id = o.Id,
                Data = o.Data,
                TipoOpcao = o.TipoOpcao,
                TipoNegociacao = o.TipoNegociacao,
                Opcao = o.Opcao,
                Vencimento = o.Vencimento,
                Strike = o.Strike.Valor,
                Quantidade = o.Quantidade,
                Preco = o.Preco.Valor,
                ValorBruto =
                    o.TipoNegociacao == TipoNegociacao.Venda
                        ? (o.Preco.Valor * o.Quantidade)
                        : -(o.Preco.Valor * o.Quantidade),
                Liquidacao = o.Liquidacao.Valor,
                Registro = o.Registro.Valor,
                Emolumentos = o.Emolumentos.Valor,
                Corretagem = o.Corretagem.Valor,
                Iss = o.Iss.Valor,
                ValorLiquido =
                    o.TipoNegociacao == TipoNegociacao.Venda
                        ? (
                            (o.Preco.Valor * o.Quantidade)
                            - o.Liquidacao.Valor
                            - o.Registro.Valor
                            - o.Emolumentos.Valor
                            - o.Corretagem.Valor
                            - o.Iss.Valor
                        )
                        : (
                            -(o.Preco.Valor * o.Quantidade)
                            - o.Liquidacao.Valor
                            - o.Registro.Valor
                            - o.Emolumentos.Valor
                            - o.Corretagem.Valor
                            - o.Iss.Valor
                        ),
                Encerramento = o.Encerramento,
                Exercido = o.Exercido,
                DataCriacao = o.DataCriacao,
                DataAlteracao = o.DataAlteracao
            })
            .OrderByDescending(o => o.Data)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<OperacaoDetalheReadModel?> ObterPorIdAsync(int operacaoId, CancellationToken cancellationToken)
    {
        return await context.Operacoes
            .AsNoTracking()
            .Select(o => new OperacaoDetalheReadModel
            {
                Id = o.Id,
                Data = o.Data,
                TipoOpcao = o.TipoOpcao,
                TipoNegociacao = o.TipoNegociacao,
                Opcao = o.Opcao,
                Vencimento = o.Vencimento,
                Strike = o.Strike.Valor,
                Quantidade = o.Quantidade,
                Preco = o.Preco.Valor,
                Liquidacao = o.Liquidacao.Valor,
                Registro = o.Registro.Valor,
                Emolumentos = o.Emolumentos.Valor,
                Corretagem = o.Corretagem.Valor,
                Iss = o.Iss.Valor,
                Encerramento = o.Encerramento,
                Exercido = o.Exercido,
                EstrategiaId = o.EstrategiaId,
                DataCriacao = o.DataCriacao,
                DataAlteracao = o.DataAlteracao
            })
            .SingleOrDefaultAsync(o => o.Id == operacaoId, cancellationToken);
    }
}

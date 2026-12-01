using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Infrastructure.Persistence;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Queries;

/// <summary>
/// Implementa as operações de leitura de estrategias.
/// </summary>
internal sealed class EstrategiaQueryRepository(InvestimentosDbContext context) : IEstrategiaQueryRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<EstrategiaListaReadModel>> ListarAsync(CancellationToken cancellationToken)
    {
        return await (
            from estrategia in context.Estrategias
            join ativo in context.Ativos
                on estrategia.AtivoId equals ativo.Id
            select new EstrategiaListaReadModel
            {
                Id = estrategia.Id,
                AtivoId = estrategia.AtivoId,
                AtivoNome = ativo.Nome.Valor,
                DataInicio = estrategia.DataInicio,
                DataCriacao = estrategia.DataCriacao,
                DataAlteracao = estrategia.DataAlteracao
            })
            .AsNoTracking()
            .OrderByDescending(f => f.DataInicio)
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
                DataInicio = estrategia.DataInicio,
                DataCriacao = estrategia.DataCriacao,
                DataAlteracao = estrategia.DataAlteracao
            })
            .AsNoTracking()
            .SingleOrDefaultAsync(cancellationToken);
    }
}

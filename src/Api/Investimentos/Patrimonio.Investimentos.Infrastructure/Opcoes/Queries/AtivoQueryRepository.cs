using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Application.Opcoes.Queries.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Queries.ReadModels;
using Patrimonio.Investimentos.Infrastructure.Persistence;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Queries;

/// <summary>
/// Implementa as operações de leitura de ativos.
/// </summary>
internal sealed class AtivoQueryRepository(InvestimentosDbContext context) : IAtivoQueryRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<AtivoListaReadModel>> ListarAsync(CancellationToken cancellationToken)
    {
        return await context.Ativos
            .AsNoTracking()
            .Select(a => new AtivoListaReadModel
            {
                Id = a.Id,
                Nome = a.Nome.Valor,
                Ticker = a.Ticker.Valor,
                DataCriacao = a.DataCriacao,
                DataAlteracao = a.DataAlteracao
            })
            .OrderBy(a => a.Nome)
            .ToListAsync(cancellationToken);
    }

    /// <inheritdoc/>
    public async Task<AtivoDetalheReadModel?> ObterPorIdAsync(int ativoId, CancellationToken cancellationToken)
    {
        return await context.Ativos
            .AsNoTracking()
            .Select(a => new AtivoDetalheReadModel
            {
                Id = a.Id,
                Nome = a.Nome.Valor,
                Ticker = a.Ticker.Valor,
                DataCriacao = a.DataCriacao,
                DataAlteracao = a.DataAlteracao
            })
            .SingleOrDefaultAsync(a => a.Id == ativoId, cancellationToken);
    }
}

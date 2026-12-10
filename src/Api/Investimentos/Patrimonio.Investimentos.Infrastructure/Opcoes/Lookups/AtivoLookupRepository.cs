using Microsoft.EntityFrameworkCore;
using Patrimonio.Investimentos.Application.Opcoes.Lookups.Abstractions;
using Patrimonio.Investimentos.Application.Opcoes.Lookups.ReadModels;
using Patrimonio.Investimentos.Infrastructure.Persistence;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Lookups;

/// <summary>
/// Implementa as operações de consulta de referência de ativos.
/// </summary>
internal sealed class AtivoLookupRepository(
    InvestimentosDbContext context) : IAtivoLookupRepository
{
    /// <inheritdoc/>
    public async Task<IReadOnlyCollection<AtivoOpcaoReadModel>> ListarOpcoesAsync(
        CancellationToken cancellationToken)
    {
        return await context.Ativos
            .AsNoTracking()
            .OrderBy(a => a.Ticker.Valor)
            .Select(a => new AtivoOpcaoReadModel
            {
                Id = a.Id,
                Nome = a.Ticker.Valor
            })
            .ToListAsync(cancellationToken);
    }
}

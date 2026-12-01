using Patrimonio.Financas.Application.Movimentacoes.Commands.Abstractions;
using Patrimonio.Financas.Domain.Movimentacoes.Entities;
using Patrimonio.Financas.Infrastructure.Persistence;
using Patrimonio.Infrastructure.Commands;

namespace Patrimonio.Financas.Infrastructure.Movimentacoes.Commands;

/// <summary>
/// Implementa as operações de persistência de comandos para movimentações.
/// </summary>
internal sealed class MovimentacaoCommandRepository(FinancasDbContext context)
    : CommandRepository<Movimentacao>(context), IMovimentacaoCommandRepository
{
}

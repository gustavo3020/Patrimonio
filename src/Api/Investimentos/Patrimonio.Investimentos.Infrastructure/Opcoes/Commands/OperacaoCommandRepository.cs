using Patrimonio.Infrastructure.Commands;
using Patrimonio.Investimentos.Application.Opcoes.Commands.Abstractions;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;
using Patrimonio.Investimentos.Infrastructure.Persistence;

namespace Patrimonio.Investimentos.Infrastructure.Opcoes.Commands;

/// <summary>
/// Implementa as operações de persistência de comandos para operações.
/// </summary>
internal sealed class OperacaoCommandRepository(InvestimentosDbContext context)
    : CommandRepository<Operacao>(context), IOperacaoCommandRepository
{
}

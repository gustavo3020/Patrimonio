using Patrimonio.Application.Abstractions;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Investimentos.Application.Opcoes.Commands.Abstractions;

/// <summary>
/// Define as operações de persistência necessárias aos comandos de operações.
/// </summary>
public interface IOperacaoCommandRepository : ICommandRepository<Operacao>
{
}

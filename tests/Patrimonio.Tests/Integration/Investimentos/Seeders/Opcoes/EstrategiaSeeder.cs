using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;

namespace Patrimonio.Tests.Integration.Investimentos.Seeders.Opcoes;

/// <summary>
/// Fornece os dados base de estratégias necessários aos testes de integração.
/// </summary>
internal sealed class EstrategiaSeeder(
    IEstrategiaCommandService commandService,
    IEstrategiaQueryService queryService)
{
    public async Task SeedAsync(BaseData data)
    {
        EstrategiaDetalheDto estrategia;

        try
        {
            estrategia = await queryService.ObterPorIdAsync(1, TestContext.Current.CancellationToken);
        }
        catch (RecursoNaoEncontradoException)
        {
            var estrategiaDto = Criar(data.Ativo.Id);

            estrategia = await commandService.CriarAsync(estrategiaDto, TestContext.Current.CancellationToken);
        }

        data.Estrategia = estrategia;
    }

    private static EstrategiaCriacaoDto Criar(int ativoId)
    {
        return new EstrategiaCriacaoDto
        {
            AtivoId = ativoId,
            Descricao = "Estratégia de Teste",
            DataInicio = new DateOnly(2026, 12, 15)
        };
    }
}

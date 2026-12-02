using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;

namespace Patrimonio.Tests.Integration.Investimentos.Seeders.Opcoes;

/// <summary>
/// Fornece os dados base de ativos necessários aos testes de integração.
/// </summary>
internal sealed class AtivoSeeder(
    IAtivoCommandService commandService,
    IAtivoQueryService queryService)
{
    public async Task SeedAsync(BaseData data)
    {
        AtivoDetalheDto ativo;

        try
        {
            ativo = await queryService.ObterPorIdAsync(1, TestContext.Current.CancellationToken);
        }
        catch (RecursoNaoEncontradoException)
        {
            var ativoDto = Criar();

            ativo = await commandService.CriarAsync(ativoDto, TestContext.Current.CancellationToken);
        }

        data.Ativo = ativo;
    }

    private static AtivoCriacaoDto Criar()
    {
        return new AtivoCriacaoDto
        {
            Nome = "Ativo de teste",
            Ticker = "TEST3"
        };
    }
}

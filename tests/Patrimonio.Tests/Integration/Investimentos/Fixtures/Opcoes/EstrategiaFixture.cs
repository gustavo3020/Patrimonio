using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;

namespace Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;

internal static class EstrategiaFixture
{
    public static async Task<EstrategiaDetalheDto> CriarAsync(IntegrationTestFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();

        var dto = EstrategiaDtoBuilder.Criar(factory.BaseData.Ativo.Id);

        return await command.CriarAsync(dto, TestContext.Current.CancellationToken);
    }
}

using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;

namespace Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;

internal static class OperacaoFixture
{
    public static async Task<OperacaoDetalheDto> CriarAsync(IntegrationTestFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();

        var dto = OperacaoDtoBuilder.Criar(factory.BaseData.Estrategia.Id);

        return await command.CriarAsync(dto, TestContext.Current.CancellationToken);
    }
}

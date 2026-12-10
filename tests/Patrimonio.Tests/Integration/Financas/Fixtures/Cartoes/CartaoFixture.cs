using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Financas.Contracts.Cartoes.Dtos;
using Patrimonio.Financas.Contracts.Cartoes.Services;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Financas.Builders.Cartoes;

namespace Patrimonio.Tests.Integration.Financas.Fixtures.Cartoes;

internal static class CartaoFixture
{
    public static async Task<CartaoDetalheDto> CriarAsync(IntegrationTestFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<ICartaoCommandService>();
        var dto = CartaoDtoBuilder.Criar(factory.BaseData.Instituicao.Id);

        return await command.CriarAsync(dto, TestContext.Current.CancellationToken);
    }
}

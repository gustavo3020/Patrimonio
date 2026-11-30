using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Financas.Contracts.Movimentacoes.Dtos;
using Patrimonio.Financas.Contracts.Movimentacoes.Services;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Financas.Builders.Movimentacoes;

namespace Patrimonio.Tests.Integration.Financas.Fixtures.Movimentacoes;

internal static class MovimentacaoFixture
{
    public static async Task<MovimentacaoDetalheDto> CriarAsync(IntegrationTestFactory factory)
    {
        using var scope = factory.Services.CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IMovimentacaoCommandService>();
        var dto = MovimentacaoDtoBuilder.Criar(
            factory.BaseData.Categoria.Id,
            factory.BaseData.Conta.Id);

        return await command.CriarAsync(dto, TestContext.Current.CancellationToken);
    }
}

using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class EstrategiaQueryServiceTests(IntegrationTestFactory factory) : IntegrationTestBase(factory)
{
    // ============================================================================
    // ListarAsync
    // ============================================================================

    [Fact]
    public async Task ListarAsync_DeveRetornarEstrategiasDoAtivoBase_QuandoAtivoTemEstrategias()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IEstrategiaQueryService>();

        var estrategias = await query.ListarAsync(TestContext.Current.CancellationToken);

        estrategias.Should().NotBeNull();
        estrategias.Should().Contain(c => c.Id == Factory.BaseData.Estrategia.Id);
    }

    // ============================================================================
    // ObterPorIdAsync
    // ============================================================================

    [Fact]
    public async Task ObterPorIdAsync_DeveObterEstrategiaPorId_QuandoEstrategiaExiste()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IEstrategiaQueryService>();
        var estrategiaEsperada = Factory.BaseData.Estrategia;

        var estrategia = await query.ObterPorIdAsync(
            estrategiaEsperada.Id,
            TestContext.Current.CancellationToken);

        estrategia.Should().NotBeNull();
        estrategia.Id.Should().Be(estrategiaEsperada.Id);
        estrategia.DataInicio.Should().Be(estrategiaEsperada.DataInicio);
    }

    [Fact]
    public async Task ObterPorIdAsync_DeveLancarExcecao_QuandoEstrategiaInexistente()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IEstrategiaQueryService>();

        var acao = () => query.ObterPorIdAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

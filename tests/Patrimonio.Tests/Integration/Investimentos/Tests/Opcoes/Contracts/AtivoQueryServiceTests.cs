using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class AtivoQueryServiceTests(IntegrationTestFactory factory) : IntegrationTestBase(factory)
{
    // ============================================================================
    // ListarAsync
    // ============================================================================

    [Fact]
    public async Task ListarAsync_DeveListarAtivos_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IAtivoQueryService>();

        var ativos = await query.ListarAsync(TestContext.Current.CancellationToken);

        ativos.Should().NotBeNull();
        ativos.Should().Contain(c => c.Id == Factory.BaseData.Ativo.Id);
    }

    // ============================================================================
    // ObterPorIdAsync
    // ============================================================================

    [Fact]
    public async Task ObterPorIdAsync_DeveObterAtivoPorId_QuandoAtivoExiste()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IAtivoQueryService>();
        var ativoEsperado = Factory.BaseData.Ativo;

        var ativo = await query.ObterPorIdAsync(
            ativoEsperado.Id,
            TestContext.Current.CancellationToken);

        ativo.Should().NotBeNull();
        ativo.Id.Should().Be(ativoEsperado.Id);
        ativo.Nome.Should().Be(ativoEsperado.Nome);
    }

    [Fact]
    public async Task ObterPorIdAsync_DeveLancarExcecao_QuandoAtivoInexistente()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IAtivoQueryService>();

        var acao = () => query.ObterPorIdAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class EstrategiaCommandServiceTests(IntegrationTestFactory factory)
    : IntegrationTestBase(factory)
{
    // ============================================================================
    // CriarAsync
    // ============================================================================

    [Fact]
    public async Task CriarAsync_DeveCriarEstrategia_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();
        var dto = EstrategiaDtoBuilder.Criar(Factory.BaseData.Ativo.Id);

        var estrategia = await command.CriarAsync(dto, TestContext.Current.CancellationToken);

        estrategia.Should().NotBeNull();
        estrategia.DataInicio.Should().Be(dto.DataInicio);
        estrategia.AtivoId.Should().Be(dto.AtivoId);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarExcecao_QuandoAtivoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();
        var dto = EstrategiaDtoBuilder.Criar(int.MaxValue);

        var acao = () => command.CriarAsync(dto, TestContext.Current.CancellationToken);
        await acao.Should().ThrowAsync<ConflitoException>();
    }

    // ============================================================================
    // AlterarAsync
    // ============================================================================

    [Fact]
    public async Task AlterarAsync_DeveAlterarEstrategia_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IEstrategiaQueryService>();
        var dto = EstrategiaDtoBuilder.Alterar(Factory.BaseData.Ativo.Id);

        var estrategia = await EstrategiaFixture.CriarAsync(Factory);

        await command.AlterarAsync(estrategia.Id, dto, TestContext.Current.CancellationToken);

        var alterado = await query.ObterPorIdAsync(estrategia.Id, TestContext.Current.CancellationToken);

        alterado.Should().NotBeNull();
        estrategia.DataInicio.Should().Be(dto.DataInicio);
        estrategia.AtivoId.Should().Be(dto.AtivoId);
    }

    [Fact]
    public async Task AlterarAsync_DeveLancarExcecao_QuandoEstrategiaInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();

        var acao = () => command.AlterarAsync(
            int.MaxValue,
            EstrategiaDtoBuilder.Alterar(Factory.BaseData.Ativo.Id),
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    // ============================================================================
    // ExcluirAsync
    // ============================================================================

    [Fact]
    public async Task ExcluirAsync_DeveExcluirEstrategia_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IEstrategiaQueryService>();

        var estrategia = await EstrategiaFixture.CriarAsync(Factory);

        await command.ExcluirAsync(estrategia.Id, TestContext.Current.CancellationToken);

        var acao = () => query.ObterPorIdAsync(estrategia.Id, TestContext.Current.CancellationToken);
        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarExcecao_QuandoEstrategiaBase()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();

        var acao = () => command.ExcluirAsync(
            Factory.BaseData.Estrategia.Id,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<ConflitoException>();
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarExcecao_QuandoEstrategiaInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IEstrategiaCommandService>();

        var acao = () => command.ExcluirAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

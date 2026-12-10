using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class AtivoCommandServiceTests(IntegrationTestFactory factory)
    : IntegrationTestBase(factory)
{
    // ============================================================================
    // CriarAsync
    // ============================================================================

    [Fact]
    public async Task CriarAsync_DeveCriarAtivo_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();
        var dto = AtivoDtoBuilder.Criar();

        var ativo = await command.CriarAsync(dto, TestContext.Current.CancellationToken);

        ativo.Should().NotBeNull();
        ativo.Nome.Should().NotBeNullOrWhiteSpace();
        ativo.Id.Should().BeGreaterThan(0);
        ativo.Nome.Should().Be(dto.Nome);
        ativo.Ticker.Should().Be(dto.Ticker);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarExcecao_QuandoDuplicarNome()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();
        var dto = AtivoDtoBuilder.Criar();

        await command.CriarAsync(dto, TestContext.Current.CancellationToken);

        var acao = () => command.CriarAsync(dto, TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<ConflitoException>();
    }

    // ============================================================================
    // AlterarAsync
    // ============================================================================

    [Fact]
    public async Task AlterarAsync_DeveAlterarAtivo_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IAtivoQueryService>();
        var dto = AtivoDtoBuilder.Alterar();

        var ativo = await AtivoFixture.CriarAsync(Factory);

        await command.AlterarAsync(ativo.Id, dto, TestContext.Current.CancellationToken);

        var alterado = await query.ObterPorIdAsync(ativo.Id, TestContext.Current.CancellationToken);

        alterado.Should().NotBeNull();
        alterado.Nome.Should().Be(dto.Nome);
        alterado.Ticker.Should().Be(dto.Ticker);
    }

    [Fact]
    public async Task AlterarAsync_DeveLancarExcecao_QuandoDuplicarNome()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();
        var dto = AtivoDtoBuilder.Alterar(nome: Factory.BaseData.Ativo.Nome);

        var ativo = await AtivoFixture.CriarAsync(Factory);

        var acao = () => command.AlterarAsync(
            ativo.Id,
            dto,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<ConflitoException>();
    }

    [Fact]
    public async Task AlterarAsync_DeveLancarExcecao_QuandoAtivoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();

        var acao = () => command.AlterarAsync(
            int.MaxValue,
            AtivoDtoBuilder.Alterar(),
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    // ============================================================================
    // ExcluirAsync
    // ============================================================================

    [Fact]
    public async Task ExcluirAsync_DeveExcluirAtivo_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IAtivoQueryService>();

        var ativo = await AtivoFixture.CriarAsync(Factory);

        await command.ExcluirAsync(ativo.Id, TestContext.Current.CancellationToken);

        var acao = () => query.ObterPorIdAsync(ativo.Id, TestContext.Current.CancellationToken);
        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarExcecao_QuandoAtivoBase()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();

        var acao = () => command.ExcluirAsync(Factory.BaseData.Ativo.Id, TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<ConflitoException>();
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarExcecao_QuandoAtivoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IAtivoCommandService>();

        var acao = () => command.ExcluirAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

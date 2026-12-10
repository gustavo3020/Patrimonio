using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class OperacaoCommandServiceTests(IntegrationTestFactory factory)
    : IntegrationTestBase(factory)
{
    // ============================================================================
    // CriarAsync
    // ============================================================================

    [Fact]
    public async Task CriarAsync_DeveCriarOperacao_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var dto = OperacaoDtoBuilder.Criar(Factory.BaseData.Estrategia.Id);

        var operacao = await command.CriarAsync(dto, TestContext.Current.CancellationToken);

        operacao.Should().NotBeNull();
        operacao.Id.Should().BeGreaterThan(0);
        operacao.Data.Should().Be(dto.Data);
        operacao.TipoOpcao.Should().Be(dto.TipoOpcao);
        operacao.TipoNegociacao.Should().Be(dto.TipoNegociacao);
        operacao.Opcao.Should().Be(dto.Opcao);
        operacao.Vencimento.Should().Be(dto.Vencimento);
        operacao.Strike.Should().Be(dto.Strike);
        operacao.Quantidade.Should().Be(dto.Quantidade);
        operacao.Preco.Should().Be(dto.Preco);
        operacao.Liquidacao.Should().Be(dto.Liquidacao);
        operacao.Registro.Should().Be(dto.Registro);
        operacao.Emolumentos.Should().Be(dto.Emolumentos);
        operacao.Corretagem.Should().Be(dto.Corretagem);
        operacao.Iss.Should().Be(dto.Iss);
        operacao.Encerramento.Should().BeNull();
        operacao.Exercido.Should().BeNull();
        operacao.EstrategiaId.Should().Be(dto.EstrategiaId);
    }

    [Fact]
    public async Task CriarAsync_DeveLancarExcecao_QuandoEstrategiaInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var dto = OperacaoDtoBuilder.Criar(int.MaxValue);

        var acao = () => command.CriarAsync(dto, TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<ConflitoException>();
    }

    // ============================================================================
    // AlterarAsync
    // ============================================================================

    [Fact]
    public async Task AlterarAsync_DeveAlterarOperacao_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();

        var operacao = await OperacaoFixture.CriarAsync(Factory);
        var dto = OperacaoDtoBuilder.Alterar();

        await command.AlterarAsync(operacao.Id, dto, TestContext.Current.CancellationToken);

        var alterado = await query.ObterPorIdAsync(operacao.Id, TestContext.Current.CancellationToken);

        alterado.Should().NotBeNull();
        alterado.Data.Should().Be(dto.Data);
        alterado.TipoOpcao.Should().Be(dto.TipoOpcao);
        alterado.TipoNegociacao.Should().Be(dto.TipoNegociacao);
        alterado.Opcao.Should().Be(dto.Opcao);
        alterado.Vencimento.Should().Be(dto.Vencimento);
        alterado.Strike.Should().Be(dto.Strike);
        alterado.Quantidade.Should().Be(dto.Quantidade);
        alterado.Preco.Should().Be(dto.Preco);
        alterado.Liquidacao.Should().Be(dto.Liquidacao);
        alterado.Registro.Should().Be(dto.Registro);
        alterado.Emolumentos.Should().Be(dto.Emolumentos);
        alterado.Corretagem.Should().Be(dto.Corretagem);
        alterado.Iss.Should().Be(dto.Iss);
        alterado.Encerramento.Should().Be(new DateOnly(2026, 12, 15));
        alterado.Exercido.Should().Be(false);
    }

    [Fact]
    public async Task AlterarAsync_DeveLancarExcecao_QuandoOperacaoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var dto = OperacaoDtoBuilder.Alterar();

        var acao = () => command.AlterarAsync(
            int.MaxValue,
            dto,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    // ============================================================================
    // ExcluirAsync
    // ============================================================================

    [Fact]
    public async Task ExcluirAsync_DeveExcluirOperacao_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();
        var dto = OperacaoDtoBuilder.Criar(Factory.BaseData.Estrategia.Id);

        var operacao = await command.CriarAsync(dto, TestContext.Current.CancellationToken);

        await command.ExcluirAsync(operacao.Id, TestContext.Current.CancellationToken);

        var acao = () => query.ObterPorIdAsync(operacao.Id, TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    [Fact]
    public async Task ExcluirAsync_DeveLancarExcecao_QuandoOperacaoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();

        var acao = () => command.ExcluirAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }

    // ============================================================================
    // FecharAsync
    // ============================================================================

    [Fact]
    public async Task FecharAsync_DeveFecharOperacao_QuandoDadosValidos()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();

        var operacao = await OperacaoFixture.CriarAsync(Factory);
        var dto = OperacaoDtoBuilder.Fechar();

        var fechado = await command.FecharAsync(operacao.Id, dto, TestContext.Current.CancellationToken);

        fechado.Should().NotBeNull();
        fechado.Preco.Should().Be(dto.Preco);
        fechado.Liquidacao.Should().Be(dto.Liquidacao);
        fechado.Registro.Should().Be(dto.Registro);
        fechado.Emolumentos.Should().Be(dto.Emolumentos);
        fechado.Corretagem.Should().Be(dto.Corretagem);
        fechado.Iss.Should().Be(dto.Iss);
        fechado.Encerramento.Should().Be(dto.DataEncerramento);
        fechado.Exercido.Should().Be(dto.Exercido);
    }

    [Fact]
    public async Task FecharAsync_DeveLancarExcecao_QuandoOperacaoInexistente()
    {
        using var scope = CreateScope();
        var command = scope.ServiceProvider.GetRequiredService<IOperacaoCommandService>();
        var dto = OperacaoDtoBuilder.Fechar();

        var acao = () => command.FecharAsync(
            int.MaxValue,
            dto,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

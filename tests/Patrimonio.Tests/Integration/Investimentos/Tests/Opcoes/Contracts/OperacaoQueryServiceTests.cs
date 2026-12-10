using FluentAssertions;
using Microsoft.Extensions.DependencyInjection;
using Patrimonio.Domain.Exceptions;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Contracts;

public sealed class OperacaoQueryServiceTests(IntegrationTestFactory factory) : IntegrationTestBase(factory)
{
    // ============================================================================
    // ListarAsync
    // ============================================================================

    [Fact]
    public async Task ListarAsync_DeveRetornarOperacoesDaEstrategiaBase_QuandoEstrategiaTemOperacoes()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();

        var operacoes = await query.ListarAsync(
            Factory.BaseData.Estrategia.Id,
            TestContext.Current.CancellationToken);

        operacoes.Should().NotBeNull();
        operacoes.Should().Contain(c => c.Id == Factory.BaseData.Operacao.Id);
    }

    [Fact]
    public async Task ListarAsync_DeveRetornarListaVazia_QuandoEstrategiaNaoPossuiOperacoes()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();

        var faturas = await query.ListarAsync(0, TestContext.Current.CancellationToken);

        faturas.Should().NotBeNull();
        faturas.Should().BeEmpty();
    }

    // ============================================================================
    // ObterPorIdAsync
    // ============================================================================

    [Fact]
    public async Task ObterPorIdAsync_DeveObterOperacaoPorId_QuandoOperacaoExiste()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();
        var operacaoEsperado = Factory.BaseData.Operacao;

        var operacao = await query.ObterPorIdAsync(
            operacaoEsperado.Id,
            TestContext.Current.CancellationToken);

        operacao.Should().NotBeNull();
        operacao.Id.Should().Be(operacaoEsperado.Id);
        operacao.Data.Should().Be(operacaoEsperado.Data);
        operacao.TipoOpcao.Should().Be(operacaoEsperado.TipoOpcao);
        operacao.TipoNegociacao.Should().Be(operacaoEsperado.TipoNegociacao);
        operacao.Opcao.Should().Be(operacaoEsperado.Opcao);
        operacao.Vencimento.Should().Be(operacaoEsperado.Vencimento);
        operacao.Strike.Should().Be(operacaoEsperado.Strike);
        operacao.Quantidade.Should().Be(operacaoEsperado.Quantidade);
        operacao.Preco.Should().Be(operacaoEsperado.Preco);
        operacao.Liquidacao.Should().Be(operacaoEsperado.Liquidacao);
        operacao.Registro.Should().Be(operacaoEsperado.Registro);
        operacao.Emolumentos.Should().Be(operacaoEsperado.Emolumentos);
        operacao.Corretagem.Should().Be(operacaoEsperado.Corretagem);
        operacao.Iss.Should().Be(operacaoEsperado.Iss);
        operacao.Encerramento.Should().Be(operacaoEsperado.Encerramento);
        operacao.Exercido.Should().Be(operacaoEsperado.Exercido);
        operacao.EstrategiaId.Should().Be(operacaoEsperado.EstrategiaId);
    }

    [Fact]
    public async Task ObterPorIdAsync_DeveLancarExcecao_QuandoOperacaoInexistente()
    {
        using var scope = CreateScope();
        var query = scope.ServiceProvider.GetRequiredService<IOperacaoQueryService>();

        var acao = () => query.ObterPorIdAsync(
            int.MaxValue,
            TestContext.Current.CancellationToken);

        await acao.Should().ThrowAsync<RecursoNaoEncontradoException>();
    }
}

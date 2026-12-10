using FluentAssertions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;
using System.Net;
using System.Net.Http.Json;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Api;

public sealed class OperacaoControllerTests(IntegrationTestFactory factory)
    : ApiIntegrationTestBase(factory)
{
    private const string RotaBase = "/api/v1/investimentos/operacoes";

    // ============================================================================
    // GET /api/v1/investimentos/operacoes
    // ============================================================================

    [Fact]
    public async Task Listar_DeveRetornarOk_QuandoEstrategiaTemOperacoes()
    {
        var estrategiaId = Factory.BaseData.Estrategia.Id;

        var resposta = await Client.GetAsync(
            $"{RotaBase}?estrategiaId={estrategiaId}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var operacoes = await resposta.Content
            .ReadFromJsonAsync<IReadOnlyCollection<OperacaoListaDto>>(TestContext.Current.CancellationToken);

        operacoes.Should().NotBeNull();
        operacoes.Should().Contain(o => o.Id == Factory.BaseData.Operacao.Id);
    }

    // ============================================================================
    // GET /api/v1/investimentos/operacoes/{operacaoId}
    // ============================================================================

    [Fact]
    public async Task ObterPorId_DeveRetornarOk_QuandoOperacaoExiste()
    {
        var operacaoEsperada = Factory.BaseData.Operacao;

        var resposta = await Client.GetAsync(
            $"{RotaBase}/{operacaoEsperada.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var operacao = await resposta.Content
            .ReadFromJsonAsync<OperacaoDetalheDto>(TestContext.Current.CancellationToken);

        operacao.Should().NotBeNull();
        operacao.Id.Should().Be(operacaoEsperada.Id);
        operacao.Data.Should().Be(operacaoEsperada.Data);
        operacao.Strike.Should().Be(operacaoEsperada.Strike);
        operacao.Quantidade.Should().Be(operacaoEsperada.Quantidade);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarNotFound_QuandoOperacaoInexistente()
    {
        var resposta = await Client.GetAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ============================================================================
    // POST /api/v1/investimentos/operacoes
    // ============================================================================

    [Fact]
    public async Task Criar_DeveRetornarCreated_QuandoDadosValidos()
    {
        var dto = OperacaoDtoBuilder.Criar(Factory.BaseData.Estrategia.Id);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Created);

        var operacao = await resposta.Content
            .ReadFromJsonAsync<OperacaoDetalheDto>(
                TestContext.Current.CancellationToken);

        operacao.Should().NotBeNull();
        operacao.Id.Should().BeGreaterThan(0);
        operacao.Data.Should().Be(dto.Data);
        operacao.Strike.Should().Be(dto.Strike);
        operacao.Quantidade.Should().Be(dto.Quantidade);

        resposta.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Criar_DeveRetornarConflict_QuandoEstrategiaInexistente()
    {
        var dto = OperacaoDtoBuilder.Criar(int.MaxValue);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ============================================================================
    // PUT /api/v1/investimentos/operacoes/{operacaoId}
    // ============================================================================

    [Fact]
    public async Task Alterar_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var dto = OperacaoDtoBuilder.Alterar();

        var operacao = await OperacaoFixture.CriarAsync(Factory);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{operacao.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Alterar_DeveRetornarNotFound_QuandoOperacaoInexistente()
    {
        var dto = OperacaoDtoBuilder.Alterar();

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{int.MaxValue}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ============================================================================
    // DELETE /api/v1/investimentos/operacoes/{operacaoId}
    // ============================================================================

    [Fact]
    public async Task Excluir_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var operacao = await OperacaoFixture.CriarAsync(Factory);

        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{operacao.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNotFound_QuandoOperacaoInexistente()
    {
        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ============================================================================
    // POST /api/v1/investimentos/operacoes/{operacaoId}/fechar
    // ============================================================================

    [Fact]
    public async Task Fechar_DeveRetornarOk_QuandoDadosValidos()
    {
        var dto = OperacaoDtoBuilder.Fechar();

        var operacao = await OperacaoFixture.CriarAsync(Factory);

        var resposta = await Client.PostAsJsonAsync(
            $"{RotaBase}/{operacao.Id}/fechar",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Fact]
    public async Task Fechar_DeveRetornarNotFound_QuandoOperacaoInexistente()
    {
        var dto = OperacaoDtoBuilder.Fechar();

        var resposta = await Client.PostAsJsonAsync(
            $"{RotaBase}/{int.MaxValue}/fechar",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }
}

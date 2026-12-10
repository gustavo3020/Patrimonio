using FluentAssertions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;
using System.Net;
using System.Net.Http.Json;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Api;

public sealed class AtivoControllerTests(IntegrationTestFactory factory)
    : ApiIntegrationTestBase(factory)
{
    private const string RotaBase = "/api/v1/investimentos/ativos";

    // ============================================================================
    // GET /api/v1/investimentos/ativos
    // ============================================================================

    [Fact]
    public async Task Listar_DeveRetornarOk_QuandoDadosValidos()
    {
        var resposta = await Client.GetAsync(
            RotaBase,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var ativos = await resposta.Content
            .ReadFromJsonAsync<IReadOnlyCollection<AtivoListaDto>>(TestContext.Current.CancellationToken);

        ativos.Should().NotBeNull();
        ativos.Should().Contain(a => a.Id == Factory.BaseData.Ativo.Id);
    }

    // ============================================================================
    // GET /api/v1/investimentos/ativos/{ativoId}
    // ============================================================================

    [Fact]
    public async Task ObterPorId_DeveRetornarOk_QuandoAtivoExiste()
    {
        var ativoEsperado = Factory.BaseData.Ativo;

        var resposta = await Client.GetAsync(
            $"{RotaBase}/{ativoEsperado.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var ativo = await resposta.Content
            .ReadFromJsonAsync<AtivoDetalheDto>(TestContext.Current.CancellationToken);

        ativo.Should().NotBeNull();
        ativo.Id.Should().Be(ativoEsperado.Id);
        ativo.Nome.Should().Be(ativoEsperado.Nome);
        ativo.Ticker.Should().Be(ativoEsperado.Ticker);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarNotFound_QuandoAtivoInexistente()
    {
        var resposta = await Client.GetAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ============================================================================
    // POST /api/v1/investimentos/ativos
    // ============================================================================

    [Fact]
    public async Task Criar_DeveRetornarCreated_QuandoDadosValidos()
    {
        var dto = AtivoDtoBuilder.Criar();

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Created);

        var ativo = await resposta.Content
            .ReadFromJsonAsync<AtivoDetalheDto>(
                TestContext.Current.CancellationToken);

        ativo.Should().NotBeNull();
        ativo.Id.Should().BeGreaterThan(0);
        ativo.Nome.Should().Be(dto.Nome);

        resposta.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Criar_DeveRetornarBadRequest_QuandoNomeVazio()
    {
        var dto = AtivoDtoBuilder.Criar(nome: String.Empty);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Criar_DeveRetornarConflict_QuandoDuplicarNome()
    {
        var dto = AtivoDtoBuilder.Criar(nome: Factory.BaseData.Ativo.Nome);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ============================================================================
    // PUT /api/v1/investimentos/ativos/{ativoId}
    // ============================================================================

    [Fact]
    public async Task Alterar_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var dto = AtivoDtoBuilder.Alterar();

        var ativo = await AtivoFixture.CriarAsync(Factory);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{ativo.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Alterar_DeveRetornarBadRequest_QuandoNomeVazio()
    {
        var dto = AtivoDtoBuilder.Alterar(nome: String.Empty);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{Factory.BaseData.Ativo.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Alterar_DeveRetornarNotFound_QuandoAtivoInexistente()
    {
        var dto = AtivoDtoBuilder.Alterar();

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{int.MaxValue}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Alterar_DeveRetornarConflict_QuandoDuplicarNome()
    {
        var ativo = await AtivoFixture.CriarAsync(Factory);

        var dto = AtivoDtoBuilder.Alterar(nome: Factory.BaseData.Ativo.Nome);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{ativo.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ============================================================================
    // DELETE /api/v1/investimentos/ativos/{ativoId}
    // ============================================================================

    [Fact]
    public async Task Excluir_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var ativo = await AtivoFixture.CriarAsync(Factory);

        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{ativo.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNotFound_QuandoAtivoInexistente()
    {
        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Excluir_DeveRetornarConflict_QuandoAtivoBase()
    {
        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{Factory.BaseData.Ativo.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}

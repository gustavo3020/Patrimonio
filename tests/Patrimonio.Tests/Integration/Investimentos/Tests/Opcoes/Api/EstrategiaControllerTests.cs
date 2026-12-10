using FluentAssertions;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Tests.Integration.Base;
using Patrimonio.Tests.Integration.Config;
using Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;
using Patrimonio.Tests.Integration.Investimentos.Fixtures.Opcoes;
using System.Net;
using System.Net.Http.Json;

namespace Patrimonio.Tests.Integration.Investimentos.Tests.Opcoes.Api;

public sealed class EstrategiaControllerTests(IntegrationTestFactory factory)
    : ApiIntegrationTestBase(factory)
{
    private const string RotaBase = "/api/v1/investimentos/estrategias";

    // ============================================================================
    // GET /api/v1/investimentos/estrategias
    // ============================================================================

    [Fact]
    public async Task Listar_DeveRetornarOk_QuandoAtivoTemEstrategias()
    {
        var ativoId = Factory.BaseData.Ativo.Id;

        var resposta = await Client.GetAsync(
            $"{RotaBase}?ativoId={ativoId}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var estrategias = await resposta.Content
            .ReadFromJsonAsync<IReadOnlyCollection<EstrategiaListaDto>>(TestContext.Current.CancellationToken);

        estrategias.Should().NotBeNull();
        estrategias.Should().Contain(e => e.Id == Factory.BaseData.Estrategia.Id);
    }

    // ============================================================================
    // GET /api/v1/investimentos/estrategias/{estrategiaId}
    // ============================================================================

    [Fact]
    public async Task ObterPorId_DeveRetornarOk_QuandoEstrategiaExiste()
    {
        var estrategiaEsperada = Factory.BaseData.Estrategia;

        var resposta = await Client.GetAsync(
            $"{RotaBase}/{estrategiaEsperada.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.OK);

        var estrategia = await resposta.Content
            .ReadFromJsonAsync<EstrategiaDetalheDto>(TestContext.Current.CancellationToken);

        estrategia.Should().NotBeNull();
        estrategia.Id.Should().Be(estrategiaEsperada.Id);
        estrategia.DataInicio.Should().Be(estrategiaEsperada.DataInicio);
        estrategia.AtivoId.Should().Be(estrategiaEsperada.AtivoId);
    }

    [Fact]
    public async Task ObterPorId_DeveRetornarNotFound_QuandoEstrategiaInexistente()
    {
        var resposta = await Client.GetAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    // ============================================================================
    // POST /api/v1/investimentos/estrategias
    // ============================================================================

    [Fact]
    public async Task Criar_DeveRetornarCreated_QuandoDadosValidos()
    {
        var dto = EstrategiaDtoBuilder.Criar(Factory.BaseData.Ativo.Id);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Created);

        var estrategia = await resposta.Content
            .ReadFromJsonAsync<EstrategiaDetalheDto>(
                TestContext.Current.CancellationToken);

        estrategia.Should().NotBeNull();
        estrategia.Id.Should().BeGreaterThan(0);
        estrategia.DataInicio.Should().Be(dto.DataInicio);
        estrategia.AtivoId.Should().Be(dto.AtivoId);

        resposta.Headers.Location.Should().NotBeNull();
    }

    [Fact]
    public async Task Criar_DeveRetornarConflict_QuandoAtivoInexistente()
    {
        var dto = EstrategiaDtoBuilder.Criar(int.MaxValue);

        var resposta = await Client.PostAsJsonAsync(
            RotaBase,
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ============================================================================
    // PUT /api/v1/investimentos/estrategias/{estrategiaId}
    // ============================================================================

    [Fact]
    public async Task Alterar_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var ativo = AtivoFixture.CriarAsync(Factory);

        var dto = EstrategiaDtoBuilder.Alterar(ativo.Id);

        var estrategia = await EstrategiaFixture.CriarAsync(Factory);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{estrategia.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Alterar_DeveRetornarNotFound_QuandoEstrategiaInexistente()
    {
        var dto = EstrategiaDtoBuilder.Alterar(Factory.BaseData.Ativo.Id);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{int.MaxValue}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Alterar_DeveRetornarConflict_QuandoAtivoInexistente()
    {
        var dto = EstrategiaDtoBuilder.Alterar(int.MaxValue);

        var resposta = await Client.PutAsJsonAsync(
            $"{RotaBase}/{Factory.BaseData.Estrategia.Id}",
            dto,
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }

    // ============================================================================
    // DELETE /api/v1/investimentos/estrategias/{estrategiaId}
    // ============================================================================

    [Fact]
    public async Task Excluir_DeveRetornarNoContent_QuandoDadosValidos()
    {
        var estrategia = await EstrategiaFixture.CriarAsync(Factory);

        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{estrategia.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Excluir_DeveRetornarNotFound_QuandoEstrategiaInexistente()
    {
        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{int.MaxValue}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Excluir_DeveRetornarConflict_QuandoEstrategiaBase()
    {
        var resposta = await Client.DeleteAsync(
            $"{RotaBase}/{Factory.BaseData.Estrategia.Id}",
            TestContext.Current.CancellationToken);

        resposta.StatusCode.Should().Be(HttpStatusCode.Conflict);
    }
}

using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;

namespace Patrimonio.Tests.Unit.Investimentos.Opcoes.Domain.Entities;

public sealed class EstrategiaTests
{
    [Fact]
    public void Criar_DeveCriarEstrategia_QuandoDadosValidos()
    {
        // Arrange
        var ativoId = 1;
        var descricao = new Descricao("Descrição da Estratégia");
        var dataInicio = DateOnly.FromDateTime(DateTime.Today);

        // Act
        var estrategia = Estrategia.Criar(ativoId, descricao, dataInicio);

        // Assert
        estrategia.AtivoId.Should().Be(ativoId);
        estrategia.Descricao.Should().Be(descricao);
        estrategia.DataInicio.Should().Be(dataInicio);
    }

    [Fact]
    public void Alterar_DeveAlterarEstrategia_QuandoDadosValidos()
    {
        // Arrange
        var ativoId = 1;
        var descricao = new Descricao("Descrição da Estratégia");
        var dataInicio = DateOnly.FromDateTime(DateTime.Today);
        var novoAtivoId = 2;
        var novaDescricao = new Descricao("Nova Descrição da Estratégia");
        var novaDataInicio = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        var estrategia = Estrategia.Criar(ativoId, descricao, dataInicio);

        // Act
        estrategia.Alterar(novoAtivoId, novaDescricao, novaDataInicio);

        // Assert
        estrategia.AtivoId.Should().Be(novoAtivoId);
        estrategia.Descricao.Should().Be(novaDescricao);
        estrategia.DataInicio.Should().Be(novaDataInicio);
    }
}

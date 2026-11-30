using FluentAssertions;
using Patrimonio.Investimentos.Domain.RendaVariavel.Entities;

namespace Patrimonio.Tests.Unit.Investimentos.RendaVariavel.Domain.Entities;

public sealed class EstrategiaTests
{
    [Fact]
    public void Criar_DeveCriarEstrategia_QuandoDadosValidos()
    {
        // Arrange
        var ativoId = 1;
        var dataInicio = DateOnly.FromDateTime(DateTime.Today);

        // Act
        var estrategia = Estrategia.Criar(ativoId, dataInicio);

        // Assert
        estrategia.AtivoId.Should().Be(ativoId);
        estrategia.DataInicio.Should().Be(dataInicio);
    }

    [Fact]
    public void Alterar_DeveAlterarEstrategia_QuandoDadosValidos()
    {
        // Arrange
        var ativoId = 1;
        var dataInicio = DateOnly.FromDateTime(DateTime.Today);
        var novoAtivoId = 2;
        var novaDataInicio = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        var estrategia = Estrategia.Criar(ativoId, dataInicio);

        // Act
        estrategia.Alterar(novoAtivoId, novaDataInicio);

        // Assert
        estrategia.AtivoId.Should().Be(novoAtivoId);
        estrategia.DataInicio.Should().Be(novaDataInicio);
    }
}

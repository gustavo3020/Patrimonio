using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.Domain.RendaVariavel.Entities;

namespace Patrimonio.Tests.Unit.Investimentos.RendaVariavel.Domain.Entities;

public sealed class AtivoTests
{
    [Fact]
    public void Criar_DeveCriarAtivo_QuandoDadosValidos()
    {
        // Arrange
        var nome = new Nome("Ativo Teste");
        var ticker = new Nome("ATVO3");

        // Act
        var ativo = Ativo.Criar(nome, ticker);

        // Assert
        ativo.Nome.Should().Be(nome);
        ativo.Ticker.Should().Be(ticker);
    }

    [Fact]
    public void Alterar_DeveAlterarAtivo_QuandoDadosValidos()
    {
        // Arrange
        var nome = new Nome("Ativo Teste");
        var novoNome = new Nome("Ativo Alterado");
        var ticker = new Nome("ATVO3");
        var novoTicker = new Nome("ATVO4");

        var ativo = Ativo.Criar(nome, ticker);

        // Act
        ativo.Alterar(novoNome, novoTicker);

        // Assert
        ativo.Nome.Should().Be(novoNome);
        ativo.Ticker.Should().Be(novoTicker);
    }
}

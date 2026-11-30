using FluentAssertions;
using Patrimonio.Investimentos.Domain.RendaVariavel.Entities;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Tests.Unit.Investimentos.RendaVariavel.Domain.Entities;

public sealed class OperacaoTests
{
    [Fact]
    public void Criar_DeveCriarOperacao_QuandoDadosValidos()
    {
        // Arrange
        var estrategiaId = 1;
        var data = DateOnly.FromDateTime(DateTime.Today);
        var tipoOpcao = TipoOpcao.Call;
        var tipoNegociacao = TipoNegociacao.Compra;
        var opcao = "OPCAO";
        var vencimento = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
        var strike = 50m;
        var quantidade = 100;
        var preco = 2m;
        var liquidacao = 0.02m;
        var registro = 0.05m;
        var emolumentos = 0.02m;
        var corretagem = 4m;
        var iss = 0.5m;

        // Act
        var operacao = Operacao.Criar(
            estrategiaId,
            data,
            tipoOpcao,
            tipoNegociacao,
            opcao,
            vencimento,
            strike,
            quantidade,
            preco,
            liquidacao,
            registro,
            emolumentos,
            corretagem,
            iss,
            null,
            null);

        // Assert
        operacao.EstrategiaId.Should().Be(estrategiaId);
        operacao.Data.Should().Be(data);
        operacao.TipoOpcao.Should().Be(tipoOpcao);
        operacao.TipoNegociacao.Should().Be(tipoNegociacao);
        operacao.Opcao.Should().Be(opcao);
        operacao.Vencimento.Should().Be(vencimento);
        operacao.Strike.Should().Be(strike);
        operacao.Quantidade.Should().Be(quantidade);
        operacao.Preco.Should().Be(preco);
        operacao.Liquidacao.Should().Be(liquidacao);
        operacao.Registro.Should().Be(registro);
        operacao.Emolumentos.Should().Be(emolumentos);
        operacao.Corretagem.Should().Be(corretagem);
        operacao.Iss.Should().Be(iss);
        operacao.Encerramento.Should().BeNull();
        operacao.Exercido.Should().BeNull();
    }

    [Fact]
    public void Alterar_DeveAlterarOperacao_QuandoDadosValidos()
    {
        // Arrange
        var estrategiaId = 1;
        var data = DateOnly.FromDateTime(DateTime.Today);
        var tipoOpcao = TipoOpcao.Call;
        var tipoNegociacao = TipoNegociacao.Compra;
        var opcao = "OPCAO";
        var vencimento = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
        var strike = 50m;
        var quantidade = 100;
        var preco = 2m;
        var liquidacao = 0.02m;
        var registro = 0.05m;
        var emolumentos = 0.02m;
        var corretagem = 4m;
        var iss = 0.5m;

        var operacao = Operacao.Criar(
            estrategiaId,
            data,
            tipoOpcao,
            tipoNegociacao,
            opcao,
            vencimento,
            strike,
            quantidade,
            preco,
            liquidacao,
            registro,
            emolumentos,
            corretagem,
            iss,
            null,
            null);

        // Act
        operacao.Alterar(
            data.AddDays(1),
            TipoOpcao.Put,
            TipoNegociacao.Venda,
            "OPCAO2",
            vencimento.AddDays(10),
            strike + 5m,
            quantidade + 100,
            preco + 1m,
            liquidacao + 0.01m,
            registro + 0.02m,
            emolumentos + 0.01m,
            corretagem + 2m,
            iss + 0.1m,
            DateOnly.FromDateTime(DateTime.Today.AddDays(40)),
            true);

        // Assert
        operacao.EstrategiaId.Should().Be(estrategiaId);
        operacao.Data.Should().Be(data.AddDays(1));
        operacao.TipoOpcao.Should().Be(TipoOpcao.Put);
        operacao.TipoNegociacao.Should().Be(TipoNegociacao.Venda);
        operacao.Opcao.Should().Be("OPCAO2");
        operacao.Vencimento.Should().Be(vencimento.AddDays(10));
        operacao.Strike.Should().Be(strike + 5m);
        operacao.Quantidade.Should().Be(quantidade + 100);
        operacao.Preco.Should().Be(preco + 1m);
        operacao.Liquidacao.Should().Be(liquidacao + 0.01m);
        operacao.Registro.Should().Be(registro + 0.02m);
        operacao.Emolumentos.Should().Be(emolumentos + 0.01m);
        operacao.Corretagem.Should().Be(corretagem + 2m);
        operacao.Iss.Should().Be(iss + 0.1m);
        operacao.Encerramento.Should().Be(DateOnly.FromDateTime(DateTime.Today.AddDays(40)));
        operacao.Exercido.Should().BeTrue();
    }
}

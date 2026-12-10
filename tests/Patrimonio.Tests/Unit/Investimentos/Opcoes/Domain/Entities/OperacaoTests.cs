using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Investimentos.Domain.Opcoes.Entities;
using Patrimonio.Investimentos.SharedKernel.Opcoes.Enums;

namespace Patrimonio.Tests.Unit.Investimentos.Opcoes.Domain.Entities;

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
        var strike = new Dinheiro(50m);
        var quantidade = 100;
        var preco = new Dinheiro(2m);
        var liquidacao = new Dinheiro(0.02m);
        var registro = new Dinheiro(0.05m);
        var emolumentos = new Dinheiro(0.02m);
        var corretagem = new Dinheiro(4m);
        var iss = new Dinheiro(0.5m);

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
            iss);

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
        var strike = new Dinheiro(50m);
        var quantidade = 100;
        var preco = new Dinheiro(2m);
        var liquidacao = new Dinheiro(0.02m);
        var registro = new Dinheiro(0.05m);
        var emolumentos = new Dinheiro(0.02m);
        var corretagem = new Dinheiro(4m);
        var iss = new Dinheiro(0.5m);

        var dataAlteracao = data.AddDays(1);
        var tipoOpcaoAlteracao = TipoOpcao.Put;
        var tipoNegociacaoAlteracao = TipoNegociacao.Venda;
        var opcaoAlteracao = "OPCAO2";
        var vencimentoAlteracao = vencimento.AddDays(10);
        var strikeAlteracao = new Dinheiro(55m);
        var quantidadeAlteracao = quantidade + 100;
        var precoAlteracao = new Dinheiro(4m);
        var liquidacaoAlteracao = new Dinheiro(0.04m);
        var registroAlteracao = new Dinheiro(0.10m);
        var emolumentosAlteracao = new Dinheiro(0.04m);
        var corretagemAlteracao = new Dinheiro(8m);
        var issAlteracao = new Dinheiro(1m);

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
            iss);

        // Act
        operacao.Alterar(
            dataAlteracao,
            tipoOpcaoAlteracao,
            tipoNegociacaoAlteracao,
            opcaoAlteracao,
            vencimentoAlteracao,
            strikeAlteracao,
            quantidadeAlteracao,
            precoAlteracao,
            liquidacaoAlteracao,
            registroAlteracao,
            emolumentosAlteracao,
            corretagemAlteracao,
            issAlteracao,
            DateOnly.FromDateTime(DateTime.Today.AddDays(40)),
            true);

        // Assert
        operacao.EstrategiaId.Should().Be(estrategiaId);
        operacao.Data.Should().Be(dataAlteracao);
        operacao.TipoOpcao.Should().Be(tipoOpcaoAlteracao);
        operacao.TipoNegociacao.Should().Be(tipoNegociacaoAlteracao);
        operacao.Opcao.Should().Be(opcaoAlteracao);
        operacao.Vencimento.Should().Be(vencimentoAlteracao);
        operacao.Strike.Should().Be(strikeAlteracao);
        operacao.Quantidade.Should().Be(quantidadeAlteracao);
        operacao.Preco.Should().Be(precoAlteracao);
        operacao.Liquidacao.Should().Be(liquidacaoAlteracao);
        operacao.Registro.Should().Be(registroAlteracao);
        operacao.Emolumentos.Should().Be(emolumentosAlteracao);
        operacao.Corretagem.Should().Be(corretagemAlteracao);
        operacao.Iss.Should().Be(issAlteracao);
        operacao.Encerramento.Should().Be(DateOnly.FromDateTime(DateTime.Today.AddDays(40)));
        operacao.Exercido.Should().BeTrue();
    }

    [Fact]
    public void Fechar_DeveFecharOperacao_QuandoDadosValidos()
    {
        // Arrange
        var estrategiaId = 1;
        var data = DateOnly.FromDateTime(DateTime.Today);
        var tipoOpcao = TipoOpcao.Call;
        var tipoNegociacao = TipoNegociacao.Compra;
        var opcao = "OPCAO";
        var vencimento = DateOnly.FromDateTime(DateTime.Today.AddDays(30));
        var strike = new Dinheiro(50m);
        var quantidade = 100;
        var preco = new Dinheiro(2m);
        var liquidacao = new Dinheiro(0.02m);
        var registro = new Dinheiro(0.05m);
        var emolumentos = new Dinheiro(0.02m);
        var corretagem = new Dinheiro(4m);
        var iss = new Dinheiro(0.5m);

        var dataFechamento = data.AddDays(1);
        var exercido = false;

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
            iss);

        // Act
        operacao.Fechar(dataFechamento, exercido);

        // Assert
        operacao.Encerramento.Should().Be(dataFechamento);
        operacao.Exercido.Should().Be(exercido);
    }
}

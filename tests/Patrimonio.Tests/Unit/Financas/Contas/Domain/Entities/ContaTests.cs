using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Financas.Domain.Contas.Entities;

namespace Patrimonio.Tests.Unit.Financas.Contas.Domain.Entities;

public sealed class ContaTests
{
    [Fact]
    public void Criar_DeveCriarConta_QuandoDadosValidos()
    {
        var nome = new Nome("Conta Corrente");

        var conta = Conta.Criar(nome, 1);

        conta.InstituicaoId.Should().Be(1);
        conta.Nome.Should().Be(nome);
    }

    [Fact]
    public void Alterar_DeveAlterarNome_QuandoDadosValidos()
    {
        var nome = new Nome("Conta Corrente");

        var conta = Conta.Criar(nome, 1);

        var novoNome = new Nome("Conta Principal");

        conta.AlterarNome(novoNome);

        conta.Nome.Should().Be(novoNome);
    }

    [Fact]
    public void Alterar_DeveAlterarInstituicao_QuandoDadosValidos()
    {
        var nome = new Nome("Conta Corrente");

        var conta = Conta.Criar(nome, 1);

        conta.AlterarInstituicao(2);

        conta.InstituicaoId.Should().Be(2);
    }
}

using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Financas.Domain.Instituicoes.Entities;

namespace Patrimonio.Tests.Unit.Financas.Instituicoes.Domain.Entities;

public sealed class InstituicaoTests
{
    [Fact]
    public void Criar_DeveCriarInstituicao_QuandoDadosValidos()
    {
        var nome = new Nome("Banco do Brasil");

        var instituicao = Instituicao.Criar(nome);

        instituicao.Nome.Should().Be(nome);
    }

    [Fact]
    public void Alterar_DeveAlterarNome_QuandoDadosValidos()
    {
        var nome = new Nome("Banco do Brasil");

        var instituicao = Instituicao.Criar(nome);

        var novoNome = new Nome("Banco Bradesco");

        instituicao.AlterarNome(novoNome);

        instituicao.Nome.Should().Be(novoNome);
    }
}

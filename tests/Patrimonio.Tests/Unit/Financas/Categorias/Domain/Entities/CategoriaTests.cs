using FluentAssertions;
using Patrimonio.Domain.ValueObjects;
using Patrimonio.Financas.Domain.Categorias.Entities;

namespace Patrimonio.Tests.Unit.Financas.Categorias.Domain.Entities;

public sealed class CategoriaTests
{
    [Fact]
    public void Criar_DeveCriarCategoria_QuandoDadosValidos()
    {
        var nome = new Nome("Salário");

        var categoria = Categoria.Criar(nome);

        categoria.Nome.Valor.Should().Be("Salário");
    }

    [Fact]
    public void Alterar_DeveAlterarNome_QuandoDadosValidos()
    {
        var nome = new Nome("Alimentação");
        var categoria = Categoria.Criar(nome);

        var novoNome = new Nome("Mercado");
        categoria.AlterarNome(novoNome);

        categoria.Nome.Valor.Should().Be("Mercado");
    }
}

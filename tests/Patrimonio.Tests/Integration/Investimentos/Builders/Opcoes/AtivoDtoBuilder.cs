using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;

internal static class AtivoDtoBuilder
{
    public static AtivoCriacaoDto Criar(string? nome = null)
    {
        return new AtivoCriacaoDto
        {
            Nome = nome ?? $"Ativo {Guid.NewGuid()}",
            Ticker = Guid.NewGuid().ToString("N").Substring(0, 10)
        };
    }

    public static AtivoAlteracaoDto Alterar(string? nome = null)
    {
        return new AtivoAlteracaoDto
        {
            Nome = nome ?? $"Ativo {Guid.NewGuid()}",
            Ticker = Guid.NewGuid().ToString("N").Substring(0, 10)
        };
    }
}

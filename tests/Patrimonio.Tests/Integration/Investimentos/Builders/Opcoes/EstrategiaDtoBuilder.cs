using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;

namespace Patrimonio.Tests.Integration.Investimentos.Builders.Opcoes;

internal static class EstrategiaDtoBuilder
{
    public static EstrategiaCriacaoDto Criar(int ativoId)
    {
        return new EstrategiaCriacaoDto
        {
            AtivoId = ativoId,
            Descricao = "Descrição da Estratégia",
            DataInicio = new DateOnly(2026, 12, 01)
        };
    }

    public static EstrategiaAlteracaoDto Alterar(int ativoId)
    {
        return new EstrategiaAlteracaoDto
        {
            AtivoId = ativoId,
            Descricao = "Nova Descrição da Estratégia",
            DataInicio = new DateOnly(2026, 12, 01)
        };
    }
}

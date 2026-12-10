using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Wpf.Core.Http;
using System.Net.Http;
using System.Net.Http.Json;

namespace Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;

/// <summary>
/// Implementa as operações HTTP de leitura e escrita de estratégias,
/// utilizando os contratos públicos disponibilizados pelo módulo.
/// </summary>
internal sealed class EstrategiaHttpClient(HttpClient httpClient)
    : HttpClientBase<EstrategiaListaDto, EstrategiaDetalheDto, EstrategiaCriacaoDto, EstrategiaAlteracaoDto>(
        httpClient, EstrategiaEndpoints.Base), IEstrategiaCommandService, IEstrategiaOpcoesCriacaoService, IEstrategiaQueryService
{
    /// <summary>
    /// Obtém as opções de referência necessárias para a criação de uma estratégia.
    /// </summary>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>A coleção de recursos retornada pela API, ou uma coleção vazia caso não haja nenhum.</returns>
    public async Task<EstrategiaOpcoesCriacaoDto> ObterOpcoesCriacaoAsync(CancellationToken cancellationToken)
    {
        return await HttpClient.GetFromJsonAsync<EstrategiaOpcoesCriacaoDto>(
            EstrategiaEndpoints.OpcoesCriacao(),
            cancellationToken)
            ?? new EstrategiaOpcoesCriacaoDto
            {
                Ativos = []
            };
    }
}

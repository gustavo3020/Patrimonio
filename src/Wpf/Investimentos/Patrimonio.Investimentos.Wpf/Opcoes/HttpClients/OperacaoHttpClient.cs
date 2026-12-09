using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Wpf.Core.Http;
using System.Net.Http;
using System.Net.Http.Json;

namespace Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;

/// <summary>
/// Implementa as operações HTTP de leitura e escrita de operações,
/// utilizando os contratos públicos disponibilizados pelo módulo.
/// </summary>
internal sealed class OperacaoHttpClient(HttpClient httpClient)
    : HttpClientBase<OperacaoListaDto, OperacaoDetalheDto, OperacaoCriacaoDto, OperacaoAlteracaoDto>(
        httpClient, OperacaoEndpoints.Base), IOperacaoCommandService, IOperacaoQueryService
{
    /// <summary>
    /// Lista os operações de uma estrategia específica.
    /// </summary>
    /// <param name="estrategiaId">Identificador da estrategia.</param>
    /// <param name="cancellationToken">Token utilizado para cancelar a operação.</param>
    /// <returns>A coleção de operações retornada pela API.</returns>
    public async Task<IReadOnlyCollection<OperacaoListaDto>> ListarAsync(int estrategiaId, CancellationToken cancellationToken)
    {
        return await HttpClient.GetFromJsonAsync<IReadOnlyCollection<OperacaoListaDto>>(
            OperacaoEndpoints.Listar(estrategiaId),
            cancellationToken
        ) ?? [];
    }
}

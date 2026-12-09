using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;
using Patrimonio.Wpf.Core.Http;
using System.Net.Http;

namespace Patrimonio.Investimentos.Wpf.Opcoes.HttpClients;

/// <summary>
/// Implementa as operações HTTP de leitura e escrita de ativos,
/// utilizando os contratos públicos disponibilizados pelo módulo.
/// </summary>
internal sealed class AtivoHttpClient(HttpClient httpClient)
    : HttpClientBase<AtivoListaDto, AtivoDetalheDto, AtivoCriacaoDto, AtivoAlteracaoDto>(
        httpClient, AtivoEndpoints.Base), IAtivoCommandService, IAtivoQueryService
{
}

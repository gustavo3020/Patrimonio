using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Api.Opcoes.Controllers;

/// <summary>
/// Disponibiliza as opções de referência necessárias para a criação de uma estratégia.
/// </summary>
[ApiController]
[Route("api/v1/investimentos/estrategias/opcoes-criacao")]
public sealed class EstrategiaOpcoesCriacaoController(
    IEstrategiaOpcoesCriacaoService opcoesCriacaoService) : ControllerBase
{
    /// <summary>
    /// Obtém as opções de referência necessárias para a criação de uma estratégia.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> ObterOpcoesCriacao(CancellationToken cancellationToken)
    {
        var opcoes = await opcoesCriacaoService.ObterOpcoesCriacaoAsync(cancellationToken);
        return Ok(opcoes);
    }
}

using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Api.Opcoes.Controllers;

/// <summary>
/// Disponibiliza as operações de gerenciamento de estratégias.
/// </summary>
[ApiController]
[Route("api/v1/investimentos/estrategias")]
public sealed class EstrategiaController(
    IEstrategiaCommandService commandService,
    IEstrategiaQueryService queryService) : ControllerBase
{
    /// <summary>
    /// Lista todas as estratégias cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var estrategias = await queryService.ListarAsync(cancellationToken);
        return Ok(estrategias);
    }

    /// <summary>
    /// Obtém uma estratégia específica pelo seu identificador.
    /// </summary>
    [HttpGet("{estrategiaId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int estrategiaId, CancellationToken cancellationToken)
    {
        var estrategia = await queryService.ObterPorIdAsync(estrategiaId, cancellationToken);
        return Ok(estrategia);
    }

    /// <summary>
    /// Cria uma nova estratégia.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(EstrategiaCriacaoDto dto, CancellationToken cancellationToken)
    {
        var estrategia = await commandService.CriarAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { estrategiaId = estrategia.Id },
            estrategia
        );
    }

    /// <summary>
    /// Altera uma estratégia existente.
    /// </summary>
    [HttpPut("{estrategiaId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Alterar(int estrategiaId, EstrategiaAlteracaoDto dto, CancellationToken cancellationToken)
    {
        await commandService.AlterarAsync(estrategiaId, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Exclui uma estratégia existente.
    /// </summary>
    [HttpDelete("{estrategiaId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int estrategiaId, CancellationToken cancellationToken)
    {
        await commandService.ExcluirAsync(estrategiaId, cancellationToken);
        return NoContent();
    }
}

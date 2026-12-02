using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Api.Opcoes.Controllers;

/// <summary>
/// Disponibiliza as operações de gerenciamento de ativos.
/// </summary>
[ApiController]
[Route("api/v1/investimentos/ativos")]
public sealed class AtivoController(
    IAtivoCommandService commandService,
    IAtivoQueryService queryService) : ControllerBase
{
    /// <summary>
    /// Lista todos os ativos cadastrados.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(CancellationToken cancellationToken)
    {
        var ativos = await queryService.ListarAsync(cancellationToken);
        return Ok(ativos);
    }

    /// <summary>
    /// Obtém um ativo específico pelo seu identificador.
    /// </summary>
    [HttpGet("{ativoId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int ativoId, CancellationToken cancellationToken)
    {
        var ativo = await queryService.ObterPorIdAsync(ativoId, cancellationToken);
        return Ok(ativo);
    }

    /// <summary>
    /// Cria um novo ativo.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(AtivoCriacaoDto dto, CancellationToken cancellationToken)
    {
        var ativo = await commandService.CriarAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { ativoId = ativo.Id },
            ativo
        );
    }

    /// <summary>
    /// Altera um ativo existente.
    /// </summary>
    [HttpPut("{ativoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Alterar(int ativoId, AtivoAlteracaoDto dto, CancellationToken cancellationToken)
    {
        await commandService.AlterarAsync(ativoId, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Exclui um ativo existente.
    /// </summary>
    [HttpDelete("{ativoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Excluir(int ativoId, CancellationToken cancellationToken)
    {
        await commandService.ExcluirAsync(ativoId, cancellationToken);
        return NoContent();
    }
}

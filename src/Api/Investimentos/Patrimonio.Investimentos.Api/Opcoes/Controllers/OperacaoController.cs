using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Patrimonio.Investimentos.Contracts.Opcoes.Dtos;
using Patrimonio.Investimentos.Contracts.Opcoes.Services;

namespace Patrimonio.Investimentos.Api.Opcoes.Controllers;

/// <summary>
/// Disponibiliza as operações de gerenciamento de operações.
/// </summary>
[ApiController]
[Route("api/v1/investimentos/operacoes")]
public sealed class OperacaoController(
    IOperacaoCommandService commandService,
    IOperacaoQueryService queryService) : ControllerBase
{
    /// <summary>
    /// Lista todas as operações cadastradas.
    /// </summary>
    [HttpGet]
    [ProducesResponseType(StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(int? estrategiaId, CancellationToken cancellationToken)
    {
        var operacoes = await queryService.ListarAsync(estrategiaId, cancellationToken);
        return Ok(operacoes);
    }

    /// <summary>
    /// Obtém uma operação específica pelo seu identificador.
    /// </summary>
    [HttpGet("{operacaoId:int}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(int operacaoId, CancellationToken cancellationToken)
    {
        var operacao = await queryService.ObterPorIdAsync(operacaoId, cancellationToken);
        return Ok(operacao);
    }

    /// <summary>
    /// Cria uma nova operação.
    /// </summary>
    [HttpPost]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Criar(OperacaoCriacaoDto dto, CancellationToken cancellationToken)
    {
        var operacao = await commandService.CriarAsync(dto, cancellationToken);

        return CreatedAtAction(
            nameof(ObterPorId),
            new { operacaoId = operacao.Id },
            operacao
        );
    }

    /// <summary>
    /// Altera uma operação existente.
    /// </summary>
    [HttpPut("{operacaoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Alterar(int operacaoId, OperacaoAlteracaoDto dto, CancellationToken cancellationToken)
    {
        await commandService.AlterarAsync(operacaoId, dto, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Exclui uma operação existente.
    /// </summary>
    [HttpDelete("{operacaoId:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(int operacaoId, CancellationToken cancellationToken)
    {
        await commandService.ExcluirAsync(operacaoId, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Fecha uma operação existente.
    /// </summary>
    [HttpPost("{operacaoId:int}/fechar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Fechar(int operacaoId, OperacaoFechamentoDto dto, CancellationToken cancellationToken)
    {
        var operacaoFechada = await commandService.FecharAsync(operacaoId, dto, cancellationToken);
        return Ok(operacaoFechada);
    }
}

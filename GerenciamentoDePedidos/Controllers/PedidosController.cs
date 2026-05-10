using GerenciamentoDePedidos.Application.DTOs;
using GerenciamentoDePedidos.Application.Services;
using GerenciamentoDePedidos.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace GerenciamentoDePedidos.Controllers;

[ApiController]
[Route("pedidos")]
public class PedidosController(IPedidoService pedidoService, ILogger<PedidosController> logger) : ControllerBase
{
    [HttpPost]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarPedidoDto dto)
    {
        logger.LogInformation("Requisição para criar pedido recebida");
        var pedido = await pedidoService.CriarAsync(dto);
        return CreatedAtAction(nameof(ObterPorId), new { id = pedido.Id }, pedido);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(PedidoDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var pedido = await pedidoService.ObterPorIdAsync(id);
        return pedido is null ? NotFound() : Ok(pedido);
    }

    [HttpGet]
    [ProducesResponseType(typeof(PedidoPaginadoDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar(
        [FromQuery] StatusPedido? status,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanhoPagina = 10)
    {
        var resultado = await pedidoService.ListarAsync(status, pagina, tamanhoPagina);
        return Ok(resultado);
    }

    [HttpPut("{id:guid}/cancelar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Cancelar(Guid id)
    {
        logger.LogInformation("Requisição para cancelar pedido {PedidoId} recebida", id);
        await pedidoService.CancelarAsync(id);
        return NoContent();
    }

    [HttpPut("{id:guid}/pagar")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Pagar(Guid id)
    {
        logger.LogInformation("Requisição para pagar pedido {PedidoId} recebida", id);
        await pedidoService.PagarAsync(id);
        return NoContent();
    }
}

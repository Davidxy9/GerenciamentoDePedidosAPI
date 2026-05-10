using GerenciamentoDePedidos.Application.DTOs;
using GerenciamentoDePedidos.Domain.Enums;

namespace GerenciamentoDePedidos.Application.Services;

public interface IPedidoService
{
    Task<PedidoDto> CriarAsync(CriarPedidoDto dto);
    Task<PedidoDto?> ObterPorIdAsync(Guid id);
    Task<PedidoPaginadoDto> ListarAsync(StatusPedido? status, int pagina, int tamanhoPagina);
    Task CancelarAsync(Guid id);
    Task PagarAsync(Guid id);
}

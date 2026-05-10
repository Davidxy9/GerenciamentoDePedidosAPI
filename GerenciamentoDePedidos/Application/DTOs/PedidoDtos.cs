using GerenciamentoDePedidos.Domain.Enums;

namespace GerenciamentoDePedidos.Application.DTOs;

public record CriarItemPedidoDto(
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario
);

public record CriarPedidoDto(
    string ClienteNome,
    List<CriarItemPedidoDto> Itens
);

public record ItemPedidoDto(
    int Id,
    string ProdutoNome,
    int Quantidade,
    decimal PrecoUnitario,
    decimal Subtotal
);

public record PedidoDto(
    Guid Id,
    string ClienteNome,
    DateTime DataCriacao,
    StatusPedido Status,
    decimal ValorTotal,
    List<ItemPedidoDto> Itens
);

public record PedidoPaginadoDto(
    int TotalItens,
    int Pagina,
    int TamanhoPagina,
    List<PedidoDto> Pedidos
);

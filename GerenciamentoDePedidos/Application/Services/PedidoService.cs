using AutoMapper;
using GerenciamentoDePedidos.Application.DTOs;
using GerenciamentoDePedidos.Domain.Entities;
using GerenciamentoDePedidos.Domain.Enums;
using GerenciamentoDePedidos.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace GerenciamentoDePedidos.Application.Services;

public class PedidoService(PedidoDbContext context, IMapper mapper, ILogger<PedidoService> logger) : IPedidoService
{
    public async Task<PedidoDto> CriarAsync(CriarPedidoDto dto)
    {
        logger.LogInformation("Criando pedido para o cliente {ClienteNome}", dto.ClienteNome);

        var itens = dto.Itens.Select(i => new ItemPedido(i.ProdutoNome, i.Quantidade, i.PrecoUnitario));
        var pedido = Pedido.Criar(dto.ClienteNome, itens);

        context.Pedidos.Add(pedido);
        await context.SaveChangesAsync();

        logger.LogInformation("Pedido {PedidoId} criado com sucesso", pedido.Id);
        return mapper.Map<PedidoDto>(pedido);
    }

    public async Task<PedidoDto?> ObterPorIdAsync(Guid id)
    {
        var pedido = await context.Pedidos
            .Include(p => p.Itens)
            .FirstOrDefaultAsync(p => p.Id == id);

        return pedido is null ? null : mapper.Map<PedidoDto>(pedido);
    }

    public async Task<PedidoPaginadoDto> ListarAsync(StatusPedido? status, int pagina, int tamanhoPagina)
    {
        var query = context.Pedidos.Include(p => p.Itens).AsQueryable();

        if (status.HasValue)
            query = query.Where(p => p.Status == status.Value);

        var total = await query.CountAsync();
        var pedidos = await query
            .OrderByDescending(p => p.DataCriacao)
            .Skip((pagina - 1) * tamanhoPagina)
            .Take(tamanhoPagina)
            .ToListAsync();

        return new PedidoPaginadoDto(total, pagina, tamanhoPagina, mapper.Map<List<PedidoDto>>(pedidos));
    }

    public async Task CancelarAsync(Guid id)
    {
        logger.LogInformation("Cancelando pedido {PedidoId}", id);

        var pedido = await context.Pedidos.FindAsync(id)
            ?? throw new KeyNotFoundException($"Pedido {id} não encontrado.");

        pedido.Cancelar();
        await context.SaveChangesAsync();

        logger.LogInformation("Pedido {PedidoId} cancelado com sucesso", id);
    }

    public async Task PagarAsync(Guid id)
    {
        logger.LogInformation("Pagando pedido {PedidoId}", id);

        var pedido = await context.Pedidos.FindAsync(id)
            ?? throw new KeyNotFoundException($"Pedido {id} não encontrado.");

        pedido.Pagar();
        await context.SaveChangesAsync();

        logger.LogInformation("Pedido {PedidoId} pago com sucesso", id);
    }
}

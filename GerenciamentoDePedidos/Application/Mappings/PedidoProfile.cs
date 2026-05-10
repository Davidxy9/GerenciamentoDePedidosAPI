using AutoMapper;
using GerenciamentoDePedidos.Application.DTOs;
using GerenciamentoDePedidos.Domain.Entities;

namespace GerenciamentoDePedidos.Application.Mappings;

public class PedidoProfile : Profile
{
    public PedidoProfile()
    {
        CreateMap<ItemPedido, ItemPedidoDto>();
        CreateMap<Pedido, PedidoDto>()
            .ForMember(dest => dest.Itens, opt => opt.MapFrom(src => src.Itens));
    }
}

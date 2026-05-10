using FluentValidation;
using GerenciamentoDePedidos.Application.DTOs;

namespace GerenciamentoDePedidos.Validators;

public class CriarItemPedidoValidator : AbstractValidator<CriarItemPedidoDto>
{
    public CriarItemPedidoValidator()
    {
        RuleFor(x => x.ProdutoNome).NotEmpty().WithMessage("Nome do produto é obrigatório.");
        RuleFor(x => x.Quantidade).GreaterThan(0).WithMessage("Quantidade deve ser maior que zero.");
        RuleFor(x => x.PrecoUnitario).GreaterThan(0).WithMessage("Preço unitário deve ser maior que zero.");
    }
}

public class CriarPedidoValidator : AbstractValidator<CriarPedidoDto>
{
    public CriarPedidoValidator()
    {
        RuleFor(x => x.ClienteNome).NotEmpty().WithMessage("Nome do cliente é obrigatório.");
        RuleFor(x => x.Itens).NotEmpty().WithMessage("O pedido deve conter ao menos um item.");
        RuleForEach(x => x.Itens).SetValidator(new CriarItemPedidoValidator());
    }
}

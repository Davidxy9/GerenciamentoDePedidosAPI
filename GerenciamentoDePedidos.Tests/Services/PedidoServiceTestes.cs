using FluentAssertions;
using GerenciamentoDePedidos.Application.DTOs;
using GerenciamentoDePedidos.Application.Services;
using GerenciamentoDePedidos.Domain.Enums;
using GerenciamentoDePedidos.Tests.Base;

namespace GerenciamentoDePedidos.Tests.Services;

public class PedidoServiceTestes : BaseTeste
{
    private readonly PedidoService _service;

    public PedidoServiceTestes()
    {
        _service = new PedidoService(Context, Mapper, CriarLogger<PedidoService>());
    }

    //  Testes de criação
    [Fact]
    public async Task Deve_CriarPedido_Quando_DadosValidos()
    {
        var dto = new CriarPedidoDto("João Silva", [
            new("Produto A", 2, 50.00m),
            new("Produto B", 1, 30.00m)
        ]);

        var resultado = await _service.CriarAsync(dto);

        resultado.Id.Should().NotBeEmpty();
        resultado.ClienteNome.Should().Be("João Silva");
        resultado.Status.Should().Be(StatusPedido.Novo);
        resultado.ValorTotal.Should().Be(130.00m);
        resultado.Itens.Should().HaveCount(2);
    }

    [Fact]
    public async Task Deve_CalcularValorTotal_Corretamente()
    {
        var dto = new CriarPedidoDto("Maria", [
            new("Item X", 3, 10.00m),
            new("Item Y", 2, 25.00m)
        ]);

        var resultado = await _service.CriarAsync(dto);

        resultado.ValorTotal.Should().Be(80.00m); // (3*10) + (2*25)
    }

    [Fact]
    public async Task NaoDeve_CriarPedido_Quando_SemItens()
    {
        var dto = new CriarPedidoDto("João Silva", []);

        var acao = async () => await _service.CriarAsync(dto);

        await acao.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*ao menos um item*");
    }

    [Fact]
    public async Task NaoDeve_CriarPedido_Quando_ItemComQuantidadeZero()
    {
        var dto = new CriarPedidoDto("João Silva", [
            new("Produto A", 0, 50.00m)
        ]);

        var acao = async () => await _service.CriarAsync(dto);

        await acao.Should().ThrowAsync<InvalidOperationException>();
    }

    [Fact]
    public async Task NaoDeve_CriarPedido_Quando_ItemComQuantidadeNegativa()
    {
        var dto = new CriarPedidoDto("João Silva", [
            new("Produto A", -1, 50.00m)
        ]);

        var acao = async () => await _service.CriarAsync(dto);

        await acao.Should().ThrowAsync<InvalidOperationException>();
    }

    // Testes de consulta
    [Fact]
    public async Task Deve_RetornarPedido_Quando_IdExistente()
    {
        var pedidoCriado = await _service.CriarAsync(new("Ana", [new("Produto", 1, 10.00m)]));

        var resultado = await _service.ObterPorIdAsync(pedidoCriado.Id);

        resultado.Should().NotBeNull();
        resultado!.Id.Should().Be(pedidoCriado.Id);
    }

    [Fact]
    public async Task Deve_RetornarNull_Quando_IdInexistente()
    {
        var resultado = await _service.ObterPorIdAsync(Guid.NewGuid());

        resultado.Should().BeNull();
    }


    //  Testes de filtro e paginação
    [Fact]
    public async Task Deve_FiltrarPedidos_Quando_FiltradoPorStatus()
    {
        var pedido2 = await _service.CriarAsync(new("Cliente 2", [new("Produto", 1, 10.00m)]));
        await _service.PagarAsync(pedido2.Id);

        var resultado = await _service.ListarAsync(StatusPedido.Novo, 1, 10);

        resultado.TotalItens.Should().Be(1);
        resultado.Pedidos.Should().OnlyContain(p => p.Status == StatusPedido.Novo);
    }

    [Fact]
    public async Task Deve_RetornarTodosPedidos_Quando_SemFiltroDeStatus()
    {
        await _service.CriarAsync(new("Cliente 1", [new("Produto", 1, 10.00m)]));
        await _service.CriarAsync(new("Cliente 2", [new("Produto", 1, 10.00m)]));

        var resultado = await _service.ListarAsync(null, 1, 10);

        resultado.TotalItens.Should().Be(2);
    }

    [Fact]
    public async Task Deve_PaginarPedidos_Corretamente()
    {
        for (var i = 1; i <= 5; i++)
            await _service.CriarAsync(new($"Cliente {i}", [new("Produto", 1, 10.00m)]));

        var pagina1 = await _service.ListarAsync(null, 1, 3);
        var pagina2 = await _service.ListarAsync(null, 2, 3);

        pagina1.Pedidos.Should().HaveCount(3);
        pagina2.Pedidos.Should().HaveCount(2);
        pagina1.TotalItens.Should().Be(5);
    }

    //  Testes de cancelamento

    [Fact]
    public async Task Deve_CancelarPedido_Quando_StatusNovo()
    {
        var pedido = await _service.CriarAsync(new("João", [new("Produto", 1, 10.00m)]));

        await _service.CancelarAsync(pedido.Id);
        var resultado = await _service.ObterPorIdAsync(pedido.Id);

        resultado!.Status.Should().Be(StatusPedido.Cancelado);
    }

    [Fact]
    public async Task NaoDeve_CancelarPedido_Quando_StatusPago()
    {
        var pedido = await _service.CriarAsync(new("João", [new("Produto", 1, 10.00m)]));
        await _service.PagarAsync(pedido.Id);

        var acao = async () => await _service.CancelarAsync(pedido.Id);

        await acao.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*'Pago'*");
    }

    [Fact]
    public async Task NaoDeve_CancelarPedido_Quando_IdInexistente()
    {
        var acao = async () => await _service.CancelarAsync(Guid.NewGuid());

        await acao.Should().ThrowAsync<KeyNotFoundException>();
    }

    //  Testes de pagamento
    [Fact]
    public async Task Deve_PagarPedido_Quando_StatusNovo()
    {
        var pedido = await _service.CriarAsync(new("João", [new("Produto", 1, 10.00m)]));

        await _service.PagarAsync(pedido.Id);
        var resultado = await _service.ObterPorIdAsync(pedido.Id);

        resultado!.Status.Should().Be(StatusPedido.Pago);
    }

    [Fact]
    public async Task NaoDeve_PagarPedido_Quando_StatusCancelado()
    {
        var pedido = await _service.CriarAsync(new("João", [new("Produto", 1, 10.00m)]));
        await _service.CancelarAsync(pedido.Id);

        var acao = async () => await _service.PagarAsync(pedido.Id);

        await acao.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*cancelado*");
    }

    [Fact]
    public async Task NaoDeve_PagarPedido_Quando_JaEstaPago()
    {
        var pedido = await _service.CriarAsync(new("João", [new("Produto", 1, 10.00m)]));
        await _service.PagarAsync(pedido.Id);

        var acao = async () => await _service.PagarAsync(pedido.Id);

        await acao.Should().ThrowAsync<InvalidOperationException>()
            .WithMessage("*já está pago*");
    }

    [Fact]
    public async Task NaoDeve_PagarPedido_Quando_IdInexistente()
    {
        var acao = async () => await _service.PagarAsync(Guid.NewGuid());

        await acao.Should().ThrowAsync<KeyNotFoundException>();
    }
}

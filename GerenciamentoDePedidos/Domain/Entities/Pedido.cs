using GerenciamentoDePedidos.Domain.Enums;

namespace GerenciamentoDePedidos.Domain.Entities;

public class Pedido
{
    public Guid Id { get; private set; }
    public string ClienteNome { get; private set; } = string.Empty;
    public DateTime DataCriacao { get; private set; }
    public StatusPedido Status { get; private set; }
    public decimal ValorTotal => _itens.Sum(i => i.Subtotal);

    private readonly List<ItemPedido> _itens = [];
    public IReadOnlyCollection<ItemPedido> Itens => _itens.AsReadOnly();

    protected Pedido() { }

    public static Pedido Criar(string clienteNome, IEnumerable<ItemPedido> itens)
    {
        var itensList = itens.ToList();

        if (itensList.Count == 0)
            throw new InvalidOperationException("O pedido deve conter ao menos um item.");

        var pedido = new Pedido
        {
            Id = Guid.NewGuid(),
            ClienteNome = clienteNome,
            DataCriacao = DateTime.UtcNow,
            Status = StatusPedido.Novo
        };

        pedido._itens.AddRange(itensList);
        return pedido;
    }

    public void Pagar()
    {
        if (Status == StatusPedido.Cancelado)
            throw new InvalidOperationException("Pedido cancelado não pode ser pago.");

        if (Status == StatusPedido.Pago)
            throw new InvalidOperationException("Pedido já está pago.");

        Status = StatusPedido.Pago;
    }

    public void Cancelar()
    {
        if (Status == StatusPedido.Pago)
            throw new InvalidOperationException("Pedido com status 'Pago' não pode ser cancelado.");

        Status = StatusPedido.Cancelado;
    }
}

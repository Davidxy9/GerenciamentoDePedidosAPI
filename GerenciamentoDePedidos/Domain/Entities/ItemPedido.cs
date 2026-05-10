namespace GerenciamentoDePedidos.Domain.Entities;

public class ItemPedido
{
    public int Id { get; private set; }
    public Guid PedidoId { get; private set; }
    public string ProdutoNome { get; private set; } = string.Empty;
    public int Quantidade { get; private set; }
    public decimal PrecoUnitario { get; private set; }

    public decimal Subtotal => Quantidade * PrecoUnitario;

    protected ItemPedido() { }

    public ItemPedido(string produtoNome, int quantidade, decimal precoUnitario)
    {
        if (quantidade <= 0)
            throw new InvalidOperationException("Quantidade deve ser maior que zero.");

        if (precoUnitario <= 0)
            throw new InvalidOperationException("Preço unitário deve ser maior que zero.");

        ProdutoNome = produtoNome;
        Quantidade = quantidade;
        PrecoUnitario = precoUnitario;
    }
}

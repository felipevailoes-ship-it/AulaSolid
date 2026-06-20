namespace AulaSolid.Repositories
{
    public class PedidoRepository : Interfaces.IPedidoRepository
    {
        public void Salvar(Models.Pedido pedido)
        {
            Console.WriteLine($"Salvando pedido de {pedido.Cliente} no valor de R${pedido.ValorTotal} no Banco de Dados...");
        }
    }
}

namespace AulaSolid.Interfaces
{
    public interface IPedidoRepository
    {
        void Salvar(Models.Pedido pedido);
    }
}
// Define o contrato de que alguém deve saber salvar um pedido.
// Utiliza dos parametros da classe Pedido no Model para isso.
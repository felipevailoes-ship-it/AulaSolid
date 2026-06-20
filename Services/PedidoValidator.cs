namespace AulaSolid.Services
{
    public class PedidoValidator
    {
        public void Validar(Models.Pedido pedido)
        {
            if (pedido.ValorTotal <= 0)
            {
                throw new ArgumentException("Valor do pedido inválido.");
            }
        }
    }
}
// Regra de negócio para que o pedido não seja no valor 0, tratado como exceção
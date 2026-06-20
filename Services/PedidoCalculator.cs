namespace AulaSolid.Services
{
    public class PedidoCalculator
    {
        public void CalcularDesconto(Models.Pedido pedido)
        {
            if (pedido.ValorTotal > 1000)
            {
                pedido.ValorTotal -= 100; // Desconto VIP
            }
        }
    }
}
// Regra de negócio isolada caso seja necessária alterações.
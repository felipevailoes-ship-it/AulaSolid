namespace AulaSolid.Services
{
    public class WhatsAppService : Interfaces.INotificacaoService
    {
        public void Enviar(Models.Pedido pedido)
        {
            Console.WriteLine($"Enviando WhatsApp para {pedido.Telefone}: Seu pedido foi processado com sucesso!");
        }
    }
}

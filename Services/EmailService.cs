namespace AulaSolid.Services
{
    public class EmailService : Interfaces.INotificacaoService
    {
        public void Enviar(Models.Pedido pedido)
        {
            Console.WriteLine($"Enviando e-mail para {pedido.EmailCliente}: Seu pedido foi processado com sucesso!");
        }
    }
}
// Implementação para cumprir o contrato com a classe inotificacaoservice
// Novamente um exemplo de O do Solid
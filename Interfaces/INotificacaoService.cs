namespace AulaSolid.Interfaces
{
    public interface INotificacaoService
    {
        void Enviar(Models.Pedido pedido);
    }
}
// Faz o envio das informações solicitados pelo model pedido
// Ela é a chave do O do SOLID, Open/CLosed
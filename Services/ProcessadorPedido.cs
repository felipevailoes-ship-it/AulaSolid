namespace AulaSolid.Services
{
    public class ProcessadorPedido
    {
        private readonly Interfaces.IPedidoRepository _repository;
        //Chama a interface IPedidoRepository
        //quem implementa é PedidoRepository
        private readonly Interfaces.INotificacaoService _notificacao;
        //Chama a interface INotificacaoService
        //quem implementa é EmailService ou WhatsAppService
        private readonly PedidoValidator _validator;
        //Não usa interface - Classe direta
        //Validar o pedido é sua responsabilidade
        private readonly PedidoCalculator _calculator;
        //Não usa interface - Classe direta
        //Calcular o desconto é sua responsabilidade

        public ProcessadorPedido(
            Interfaces.IPedidoRepository repository,
            Interfaces.INotificacaoService notificacao,
            PedidoValidator validator,
            PedidoCalculator calculator)
        {
            _repository = repository;
            _notificacao = notificacao;
            _validator = validator;
            _calculator = calculator;
        }

        public void Processar(Models.Pedido pedido)
        {
            _validator.Validar(pedido);
            _calculator.CalcularDesconto(pedido);
            _repository.Salvar(pedido);
            _notificacao.Enviar(pedido);
        }
    }
}
// Faz a orquestra das ações das outras classes
// Não sabe como funciona, ele só chama quem sabe
// Diferente do código antigo que fazia todas essas ações
// Construtor processadorpedido faz tudo via injeção de dependencia
// Ele depende das interfaces e não de classes concretas, é o D do SOLID 
using AulaSolid.Services;
using AulaSolid.Repositories;
using AulaSolid.Models;

var pedido = new Pedido
{
    Cliente = "Felipe",
    ValorTotal = 1500,
    EmailCliente = "felipe@email.com",
    Telefone = "49999788456"
};

var validator = new PedidoValidator();
var calculator = new PedidoCalculator();
var repository = new PedidoRepository();
var notificacao = new EmailService();

var processador = new ProcessadorPedido(repository, notificacao, validator, calculator);
processador.Processar(pedido);


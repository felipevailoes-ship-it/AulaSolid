using System.Runtime.CompilerServices;

namespace AulaSolid.Models
{
    public class Pedido
    {
        public string Cliente { get; set; }
        public double ValorTotal { get; set; }
        public string EmailCliente { get; set; }
        public string Telefone { get; set; }
    }
}
// Molde dos dados, define quais informações um pedido tem sem regre ou lógica.
// Isso respeita o S no SOLID de Single Responsibility, ela tem uma única responsabilidade que é representar os dados do pedido
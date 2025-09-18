using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_3_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Pedido pedido = new Pedido();
            Cliente cliente = new Cliente();
            pedido.cliente = cliente;
            pedido.Npedido = 312;
            cliente.nome = "Carlos";
            pedido.NPedido();


        }
        public class Cliente 
        {
            public string nome;
            public string cpf;
        }
        public class Pedido
        {
            public int Npedido;
            public Cliente cliente;

            public void NPedido()
            {
                Console.WriteLine($"Pedido {Npedido} Cliente {cliente.nome}");
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_18_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            restaurante restaurante = new restaurante();
            restaurante.fazerPedido();
        }
        public class cozinha
        {
            public void prepararComida()
            {
                Console.WriteLine("Comida sendo preparada");
            }
        }
        public class restaurante
        {
            public cozinha cozinha;
            public restaurante()
            {
                cozinha = new cozinha();
            }
            public void fazerPedido()
            {
                cozinha.prepararComida();
            }
        }
    }
}

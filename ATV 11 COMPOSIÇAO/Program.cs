using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_11_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Computador computador = new Computador();
            computador.LigarComp();


        }
        public class Processador
        { 
            public void iniciar()
            {
                Console.WriteLine("Processador iniciado");
            }
        }
        public class Computador
        {
            public Processador processador;

            public void LigarComp()
            {
                Processador processador = new Processador();
                processador.iniciar();
            }

        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_12_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Casa casa = new Casa();
            casa.AbrirPortaCasa();
        }
        public class Porta
        {
            public void abrir()
            {
                Console.WriteLine("Porta aberta");
            }
            
        }
        public class Casa
        {
            public Porta porta;
            public Casa()
            {
                porta = new Porta();
            }
            public void AbrirPortaCasa()
            {
                porta.abrir();
            }
        }
    }
}

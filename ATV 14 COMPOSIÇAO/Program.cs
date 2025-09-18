using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_14_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Escola escola = new Escola();
            escola.IniciarAula();

        }
        public class SalaDeAula
        {
            public void Abrirsala()
            {
                Console.WriteLine("Sala aberta");
            }
        }
        public class Escola
        {
            public SalaDeAula salaDeAula;
            public void IniciarAula()
            {
                salaDeAula = new SalaDeAula();
                salaDeAula.Abrirsala();
            }
        }
    }
}

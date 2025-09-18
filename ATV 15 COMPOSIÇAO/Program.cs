using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_15_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            celular celular = new celular();
            celular.ligarCelular();
        }

        public class chip
        {
            public void ligar()
            {
                Console.WriteLine("Chip ligado");
            }
        }
        public class celular
        {
            public chip chip;
            public celular()
            {
                chip = new chip();
            }
            public void ligarCelular()
            {
                chip.ligar();
            }
        }
    }
}

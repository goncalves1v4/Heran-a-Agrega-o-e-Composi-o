using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_20_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {

           impressora impressora = new impressora();
            impressora.ImprimirDocumento();

        }
        public class Cartucho
        { 
             public void usar()
             {
                Console.WriteLine("Cartucho em uso");
             }
        }
        public class impressora
        {
            public Cartucho cartucho;

            public void Impressora()
            {
                cartucho = new Cartucho();
            }
            public void ImprimirDocumento()
            {
                cartucho.usar();
            }
        
        
        }
    }
}

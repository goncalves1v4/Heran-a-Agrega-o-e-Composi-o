using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_17_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        { 
            tv tv = new tv();
            tv.ligarTv();
        }
        public class ControleRemoto
        { 
             public void ligartv()
             {
                Console.WriteLine("TV ligada pelo controle");
             }
        }
        public class tv
        {
            public ControleRemoto controleRemoto;
            public tv()
            {
                controleRemoto = new ControleRemoto();
            }
            public void ligarTv()
            {
                controleRemoto.ligartv();
            }
        }
    }
}

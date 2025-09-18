using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_19_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            PilotoAut pilotoAut = new PilotoAut();
            Aviao aviao = new Aviao();
        }
        public class PilotoAut
        { 
          public void Ativar()
            {
                Console.WriteLine("Piloto automático ativado");
            }
        }
        public class Aviao
        {
            public PilotoAut PilotoAut;
            public Aviao()
            {  
                   PilotoAut = new PilotoAut();
                   PilotoAut.Ativar();

            }

        }
    }
}

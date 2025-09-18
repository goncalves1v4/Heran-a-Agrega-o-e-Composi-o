using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_16_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Livro livro = new Livro();
            livro.lerLivro();
        }
        public class pagina
        {
            public void ler()
            { 
               Console.WriteLine("pagina sendo lida");
            }
        }
        public class Livro
        {
            public pagina pagina;
            public Livro()
            {
                pagina = new pagina();
            }
            public void lerLivro()
            {
                pagina.ler();
            }
        }
    }
}

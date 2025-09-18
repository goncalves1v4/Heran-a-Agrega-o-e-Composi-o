using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_10_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Cantor cantor = new Cantor();
            musica musica = new musica();
            musica.titulo = "aaaaa";    
            cantor.nome="Frejat";
            cantor.estilomsc = "Rock";
            musica.cantor = cantor;
            musica.ExibirCantor();
        }
        public class Cantor
        {
            public string nome;
            public string estilomsc;
        }
        public class musica
        {
            public string titulo;
            public Cantor cantor;

            public void ExibirCantor()
            { 
                Console.WriteLine($"musica {titulo} cantor {cantor.nome} estilo musica {cantor.estilomsc}"); 
            }

        }

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Principal;
using System.Text;
using System.Threading.Tasks;

namespace ATV_9_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Diretor diretor = new Diretor();
            Filme filme = new Filme();
            filme.diretor = diretor;
            filme.titulo = "aaaa";
            diretor.nome = "bbbb";
            diretor.nacionalidade = "cccc";
            filme.Exibirfilme();
        }
        public class Diretor
        {
            public string nome;
            public string nacionalidade;

        }
        public class Filme
        {
            public string titulo;
            public Diretor diretor;

            public void Exibirfilme()
            {
                Console.WriteLine($"titulo do filme {titulo} diretor {diretor.nome}  e nacionalidade  {diretor.nacionalidade}");
            }

        }
    }
}

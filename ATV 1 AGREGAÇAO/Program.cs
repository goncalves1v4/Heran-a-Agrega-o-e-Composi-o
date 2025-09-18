using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_1_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {

            autor Autor = new autor();
            Livro livro = new Livro();
            livro.autor = Autor;
            livro.titulo = "cachorro";

            Autor.nome = "Carlos";
            Autor.nacionalidade = "Brasileiro";
            livro.ExibirAutor();

        }
        public class autor
        {
            public string  nome;
            public string nacionalidade;
        }

        public class Livro
        {
            public string titulo;
            public autor autor;
            public void ExibirAutor()
            {
                Console.WriteLine($"Livro {titulo} autor {autor.nome} nacionalidade {autor.nacionalidade}");
            }
        }




    }
}

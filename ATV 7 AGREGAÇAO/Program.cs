using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_7_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
        }
        public class aluno
        {
            public string nome;
            public string curso;
        }
        public class curso
        {
            public string nomecurso;
            public aluno aluno;
            public void ExibirCurso()
            {
                Console.WriteLine($"Aluno {aluno.nome} Curso {nomecurso} ");
            }
        }
    }
}

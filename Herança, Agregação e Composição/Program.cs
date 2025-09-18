using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Herança__Agregação_e_Composição
{
    internal class Program
    {
        static void Main(string[] args)
        {
            turma turma = new turma();
            aluno aluno = new aluno();
            aluno.nome = "joao";
            turma.aluno = aluno;
            turma.nometurma = "2a";
            turma.exibirturma();



        }

        public class turma
        {
            public string nometurma;
            public aluno aluno;
            public void exibirturma()
            {

                Console.WriteLine($" aluno {aluno.nome} turma {nometurma}");
            }
        }

        public class aluno
        {
            public string nome;
        }



    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATIVIDADE_2_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Professor professor = new Professor();
            Disciplina disciplina = new Disciplina();
            disciplina.professor = professor;
            disciplina.nomeDisciplina = "Matematica";
            professor.nome = "Carlos";
            disciplina.ProfDisciplina();

        }
        public class Professor
        {
            public string nome;
            public string Especialidade;
        }
        public class Disciplina
        {
            public string nomeDisciplina;
            public Professor professor;
            public void ProfDisciplina()
            {
                Console.WriteLine($"Disciplina {nomeDisciplina} Professor {professor.nome} ");
            }
        }
    }
}

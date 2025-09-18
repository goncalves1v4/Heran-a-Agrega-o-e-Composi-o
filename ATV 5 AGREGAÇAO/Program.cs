using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_5_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            paciente Paciente = new paciente();
            Medico medico = new Medico();
            Paciente.medico = medico;
            Paciente.nome = "Carlos";
            medico.nome = "Dr. Silva";
            medico.especialidade = "Cardiologista";
            Console.WriteLine($"Paciente: {Paciente.nome}, Médico: {medico.nome}, Especialidade: {medico.especialidade}");
        }
        public class Medico
        {
            public string nome;
            public string especialidade;
        }   
        public class paciente 
        {
            public string nome;
            public Medico medico;

            public void ExibirPaciente()
            {
                Console.WriteLine($"Paciente {nome} Médico {medico.nome} Especialidade {medico.especialidade}");
            }   
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_6_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Funcionario funcionario = new Funcionario();
            Empresa empresa = new Empresa();
            empresa.funcionario = funcionario;
            empresa.nomeempresa = "Google";
            funcionario.nome = "Carlos";
            funcionario.cargo = "Desenvolvedor";
            empresa.ExibirEmpresa();


        }
        public class Funcionario
        {
            public string nome;
            public string cargo;
        }
        public class Empresa
        {
            public string nomeempresa;
            public Funcionario funcionario;



            public void ExibirEmpresa()
            {
                Console.WriteLine($"Empresa {nomeempresa} Funcionario {funcionario.nome} Cargo {funcionario.cargo}");
            }
        }
    }
}

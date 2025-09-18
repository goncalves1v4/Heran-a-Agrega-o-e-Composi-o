using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_8_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            motorista motorista = new motorista();
            Carro carro = new Carro();
            carro.motorista = motorista;
            carro.modelo = "Gol";
            motorista.nome = "Carlos";
            motorista.cnh = "123456";
            carro.ExibirCarro();
        }
        public class motorista
        {
            public string nome;
            public string cnh;
        }
        public class Carro
        {
            public string modelo;
            public motorista motorista; 

            public void ExibirCarro()
            {
                Console.WriteLine($"Carro {modelo} Motorista {motorista.nome} CNH {motorista.cnh}");
            }
        }
    }

}

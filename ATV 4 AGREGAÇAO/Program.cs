using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_4_AGREGAÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Time time = new Time();
            Jogador jogador = new Jogador();
            time.jogador = jogador;
            jogador.nome = "Carlos";
            jogador.posicao = "Atacante";
            time.time = "Palmeiras";
            time.ExibirTime();
        }
        public class Jogador
        {
            public string nome;
            public string posicao;
        }
        public class Time
        {
            public string time;
            public Jogador jogador;

            public void ExibirTime()
            {
                Console.WriteLine($"jogador{jogador.nome} da posiçao {jogador.posicao} do time {time}");
            }
        }
    }
}

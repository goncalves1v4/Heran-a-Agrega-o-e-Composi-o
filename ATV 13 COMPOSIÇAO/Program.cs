using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ATV_13_COMPOSIÇAO
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Carro carro = new Carro();
            carro.LigarCarro();
        }
        public class Motor
        {
            public void ligar()
            {
                Console.WriteLine("Motor ligado");
            }
        }
        public class Carro
        {
            public Motor motor;
            public Carro()
            {
                motor = new Motor();
            }
            public void LigarCarro()
            {
                motor.ligar();
            }
        }







    }
}

using System;
using System.Collections.Generic;

namespace EvolucaoDoNameof
{
    class Ponto
    {
        public int X { get; set; }

        public void Mover() { }

        public void Mover(int deslocamento) { }
    }

    class Program
    {
        static void Main()
        {
            Ponto ponto = new Ponto();
            Console.WriteLine(nameof(Ponto.X));
            Console.WriteLine(nameof(ponto.X));
            Console.WriteLine(nameof(Ponto.Mover));
            Console.WriteLine(nameof(List<>));
        }
    }
}

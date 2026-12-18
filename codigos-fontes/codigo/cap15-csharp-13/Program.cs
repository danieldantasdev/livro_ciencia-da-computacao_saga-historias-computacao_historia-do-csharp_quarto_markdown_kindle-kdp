using System;
using System.Collections.Generic;

namespace ParametrosColecoes
{
    class Program
    {
        static int Somar(params ReadOnlySpan<int> valores)
        {
            var total = 0;
            foreach (var valor in valores)
            {
                total += valor;
            }

            return total;
        }

        static string Juntar(params IEnumerable<string> partes)
        {
            return string.Join(", ", partes);
        }

        static void Main()
        {
            Console.WriteLine(Somar(1, 2, 3));
            Console.WriteLine(Somar());
            Console.WriteLine(Juntar("a", "b"));
        }
    }
}

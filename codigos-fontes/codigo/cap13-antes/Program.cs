using System;
using System.Collections.Generic;

namespace Antes
{
    class Program
    {
        static int Main()
        {
            var nomes = new List<string> { "Ana", "Rui" };

            foreach (var nome in nomes)
            {
                Console.WriteLine(Nivel.Mensagens.Saudacao(nome));
            }

            return 0;
        }
    }
}

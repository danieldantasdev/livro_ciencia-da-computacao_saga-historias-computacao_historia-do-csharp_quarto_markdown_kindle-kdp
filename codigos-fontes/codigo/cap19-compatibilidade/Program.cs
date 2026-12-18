using System;

namespace Compatibilidade
{
    public static class Programa
    {
        public static int Tamanho(string texto)
        {
            return texto.Length;
        }

        public static void Main()
        {
            Console.WriteLine(Tamanho("livro"));
            try
            {
                Console.WriteLine(Tamanho(null));
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("referência nula");
            }
        }
    }
}

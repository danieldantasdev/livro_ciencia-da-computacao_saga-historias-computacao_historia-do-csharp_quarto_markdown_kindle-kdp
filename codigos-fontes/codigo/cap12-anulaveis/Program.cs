using System;

namespace Anulaveis
{
    class Pessoa
    {
        public string Nome { get; }
        public string? NomeDoMeio { get; }

        public Pessoa(string nome, string? nomeDoMeio)
        {
            Nome = nome;
            NomeDoMeio = nomeDoMeio;
        }
    }

    class Program
    {
        static int TamanhoSeguro(string? texto)
        {
            if (texto == null)
            {
                return 0;
            }

            return texto.Length;
        }

        static int TamanhoSemChecar(string? texto)
        {
            return texto.Length;
        }

        static void Main()
        {
            var ana = new Pessoa("Ana", "Maria");
            var rui = new Pessoa("Rui", null);

            Console.WriteLine("Ana: " + TamanhoSeguro(ana.NomeDoMeio));
            Console.WriteLine("Rui: " + TamanhoSeguro(rui.NomeDoMeio));

            try
            {
                Console.WriteLine(TamanhoSemChecar(rui.NomeDoMeio));
            }
            catch (NullReferenceException)
            {
                Console.WriteLine("Rui: NullReferenceException");
            }
        }
    }
}

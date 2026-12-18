using System;
using System.Collections.Generic;
using System.Linq;

namespace ExtensoesEPropriedades
{
    class Mensagem
    {
        public string Texto
        {
            get;
            set => field = value?.Trim() ?? "";
        }
    }

    class Caixa
    {
        public string Nome { get; set; }
    }

    static class Extensoes
    {
        extension(IEnumerable<int> numeros)
        {
            public bool EstaVazia => !numeros.Any();
        }
    }

    class Program
    {
        static void Main()
        {
            var mensagem = new Mensagem();
            mensagem.Texto = "  oi  ";
            Console.WriteLine("[" + mensagem.Texto + "]");

            Caixa caixa = null;
            caixa?.Nome = "x";
            Console.WriteLine(caixa == null);

            Console.WriteLine(new int[0].EstaVazia);
        }
    }
}

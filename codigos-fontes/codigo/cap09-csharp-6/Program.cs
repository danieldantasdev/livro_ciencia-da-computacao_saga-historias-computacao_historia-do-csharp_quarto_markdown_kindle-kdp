using System;
using System.Collections.Generic;
using static System.Math;

namespace RecursosDoCSharp6
{
    class Pessoa
    {
        public string Nome { get; } = "Ada";
        public string Apelido { get; set; }
        public string Saudacao => $"Olá, {Nome}!";
        public int TamanhoDoApelido => Apelido?.Length ?? 0;
    }

    class Program
    {
        static void Validar(string parametro)
        {
            if (parametro == null)
            {
                throw new ArgumentNullException(nameof(parametro));
            }
        }

        static void Tentar(string mensagem)
        {
            try
            {
                try
                {
                    throw new InvalidOperationException(mensagem);
                }
                catch (InvalidOperationException excecao) when (excecao.Message.StartsWith("fatal"))
                {
                    Console.WriteLine("Filtro aceitou: " + excecao.Message);
                }
            }
            catch (InvalidOperationException excecao)
            {
                Console.WriteLine("Filtro recusou: " + excecao.Message);
            }
        }

        static void Main()
        {
            Pessoa pessoa = new Pessoa();
            Console.WriteLine(pessoa.Saudacao);
            Console.WriteLine($"Tamanho do apelido: {pessoa.TamanhoDoApelido}");
            pessoa.Apelido = "Lovelace";
            Console.WriteLine($"Tamanho do apelido: {pessoa.TamanhoDoApelido}");

            try { Validar(null); }
            catch (ArgumentNullException excecao) { Console.WriteLine("nameof deu: " + excecao.ParamName); }

            Console.WriteLine($"Raiz de 16: {Sqrt(16)}");

            Dictionary<string, int> numeros = new Dictionary<string, int> { ["um"] = 1, ["dois"] = 2 };
            Console.WriteLine($"dois = {numeros["dois"]}");

            Tentar("fatal: disco cheio");
            Tentar("falha comum");
        }
    }
}

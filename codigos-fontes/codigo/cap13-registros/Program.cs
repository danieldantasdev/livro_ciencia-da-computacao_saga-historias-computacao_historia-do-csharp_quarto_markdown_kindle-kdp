using System;

namespace Registros
{
    record Pessoa(string Nome, string Sobrenome);

    class Contato
    {
        public string Nome { get; init; }
        public string Email { get; init; }
    }

    class Program
    {
        static void Main()
        {
            var ana = new Pessoa("Ana", "Silva");
            var outra = ana with { Sobrenome = "Souza" };
            var igual = outra with { Sobrenome = "Silva" };

            Console.WriteLine(ana);
            Console.WriteLine(outra);
            Console.WriteLine("Iguais por valor: " + (ana == igual));
            Console.WriteLine("Mesmo objeto: " + ReferenceEquals(ana, igual));

            var (nome, sobrenome) = ana;
            Console.WriteLine(nome + " " + sobrenome);

            var contato = new Contato { Nome = "Rui", Email = "rui@exemplo.com" };
            Console.WriteLine(contato.Nome + " " + contato.Email);
        }
    }
}

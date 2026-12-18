using System;
using System.Collections.Generic;

namespace ConstrutoresEColecoes
{
    class ContaBancaria(string numero, string titular)
    {
        public string Numero { get; } = numero;
        public string Titular { get; } = titular;

        public override string ToString() => "Conta " + Numero + " de " + Titular;
    }

    class Program
    {
        static void Main()
        {
            var conta = new ContaBancaria("123-4", "Ana");
            Console.WriteLine(conta);

            int[] primeiros = [1, 2, 3];
            int[] ultimos = [4, 5, 6];
            int[] todos = [.. primeiros, .. ultimos, 7];
            List<int> lista = [10, 20];
            int[] vazio = [];

            Console.WriteLine(string.Join(" ", todos));
            Console.WriteLine(lista.Count + " e " + vazio.Length);
        }
    }
}

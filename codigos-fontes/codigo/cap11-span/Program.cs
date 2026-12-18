using System;

namespace SpanEmCSharp72
{
    class Program
    {
        static void Dobrar(Span<int> trecho)
        {
            for (int i = 0; i < trecho.Length; i++)
            {
                trecho[i] *= 2;
            }
        }

        static int Somar(ReadOnlySpan<int> trecho)
        {
            int soma = 0;
            foreach (int numero in trecho)
            {
                soma += numero;
            }
            return soma;
        }

        static void Main()
        {
            int[] numeros = { 1, 2, 3, 4, 5, 6 };
            Span<int> meio = new Span<int>(numeros, 2, 3);
            Dobrar(meio);
            Console.WriteLine("Vetor depois: " + string.Join(" ", numeros));
            Console.WriteLine("Soma do trecho: " + Somar(meio));

            Span<int> pilha = stackalloc int[3];
            pilha[0] = 7;
            pilha[1] = 8;
            pilha[2] = 9;
            Console.WriteLine("Soma da pilha: " + Somar(pilha));

            ReadOnlySpan<char> ano = "C# 7.2 de 2017".AsSpan(10, 4);
            Console.WriteLine("Ano: " + new string(ano.ToArray()));
        }
    }
}

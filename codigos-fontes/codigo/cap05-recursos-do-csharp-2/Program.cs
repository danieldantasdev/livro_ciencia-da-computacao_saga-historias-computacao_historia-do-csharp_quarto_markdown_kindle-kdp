using System;
using System.Collections.Generic;

namespace RecursosDoCSharp2
{
    class Par<T> where T : IComparable<T>
    {
        private T primeiro;
        private T segundo;

        public Par(T primeiro, T segundo)
        {
            this.primeiro = primeiro;
            this.segundo = segundo;
        }

        public T Maior()
        {
            return primeiro.CompareTo(segundo) >= 0 ? primeiro : segundo;
        }
    }

    static class Sequencias
    {
        public static T Maior<T>(T a, T b) where T : IComparable<T>
        {
            return a.CompareTo(b) >= 0 ? a : b;
        }

        public static IEnumerable<int> Quadrados(int quantidade)
        {
            Console.WriteLine("Iterador: o corpo começou");
            for (int i = 1; i <= quantidade; i++)
            {
                if (i > 5)
                {
                    yield break;
                }
                yield return i * i;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            Par<int> numeros = new Par<int>(3, 9);
            Par<string> palavras = new Par<string>("ameixa", "banana");
            Console.WriteLine("Genérico: " + numeros.Maior() + " e " + palavras.Maior());
            Console.WriteLine("Método genérico: " + Sequencias.Maior(20, 15));

            Console.WriteLine("Mesmo tipo em tempo de execução: " +
                (new List<int>().GetType() == new List<string>().GetType()));
            Console.WriteLine("Argumento de tipo: " + typeof(List<int>).GetGenericArguments()[0]);

            IEnumerable<int> quadrados = Sequencias.Quadrados(8);
            Console.WriteLine("Iterador: chamado, ainda sem executar");
            foreach (int valor in quadrados)
            {
                Console.WriteLine("Iterador: " + valor);
            }

            int? idade = null;
            int? outra = 7;
            Console.WriteLine("Anulável: HasValue = " + idade.HasValue + ", valor ou padrão = " + (idade ?? -1));
            Console.WriteLine("Operador elevado: " + (idade + outra).HasValue + ", " + (outra + outra));

            List<string> nomes = new List<string>();
            nomes.Add("Maria");
            nomes.Add("Ana");
            nomes.Add("Roberto");
            int limite = 4;
            Comparison<string> porTamanho = delegate (string a, string b)
            {
                return a.Length.CompareTo(b.Length);
            };
            nomes.Sort(porTamanho);
            int curtos = nomes.FindAll(delegate (string nome) { return nome.Length < limite; }).Count;
            Console.WriteLine("Método anônimo: " + string.Join(", ", nomes.ToArray()) + "; curtos: " + curtos);

            Conta conta = new Conta(100m);
            conta.Depositar(50m);
            Console.WriteLine("Classe parcial: " + conta.Descrever());
        }
    }
}

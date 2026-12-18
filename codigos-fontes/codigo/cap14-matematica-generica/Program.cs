using System;
using System.Numerics;

namespace MatematicaGenerica
{
    interface IMonoide<TSelf> where TSelf : IMonoide<TSelf>
    {
        static abstract TSelf operator +(TSelf a, TSelf b);
        static abstract TSelf Zero { get; }
    }

    struct Inteiro : IMonoide<Inteiro>
    {
        public int Valor;

        public Inteiro(int valor)
        {
            Valor = valor;
        }

        public static Inteiro operator +(Inteiro a, Inteiro b) => new Inteiro(a.Valor + b.Valor);

        public static Inteiro Zero => new Inteiro(0);
    }

    class Program
    {
        static T SomarTudo<T>(params T[] elementos) where T : IMonoide<T>
        {
            T resultado = T.Zero;
            foreach (var elemento in elementos)
            {
                resultado += elemento;
            }

            return resultado;
        }

        static T Somar<T>(T[] valores) where T : INumber<T>
        {
            T total = T.Zero;
            foreach (var valor in valores)
            {
                total += valor;
            }

            return total;
        }

        static void Main()
        {
            Inteiro soma = SomarTudo(new Inteiro(3), new Inteiro(4), new Inteiro(5));
            Console.WriteLine("Interface própria: " + soma.Valor);
            Console.WriteLine("Inteiros: " + Somar(new[] { 1, 2, 3 }));
            Console.WriteLine("Reais: " + Somar(new[] { 1.5, 2.5 }));
        }
    }
}

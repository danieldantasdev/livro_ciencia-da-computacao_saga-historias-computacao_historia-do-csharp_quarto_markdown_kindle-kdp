using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Comparacao
{
    public abstract record Forma;
    public sealed record Quadrado(int Lado) : Forma;
    public sealed record Retangulo(int Largura, int Altura) : Forma;

    public static class Programa
    {
        public static T Maior<T>(T a, T b) where T : IComparable<T> =>
            a.CompareTo(b) > 0 ? a : b;

        public static int Area(Forma forma) => forma switch
        {
            Quadrado q => q.Lado * q.Lado,
            Retangulo r => r.Largura * r.Altura,
            _ => throw new ArgumentException("forma desconhecida"),
        };

        public static async Task<int> ObterAsync()
        {
            await Task.Delay(10);
            return 42;
        }

        public static async Task Main()
        {
            Console.WriteLine(Maior(3, 7));

            var nomes = new Dictionary<int, string> { [1] = "Ana" };
            string? nome = nomes.GetValueOrDefault(2);
            Console.WriteLine(nome ?? "sem valor");

            Console.WriteLine(await ObterAsync());

            Console.WriteLine(Area(new Quadrado(3)) + " e " + Area(new Retangulo(2, 5)));
        }
    }
}

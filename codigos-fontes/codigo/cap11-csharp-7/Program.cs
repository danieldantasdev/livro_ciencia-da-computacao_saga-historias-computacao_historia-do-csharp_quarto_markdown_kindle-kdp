using System;

namespace RecursosDoCSharp7
{
    class Ponto
    {
        public int X { get; }

        public int Y { get; }

        public Ponto(int x, int y)
        {
            X = x;
            Y = y;
        }

        public void Deconstruct(out int x, out int y)
        {
            x = X;
            y = Y;
        }
    }

    class Program
    {
        static (int minimo, int maximo) Limites(int[] numeros)
        {
            int minimo = numeros[0];
            int maximo = numeros[0];
            foreach (int numero in numeros)
            {
                if (numero < minimo) { minimo = numero; }
                if (numero > maximo) { maximo = numero; }
            }
            return (minimo, maximo);
        }

        static string Descrever(object valor)
        {
            switch (valor)
            {
                case null:
                    return "nulo";
                case int n when n < 0:
                    return "inteiro negativo";
                case int n:
                    return "inteiro " + n;
                case string texto:
                    return "texto de " + texto.Length + " letras";
                default:
                    return "outro tipo";
            }
        }

        static int Fatorial(int n)
        {
            if (n < 0)
            {
                throw new ArgumentOutOfRangeException(nameof(n));
            }
            return Passo(n);

            int Passo(int k)
            {
                return k <= 1 ? 1 : k * Passo(k - 1);
            }
        }

        static ref int Localizar(int[] numeros, int alvo)
        {
            for (int i = 0; i < numeros.Length; i++)
            {
                if (numeros[i] == alvo)
                {
                    return ref numeros[i];
                }
            }
            throw new InvalidOperationException("Valor não encontrado");
        }

        static void Main()
        {
            if (int.TryParse("42", out var numero))
            {
                Console.WriteLine("out var: " + numero);
            }

            var limites = Limites(new[] { 4, 7, 9 });
            Console.WriteLine("Limites: " + limites.minimo + " e " + limites.maximo);

            var (menor, maior) = Limites(new[] { -9, 0, 67 });
            Console.WriteLine("Desconstruído: " + menor + " e " + maior);

            var (x, y) = new Ponto(3, 5);
            Console.WriteLine("Ponto: " + x + ", " + y);

            Console.WriteLine(Descrever(null));
            Console.WriteLine(Descrever(-3));
            Console.WriteLine(Descrever(8));
            Console.WriteLine(Descrever("Roslyn"));
            Console.WriteLine(Descrever(2.5));

            Console.WriteLine("Fatorial de 5: " + Fatorial(5));

            int[] valores = { 1, 15, -39, 0, 7 };
            ref int lugar = ref Localizar(valores, 7);
            lugar = 9;
            Console.WriteLine("Depois do ref: " + string.Join(" ", valores));
        }
    }
}

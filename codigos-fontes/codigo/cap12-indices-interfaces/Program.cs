using System;

namespace IndicesEInterfaces
{
    interface IRegistro
    {
        void Gravar(string mensagem);

        void GravarErro(string erro) => Gravar("ERRO: " + erro);
    }

    class RegistroNoConsole : IRegistro
    {
        public void Gravar(string mensagem)
        {
            Console.WriteLine(mensagem);
        }
    }

    class Program
    {
        static void Main()
        {
            int[] numeros = { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9 };

            Index inicio = 3;
            Index fim = ^4;
            Console.WriteLine(numeros[inicio] + ", " + numeros[fim]);

            int[] trecho = numeros[inicio..fim];
            Console.WriteLine(string.Join(" ", trecho));
            Console.WriteLine("Último: " + numeros[^1]);

            IRegistro registro = new RegistroNoConsole();
            registro.GravarErro("disco cheio");
        }
    }
}

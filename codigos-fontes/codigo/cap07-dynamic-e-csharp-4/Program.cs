using System;
using System.Collections.Generic;
using Microsoft.CSharp.RuntimeBinder;

namespace RecursosDoCSharp4
{
    static class Pedido
    {
        public static string Descrever(string produto, int quantidade = 1, string moeda = "BRL")
        {
            return produto + " x" + quantidade + " em " + moeda;
        }
    }

    class Program
    {
        static int Contar(IEnumerable<object> itens)
        {
            int total = 0;
            foreach (object item in itens)
            {
                total++;
            }
            return total;
        }

        static void Main()
        {
            Console.WriteLine("Padrão: " + Pedido.Descrever("caneta"));
            Console.WriteLine("Nomeado: " + Pedido.Descrever("caderno", moeda: "USD"));
            Console.WriteLine("Fora de ordem: " + Pedido.Descrever(moeda: "EUR", produto: "lápis", quantidade: 3));

            dynamic valor = 40;
            Console.WriteLine("Dynamic soma: " + (valor + 2));
            valor = "texto";
            Console.WriteLine("Dynamic troca de tipo: " + valor.ToUpper());
            try
            {
                valor.Inexistente();
            }
            catch (RuntimeBinderException)
            {
                Console.WriteLine("Dynamic erra só na execução");
            }

            List<string> nomes = new List<string> { "ana", "bia", "caio" };
            Console.WriteLine("Covariância: " + Contar(nomes));

            Action<object> mostrar = delegate(object item) { Console.WriteLine("Contravariância: " + item); };
            Action<string> mostrarTexto = mostrar;
            mostrarTexto("olá");

            object[] array = new string[1];
            try
            {
                array[0] = 10;
            }
            catch (ArrayTypeMismatchException excecao)
            {
                Console.WriteLine("Array covariante: " + excecao.GetType().Name);
            }
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace LinqECSharp3
{
    class Produto
    {
        public string Nome { get; set; }
        public string Categoria { get; set; }
        public int Preco { get; set; }
    }

    static class Extensoes
    {
        public static bool EhPar(this int numero)
        {
            return numero % 2 == 0;
        }

        public static IEnumerable<T> Primeiros<T>(this IEnumerable<T> fonte, int quantidade)
        {
            int contados = 0;
            foreach (T item in fonte)
            {
                if (contados >= quantidade)
                {
                    yield break;
                }
                yield return item;
                contados++;
            }
        }
    }

    class Program
    {
        static void Main()
        {
            var produtos = new List<Produto>
            {
                new Produto { Nome = "caneta", Categoria = "escrita", Preco = 3 },
                new Produto { Nome = "caderno", Categoria = "papel", Preco = 15 },
                new Produto { Nome = "lápis", Categoria = "escrita", Preco = 2 },
                new Produto { Nome = "mochila", Categoria = "bolsa", Preco = 80 },
                new Produto { Nome = "régua", Categoria = "medida", Preco = 6 },
            };

            Console.WriteLine("Extensão: " + 10.EhPar() + ", " + 7.EhPar());
            Console.WriteLine("Extensão genérica: " + string.Join(", ", produtos.Select(p => p.Nome).Primeiros(2).ToArray()));

            var anonimo = new { Nome = "estojo", Preco = 12 };
            Console.WriteLine("Tipo anônimo: " + anonimo.Nome + " custa " + anonimo.Preco);

            var porConsulta = from p in produtos
                              where p.Preco < 10
                              orderby p.Nome
                              select p.Nome;
            var porMetodo = produtos.Where(p => p.Preco < 10).OrderBy(p => p.Nome).Select(p => p.Nome);
            Console.WriteLine("Sintaxe de consulta: " + string.Join(", ", porConsulta.ToArray()));
            Console.WriteLine("Sintaxe de método: " + string.Join(", ", porMetodo.ToArray()));

            var caros = from p in produtos where p.Preco >= 10 select p.Nome;
            int antes = caros.Count();
            var copia = caros.ToList();
            produtos.Add(new Produto { Nome = "estojo", Categoria = "bolsa", Preco = 12 });
            Console.WriteLine("Execução adiada: antes " + antes + ", depois " + caros.Count() + ", cópia " + copia.Count);

            var totais = from p in produtos
                         group p by p.Categoria into grupo
                         orderby grupo.Key
                         select new { Categoria = grupo.Key, Total = grupo.Sum(p => p.Preco) };
            foreach (var total in totais)
            {
                Console.WriteLine("Grupo: " + total.Categoria + " = " + total.Total);
            }

            Func<int, int> dobro = x => x * 2;
            Expression<Func<int, int>> arvore = x => x * 2;
            Console.WriteLine("Delegado: " + dobro(21));
            Console.WriteLine("Árvore: " + arvore + "; corpo " + arvore.Body.NodeType + "; executada " + arvore.Compile()(21));
        }
    }
}

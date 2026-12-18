using System;

namespace TextosBrutos
{
    class Program
    {
        static void Main()
        {
            var comum = "Pasta C:\\dados com \"aspas\" dentro";
            var bruto = """Pasta C:\dados com "aspas" dentro""";

            Console.WriteLine(comum);
            Console.WriteLine(bruto);
            Console.WriteLine(comum == bruto);

            var json = """
                {
                  "nome": "Ana"
                }
                """;
            Console.WriteLine(json);
        }
    }
}

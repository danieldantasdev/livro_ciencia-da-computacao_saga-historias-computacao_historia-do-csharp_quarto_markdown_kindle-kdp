using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace AsyncStreams
{
    class Program
    {
        static async IAsyncEnumerable<int> GerarAsync(int quantidade)
        {
            for (int i = 1; i <= quantidade; i++)
            {
                await Task.Delay(10);
                yield return i * i;
            }
        }

        static async Task Main()
        {
            await foreach (var quadrado in GerarAsync(4))
            {
                Console.WriteLine("Recebi " + quadrado);
            }

            Console.WriteLine("Fim do fluxo");
        }
    }
}

using System;
using System.Threading.Tasks;

namespace RecursosDoCSharp5
{
    class Program
    {
        static Task<int> DobrarComContinuacao(int valor)
        {
            return Task.FromResult(valor).ContinueWith(anterior => anterior.Result * 2);
        }

        static async Task<int> DobrarAsync(Task<int> origem)
        {
            Console.WriteLine("Dobrar: antes do await");
            int valor = await origem;
            Console.WriteLine("Dobrar: depois do await");
            return valor * 2;
        }

        static async Task FalharAsync()
        {
            await Task.FromResult(0);
            throw new InvalidOperationException("falha no método assíncrono");
        }

        static async Task ExecutarAsync()
        {
            int comContinuacao = await DobrarComContinuacao(20);
            Console.WriteLine("Continuação: " + comContinuacao);

            TaskCompletionSource<int> fonte = new TaskCompletionSource<int>();
            Task<int> espera = DobrarAsync(fonte.Task);
            Console.WriteLine("Chamador seguiu: " + espera.IsCompleted);
            fonte.SetResult(5);
            Console.WriteLine("Resultado: " + await espera);

            Task falha = FalharAsync();
            Console.WriteLine("Exceção guardada na tarefa: " + falha.IsFaulted);
            try
            {
                await falha;
            }
            catch (InvalidOperationException excecao)
            {
                Console.WriteLine("Await relançou: " + excecao.Message);
            }
        }

        static void Main()
        {
            ExecutarAsync().Wait();
        }
    }
}

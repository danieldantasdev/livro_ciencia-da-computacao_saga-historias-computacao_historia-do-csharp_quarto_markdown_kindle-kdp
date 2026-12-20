using System.Diagnostics;

namespace ExemplosDoLivro.Testes;

public static class ExecutorDeContainers
{
    public static ResultadoDoDotnet Docker(params string[] argumentos)
    {
        var info = new ProcessStartInfo("docker")
        {
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argumento in argumentos)
        {
            info.ArgumentList.Add(argumento);
        }

        using var processo = Process.Start(info)!;
        var saida = processo.StandardOutput.ReadToEndAsync();
        var erro = processo.StandardError.ReadToEndAsync();
        processo.WaitForExit();
        return new ResultadoDoDotnet(processo.ExitCode, saida.Result + erro.Result);
    }

    public static void ExigirSucesso(ResultadoDoDotnet resultado, string etapa)
    {
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries);
        var fim = string.Join('\n', linhas.TakeLast(60));
        Assert.True(
            resultado.CodigoDeSaida == 0,
            $"{etapa}: o docker saiu com o código {resultado.CodigoDeSaida}. Últimas linhas da saída:\n{fim}");
    }

    public static ResultadoDoDotnet Executar(string pasta, string imagem, string comando) =>
        Docker("run", "--quiet", "--rm", "-v", pasta + ":/w", "-w", "/w", imagem, "sh", "-c", comando);
}

using System.Diagnostics;

namespace ExemplosDoLivro.Testes;

public record ResultadoDoDotnet(int CodigoDeSaida, string Saida);

public static class ExecutorDeExemplos
{
    public static string RaizDoRepositorio()
    {
        var pasta = new DirectoryInfo(AppContext.BaseDirectory);
        while (pasta is not null && !Directory.Exists(Path.Combine(pasta.FullName, "codigos-fontes", "codigo")))
        {
            pasta = pasta.Parent;
        }
        return pasta?.FullName ?? throw new DirectoryNotFoundException("Raiz do repositório não encontrada.");
    }

    public static string CopiarExemplo(string nomeDaPasta)
    {
        var origem = Path.Combine(RaizDoRepositorio(), "codigos-fontes", "codigo", nomeDaPasta);
        var destino = Path.Combine(Path.GetTempPath(), "exemplos-do-livro", Guid.NewGuid().ToString("N"), nomeDaPasta);
        Directory.CreateDirectory(destino);
        foreach (var arquivo in Directory.GetFiles(origem))
        {
            File.Copy(arquivo, Path.Combine(destino, Path.GetFileName(arquivo)));
        }
        return destino;
    }

    public static ResultadoDoDotnet Dotnet(string pasta, params string[] argumentos)
    {
        var info = new ProcessStartInfo("dotnet")
        {
            WorkingDirectory = pasta,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
        };
        foreach (var argumento in argumentos)
        {
            info.ArgumentList.Add(argumento);
        }
        info.Environment["DOTNET_NOLOGO"] = "1";
        info.Environment["DOTNET_CLI_TELEMETRY_OPTOUT"] = "1";

        using var processo = Process.Start(info)!;
        var saida = processo.StandardOutput.ReadToEndAsync();
        var erro = processo.StandardError.ReadToEndAsync();
        processo.WaitForExit();
        return new ResultadoDoDotnet(processo.ExitCode, saida.Result + erro.Result);
    }
}

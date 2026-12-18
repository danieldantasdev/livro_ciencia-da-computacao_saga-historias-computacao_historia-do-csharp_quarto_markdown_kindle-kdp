namespace ExemplosDoLivro.Testes;

public class Capitulo10Testes
{
    private const string Exemplo = "cap10-nameof";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_os_nomes()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();
        string[] esperadas = ["X", "X", "Mover", "List"];
        Assert.Equal(esperadas, linhas);
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=14", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_13_recusa_o_nameof_de_tipo_generico_sem_argumentos()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=13", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS9260", resultado.Saida);
        Assert.Contains("unbound generic types in nameof operator", resultado.Saida);
    }

    [Fact]
    public void Sem_o_tipo_generico_sem_argumentos_o_exemplo_compila_no_modo_csharp_6()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);
        var arquivo = Path.Combine(pasta, "Program.cs");
        File.WriteAllText(arquivo, File.ReadAllText(arquivo).Replace("List<>", "List<int>"));

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=6", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }
}

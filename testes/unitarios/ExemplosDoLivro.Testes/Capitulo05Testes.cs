namespace ExemplosDoLivro.Testes;

public class Capitulo05Testes
{
    private const string Exemplo = "cap05-recursos-do-csharp-2";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_os_recursos_do_csharp_2()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("Genérico: 9 e banana", resultado.Saida);
        Assert.Contains("Método genérico: 20", resultado.Saida);
        Assert.Contains("Mesmo tipo em tempo de execução: False", resultado.Saida);
        Assert.Contains("Argumento de tipo: System.Int32", resultado.Saida);
        Assert.Contains("Iterador: chamado, ainda sem executar", resultado.Saida);
        Assert.Contains("Iterador: o corpo começou", resultado.Saida);
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries);
        foreach (var quadrado in new[] { "1", "4", "9", "16", "25" })
        {
            Assert.Contains("Iterador: " + quadrado, linhas);
        }
        Assert.Contains("Anulável: HasValue = False, valor ou padrão = -1", resultado.Saida);
        Assert.Contains("Operador elevado: False, 14", resultado.Saida);
        Assert.Contains("Método anônimo: Ana, Maria, Roberto; curtos: 1", resultado.Saida);
        Assert.Contains("Classe parcial: conta com saldo 150", resultado.Saida);
    }

    [Fact]
    public void Iterador_so_executa_depois_da_chamada()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        var chamado = resultado.Saida.IndexOf("Iterador: chamado, ainda sem executar", StringComparison.Ordinal);
        var corpo = resultado.Saida.IndexOf("Iterador: o corpo começou", StringComparison.Ordinal);
        Assert.InRange(chamado, 0, int.MaxValue);
        Assert.True(corpo > chamado);
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_2()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=ISO-2", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_2_recusa_expressao_lambda()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);
        File.WriteAllText(
            Path.Combine(pasta, "Lambda.cs"),
            "using System;\nclass UsaLambda { static Func<int, int> f = x => x + 1; }\n");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=ISO-2", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8023", resultado.Saida);
    }

    [Fact]
    public void Generico_sem_restricao_nao_chama_compareto()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);
        File.WriteAllText(
            Path.Combine(pasta, "SemRestricao.cs"),
            "class Par<T> { public T a, b; public T Maior() { return a.CompareTo(b) >= 0 ? a : b; } }\n");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build");

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS1061", resultado.Saida);
    }
}

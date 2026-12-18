namespace ExemplosDoLivro.Testes;

public class Capitulo08Testes
{
    private const string Exemplo = "cap08-async-e-csharp-5";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_a_ordem_do_async_e_do_await()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();
        string[] esperadas =
        [
            "Continuação: 40",
            "Dobrar: antes do await",
            "Chamador seguiu: False",
            "Dobrar: depois do await",
            "Resultado: 10",
            "Exceção guardada na tarefa: True",
            "Await relançou: falha no método assíncrono",
        ];
        Assert.Equal(esperadas, linhas);
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_5()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=5", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_4_recusa_a_funcao_assincrona()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=4", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8025", resultado.Saida);
        Assert.Contains("async function", resultado.Saida);
    }
}

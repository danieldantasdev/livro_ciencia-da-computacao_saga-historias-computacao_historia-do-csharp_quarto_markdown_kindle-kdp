namespace ExemplosDoLivro.Testes;

public class Capitulo15Testes
{
    private const string ExemploCsharp13 = "cap15-csharp-13";
    private const string ExemploCsharp14 = "cap15-csharp-14";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_do_csharp_13_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp13);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas = ["6", "0", "a, b"];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_do_csharp_13_compila_no_modo_csharp_13()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp13);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=13", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_12_recusa_as_colecoes_em_params()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp13);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=12", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS9202", resultado.Saida);
        Assert.Contains("Feature 'params collections' is not available in C# 12.0", resultado.Saida);
    }

    [Fact]
    public void Exemplo_do_csharp_14_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp14);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas = ["[oi]", "True", "True"];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_do_csharp_14_compila_no_modo_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp14);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=14", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_13_recusa_o_exemplo_do_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCsharp14);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=13", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS1513", resultado.Saida);
    }
}

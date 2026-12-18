namespace ExemplosDoLivro.Testes;

public class Capitulo14Testes
{
    private const string ExemploTextosBrutos = "cap14-textos-brutos";
    private const string ExemploMatematicaGenerica = "cap14-matematica-generica";
    private const string ExemploConstrutoresColecoes = "cap14-construtores-colecoes";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_dos_textos_brutos_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploTextosBrutos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Pasta C:\\dados com \"aspas\" dentro",
            "Pasta C:\\dados com \"aspas\" dentro",
            "True",
            "{",
            "  \"nome\": \"Ana\"",
            "}",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_dos_textos_brutos_compila_no_modo_csharp_11()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploTextosBrutos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=11", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_10_recusa_os_literais_de_texto_brutos()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploTextosBrutos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=10", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8936", resultado.Saida);
        Assert.Contains("Feature 'raw string literals' is not available in C# 10.0", resultado.Saida);
    }

    [Fact]
    public void Exemplo_da_matematica_generica_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploMatematicaGenerica);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas = ["Interface própria: 12", "Inteiros: 6", "Reais: 4"];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_da_matematica_generica_compila_no_modo_csharp_11()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploMatematicaGenerica);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=11", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_10_recusa_o_modificador_abstract_em_membro_estatico_de_interface()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploMatematicaGenerica);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=10", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8703", resultado.Saida);
        Assert.Contains("The modifier 'abstract' is not valid for this item in C# 10.0", resultado.Saida);
    }

    [Fact]
    public void Exemplo_dos_construtores_e_colecoes_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploConstrutoresColecoes);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas = ["Conta 123-4 de Ana", "1 2 3 4 5 6 7", "2 e 0"];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_dos_construtores_e_colecoes_compila_no_modo_csharp_12()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploConstrutoresColecoes);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=12", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_11_recusa_os_construtores_primarios()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploConstrutoresColecoes);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=11", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS9058", resultado.Saida);
        Assert.Contains("Feature 'primary constructors' is not available in C# 11.0", resultado.Saida);
    }
}

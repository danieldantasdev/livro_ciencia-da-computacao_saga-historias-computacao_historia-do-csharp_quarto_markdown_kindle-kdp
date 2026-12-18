namespace ExemplosDoLivro.Testes;

public class Capitulo11Testes
{
    private const string ExemploCSharp7 = "cap11-csharp-7";
    private const string ExemploSpan = "cap11-span";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_do_csharp_7_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp7);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "out var: 42",
            "Limites: 4 e 9",
            "Desconstruído: -9 e 67",
            "Ponto: 3, 5",
            "nulo",
            "inteiro negativo",
            "inteiro 8",
            "texto de 6 letras",
            "outro tipo",
            "Fatorial de 5: 120",
            "Depois do ref: 1 15 -39 0 9",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_do_csharp_7_compila_no_modo_csharp_7()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp7);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=7", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_6_recusa_as_tuplas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp7);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=6", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8059", resultado.Saida);
        Assert.Contains("Feature 'tuples' is not available in C# 6", resultado.Saida);
    }

    [Fact]
    public void Exemplo_do_span_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploSpan);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Vetor depois: 1 2 6 8 10 6",
            "Soma do trecho: 24",
            "Soma da pilha: 24",
            "Ano: 2017",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_do_span_compila_no_modo_csharp_7_2()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploSpan);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=7.2", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Theory]
    [InlineData("7.1", "CS8302")]
    [InlineData("7", "CS8107")]
    [InlineData("6", "CS8059")]
    public void Modos_anteriores_ao_csharp_7_2_recusam_as_estruturas_ref(string versao, string erro)
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploSpan);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", $"-p:LangVersion={versao}", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains(erro, resultado.Saida);
        Assert.Contains("Feature 'ref structs' is not available", resultado.Saida);
    }

    [Fact]
    public void Campo_de_classe_do_tipo_span_e_recusado()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploSpan);
        var arquivo = Path.Combine(pasta, "Program.cs");
        File.WriteAllText(arquivo, File.ReadAllText(arquivo).Replace(
            "    class Program\n",
            "    class Guarda\n    {\n        public Span<int> Trecho;\n    }\n\n    class Program\n"));

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8345", resultado.Saida);
    }
}

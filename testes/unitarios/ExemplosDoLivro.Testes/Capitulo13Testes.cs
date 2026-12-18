namespace ExemplosDoLivro.Testes;

public class Capitulo13Testes
{
    private const string ExemploRegistros = "cap13-registros";
    private const string ExemploNivelSuperior = "cap13-nivel-superior";
    private const string ExemploAntes = "cap13-antes";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_dos_registros_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploRegistros);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Pessoa { Nome = Ana, Sobrenome = Silva }",
            "Pessoa { Nome = Ana, Sobrenome = Souza }",
            "Iguais por valor: True",
            "Mesmo objeto: False",
            "Ana Silva",
            "Rui rui@exemplo.com",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_dos_registros_compila_no_modo_csharp_9()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploRegistros);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=9", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_8_recusa_os_setters_somente_de_inicializacao()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploRegistros);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=8", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8400", resultado.Saida);
        Assert.Contains("Feature 'init-only setters' is not available in C# 8.0", resultado.Saida);
    }

    [Fact]
    public void Exemplo_antes_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAntes);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Equal(new[] { "Olá, Ana", "Olá, Rui" }, Linhas(resultado.Saida));
    }

    [Theory]
    [InlineData("8")]
    [InlineData("9")]
    [InlineData("10")]
    public void Exemplo_antes_compila_nos_modos_csharp_8_a_10(string versao)
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAntes);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", $"-p:LangVersion={versao}", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Exemplo_depois_executa_e_mostra_a_mesma_saida_do_antes()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploNivelSuperior);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Equal(new[] { "Olá, Ana", "Olá, Rui" }, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_depois_compila_no_modo_csharp_10()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploNivelSuperior);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=10", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_9_recusa_a_diretiva_global_using()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploNivelSuperior);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=9", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8773", resultado.Saida);
        Assert.Contains("Feature 'global using directive' is not available in C# 9.0", resultado.Saida);
    }
}

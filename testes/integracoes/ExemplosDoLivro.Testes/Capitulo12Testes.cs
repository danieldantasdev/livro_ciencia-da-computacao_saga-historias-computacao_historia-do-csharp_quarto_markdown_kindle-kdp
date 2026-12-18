namespace ExemplosDoLivro.Testes;

public class Capitulo12Testes
{
    private const string ExemploAnulaveis = "cap12-anulaveis";
    private const string ExemploFluxos = "cap12-async-streams";
    private const string ExemploIndices = "cap12-indices-interfaces";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_dos_anulaveis_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnulaveis);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Ana: 5",
            "Rui: 0",
            "Rui: NullReferenceException",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida).Where(l => !l.Contains("warning")));
    }

    [Fact]
    public void Exemplo_dos_anulaveis_compila_no_modo_csharp_8_com_aviso()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnulaveis);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=8", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("warning CS8602: Dereference of a possibly null reference", resultado.Saida);
    }

    [Fact]
    public void Tratar_avisos_como_erros_faz_o_aviso_de_nulo_falhar_a_compilacao()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnulaveis);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:TreatWarningsAsErrors=true", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("error CS8602", resultado.Saida);
    }

    [Fact]
    public void Modo_csharp_7_3_recusa_o_valor_enable_da_propriedade_nullable()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnulaveis);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=7.3", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8630", resultado.Saida);
        Assert.Contains("Invalid 'nullable' value: 'Enable' for C# 7.3", resultado.Saida);
    }

    [Fact]
    public void Exemplo_do_fluxo_assincrono_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploFluxos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Recebi 1",
            "Recebi 4",
            "Recebi 9",
            "Recebi 16",
            "Fim do fluxo",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_do_fluxo_assincrono_compila_no_modo_csharp_8()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploFluxos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=8", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_7_3_recusa_os_fluxos_assincronos()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploFluxos);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=7.3", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8370", resultado.Saida);
        Assert.Contains("Feature 'async streams' is not available in C# 7.3", resultado.Saida);
    }

    [Fact]
    public void Exemplo_dos_indices_e_da_interface_padrao_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploIndices);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "3, 6",
            "3 4 5",
            "Último: 9",
            "ERRO: disco cheio",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_dos_indices_e_da_interface_padrao_compila_no_modo_csharp_8()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploIndices);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=8", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_7_3_recusa_a_implementacao_padrao_de_interface()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploIndices);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=7.3", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8370", resultado.Saida);
        Assert.Contains("Feature 'default interface implementation' is not available in C# 7.3", resultado.Saida);
    }
}

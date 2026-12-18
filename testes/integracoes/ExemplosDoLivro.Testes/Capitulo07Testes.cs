namespace ExemplosDoLivro.Testes;

public class Capitulo07Testes
{
    private const string Exemplo = "cap07-dynamic-e-csharp-4";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_os_recursos_do_csharp_4()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();
        string[] esperadas =
        [
            "Padrão: caneta x1 em BRL",
            "Nomeado: caderno x1 em USD",
            "Fora de ordem: lápis x3 em EUR",
            "Dynamic soma: 42",
            "Dynamic troca de tipo: TEXTO",
            "Dynamic erra só na execução",
            "Covariância: 3",
            "Contravariância: olá",
            "Array covariante: ArrayTypeMismatchException",
        ];
        Assert.Equal(esperadas, linhas);
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_4()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=4", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_3_recusa_o_parametro_opcional()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=3", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8024", resultado.Saida);
        Assert.Contains("optional parameter", resultado.Saida);
    }
}

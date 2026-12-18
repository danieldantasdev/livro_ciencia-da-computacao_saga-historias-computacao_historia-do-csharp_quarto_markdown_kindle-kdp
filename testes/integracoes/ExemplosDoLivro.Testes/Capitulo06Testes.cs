namespace ExemplosDoLivro.Testes;

public class Capitulo06Testes
{
    private const string Exemplo = "cap06-linq-e-csharp-3";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_os_recursos_do_csharp_3()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        var linhas = resultado.Saida.Split('\n', StringSplitOptions.TrimEntries);
        string[] esperadas =
        [
            "Extensão: True, False",
            "Extensão genérica: caneta, caderno",
            "Tipo anônimo: estojo custa 12",
            "Sintaxe de consulta: caneta, lápis, régua",
            "Sintaxe de método: caneta, lápis, régua",
            "Execução adiada: antes 2, depois 3, cópia 2",
            "Grupo: bolsa = 92",
            "Grupo: escrita = 5",
            "Grupo: medida = 6",
            "Grupo: papel = 15",
            "Delegado: 42",
            "Árvore: x => (x * 2); corpo Multiply; executada 42",
        ];
        Assert.Equal(12, linhas.Count(l => l.Length > 0));
        foreach (var linha in esperadas)
        {
            Assert.Contains(linha, linhas);
        }
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_3()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=3", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_2_recusa_propriedade_automatica_e_metodo_de_extensao()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=ISO-2", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8023", resultado.Saida);
        Assert.Contains("automatically implemented properties", resultado.Saida);
        Assert.Contains("extension method", resultado.Saida);
    }
}

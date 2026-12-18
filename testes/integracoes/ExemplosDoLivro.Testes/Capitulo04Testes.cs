namespace ExemplosDoLivro.Testes;

public class Capitulo04Testes
{
    private const string Exemplo = "cap04-recursos-do-csharp-1";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    [Fact]
    public void Exemplo_executa_e_mostra_os_recursos_do_csharp_1()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("Struct e operador: (4, 6)", resultado.Saida);
        Assert.Contains("Evento: retângulo tem área 12", resultado.Saida);
        Assert.Contains("Interface: 12", resultado.Saida);
        Assert.Contains("Virtual e override: 12", resultado.Saida);
        Assert.Contains("Atributo: Forma base", resultado.Saida);
        Assert.Contains("Instruções: 3 é ímpar", resultado.Saida);
    }

    [Fact]
    public void Exemplo_compila_no_modo_csharp_1()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=ISO-1", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_1_recusa_classe_generica()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);
        File.WriteAllText(Path.Combine(pasta, "Generica.cs"), "class Caixa<T> { }\n");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=ISO-1", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8022", resultado.Saida);
    }
}

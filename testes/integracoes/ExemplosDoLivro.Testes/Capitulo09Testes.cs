namespace ExemplosDoLivro.Testes;

public class Capitulo09Testes
{
    private const string ExemploCSharp6 = "cap09-csharp-6";
    private const string ExemploRoslyn = "cap09-roslyn-analisador";

    private static readonly string[] SemArquivosGerados =
    [
        "-p:GenerateAssemblyInfo=false",
        "-p:GenerateTargetFrameworkAttribute=false",
    ];

    private static string[] Linhas(string saida) =>
        saida.Split('\n', StringSplitOptions.TrimEntries).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Exemplo_dos_recursos_do_csharp_6_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp6);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Olá, Ada!",
            "Tamanho do apelido: 0",
            "Tamanho do apelido: 8",
            "nameof deu: parametro",
            "Raiz de 16: 4",
            "dois = 2",
            "Filtro aceitou: fatal: disco cheio",
            "Filtro recusou: falha comum",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Exemplo_dos_recursos_do_csharp_6_compila_no_modo_csharp_6()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp6);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=6", .. SemArquivosGerados]);

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Modo_csharp_5_recusa_os_recursos_do_csharp_6()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploCSharp6);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, ["build", "-p:LangVersion=5", .. SemArquivosGerados]);

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS8026", resultado.Saida);
        Assert.Contains("Feature 'using static' is not available in C# 5", resultado.Saida);
        Assert.Contains("Feature 'auto property initializer' is not available in C# 5", resultado.Saida);
        Assert.Contains("Feature 'readonly automatically implemented properties' is not available in C# 5", resultado.Saida);
    }

    [Fact]
    public void Exemplo_do_roslyn_executa_e_mostra_a_saida()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploRoslyn);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Raiz: CompilationUnit, 2 using, 1 membro",
            "Métodos: Dispara, AoClicar, Correto",
            "Aviso (linha 6): Exemplo.Dispara é async void e não parece tratador de evento",
            "Símbolo: System.Console.WriteLine, retorno void",
            "Modo CSharp5: CS8026",
            "Modo CSharp6: sem erros",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }
}

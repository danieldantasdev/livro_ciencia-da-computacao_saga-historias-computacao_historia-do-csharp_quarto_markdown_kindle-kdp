namespace ExemplosDoLivro.Testes;

public class Capitulo16Testes
{
    private const string ExemploAnalisador = "cap16-analisador";
    private const string ExemploGerador = "cap16-gerador";

    private static string[] Linhas(string saida) =>
        saida.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Analisador_acusa_o_metodo_aplica_a_correcao_e_nao_acusa_mais()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnalisador);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "LIV001 linha 3: O método público 'somar' começa com letra minúscula",
            "Correção: Usar inicial maiúscula: Somar",
            "public int Somar(int a, int b) { return a + b; }",
            "Depois da correção: 0 diagnósticos",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Analisador_compila_no_modo_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploAnalisador);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:LangVersion=14");

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Gerador_cria_dois_arquivos_e_a_compilacao_fecha_sem_erros()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploGerador);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        string[] esperadas =
        [
            "Arquivos gerados: DescreverAttribute.g.cs, Pessoa.g.cs",
            "Erros: 0",
            "public static string Descricao => \"Pessoa: Nome, Idade\";",
        ];
        Assert.Equal(esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Gerador_compila_no_modo_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(ExemploGerador);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:LangVersion=14");

        Assert.Equal(0, resultado.CodigoDeSaida);
    }
}

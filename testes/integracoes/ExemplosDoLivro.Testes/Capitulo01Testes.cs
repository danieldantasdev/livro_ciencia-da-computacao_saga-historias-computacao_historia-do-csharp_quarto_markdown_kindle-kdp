namespace ExemplosDoLivro.Testes;

public class Capitulo01Testes
{
    private const string Exemplo = "cap01-versao-da-linguagem";

    [Fact]
    public void Exemplo_executa_e_imprime_os_valores_esperados()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("Origem: Ponto { X = 0, Y = 0 }", resultado.Saida);
        Assert.Contains("Destino: Ponto { X = 3, Y = 4 }", resultado.Saida);
        Assert.Contains("Versões: C# 1.0, C# 2.0", resultado.Saida);
    }

    [Fact]
    public void LangVersion_11_recusa_a_expressao_de_colecao()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:LangVersion=11.0");

        Assert.NotEqual(0, resultado.CodigoDeSaida);
        Assert.Contains("CS9058", resultado.Saida);
    }

    [Fact]
    public void LangVersion_12_compila()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:LangVersion=12.0");

        Assert.Equal(0, resultado.CodigoDeSaida);
    }
}

namespace ExemplosDoLivro.Testes;

public class Capitulo19Testes
{
    private const string Exemplo = "cap19-compatibilidade";

    private static string[] Linhas(string saida) =>
        saida.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Com_anulabilidade_ligada_o_compilador_avisa_e_nao_recusa()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:Nullable=enable", "-p:LangVersion=14");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("Program.cs(17,43): warning CS8625: Cannot convert null literal to non-nullable reference type.", resultado.Saida);
        Assert.Contains("0 Error(s)", resultado.Saida);
    }

    [Fact]
    public void Com_anulabilidade_desligada_o_mesmo_codigo_compila_sem_avisos()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:Nullable=disable", "-p:LangVersion=14");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("0 Warning(s)", resultado.Saida);
    }

    [Theory]
    [InlineData("enable")]
    [InlineData("disable")]
    public void O_programa_imprime_o_mesmo_nos_dois_modos(string modo)
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo(Exemplo);

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run", $"-p:Nullable={modo}");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Equal(["5", "referência nula"], Linhas(resultado.Saida).TakeLast(2));
    }
}

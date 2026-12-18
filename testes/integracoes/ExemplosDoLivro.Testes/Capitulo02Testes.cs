namespace ExemplosDoLivro.Testes;

public class Capitulo02Testes
{
    [Fact]
    public void Exemplo_em_csharp_imprime_a_soma()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap02-mesmo-programa-em-tres-linguagens");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("soma=14", resultado.Saida);
    }
}

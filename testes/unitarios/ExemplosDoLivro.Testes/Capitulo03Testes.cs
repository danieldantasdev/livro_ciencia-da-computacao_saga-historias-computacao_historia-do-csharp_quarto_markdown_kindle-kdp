namespace ExemplosDoLivro.Testes;

public class Capitulo03Testes
{
    [Fact]
    public void Exemplo_mostra_as_quatro_decisoes_de_design()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap03-decisoes-iniciais");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Contains("int como object: 42 (Int32)", resultado.Saida);
        Assert.Contains("Texto de um literal: 42", resultado.Saida);
        Assert.Contains("Celsius: 25, Fahrenheit: 77", resultado.Saida);
        Assert.Contains("Aviso: a temperatura mudou para 30", resultado.Saida);
    }
}

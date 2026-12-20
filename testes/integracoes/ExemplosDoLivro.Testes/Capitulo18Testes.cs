namespace ExemplosDoLivro.Testes;

public class Capitulo18Testes
{
    private static readonly string[] Esperadas = ["7", "sem valor", "42", "9 e 10"];

    private static string[] Linhas(string saida) =>
        saida.Split('\n').Select(l => l.TrimEnd('\r')).Where(l => l.Length > 0).ToArray();

    [Fact]
    public void Csharp_imprime_as_quatro_linhas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-csharp");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "run");

        Assert.Equal(0, resultado.CodigoDeSaida);
        Assert.Equal(Esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Csharp_compila_no_modo_csharp_14()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-csharp");

        var resultado = ExecutorDeExemplos.Dotnet(pasta, "build", "-p:LangVersion=14");

        Assert.Equal(0, resultado.CodigoDeSaida);
    }

    [Fact]
    public void Java_25_imprime_as_quatro_linhas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-java");

        var resultado = ExecutorDeContainers.Executar(pasta, "eclipse-temurin:25-jdk", "java Main.java");

        ExecutorDeContainers.ExigirSucesso(resultado, "execução do Java");
        Assert.Equal(Esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Kotlin_2_5_imprime_as_quatro_linhas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-kotlin");
        var imagem = "livro-cap18-kotlin:2.5.0";

        var construcao = ExecutorDeContainers.Docker("build", "-t", imagem, pasta);
        ExecutorDeContainers.ExigirSucesso(construcao, "construção da imagem do Kotlin");

        var resultado = ExecutorDeContainers.Executar(
            pasta,
            imagem,
            "kotlinc Main.kt -cp /opt/coroutines.jar -include-runtime -d /tmp/app.jar && java -cp /tmp/app.jar:/opt/coroutines.jar MainKt");

        ExecutorDeContainers.ExigirSucesso(resultado, "execução do Kotlin");
        Assert.Equal(Esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void TypeScript_7_1_imprime_as_quatro_linhas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-typescript");

        var resultado = ExecutorDeContainers.Executar(
            pasta,
            "node:26",
            "npm install --no-save --no-package-lock typescript@7.1.2 >/dev/null 2>&1 && npx tsc --strict --target es2022 --module nodenext --lib es2022,dom principal.ts && node principal.js");

        ExecutorDeContainers.ExigirSucesso(resultado, "execução do TypeScript");
        Assert.Equal(Esperadas, Linhas(resultado.Saida));
    }

    [Fact]
    public void Rust_1_100_imprime_as_quatro_linhas()
    {
        var pasta = ExecutorDeExemplos.CopiarExemplo("cap18-rust");

        var resultado = ExecutorDeContainers.Executar(pasta, "rust:1.100.1", "cargo run -q");

        ExecutorDeContainers.ExigirSucesso(resultado, "execução do Rust");
        Assert.Equal(Esperadas, Linhas(resultado.Saida));
    }
}

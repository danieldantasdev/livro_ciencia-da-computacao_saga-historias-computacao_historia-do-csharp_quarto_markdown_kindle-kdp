using System;
using System.IO;
using System.Linq;
using GeradorDeDescricao;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

public static class Programa
{
    private const string Codigo =
        "[Livro.Descrever]\n" +
        "public partial class Pessoa\n" +
        "{\n" +
        "    public string Nome { get; set; }\n" +
        "    public int Idade { get; set; }\n" +
        "}\n";

    public static void Main()
    {
        var arvore = CSharpSyntaxTree.ParseText(Codigo);
        var referencias = new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) };
        var compilacao = CSharpCompilation.Create(
            "Exemplo", new[] { arvore }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        // O gerador roda como uma fase da compilação e devolve a compilação com os arquivos novos.
        GeneratorDriver motor = CSharpGeneratorDriver.Create(new GeradorDeDescricaoDeClasses());
        motor = motor.RunGeneratorsAndUpdateCompilation(compilacao, out var resultado, out var diagnosticos);

        var arquivos = motor.GetRunResult().GeneratedTrees;
        Console.WriteLine("Arquivos gerados: " + string.Join(", ", arquivos.Select(t => Path.GetFileName(t.FilePath))));
        Console.WriteLine("Erros: " + resultado.GetDiagnostics().Count(d => d.Severity == DiagnosticSeverity.Error));

        // A classe escrita à mão e a gerada são a mesma, porque a classe é partial.
        var gerada = arquivos.Single(t => t.FilePath.EndsWith("Pessoa.g.cs"));
        Console.WriteLine(gerada.ToString().Split('\n')[2].Trim());
    }
}

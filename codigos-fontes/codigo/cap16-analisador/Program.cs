using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using AnalisadorDeNomes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.Diagnostics;

public static class Programa
{
    private const string Codigo =
        "public class Calculadora\n" +
        "{\n" +
        "    public int somar(int a, int b) { return a + b; }\n" +
        "    public int Dobrar(int a) { return a * 2; }\n" +
        "}\n";

    public static async Task Main()
    {
        // O compilador recebe o código como texto e as referências básicas do .NET.
        var arvore = CSharpSyntaxTree.ParseText(Codigo);
        var referencias = new[] { MetadataReference.CreateFromFile(typeof(object).Assembly.Location) };
        var compilacao = CSharpCompilation.Create(
            "Exemplo", new[] { arvore }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

        // O analisador roda sobre a compilação, como roda dentro do compilador ou do editor.
        var analisadores = ImmutableArray.Create<DiagnosticAnalyzer>(new AnalisadorDeMetodosPublicos());
        var diagnosticos = await compilacao.WithAnalyzers(analisadores).GetAnalyzerDiagnosticsAsync();
        foreach (var d in diagnosticos)
        {
            Console.WriteLine(d.Id + " linha " + (d.Location.GetLineSpan().StartLinePosition.Line + 1) + ": " + d.GetMessage());
        }

        // A correção recebe o diagnóstico, devolve uma ação e a ação devolve o documento novo.
        using var espaco = new AdhocWorkspace();
        var projeto = espaco.AddProject("Exemplo", LanguageNames.CSharp)
            .AddMetadataReferences(referencias);
        var documento = projeto.AddDocument("Calculadora.cs", Codigo);
        var provedor = new CorrecaoDeMetodosPublicos();
        var acoes = new List<CodeAction>();
        var contexto = new CodeFixContext(documento, diagnosticos[0],
            (acao, _) => acoes.Add(acao), CancellationToken.None);
        await provedor.RegisterCodeFixesAsync(contexto);
        Console.WriteLine("Correção: " + acoes[0].Title);

        var operacoes = await acoes[0].GetOperationsAsync(CancellationToken.None);
        var aplicar = operacoes.OfType<ApplyChangesOperation>().Single();
        var novo = aplicar.ChangedSolution.GetDocument(documento.Id);
        var texto = (await novo.GetTextAsync()).ToString();
        Console.WriteLine(texto.Split('\n')[2].Trim());

        // O analisador roda de novo sobre o código corrigido e não acha mais nada.
        var compilacaoNova = CSharpCompilation.Create(
            "Exemplo", new[] { CSharpSyntaxTree.ParseText(texto) }, referencias,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));
        var depois = await compilacaoNova.WithAnalyzers(analisadores).GetAnalyzerDiagnosticsAsync();
        Console.WriteLine("Depois da correção: " + depois.Length + " diagnósticos");
    }
}

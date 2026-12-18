using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace VerificadorDeAsyncVoid
{
    class ColetorDeAsyncVoid : CSharpSyntaxWalker
    {
        public List<string> Avisos { get; } = new List<string>();

        public override void VisitMethodDeclaration(MethodDeclarationSyntax metodo)
        {
            bool assincrono = metodo.Modifiers.Any(m => m.IsKind(SyntaxKind.AsyncKeyword));
            bool semRetorno = metodo.ReturnType.ToString() == "void";
            if (assincrono && semRetorno && !ParecidoComTratadorDeEvento(metodo))
            {
                string classe = ((ClassDeclarationSyntax)metodo.Parent).Identifier.Text;
                int linha = metodo.GetLocation().GetLineSpan().StartLinePosition.Line + 1;
                Avisos.Add("Aviso (linha " + linha + "): " + classe + "." + metodo.Identifier.Text
                    + " é async void e não parece tratador de evento");
            }
            base.VisitMethodDeclaration(metodo);
        }

        static bool ParecidoComTratadorDeEvento(MethodDeclarationSyntax metodo)
        {
            var parametros = metodo.ParameterList.Parameters;
            return parametros.Count == 2
                && parametros[0].Type.ToString() == "object"
                && parametros[1].Type.ToString().EndsWith("EventArgs");
        }
    }

    class Program
    {
        const string CodigoAnalisado =
@"using System;
using System.Threading.Tasks;

class Exemplo
{
    async void Dispara() { await Task.Delay(1); }
    async void AoClicar(object remetente, EventArgs e) { await Task.Delay(1); }
    async Task Correto() { await Task.Delay(1); }
}";

        const string CodigoComChamada =
@"using System;
class Teste { static void Main() { Console.WriteLine(""oi""); } }";

        static void Main()
        {
            SyntaxTree arvore = CSharpSyntaxTree.ParseText(CodigoAnalisado);
            CompilationUnitSyntax raiz = arvore.GetCompilationUnitRoot();
            Console.WriteLine("Raiz: " + raiz.Kind() + ", " + raiz.Usings.Count + " using, "
                + raiz.Members.Count + " membro");

            var metodos = raiz.DescendantNodes().OfType<MethodDeclarationSyntax>().ToList();
            Console.WriteLine("Métodos: " + string.Join(", ", metodos.Select(m => m.Identifier.Text)));

            ColetorDeAsyncVoid coletor = new ColetorDeAsyncVoid();
            coletor.Visit(raiz);
            foreach (string aviso in coletor.Avisos)
            {
                Console.WriteLine(aviso);
            }

            SyntaxTree outra = CSharpSyntaxTree.ParseText(CodigoComChamada);
            CSharpCompilation compilacao = CSharpCompilation.Create("Teste")
                .AddReferences(
                    MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
                    MetadataReference.CreateFromFile(typeof(Console).Assembly.Location))
                .AddSyntaxTrees(outra);
            SemanticModel modelo = compilacao.GetSemanticModel(outra);
            InvocationExpressionSyntax chamada = outra.GetRoot()
                .DescendantNodes().OfType<InvocationExpressionSyntax>().Single();
            ISymbol simbolo = modelo.GetSymbolInfo(chamada).Symbol;
            IMethodSymbol metodoChamado = (IMethodSymbol)simbolo;
            Console.WriteLine("Símbolo: " + metodoChamado.ContainingType.ToDisplayString() + "."
                + metodoChamado.Name + ", retorno " + metodoChamado.ReturnType.ToDisplayString());

            const string comInterpolacao = "class C { string S(string n) { return $\"oi {n}\"; } }";
            foreach (LanguageVersion versao in new[] { LanguageVersion.CSharp5, LanguageVersion.CSharp6 })
            {
                CSharpParseOptions opcoes = CSharpParseOptions.Default.WithLanguageVersion(versao);
                CSharpCompilation modo = CSharpCompilation.Create("Modo", options: new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary))
                    .AddReferences(MetadataReference.CreateFromFile(typeof(object).Assembly.Location))
                    .AddSyntaxTrees(CSharpSyntaxTree.ParseText(comInterpolacao, opcoes));
                List<string> erros = modo.GetDiagnostics()
                    .Where(d => d.Severity == DiagnosticSeverity.Error).Select(d => d.Id).ToList();
                Console.WriteLine("Modo " + versao + ": " + (erros.Count == 0 ? "sem erros" : string.Join(", ", erros)));
            }
        }
    }
}

using System.Collections.Immutable;
using System.Composition;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CodeActions;
using Microsoft.CodeAnalysis.CodeFixes;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace AnalisadorDeNomes
{
    [ExportCodeFixProvider(LanguageNames.CSharp), Shared]
    public sealed class CorrecaoDeMetodosPublicos : CodeFixProvider
    {
        public override ImmutableArray<string> FixableDiagnosticIds
        {
            get { return ImmutableArray.Create(AnalisadorDeMetodosPublicos.Id); }
        }

        public override async Task RegisterCodeFixesAsync(CodeFixContext contexto)
        {
            SyntaxNode raiz = await contexto.Document.GetSyntaxRootAsync(contexto.CancellationToken);
            Diagnostic diagnostico = contexto.Diagnostics[0];
            SyntaxToken identificador = raiz.FindToken(diagnostico.Location.SourceSpan.Start);
            string nome = identificador.Text;
            string novoNome = char.ToUpperInvariant(nome[0]) + nome.Substring(1);

            CodeAction acao = CodeAction.Create(
                "Usar inicial maiúscula: " + novoNome,
                ct => Task.FromResult(contexto.Document.WithSyntaxRoot(
                    raiz.ReplaceToken(identificador, SyntaxFactory.Identifier(novoNome)))),
                equivalenceKey: AnalisadorDeMetodosPublicos.Id);
            contexto.RegisterCodeFix(acao, diagnostico);
        }
    }
}

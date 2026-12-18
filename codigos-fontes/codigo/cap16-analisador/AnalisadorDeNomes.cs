using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.Diagnostics;

namespace AnalisadorDeNomes
{
    [DiagnosticAnalyzer(LanguageNames.CSharp)]
    public sealed class AnalisadorDeMetodosPublicos : DiagnosticAnalyzer
    {
        public const string Id = "LIV001";

        private static readonly DiagnosticDescriptor Regra = new DiagnosticDescriptor(
            Id,
            "Método público com inicial minúscula",
            "O método público '{0}' começa com letra minúscula",
            "Nomes",
            DiagnosticSeverity.Warning,
            isEnabledByDefault: true);

        public override ImmutableArray<DiagnosticDescriptor> SupportedDiagnostics
        {
            get { return ImmutableArray.Create(Regra); }
        }

        public override void Initialize(AnalysisContext context)
        {
            context.ConfigureGeneratedCodeAnalysis(GeneratedCodeAnalysisFlags.None);
            context.EnableConcurrentExecution();
            context.RegisterSymbolAction(Analisar, SymbolKind.Method);
        }

        private static void Analisar(SymbolAnalysisContext contexto)
        {
            IMethodSymbol metodo = (IMethodSymbol)contexto.Symbol;
            if (metodo.MethodKind != MethodKind.Ordinary || metodo.DeclaredAccessibility != Accessibility.Public)
            {
                return;
            }
            if (char.IsLower(metodo.Name[0]))
            {
                contexto.ReportDiagnostic(Diagnostic.Create(Regra, metodo.Locations[0], metodo.Name));
            }
        }
    }
}

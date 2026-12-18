using System.Linq;
using System.Text;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;

namespace GeradorDeDescricao
{
    [Generator]
    public sealed class GeradorDeDescricaoDeClasses : IIncrementalGenerator
    {
        private const string NomeDoAtributo = "Livro.DescreverAttribute";

        private const string CodigoDoAtributo =
            "namespace Livro\n" +
            "{\n" +
            "    [System.AttributeUsage(System.AttributeTargets.Class)]\n" +
            "    internal sealed class DescreverAttribute : System.Attribute { }\n" +
            "}\n";

        public void Initialize(IncrementalGeneratorInitializationContext contexto)
        {
            // O atributo que marca as classes também é gerado, para o projeto não precisar defini-lo.
            contexto.RegisterPostInitializationOutput(
                saida => saida.AddSource("DescreverAttribute.g.cs", SourceText.From(CodigoDoAtributo, Encoding.UTF8)));

            // O gerador só olha as classes com o atributo e guarda, de cada uma, o nome e as propriedades.
            var classes = contexto.SyntaxProvider.ForAttributeWithMetadataName(
                NomeDoAtributo,
                (no, _) => no is ClassDeclarationSyntax,
                (alvo, _) =>
                {
                    var simbolo = (INamedTypeSymbol)alvo.TargetSymbol;
                    var propriedades = simbolo.GetMembers().OfType<IPropertySymbol>().Select(p => p.Name).ToArray();
                    return (Nome: simbolo.Name, Propriedades: string.Join(", ", propriedades));
                });

            contexto.RegisterSourceOutput(classes, (saida, classe) =>
            {
                string codigo =
                    "partial class " + classe.Nome + "\n" +
                    "{\n" +
                    "    public static string Descricao => \"" + classe.Nome + ": " + classe.Propriedades + "\";\n" +
                    "}\n";
                saida.AddSource(classe.Nome + ".g.cs", SourceText.From(codigo, Encoding.UTF8));
            });
        }
    }
}

// Cada recurso abaixo entrou na linguagem em uma versão diferente.
// O comentário ao lado diz qual, segundo o histórico de versões do C#.

Ponto origem = new(0, 0);                       // expressão new com tipo inferido: C# 9
Ponto destino = origem with { X = 3, Y = 4 };   // record e expressão with: C# 9
List<string> versoes = ["C# 1.0", "C# 2.0"];    // expressão de coleção: C# 12

Console.WriteLine($"Plataforma: {System.Runtime.InteropServices.RuntimeInformation.FrameworkDescription}");
Console.WriteLine($"Origem: {origem}");
Console.WriteLine($"Destino: {destino}");
Console.WriteLine($"Versões: {string.Join(", ", versoes)}");

public record Ponto(int X, int Y);

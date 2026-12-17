// As quatro decisões de design do capítulo 3, em um só programa.
// Os quatro recursos já existiam no C# 1.0; a sintaxe do programa é atual.

// 1. Sistema de tipos unificado: um int também é um object.
int idade = 42;
object caixa = idade;                    // boxing: o valor vai para o heap
int devolvida = (int)caixa;              // unboxing: o valor volta
Console.WriteLine($"int como object: {caixa} ({caixa.GetType().Name})");
Console.WriteLine($"Texto de um literal: {42.ToString()}");

// 2. Propriedade: a sintaxe de campo, o comportamento de método.
Termometro termometro = new Termometro();
termometro.Celsius = 25;
Console.WriteLine($"Celsius: {termometro.Celsius}, Fahrenheit: {termometro.Fahrenheit}");

// 3. Delegado e 4. evento: o assinante liga um método ao aviso.
termometro.Mudou += new AvisoDeMudanca(AoMudar);
termometro.Celsius = 30;

static void AoMudar(double novoValor)
{
    Console.WriteLine($"Aviso: a temperatura mudou para {novoValor}");
}

delegate void AvisoDeMudanca(double novoValor);

class Termometro
{
    private double celsius;

    public event AvisoDeMudanca? Mudou;

    public double Celsius
    {
        get { return celsius; }
        set
        {
            celsius = value;
            if (Mudou != null)
            {
                Mudou(value);
            }
        }
    }

    public double Fahrenheit
    {
        get { return celsius * 9 / 5 + 32; }
    }
}

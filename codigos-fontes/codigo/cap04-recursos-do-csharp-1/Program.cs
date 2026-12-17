using System;
using System.Reflection;

// Os recursos que a documentação atribui ao C# 1.0: classes, structs,
// interfaces, eventos, propriedades, delegates, operadores, instruções e atributos.
// Também usa virtual e override, decisão que o capítulo comenta.

[AttributeUsage(AttributeTargets.Class)]
class DescricaoAttribute : Attribute
{
    private string texto;

    public DescricaoAttribute(string texto)
    {
        this.texto = texto;
    }

    public string Texto
    {
        get { return texto; }
    }
}

struct Ponto
{
    public int X;
    public int Y;

    public Ponto(int x, int y)
    {
        X = x;
        Y = y;
    }

    public static Ponto operator +(Ponto a, Ponto b)
    {
        return new Ponto(a.X + b.X, a.Y + b.Y);
    }

    public override string ToString()
    {
        return "(" + X + ", " + Y + ")";
    }
}

interface IForma
{
    double Area();
}

delegate void AvisoDeArea(string nome, double area);

[Descricao("Forma base: não sabe calcular a própria área.")]
class Forma : IForma
{
    public event AvisoDeArea Calculada;

    public virtual double Area()
    {
        return 0;
    }

    public void Calcular(string nome)
    {
        double area = Area();
        if (Calculada != null)
        {
            Calculada(nome, area);
        }
    }
}

class Retangulo : Forma
{
    private double largura;
    private double altura;

    public Retangulo(double largura, double altura)
    {
        this.largura = largura;
        this.altura = altura;
    }

    public double Largura
    {
        get { return largura; }
    }

    public override double Area()
    {
        return largura * altura;
    }
}

class Programa
{
    static void Main()
    {
        Ponto soma = new Ponto(1, 2) + new Ponto(3, 4);
        Console.WriteLine("Struct e operador: " + soma);

        Retangulo retangulo = new Retangulo(3, 4);
        retangulo.Calculada += new AvisoDeArea(Mostrar);
        retangulo.Calcular("retângulo");

        IForma forma = retangulo;
        Console.WriteLine("Interface: " + forma.Area());

        Forma comoBase = retangulo;
        Console.WriteLine("Virtual e override: " + comoBase.Area());

        object[] atributos = typeof(Forma).GetCustomAttributes(typeof(DescricaoAttribute), false);
        DescricaoAttribute descricao = (DescricaoAttribute)atributos[0];
        Console.WriteLine("Atributo: " + descricao.Texto);

        for (int i = 1; i <= 3; i++)
        {
            if (i % 2 == 1)
            {
                Console.WriteLine("Instruções: " + i + " é ímpar");
            }
        }
    }

    static void Mostrar(string nome, double area)
    {
        Console.WriteLine("Evento: " + nome + " tem área " + area);
    }
}

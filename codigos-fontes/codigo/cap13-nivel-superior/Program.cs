var nomes = new List<string> { "Ana", "Rui" };

foreach (var nome in nomes)
{
    Console.WriteLine(Nivel.Mensagens.Saudacao(nome));
}

return 0;

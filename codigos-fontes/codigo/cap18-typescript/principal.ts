type Forma =
  | { tipo: "quadrado"; lado: number }
  | { tipo: "retangulo"; largura: number; altura: number };

function maior<T extends number | string>(a: T, b: T): T {
  return a > b ? a : b;
}

function area(forma: Forma): number {
  switch (forma.tipo) {
    case "quadrado":
      return forma.lado * forma.lado;
    case "retangulo":
      return forma.largura * forma.altura;
  }
}

async function obter(): Promise<number> {
  await new Promise((resolver) => setTimeout(resolver, 10));
  return 42;
}

async function principal(): Promise<void> {
  console.log(maior(3, 7));

  const nomes = new Map<number, string>([[1, "Ana"]]);
  const nome: string | undefined = nomes.get(2);
  console.log(nome ?? "sem valor");

  console.log(await obter());

  console.log(`${area({ tipo: "quadrado", lado: 3 })} e ${area({ tipo: "retangulo", largura: 2, altura: 5 })}`);
}

principal();

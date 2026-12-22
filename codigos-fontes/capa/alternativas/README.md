# Capas alternativas do volume 1

Na troca da capa, o Daniel pediu as variantes lado a lado para escolher. A escolhida é a **B, o trocadilho**, na versão em índigo e lilás, ajustada a pedido dele: o `C` grande com os quatro sinais de mais saiu, e a capa ficou só com o código, um programa que executa `C`, `C++` e `C++++` e dá o foco na última saída (`b4-trocadilho-programa-roxa`). Ela virou a capa do volume 1 (ADR003) e é gerada pelo `modelo.svg`; as outras, inclusive a versão clara (`b5`) e a capa anterior (`d`), ficam aqui, versionadas, para uma troca futura sem refazer o trabalho. Todas têm 1600 x 2560 px.

| Arquivo | O que mostra | Fundo | Situação |
| --- | --- | --- | --- |
| `a-codigo-real` | O "Olá, C#" em C# 1.0 (`using`, `class`, `Main`), com números de linha, o `Main` em destaque e o `dotnet run` com a saída | off-white `#F7F4EC` | Alternativa |
| `a2-codigo-real-roxa` | A mesma capa, em índigo e lilás, com as cores da saga | índigo `#1A0F3D` | Alternativa |
| `a3-antes-e-depois` | O mesmo programa em C# 1.0 (2002), em tom discreto, e em C# 9 (2020), em duas linhas, com o `dotnet run` | índigo `#1A0F3D` | Alternativa |
| `b-trocadilho-clara` | `C`, `C++` e `C++++`; quatro sinais de mais encostados formam o sustenido de `C#` ao lado de um `C` grande | off-white `#F7F4EC` | Descartada: o `C` grande com os quatro sinais de mais saiu da capa |
| `b2-trocadilho-roxa` | A mesma ideia, em índigo e lilás | índigo `#1A0F3D` | Descartada: o `C` grande com os quatro sinais de mais saiu da capa |
| `b3-trocadilho-solto-roxa` | O mesmo trocadilho com os quatro sinais de mais separados, em grade de dois por dois | índigo `#1A0F3D` | Descartada: o `C` grande com os quatro sinais de mais saiu da capa |
| `b4-trocadilho-programa-roxa` | Um programa em C# de oito linhas, tipado, com `const string maisMais = "++";` e `string nome = "C";`, que imprime `nome` e acrescenta `maisMais` a cada volta; o `dotnet run` mostra `C`, `C++` e `C++++`, com a última saída em destaque e o comentário "quatro + formam o sustenido" | índigo `#1A0F3D` | Escolhida (é a capa em uso; o modelo gera a mesma imagem, byte a byte) |
| `b5-trocadilho-programa-clara` | A mesma capa, em off-white e roxo | off-white `#F7F4EC` | Alternativa: a versão clara da escolhida |
| `c-desenho-tecnico` | Cinco faixas empilhadas (código-fonte C#, árvore sintática, Roslyn, IL e execução no .NET), com as chaves de compilação e de execução | índigo `#1A0F3D` | Alternativa |
| `c2-desenho-tecnico-clara` | O mesmo desenho, em off-white e roxo | off-white `#F7F4EC` | Alternativa |
| `d-degraus-das-versoes` | A capa anterior: os degraus das versões do C# (1.0 a 15), em âmbar, com tipografia sobre degradê índigo (ADR001) | degradê índigo `#2B1660`, `#1A0F3D` e `#0F0826` | Alternativa; foi a capa em uso até 20/12/2026 |

Cada variante tem o SVG (`NOME.svg`) e a prévia (`NOME.jpg`, 1600 x 2560 px). Não há imagem de terceiros: tudo é desenhado em SVG, com as fontes da pasta `../fontes/` (Source Serif 4, Inter e JetBrains Mono, todas OFL 1.1), e por isso a pasta não tem arquivo de créditos. O roxo do miolo `#5B3BB0` é a cor de família nas capas claras; nas escuras o destaque é o lilás `#B794F6`.

A gravura de domínio público, que o volume 2 usou, não foi feita: nenhuma imagem com fonte e licença conferidas foi escolhida para o C#.

## Como refazer a prévia

```sh
cd codigos-fontes/capa
sh gerar-capa.sh . alternativas/b-trocadilho-clara
```

O script exige macOS (`qlmanage` e `sips`). Os SVG apontam para as fontes de `../fontes/` por caminho relativo, e o script as embute antes de exportar; aberto direto no navegador, o SVG só mostra a fonte certa se o navegador achar `../fontes/`.

## Para trocar a capa em uso

Uma alternativa vira a capa de verdade passando o conteúdo dela para o `codigo.svg` e as cores para o `dados.env` do volume, por uma tarefa própria e um ADR que substitua o [ADR003](../../../documentacoes/registros-de-decisao-de-arquitetura/ADR003-capa-de-codigo-real.md). Trocar a capa já enviada à KDP é porta sem volta (veja `documentacoes/publicacao-kdp.md`).

## O programa das variantes de código

O programa é o "Olá" mínimo do C#, na forma que a linguagem tinha na versão 1.0 (2002): `using System;`, uma classe e o método `Main`, que é o ponto de entrada. A variante `a3-antes-e-depois` mostra ao lado a forma de C# 9 (2020), em que as instruções de nível superior dispensam a classe e o `Main`. O "Olá, C#" é um texto de exemplo, e não um trecho de um capítulo.

## O trocadilho

`C`, `C++` e `C++++` são a sequência; quatro sinais de mais, em grade de dois por dois, desenham o sustenido do nome `C#` (o `#` é o sinal musical sustenido). É uma brincadeira de capa, e nenhuma data nem afirmação histórica depende dela. Na escolhida (`b4`), o programa é um laço de três voltas, com `using System;`, `const string maisMais = "++";`, `string nome = "C";`, `Console.WriteLine(nome);` e `nome += maisMais;` (o `const` fica no `"++"` porque uma constante não aceita reatribuição, e o `nome` muda a cada volta; sem `var`, com os tipos escritos). Foi compilado e executado no .NET 10 para conferir a saída: a primeira volta imprime `C`, a segunda `C++` e a terceira `C++++`, que fica em destaque. As ligaduras da fonte JetBrains Mono estão desligadas no SVG, para os sinais de mais não virarem um glifo só.

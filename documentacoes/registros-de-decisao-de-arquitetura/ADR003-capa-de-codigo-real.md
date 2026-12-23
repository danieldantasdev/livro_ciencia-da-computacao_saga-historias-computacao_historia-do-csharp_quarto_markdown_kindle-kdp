# ADR003: capa de código real

- **Situação:** Proposto
- **Data:** 2026-12-20
- **Tarefa:** #200

> Alterado pelo [ADR004](ADR004-tres-sagas.md): a linha do alto traz só a categoria, sem "Biblioteca de Computação"; o número do volume passa para a linha do autor, e o `modelo.svg` deixa de ser igual ao do livro do .NET até ele receber a mesma mudança.

## Contexto

O [ADR001](ADR001-identidade-visual-da-saga.md) fixou a capa como tipografia sobre fundo índigo em degradê, com uma forma geométrica por volume (no volume 1, os degraus das versões do C#). O volume 2 já trocou essa capa por uma de código real (o ADR003 dele, tarefa #245), com um programa no lugar da forma, e os dois volumes devem manter a mesma identidade: a saga é uma só, e depois que o volume 1 for publicado mudá-la fica caro. A KDP ainda está em rascunho, então trocar a capa agora não obriga a refazer capa publicada.

## Opções consideradas

As variantes foram construídas e comparadas em 20/12/2026 (tarefa #199), e todas ficam guardadas em `codigos-fontes/capa/alternativas/`:

1. **A, código real:** o "Olá, C#" na forma do C# 1.0 (`using`, `class`, `Main`), com números de linha, o `Main` em destaque e o `dotnet run` com a saída, em versão clara e em índigo e lilás. Há ainda a **A3, antes e depois**, que põe lado a lado o programa de C# 1.0 (2002) e o de C# 9 (2020).
2. **B, trocadilho:** a sequência `C`, `C++` e `C++++`, em que quatro sinais de mais formam o sustenido de `C#`. Foi feita primeiro com um `C` grande e os quatro sinais ao lado (versão clara, em índigo e com os sinais soltos) e, a pedido do autor, de novo como um programa: um laço que imprime as três formas, com a última saída em destaque (**B4**, em índigo e lilás, e **B5**, a versão clara).
3. **C, desenho técnico:** cinco faixas (código-fonte C#, árvore sintática, Roslyn, IL e execução no .NET) com as chaves de compilação e de execução, em índigo e em versão clara. Segura quanto à licença, mas lembra o gráfico genérico de antes e os rótulos pequenos não leem em miniatura.
4. **D, a capa anterior:** os degraus das versões do C# sobre o degradê do ADR001, guardada para uma volta.

A gravura de domínio público, que o volume 2 avaliou, não foi feita: nenhuma imagem com fonte e licença conferidas foi escolhida para o C#.

## Decisão

- Vale a opção **B4**, o trocadilho em forma de programa, em **índigo e lilás**, escolhida pelo autor: um programa em C# de oito linhas (`using System;`, `const string maisMais = "++";`, `string nome = "C";` e um `for` de três voltas que imprime `nome` e acrescenta `maisMais`), cujo `dotnet run` mostra `C`, `C++` e `C++++`, com a última saída em destaque e o comentário "quatro + formam o sustenido". A versão clara (B5) fica pronta nas alternativas para uma troca futura.
- O `const` fica no `"++"` porque uma constante não aceita reatribuição, e o `nome` muda a cada volta; os tipos vão escritos, sem `var`. O programa foi compilado e executado com o SDK 10.0.202 do .NET em 20/12/2026, e a saída conferida foi `C`, `C++` e `C++++`.
- Estrutura fixa, de cima para baixo, igual à do volume 2: linha da coleção e da categoria ("Biblioteca de Computação · Ciência da Computação"), título, linha de apoio, bloco de código do volume, **faixa da saga** (saga e número do volume) e autor. O que muda por volume é o bloco de código (`codigo.svg`), a **cor do volume** e os textos.
- Fundo índigo liso `#1A0F3D` (sem degradê), texto `#F4EFFF`, destaque lilás `#B794F6` como **cor do volume** (linha da coleção, trechos de código em destaque, filetes e faixa da saga), filetes e comentário em `#9C8FC4` e números de linha em `#6F5FA3`; são os valores do volume 2.
- Título com serifa (Source Serif 4, negrito), apoio e textos da capa sem serifa (Inter) e o código em JetBrains Mono, as três com licença OFL 1.1. As ligaduras da JetBrains Mono ficam desligadas no bloco de código, porque ela funde `++` num glifo só e os quatro sinais de mais deixariam de aparecer.
- Mantém do ADR001: a capa é um SVG (`modelo.svg` mais os dados do volume) exportado em JPEG de 1600 x 2560 px; a capa é original e não usa o logotipo do C# nem da Microsoft; o roxo da saga (`#5B3BB0`) como cor de títulos, links e tabelas do miolo; a fonte do título vale só para a capa; as fontes ficam no repositório com a licença da OFL.

## Consequências

- Substitui o ADR001 no que toca à capa (forma, degradê e paleta); o que ele fixou para o miolo continua valendo, e o [ADR002](ADR002-estilo-dos-diagramas-da-saga.md), que se apoia nele, não muda.
- O `modelo.svg` e o `gerar-capa.sh` passam a ter o mesmo código do volume 2 (o `modelo.svg` é idêntico; no script, só o exemplo de uso muda; desde a tarefa #212, o script é a cópia do repositório central, a fonte única, conforme o ADR013 do central); o volume 1 troca a `forma.svg` por um `codigo.svg` (o programa em C#) e o `dados.env` ganha as cores (`FUNDO`, `TINTA`, `DESTAQUE`, `FILETE`, `REALCE`, `COMENTARIO` e `NUMERO`).
- O PDF segue abrindo com a capa em página inteira sobre o índigo `#1A0F3D`, que agora é o fundo liso da capa; nada muda no `_quarto.yml`.
- A miniatura de 200 x 320 px foi vista: o título lê e o código fica como textura; a miniatura da loja da Amazon só pode ser vista no painel da KDP, e a versão clara é a troca à mão se o lilás sobre índigo perder contraste.
- A declaração de IA da KDP sobre a capa segue como decisão do Daniel (`documentacoes/publicacao-kdp.md`); a capa é gerada por um script a partir de um SVG escrito à mão no repositório, sem imagem de terceiros.
- Porta sem volta: trocar uma capa já enviada à KDP depois da publicação do volume 1. Enquanto o livro está em rascunho, a troca é livre.
- As alternativas ficam em `codigos-fontes/capa/alternativas/`; adotar uma delas é uma tarefa nova, com um ADR que substitua este.

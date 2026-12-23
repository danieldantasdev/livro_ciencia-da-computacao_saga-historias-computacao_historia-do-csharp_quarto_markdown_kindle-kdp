# Capa e identidade visual da saga

A capa de cada volume é um SVG gerado a partir de um modelo comum, exportado em JPEG de 1600 x 2560 px (o tamanho ideal da KDP para a capa de e-book, em JPEG ou TIFF e RGB, segundo a página "What criteria does my eBook's cover image need to meet?" da KDP, lida em 16/12/2026). As decisões estão no [ADR003](../../documentacoes/registros-de-decisao-de-arquitetura/ADR003-capa-de-codigo-real.md), que substitui o ADR001 no que toca à capa.

## Pastas

- `modelo.svg` e `gerar-capa.sh`: a estrutura fixa da capa (título no alto, bloco de código, faixa da saga e autor), com marcas `@@...@@` no lugar do que muda por volume, e o script que a gera; o `modelo.svg` difere do do livro do .NET só na posição do número do volume, que fica na linha do autor para o nome da saga caber (ADR004), e o `gerar-capa.sh` é cópia do script do repositório central, o mesmo dos outros livros
- `fontes/`: Source Serif 4 (só a capa usa), Inter e JetBrains Mono (só as variantes de código usam), com as licenças OFL 1.1
- `alternativas/`: as capas deste livro que foram propostas (a em uso é a `b4-trocadilho-programa-roxa`, de que o modelo hoje difere na saga e na posição do número, e a capa anterior está lá como `d-degraus-das-versoes`), cada uma com o SVG e a prévia em JPEG; veja o [README dela](alternativas/README.md)
- `volume-a-verificar/`: `dados.env` (textos e cores), `codigo.svg` (o bloco de código da capa, com os números de linha, o destaque e o `dotnet run`) e `capa.jpg` (o resultado)

## Gerar a capa

```sh
cd codigos-fontes/capa
sh gerar-capa.sh volume-a-verificar
```

O script embute as três fontes no SVG e exporta pelo Quick Look do macOS (`qlmanage` e `sips`); em outro sistema, troque essa etapa por outra ferramenta de rasterização. Para refazer a prévia de uma alternativa, `sh gerar-capa.sh alternativas/NOME`. Com um argumento só, ele é sempre o alvo e a pasta da capa é a do script; de outra pasta, `sh codigos-fontes/capa/gerar-capa.sh volume-a-verificar` vale, e com dois argumentos o primeiro é a pasta da capa.

O `gerar-capa.sh` é uma cópia igual à do repositório central, que é a fonte única (ADR013); não se edita aqui. Ele não executa o `dados.env`: lê uma linha `CHAVE="valor"` por vez, com o valor entre aspas duplas, e para na linha fora desse formato, na chave que não conhece e no valor com aspas duplas, barra invertida ou `@@`. Comentário só em linha própria, começada por `#`.

**A capa não entra no EPUB da KDP.** O `_quarto.yml` não tem `epub-cover-image`, porque a Amazon KDP não converteu o EPUB com a capa dentro no livro do .NET (decisão "Capa no EPUB" em `documentacoes/publicacao-kdp.md`). O `capa.jpg` é enviado à parte, na etapa de capa do painel da KDP. O EPUB só para leitura, com a capa dentro, sai pela linha de comando (`quarto render --to epub -M epub-cover-image:capa/volume-a-verificar/capa.jpg --output-dir _book/com-capa`, dentro de `codigos-fontes/`), com o mesmo nome do EPUB da KDP, só em `_book/com-capa/`; só o de `_book/` vai ao painel. Na CI e na release, o `capa-do-epub` do `livro.yml` e do `publicar.yml` gera o mesmo arquivo com `-com-capa` no nome, e esse nome também nunca vai ao painel.

**A capa abre o PDF.** O `include-in-header` do `pdf` no `_quarto.yml` põe o `volume-a-verificar/capa.jpg` em página inteira, antes da folha de rosto, centrado pela altura da página sobre o fundo `#1A0F3D`, que é o fundo liso da capa (as faixas laterais saem dessa cor, porque o A5 é mais largo que a capa). Se o caminho ou o fundo da capa mudar, o bloco muda junto (decisão "Capa no PDF" em `documentacoes/publicacao-kdp.md`).

## Novo volume

Copie `volume-a-verificar/` para `volume-N/`, mude os textos e as cores (`FUNDO`, `TINTA`, `DESTAQUE`, `FILETE`, `REALCE`, `COMENTARIO` e `NUMERO`) em `dados.env` e escreva o programa do volume em `codigo.svg` (um fragmento SVG, só com os elementos, sem a marca `<svg>`, no sistema de coordenadas de 1600 x 2560 px e na área entre y 980 e 2230; as cores vão pelas classes `dest`, `com`, `num`, `realce`, `tr-dest` e `tr-filete` do modelo, nunca por `@@...@@`, que o fragmento não troca) e rode o script. O `dados.env` é lido como script de shell: use aspas nos valores e não ponha `$` nem crases neles.

O `codigo.svg` deste livro envolve tudo num `<g>` que desliga as ligaduras da JetBrains Mono (`font-variant-ligatures` e `font-feature-settings`), porque ela funde `++` num glifo só e a capa depende de ver os quatro sinais de mais.

## Paleta deste livro

| Uso | Cor |
| --- | --- |
| Fundo (`FUNDO`) | #1A0F3D |
| Texto (`TINTA`) | #F4EFFF |
| Destaque, a cor do volume (`DESTAQUE`) | #B794F6 |
| Filetes (`FILETE`) e comentário do código (`COMENTARIO`) | #9C8FC4 |
| Números de linha (`NUMERO`) | #6F5FA3 |
| Realce da linha de código (`REALCE`, opacidade do destaque) | 0,16 |
| Roxo do miolo | #5B3BB0 |

O fundo, o texto e as demais cores são os mesmos nos dois livros; só o bloco de código, a cor do volume (hoje a mesma nos dois) e os textos mudam.

# Capa e identidade visual da saga

A capa de cada volume é um SVG gerado a partir de um modelo comum, exportado em JPEG de 1600 x 2560 px (o tamanho ideal da KDP para a capa de e-book, em JPEG ou TIFF e RGB, segundo a página "What criteria does my eBook's cover image need to meet?" da KDP, lida em 16/12/2026). As decisões estão no [ADR001](../../documentacoes/registros-de-decisao-de-arquitetura/ADR001-identidade-visual-da-saga.md), cópia do ADR001 do volume 2.

## Pastas

- `modelo.svg` e `gerar-capa.sh`: a estrutura fixa da capa, com marcas `@@...@@` no lugar do que muda por volume, e o script que a gera; são os mesmos do volume 2
- `fontes/`: Source Serif 4 (só a capa usa), Inter e JetBrains Mono (só as variantes de código usam), com as licenças OFL 1.1
- `alternativas/`: as capas alternativas do volume 1, cada uma com o SVG e a prévia em JPEG, e o `README.md` que as descreve
- `volume-1/`: `dados.env` (textos e cores), `forma.svg` (os degraus das versões do C#, 1.0 a 15) e `capa.jpg` (o resultado)

## Gerar a capa

```sh
cd codigos-fontes/capa
sh gerar-capa.sh volume-1
```

O script embute as fontes no SVG e exporta pelo Quick Look do macOS (`qlmanage` e `sips`); em outro sistema, troque essa etapa por outra ferramenta de rasterização. Para refazer a prévia de uma alternativa, `sh gerar-capa.sh alternativas/NOME`.

**A capa não entra no EPUB.** O `_quarto.yml` não tem `epub-cover-image`, porque a Amazon KDP não converteu o EPUB com a capa dentro (decisão "Capa no EPUB" em `documentacoes/publicacao-kdp.md` do volume 2). O `capa.jpg` é enviado à parte, na etapa de capa do painel da KDP.

**A capa abre o PDF.** O `include-in-header` do `pdf` no `_quarto.yml` põe o `volume-1/capa.jpg` em página inteira, antes da folha de rosto, centrado pela altura da página sobre o fundo `#1A0F3D` (as faixas laterais saem dessa cor, porque o A5 é mais largo que a capa). Se o caminho ou o fundo da capa mudar, o bloco muda junto (decisão "Capa no PDF" em `documentacoes/publicacao-kdp.md`).

## Novo volume

Copie `volume-1/` para `volume-N/`, mude os textos e a cor de destaque em `dados.env`, desenhe a forma em `forma.svg` (um fragmento SVG, só com os elementos, sem a marca `<svg>`, no sistema de coordenadas de 1600 x 2560 px e na área entre y 330 e 1400) e rode o script. O `dados.env` é lido como script de shell: use aspas nos valores e não ponha `$` nem crases neles.

## Paleta do volume 1

| Uso | Cor |
| --- | --- |
| Fundo (degradê) | #2B1660, #1A0F3D, #0F0826 |
| Destaque do volume | #FFC857, #F59E0B |
| Texto | #F4EFFF |
| Texto de apoio | #B9A9E0 |
| Roxo do miolo | #5B3BB0 |

O fundo, o texto e o roxo do miolo são os da saga, iguais nos dois volumes; só a forma, a cor de destaque e os textos mudam.

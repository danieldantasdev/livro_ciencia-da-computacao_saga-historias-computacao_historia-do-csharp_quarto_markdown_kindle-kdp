# Da fonte ao livro

- **Pergunta que responde:** que peças de `codigos-fontes/` viram o EPUB e o PDF, e quais ficam de fora do livro?
- **Tipo:** contêineres
- **Assunto:** geração do livro
- **Descreve:** `codigos-fontes/_quarto.yml`, `codigos-fontes/capitulos/`, `codigos-fontes/apendices/`, `codigos-fontes/figuras/`, `codigos-fontes/codigo/`, `codigos-fontes/referencias.bib`, `codigos-fontes/templates/`, `codigos-fontes/capa/`, `codigos-fontes/scripts/`, `codigos-fontes/index.qmd`, `codigos-fontes/agradecimentos.qmd`, `codigos-fontes/sobre-o-autor.qmd`, `codigos-fontes/referencias.qmd`
- **Última conferência:** 2026-12-25

```mermaid
flowchart TD
    subgraph fonte["codigos-fontes"]
        exemplos["<b>Exemplos de código</b><br/>codigo/<br/>32 pastas: 28 projetos .NET e 4 em outras linguagens (capítulo 18); o EPUB não as inclui"]
        figuras["<b>Figuras</b><br/>figuras/<br/>32 figuras em SVG e PNG; o gerar-figura.sh do repositório central exporta o PNG"]
        texto["<b>Texto</b><br/>capitulos/, apendices/ e .qmd da raiz<br/>19 capítulos, 4 apêndices, prefácio, agradecimentos, sobre o autor e referências"]
        refs["<b>Referências</b><br/>referencias.bib<br/>214 entradas, citadas com [@chave]"]
        estilo["<b>Estilo do EPUB</b><br/>templates/epub.css<br/>Roxo da saga em títulos, links e tabelas; figuras centralizadas"]
        filtro["<b>Filtro da referência</b><br/>templates/referencia-inteira.lua<br/>Junta a palavra e o número da referência num link só"]
        capa["<b>Capa</b><br/>capa/<br/>Modelo, fontes, volume-a-verificar/ (dados, bloco de código e capa.jpg) e alternativas/ (prévias das capas alternativas), gerados por gerar-capa.sh (cópia do script do repositório central); a capa vai à parte para o painel da KDP"]
        quarto["<b>Quarto</b><br/>_quarto.yml<br/>Partes, ordem dos capítulos e os formatos EPUB e PDF"]
        conferencia["<b>Conferência do texto</b><br/>scripts/, em sh<br/>Termos, aspas, fontes, versões, citações, siglas, glossário e status do README; apêndices e referências vêm do repositório central (a pasta traz também o renderizar-diagramas.sh, de apoio)"]
        livro["<b>Livro gerado</b><br/>_book/<br/>O EPUB e o PDF; o EPUB com capa, só para leitura, sai em com-capa/ no comando local e com -com-capa no nome na release"]
    end

    exemplos -.->|"citados no texto"| texto
    figuras -->|"o texto usa o PNG"| texto
    conferencia -.->|"confere o texto e o .bib"| texto
    conferencia -.-> refs
    texto -->|"lido na ordem do _quarto.yml"| quarto
    refs -->|"bibliografia"| quarto
    estilo -->|"usado no formato EPUB"| quarto
    filtro -->|"usado no EPUB e no PDF"| quarto
    capa -->|"capa.jpg abre o PDF"| quarto
    capa -.->|"fora do EPUB da KDP"| livro
    quarto -->|"gera o EPUB e o PDF"| livro
```

**Legenda:** cada caixa é uma pasta ou um arquivo de `codigos-fontes/`, com o caminho na segunda linha. A seta cheia é o que o Quarto lê para gerar o livro (inclusive o `capa.jpg`, que é a primeira página do PDF). A tracejada é o que não entra no livro: os exemplos, que o texto cita e o EPUB não inclui; a capa, cujo `capa.jpg` (como as prévias de `alternativas/`) fica fora do EPUB da KDP (o `_quarto.yml` não tem `epub-cover-image`) e é enviado à parte, na etapa de capa do painel da KDP, e só entra no EPUB de leitura gerado pela linha de comando com `epub-cover-image` (em `_book/com-capa/`) e, na release, pela entrada `capa-do-epub` do modelo central; e a conferência do texto, que roda no CI e não faz parte do livro. O `post-render` do `_quarto.yml` roda o `ajustar-epub.sh` depois de cada geração do EPUB (marco do começo da leitura, para a KDP, e partes no índice). Fica de fora quem testa os exemplos (`testes/integracoes/`, em `conteineres/testes.md`) e quem roda a geração no CI (em `sequencias/publicar-depois-do-merge.md`).

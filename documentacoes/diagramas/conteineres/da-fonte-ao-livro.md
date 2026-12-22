# Da fonte ao livro

- **Pergunta que responde:** que peças de `codigos-fontes/` viram o EPUB e o PDF, e quais ficam de fora do livro?
- **Tipo:** contêineres
- **Assunto:** geração do livro
- **Descreve:** `codigos-fontes/_quarto.yml`, `codigos-fontes/capitulos/`, `codigos-fontes/apendices/`, `codigos-fontes/figuras/`, `codigos-fontes/codigo/`, `codigos-fontes/referencias.bib`, `codigos-fontes/templates/`, `codigos-fontes/capa/`, `codigos-fontes/scripts/`
- **Última conferência:** 2026-12-21

```mermaid
flowchart TD
    subgraph fonte["codigos-fontes"]
        exemplos["<b>Exemplos de código</b><br/>codigo/<br/>32 pastas: 28 projetos .NET e 4 em outras linguagens (capítulo 18); o EPUB não as inclui"]
        figuras["<b>Figuras</b><br/>figuras/<br/>Em dezembro de 2026, só o gerar-figura.sh e o README"]
        texto["<b>Texto</b><br/>capitulos/ e apendices/, em .qmd<br/>19 capítulos, 4 apêndices e o prefácio"]
        refs["<b>Referências</b><br/>referencias.bib<br/>213 entradas, citadas com [@chave]"]
        estilo["<b>Estilo do EPUB</b><br/>templates/epub.css<br/>Roxo da saga em títulos, links e tabelas; figuras centralizadas"]
        capa["<b>Capa</b><br/>capa/<br/>Modelo, fontes, volume-1/ (dados, bloco de código e capa.jpg) e alternativas/ (prévias das capas alternativas), gerados por gerar-capa.sh (cópia do script do repositório central); a capa vai à parte para o painel da KDP"]
        quarto["<b>Quarto</b><br/>_quarto.yml<br/>Ordem dos capítulos e os formatos EPUB e PDF"]
        conferencia["<b>Conferência do texto</b><br/>scripts/, em sh<br/>Termos, aspas, fontes, versões, citações, siglas e glossário (a pasta traz também o renderizar-diagramas.sh, de apoio)"]
        livro["<b>Livro gerado</b><br/>_book/<br/>O EPUB e o PDF; o EPUB com capa, só para leitura, sai em com-capa/ no comando local e com -com-capa no nome na release"]
    end

    exemplos -.->|"citados no texto"| texto
    figuras -.->|"entrarão pelo PNG"| texto
    conferencia -.->|"confere o texto e o .bib"| texto
    conferencia -.-> refs
    texto -->|"lido na ordem do _quarto.yml"| quarto
    refs -->|"bibliografia"| quarto
    estilo -->|"usado no formato EPUB"| quarto
    capa -.->|"fora do EPUB da KDP"| livro
    quarto -->|"gera o EPUB e o PDF"| livro
```

**Legenda:** cada caixa é uma pasta ou um arquivo de `codigos-fontes/`, com o caminho na segunda linha. A seta cheia é o que o Quarto lê para gerar o livro. A tracejada é o que não entra no livro: os exemplos, que o texto cita e o EPUB não inclui; as figuras, que só terão arquivo quando houver a primeira; a capa, cujo `capa.jpg` (e as prévias de `alternativas/`) fica fora do EPUB da KDP (o `_quarto.yml` não tem `epub-cover-image`) e é enviado à parte, na etapa de capa do painel da KDP, e só entra no EPUB de leitura gerado pela linha de comando com `epub-cover-image` (em `_book/com-capa/`) e, na release, pela entrada `capa-do-epub` do modelo central; e a conferência do texto, que roda no CI e não faz parte do livro. O `post-render` do `_quarto.yml` roda o `ajustar-epub.sh` depois de cada geração do EPUB (marco do começo da leitura, para a KDP). Fica de fora quem testa os exemplos (`testes/integracoes/`, em `conteineres/testes.md`) e quem roda a geração no CI (em `sequencias/publicar-depois-do-merge.md`).

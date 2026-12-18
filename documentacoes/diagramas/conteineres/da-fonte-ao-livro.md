# Da fonte ao livro

- **Pergunta que responde:** que peças de `codigos-fontes/` viram o EPUB e o PDF, e quais ficam de fora do livro?
- **Tipo:** contêineres
- **Assunto:** geração do livro
- **Descreve:** `codigos-fontes/_quarto.yml`, `codigos-fontes/capitulos/`, `codigos-fontes/apendices/`, `codigos-fontes/figuras/`, `codigos-fontes/codigo/`, `codigos-fontes/referencias.bib`, `codigos-fontes/templates/`, `codigos-fontes/capa/`, `codigos-fontes/scripts/`
- **Última conferência:** 2026-12-18

```mermaid
---
config:
  c4:
    c4ShapeMargin: 100
    diagramMarginX: 40
    wrap: true
---
C4Container
    title Da fonte ao livro

    Container_Boundary(fonte, "codigos-fontes") {
        Container(exemplos, "Exemplos de código", "codigo/", "32 pastas: 28 projetos .NET e 4 em outras linguagens (capítulo 18); o texto as cita, e o EPUB não as inclui")
        Container(texto, "Texto", "capitulos/ e apendices/, em .qmd", "19 capítulos, 4 apêndices e o prefácio")
        Container(figuras, "Figuras", "figuras/", "Em dezembro de 2026, só o script gerar-figura.sh e o README; quando houver figura, o SVG será a fonte e o PNG, o que o texto usa")
        Container(refs, "Referências", "referencias.bib", "213 entradas, citadas no texto com [@chave]")
        Container(quarto, "Quarto", "_quarto.yml", "Ordem dos capítulos e os formatos EPUB e PDF")
        Container(estilo, "Estilo do EPUB", "templates/epub.css", "Figuras centralizadas e tabelas com borda; só vale para o EPUB")
        Container(conferencia, "Conferência do texto", "scripts/, em sh", "Termos, aspas, fontes, versões, citações, siglas e glossário; rodam no CI e não entram no livro")
        Container(livro, "Livro gerado", "_book/", "O EPUB e o PDF, que o Quarto gera direto")
    }

    Rel_R(exemplos, texto, "Citados no texto")
    Rel_L(figuras, texto, "Entrarão pelo PNG")
    Rel_D(texto, quarto, "Lê na ordem do _quarto.yml")
    Rel_R(refs, quarto, "Bibliografia")
    Rel_D(quarto, livro, "Gera o EPUB e o PDF")
    Rel_L(estilo, quarto, "Usado no formato EPUB")
    Rel_U(conferencia, refs, "Confere o texto e o .bib")

    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

**Legenda:** padrão do C4 nível 2: cada caixa é uma pasta ou um arquivo de `codigos-fontes/`. Toda seta é horizontal ou vertical, porque o Mermaid curva as diagonais. Por isso a conferência do texto aparece ligada só às referências, embora leia também os capítulos, e as figuras ainda não têm arquivo nenhum (a seta mostra como o texto passará a usá-las). O `epub.css` é chamado pelo `_quarto.yml` no formato EPUB. Em dezembro de 2026, a pasta `capa/` guarda só a fonte Inter e a licença; o modelo da capa ainda não está no repositório, e por isso não tem caixa. Este livro não tem passo de ajuste do EPUB depois da geração. Fica de fora quem testa os exemplos (`testes/integracoes/`, em `conteineres/testes.md`) e quem roda a geração no CI (em `sequencias/publicar-depois-do-merge.md`).

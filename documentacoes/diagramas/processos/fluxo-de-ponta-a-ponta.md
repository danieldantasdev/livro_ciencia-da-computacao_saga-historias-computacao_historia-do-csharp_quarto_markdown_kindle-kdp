# Fluxo de ponta a ponta

- **Pergunta que responde:** por onde uma mudança deste livro entra e que caminho percorre até chegar à venda?
- **Tipo:** processo
- **Assunto:** fluxo de trabalho
- **Descreve:** o GitHub Project 20, `.github/workflows/`, `documentacoes/publicacao-kdp.md`
- **Última conferência:** 2026-12-22

```mermaid
flowchart TD
    links[["Verificação semanal<br/>de links"]] -->|"link quebrado"| tarefa
    daniel{{"Daniel pede<br/>uma mudança"}} --> tarefa["Tarefa no Project"]
    tarefa -->|"pode começar"| branch["Branch, mudança<br/>e revisão"]
    branch --> pr["Pull request"]
    pr --> ci[["CI do livro"]]
    ci -->|"vermelho"| branch
    ci -->|"verde"| merge{{"Daniel pede<br/>o merge"}}
    merge --> versao{"Fechou<br/>uma versão?"}
    versao -->|"não"| fim(["Tarefa concluída"])
    versao -->|"sim"| publicar[["publicar:<br/>tag e release"]]
    main(["EPUB gerado da main"]) --> previewer{{"Daniel confere no<br/>Kindle Previewer"}}
    merge --> main
    previewer -->|"há defeito"| tarefa
    previewer -->|"certo"| kdp{{"Daniel salva o rascunho<br/>e envia para revisão"}}
    kdp --> venda(["Livro à venda"])
    venda -->|"tarefa #69, v1.5.0"| publicar

    classDef humano stroke-dasharray: 5 5
    class daniel,merge,previewer,kdp humano
```

**Legenda:** borda tracejada: o Daniel decide ou faz. Barras laterais: automático. O envio à KDP não depende do release: o arquivo sai da `main`, e o merge da tarefa #69, depois da publicação, é o que cria o release v1.5.0. Este é o mapa; o detalhe está em [da tarefa ao release](da-tarefa-ao-release.md), [status da tarefa](../estados/status-da-tarefa.md), [publicar depois do merge](../sequencias/publicar-depois-do-merge.md), [do EPUB ao painel da KDP](do-epub-ao-painel-da-kdp.md) e [verificação semanal de links](verificacao-semanal-de-links.md). O começo da ideia até a tarefa é o do [mapa do repositório central](https://github.com/danieldantasdev/claude-code-vertical_marketplace-skills-agents-hooks_personal-toolkit_github-actions_posix-sh-2024/blob/main/documentacoes/diagramas/processos/fluxo-de-ponta-a-ponta.md).

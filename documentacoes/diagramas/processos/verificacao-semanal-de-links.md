# Verificação semanal de links

- **Pergunta que responde:** o que acontece quando um link do `referencias.bib` quebra?
- **Tipo:** processo
- **Assunto:** publicação
- **Descreve:** `.github/workflows/verificar-links.yml`, `codigos-fontes/referencias.bib`
- **Última conferência:** 2026-12-22

```mermaid
flowchart TD
    agenda(["Segunda-feira, 12h UTC,<br/>ou pedido à mão"]) --> le[["Lê o campo url<br/>de cada entrada do .bib"]]
    le --> resposta{"Resposta<br/>do endereço?"}
    resposta -->|"abre"| nada(["Nada a fazer"])
    resposta -->|"outra resposta, como 403<br/>ou 500, ou nenhuma"| resumo(["Só no resumo da execução:<br/>conferir no navegador"])
    resposta -->|"404, 410 ou falha de DNS"| aberta{"Já há tarefa aberta<br/>para a chave?"}
    aberta -->|"sim"| nada
    aberta -->|"não"| tarefa["Cria a tarefa<br/>docs: corrige o link quebrado de (chave)"]
```

**Legenda:** losango é decisão, e barras laterais marcam o que é automático. O workflow chama o `modelo-verificar-links.yml@v2` do repositório central, não roda em PR e não bloqueia nada. Entrada sem `url` é ignorada. Fechada a tarefa com o link ainda quebrado, a semana seguinte abre outra. Só o endereço é conferido, não o conteúdo da página.

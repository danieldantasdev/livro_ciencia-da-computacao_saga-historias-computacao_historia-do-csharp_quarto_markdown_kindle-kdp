# Job de integração no CI

- **Pergunta que responde:** em que ordem o CI de um PR roda os testes de integração dos exemplos de código?
- **Tipo:** sequência
- **Assunto:** testes
- **Descreve:** `.github/workflows/livro.yml`, `testes/integracoes/`, `codigos-fontes/codigo/`
- **Última conferência:** 2026-12-22

```mermaid
sequenceDiagram
    autonumber
    participant pr as Pull request
    participant livro as livro.yml
    participant modelo as modelo-testes-livro.yml@v2
    participant runner as Runner ubuntu
    participant executor as executar-integracoes.sh
    participant xunit as dotnet test, xUnit
    participant copia as Cópia do exemplo

    pr->>livro: Abre ou atualiza o PR
    livro->>modelo: Job testes, com o SDK 10.0.x
    modelo->>runner: Sobe o job integracao
    runner->>runner: Baixa o livro e o central na tag v2
    runner->>runner: Instala o SDK do .NET
    runner->>executor: Roda sobre a raiz do livro
    executor->>xunit: dotnet test de cada projeto de testes/integracoes/
    loop Cada exemplo de codigo/ testado
        xunit->>copia: Copia o exemplo para uma pasta temporária
        xunit->>copia: Roda o dotnet na cópia, com a cultura pt-BR
        copia-->>xunit: Código de saída e linhas de saída
        xunit->>xunit: Confere o que o capítulo mostra
    end
    xunit-->>executor: Aprovado ou reprovado
    executor-->>runner: Código de saída 0 ou 1
    runner-->>pr: Checagem testes / integracao
```

**Legenda:** cada seta cheia é uma chamada, e a tracejada é uma resposta. Os jobs de testes unitários, de arquitetura e de diagramas do mesmo modelo rodam em paralelo com este, e não aparecem aqui (em `conteineres/testes.md`). Os exemplos do capítulo 18 em Java, Kotlin, TypeScript e Rust passam pelo mesmo laço, mas a cópia roda num contêiner do Docker, e não no `dotnet`. O executor também roda os `testar*.sh` de `testes/integracoes/`, que este livro não tem.

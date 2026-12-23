# Testes do livro

- **Pergunta que responde:** onde vive cada tipo de teste do livro, e o que vem do repositório central?
- **Tipo:** contêineres
- **Assunto:** testes
- **Descreve:** `.github/workflows/livro.yml`, `testes/`, `codigos-fontes/codigo/`, `codigos-fontes/scripts/`, `codigos-fontes/templates/`
- **Última conferência:** 2026-12-22

```mermaid
flowchart TD
    ci["<b>CI do livro</b><br/>livro.yml, jobs testes e termos<br/>O job testes usa o SDK do .NET 10; o job termos roda os scripts de conferência"]

    subgraph central["Repositório central"]
        modelo["<b>Modelo de testes</b><br/>modelo-testes-livro.yml@v2<br/>Jobs: unitários, integração, arquitetura e diagramas"]
        regras["<b>Regras de arquitetura</b><br/>regra-01 a regra-09, em sh"]
    end

    subgraph livro["Este livro"]
        unitarios["<b>Testes unitários</b><br/>testes/unitarios/, em sh<br/>Um testar.sh para cada script"]
        arquitetura["<b>Job de arquitetura</b><br/>testes/arquiteturas/ está vazio<br/>Roda as regras do central sobre este livro"]
        integracao["<b>Testes de integração</b><br/>testes/integracoes/, em xUnit<br/>Copia cada exemplo, roda o dotnet e confere a saída do capítulo"]
        scripts["<b>Scripts de conferência</b><br/>codigos-fontes/scripts/, em sh<br/>Dez scripts que leem o texto e o referencias.bib"]
        geracao["<b>Scripts da geração e de apoio</b><br/>templates/ajustar-epub.sh, templates/referencia-inteira.lua e scripts/renderizar-diagramas.sh<br/>Ajuste do EPUB, link da referência e desenho dos diagramas"]
        exemplos["<b>Exemplos de código</b><br/>codigo/<br/>32 pastas: 28 projetos .NET e 4 em outras linguagens"]
        docker["<b>Contêineres do Docker</b><br/>ExecutorDeContainers.cs<br/>Java, Kotlin, TypeScript e Rust do capítulo 18"]
    end

    ci -->|"chama na tag v2"| modelo
    regras -->|"baixadas pelo job"| arquitetura
    modelo -->|"job unitários"| unitarios
    modelo -->|"job arquitetura"| arquitetura
    modelo -->|"job integração"| integracao
    unitarios -->|"testa"| scripts
    unitarios -->|"testa"| geracao
    integracao -->|"copia e roda"| exemplos
    integracao -->|"capítulo 18"| docker

    classDef externo fill:#eeeeee,stroke:#555555
    class modelo,regras externo
```

**Legenda:** as caixas cinzas são do repositório central, e as demais são deste livro. A regra 09 confere que a cópia do `gerar-capa.sh` é igual à do central e liga com `regra-capa: true` no `livro.yml`; o job de diagramas renderiza com o `mmdc` cada diagrama de `documentacoes/diagramas/` e liga com `diagramas: true`. O `testes/arquiteturas/` do livro está vazio, porque as regras de arquitetura vêm todas do central. O job `termos` do `livro.yml` roda os próprios scripts de conferência sobre o texto, ao lado do modelo, porque o modelo central não os conhece; já o teste de cada script é o job unitário. Os exemplos do capítulo 18 em Java, Kotlin, TypeScript e Rust só rodam com o Docker, e por isso o CI os roda em contêineres. Fica de fora a ordem das chamadas, que está em `sequencias/job-de-integracao-no-ci.md`.

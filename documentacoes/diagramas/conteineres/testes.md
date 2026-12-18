# Testes do livro

- **Pergunta que responde:** onde vive cada tipo de teste do livro, e o que vem do repositório central?
- **Tipo:** contêineres
- **Assunto:** testes
- **Descreve:** `.github/workflows/livro.yml`, `testes/`, `codigos-fontes/codigo/`, `codigos-fontes/scripts/`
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
    title Testes do livro

    Container(scripts, "Scripts de conferência", "codigos-fontes/scripts/, em sh", "Sete scripts que leem o texto e o referencias.bib")
    Container(livro, "CI do livro", "livro.yml, jobs testes e termos", "O job testes chama o modelo com o SDK do .NET 10; o job termos roda os scripts")
    Container_Ext(regras, "Regras de arquitetura", "regra-01 a regra-08, em sh", "Do repositório central; baixadas no job de arquitetura")
    Container(unitarios, "Testes unitários", "testes/unitarios/, em sh", "Um testar.sh para cada script de conferência")
    Container_Ext(modelo, "Modelo de testes", "modelo-testes-livro.yml@v2", "Do repositório central; três jobs: unitários, integração e arquitetura")
    Container(arquitetura, "Job de arquitetura", "executar-arquitetura.sh", "Roda as regras sobre este livro; testes/arquiteturas/ está vazio")
    Container(exemplos, "Exemplos de código", "codigo/", "32 pastas: 28 projetos .NET e 4 em outras linguagens")
    Container(integracao, "Testes de integração", "testes/integracoes/, em xUnit", "Copia cada exemplo para uma pasta temporária, roda o dotnet e confere a saída que o capítulo mostra")
    Container(docker, "Contêineres do Docker", "ExecutorDeContainers.cs", "Rodam os exemplos de Java, Kotlin, TypeScript e Rust do capítulo 18")

    Rel_D(livro, modelo, "Chama na tag v2")
    Rel_L(modelo, unitarios, "Job unitários")
    Rel_R(modelo, arquitetura, "Job arquitetura")
    Rel_D(modelo, integracao, "Job integração")
    Rel_U(unitarios, scripts, "Testa")
    Rel_D(regras, arquitetura, "Baixadas do central")
    Rel_L(integracao, exemplos, "Copia e roda")
    Rel_R(integracao, docker, "Capítulo 18")

    UpdateLayoutConfig($c4ShapeInRow="3", $c4BoundaryInRow="1")
```

**Legenda:** padrão do C4 nível 2. As caixas cinzas são do repositório central; as demais são deste livro. Toda seta é horizontal ou vertical, porque o Mermaid curva as diagonais. O `testes/arquiteturas/` do livro está vazio, porque as regras de arquitetura vêm todas do central. O job `termos` do `livro.yml` roda os próprios scripts de conferência sobre o texto, ao lado do modelo, porque o modelo central não os conhece; já o teste de cada script é o job unitário. Os exemplos do capítulo 18 em Java, Kotlin, TypeScript e Rust só rodam com o Docker, e por isso o CI os roda em contêineres. Fica de fora a ordem das chamadas, que está em `sequencias/job-de-integracao-no-ci.md`.

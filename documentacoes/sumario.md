# Sumário

Sumário aprovado pelo Daniel em 14/12/2026. Escopo: a linguagem C#, o compilador, o processo de design e as pessoas. A plataforma (.NET, CLR, BCL, Mono, Xamarin, Unity, Blazor, MAUI) fica no volume [a verificar], [A História do .NET](https://github.com/danieldantasdev/livro_ciencia-da-computacao_saga-historias-plataformas_historia-do-dotnet_quarto_markdown_kindle-kdp), e aqui entra só como parágrafo com remissão. O Roslyn é detalhado neste livro; o volume [a verificar] só o cita como marco.

**Todas as datas e números de versão abaixo são hipóteses de planejamento e estão a verificar** na pesquisa de cada capítulo (ver [fontes a pesquisar](fontes-a-pesquisar.md)). Os objetivos descrevem o que o capítulo deve cumprir, não fatos já conferidos.

Cada capítulo segue a estrutura do repositório: objetivos, conteúdo, exemplos, resumo e exercícios. As páginas são estimativas (formato A5, total de cerca de 520 páginas). O cronograma é de cerca de um capítulo por semana, de janeiro a agosto de 2027, com a revisão e a publicação em setembro.

## Visão geral

| Cap. | Título | Parte | Páginas | Início | Entrega | Milestone |
| --- | --- | --- | --- | --- | --- | --- |
| 1 | Introdução | Parte I | ~15 | 04/01/2027 | 08/01/2027 | v0.2.0 · Parte I |
| 2 | O mundo antes: C, C++, Java, Delphi e Anders Hejlsberg, Visual J++ e a disputa com a Sun | Parte I | ~30 | 11/01/2027 | 22/01/2027 | v0.2.0 · Parte I |
| 3 | O projeto COOL, a equipe e as decisões de design iniciais | Parte II | ~25 | 01/02/2027 | 05/02/2027 | v0.3.0 · Parte II |
| 4 | C# 1.0, o anúncio de 2000 e a padronização ECMA/ISO | Parte II | ~25 | 08/02/2027 | 12/02/2027 | v0.3.0 · Parte II |
| 5 | C# 2.0: generics, iteradores, tipos de valor anuláveis | Parte III | ~30 | 22/02/2027 | 05/03/2027 | v0.4.0 · Parte III |
| 6 | C# 3.0: LINQ, expressões lambda, métodos de extensão | Parte III | ~35 | 08/03/2027 | 19/03/2027 | v0.4.0 · Parte III |
| 7 | C# 4.0: dynamic, argumentos nomeados, variância | Parte III | ~25 | 22/03/2027 | 26/03/2027 | v0.4.0 · Parte III |
| 8 | C# 5.0: async/await | Parte III | ~30 | 29/03/2027 | 09/04/2027 | v0.4.0 · Parte III |
| 9 | Roslyn, o compilador como serviço, e o C# 6 | Parte IV | ~30 | 03/05/2027 | 14/05/2027 | v0.5.0 · Parte IV |
| 10 | O design em aberto: LDM, csharplang e propostas da comunidade | Parte IV | ~25 | 17/05/2027 | 21/05/2027 | v0.5.0 · Parte IV |
| 11 | C# 7.x: tuplas, pattern matching, ref e Span | Parte IV | ~30 | 24/05/2027 | 04/06/2027 | v0.5.0 · Parte IV |
| 12 | C# 8: tipos de referência anuláveis e async streams | Parte V | ~30 | 07/06/2027 | 18/06/2027 | v0.6.0 · Parte V |
| 13 | C# 9 e 10: records, top-level statements, global usings | Parte V | ~30 | 21/06/2027 | 02/07/2027 | v0.6.0 · Parte V |
| 14 | C# 11 e 12: raw strings, matemática genérica, primary constructors | Parte V | ~30 | 05/07/2027 | 16/07/2027 | v0.6.0 · Parte V |
| 15 | C# 13, 14 e 15: o presente e o que está em discussão | Parte V | ~25 | 19/07/2027 | 23/07/2027 | v0.6.0 · Parte V |
| 16 | Ferramentas: Visual Studio, VS Code, Rider, analyzers | Parte VI | ~25 | 26/07/2027 | 30/07/2027 | v0.7.0 · Parte VI |
| 17 | Pessoas e comunidade | Parte VI | ~20 | 02/08/2027 | 06/08/2027 | v0.7.0 · Parte VI |
| 18 | C# frente a Java, Kotlin, TypeScript e Rust | Parte VI | ~30 | 09/08/2027 | 20/08/2027 | v0.7.0 · Parte VI |
| 19 | Lições de design e o futuro | Parte VI | ~20 | 23/08/2027 | 27/08/2027 | v0.7.0 · Parte VI |
| A–D | Apêndices | — | ~30 | 16/08/2027 | 03/09/2027 | v0.8.0 · Apêndices |
| — | Revisão técnica, didática e de português, e o prefácio | — | — | 01/09/2027 | 05/09/2027 | v0.9.0 · Revisão geral |
| — | Capa, metadados e rascunho na KDP | — | — | 06/09/2027 | 15/11/2027 | v1.4.0 · Rascunho na KDP |

## Milestones

| Milestone | Descrição | Entrega |
| --- | --- | --- |
| v0.2.0 · Parte I | Parte I, Antes do C#: capítulos 1 e 2 escritos e revisados pelo autor. | 31/01/2027 |
| v0.3.0 · Parte II | Parte II, Nascimento: capítulos 3 e 4 escritos e revisados pelo autor. | 28/02/2027 |
| v0.4.0 · Parte III | Parte III, A linguagem amadurece: capítulos 5 a 8 escritos e revisados pelo autor. | 30/04/2027 |
| v0.5.0 · Parte IV | Parte IV, Roslyn e a abertura: capítulos 9 a 11 escritos e revisados pelo autor. | 18/06/2027 |
| v0.6.0 · Parte V | Parte V, C# moderno: capítulos 12 a 15 escritos e revisados pelo autor. | 30/07/2027 |
| v0.7.0 · Parte VI | Parte VI, Ao redor da linguagem: capítulos 16 a 19 escritos e revisados pelo autor. | 31/08/2027 |
| v0.8.0 · Apêndices | Apêndices A a D: linha do tempo, recursos por versão, glossário e fontes. | 03/09/2027 |
| v0.9.0 · Revisão geral | Revisão técnica, didática e de português do livro, parte por parte, e o prefácio. | 05/09/2027 |
| v1.0.0 · Testes | Testes dos exemplos de código e dos scripts de conferência, rodando no CI. | 15/09/2027 |
| v1.1.0 · Diagramas | Diagramas do projeto em `documentacoes/diagramas/`. | 20/09/2027 |
| v1.2.0 · Verificação de links | Conferência semanal dos links do `referencias.bib`. | 30/09/2027 |
| v1.3.0 · Alinhamento com o .NET | Figuras do miolo, regras de texto que valem para os dois livros e tabela de status do README. | 31/10/2027 |
| v1.4.0 · Rascunho na KDP | Capa, metadados, validação do EPUB no Kindle Previewer e rascunho completo na Amazon KDP, sem publicar. | 15/11/2027 |
| v1.5.0 · Publicação em produção | Publicação do livro em produção na Amazon KDP e registro do lançamento. | 30/11/2027 |

## Parte I. Antes do C# (1969–2001)

### Capítulo 1. Introdução

- Páginas: ~15. Cronograma: 04/01/2027 a 08/01/2027.
- Arquivo: `codigos-fontes/capitulos/01-introducao.qmd`
- Objetivos de aprendizagem:
  - Explicar o que o livro cobre, para quem é e como está organizado, incluindo a fronteira com o volume [a verificar] (A História do .NET).
  - Apresentar a linha do tempo da linguagem em uma página, como mapa para o restante do livro.
  - Definir a convenção do livro para versões, datas e termos em inglês.
- Fontes a pesquisar: Notas de versão "What's new in C#" (Microsoft Learn), repositório dotnet/csharplang, especificação da linguagem.
- Observação: Completa o esqueleto já existente em `codigos-fontes/capitulos/01-introducao.qmd`.

### Capítulo 2. O mundo antes: C, C++, Java, Delphi e Anders Hejlsberg, Visual J++ e a disputa com a Sun

- Páginas: ~30. Cronograma: 11/01/2027 a 22/01/2027.
- Arquivo: `codigos-fontes/capitulos/02-mundo-antes.qmd`
- Objetivos de aprendizagem:
  - Situar C, C++ e Java como as influências diretas sobre a sintaxe e as decisões do C#.
  - Contar a trajetória de Anders Hejlsberg do Turbo Pascal e do Delphi até a Microsoft.
  - Explicar o Visual J++, a disputa judicial com a Sun e como ela empurrou a Microsoft para uma linguagem própria.
  - Apontar o que cada linguagem anterior resolvia e o que deixava em aberto.
- Fontes a pesquisar: Entrevistas e palestras de Hejlsberg, documentos do processo Sun vs. Microsoft, especificações do Java e do C++ da época, histórico do Delphi e do Turbo Pascal.
- Fronteira: Não entrar no .NET Framework; só o contexto que levou à linguagem.

## Parte II. Nascimento (2000–2002)

### Capítulo 3. O projeto COOL, a equipe e as decisões de design iniciais

- Páginas: ~25. Cronograma: 01/02/2027 a 05/02/2027.
- Arquivo: `codigos-fontes/capitulos/03-projeto-cool.qmd`
- Objetivos de aprendizagem:
  - Reconstruir a origem do projeto COOL e a equipe de design do C#.
  - Explicar as decisões iniciais de design (sistema de tipos unificado, propriedades, eventos, delegados) e o que cada uma buscava resolver.
  - Registrar como e quando o nome COOL virou C#.
- Fontes a pesquisar: Entrevistas e artigos de Hejlsberg, Scott Wiltamuth, Peter Golde, Eric Gunnerson e colegas da época; primeiras especificações públicas; ECMA-334.
- Fronteira: CLR e BCL só em remissão ao volume [a verificar].

### Capítulo 4. C# 1.0, o anúncio de 2000 e a padronização ECMA/ISO

- Páginas: ~25. Cronograma: 08/02/2027 a 12/02/2027.
- Arquivo: `codigos-fontes/capitulos/04-csharp-1.qmd`
- Objetivos de aprendizagem:
  - Descrever o conjunto de recursos do C# 1.0 e o que ele tinha de novo em relação a Java e C++.
  - Contar o anúncio de 2000 e o lançamento da primeira versão.
  - Explicar a padronização na ECMA (ECMA-334) e na ISO/IEC (23270), o que ela cobre e quem a conduziu.
- Fontes a pesquisar: ECMA-334 e ISO/IEC 23270, material do lançamento e da conferência de 2000, primeira edição da especificação.
- Fronteira: Visual Studio .NET e o .NET Framework 1.0 ficam no volume [a verificar], só com remissão.

## Parte III. A linguagem amadurece (2005–2012)

### Capítulo 5. C# 2.0: generics, iteradores, tipos de valor anuláveis

- Páginas: ~30. Cronograma: 22/02/2027 a 05/03/2027.
- Arquivo: `codigos-fontes/capitulos/05-csharp-2.qmd`
- Objetivos de aprendizagem:
  - Explicar generics (genéricos) em C# e a diferença para templates de C++ e para generics de Java.
  - Descrever iteradores (`yield`), tipos de valor anuláveis, métodos anônimos e classes parciais, com exemplo mínimo executável de cada.
  - Mostrar o que cada recurso tornou possível nas versões seguintes.
- Fontes a pesquisar: Notas de versão do C# 2.0, especificação do C# 2.0, artigos da equipe de design, dotnet/csharplang (histórico).
- Fronteira: Mudanças do CLR para generics ficam no volume [a verificar].

### Capítulo 6. C# 3.0: LINQ, expressões lambda, métodos de extensão

- Páginas: ~35. Cronograma: 08/03/2027 a 19/03/2027.
- Arquivo: `codigos-fontes/capitulos/06-csharp-3.qmd`
- Objetivos de aprendizagem:
  - Reconstruir como expressões lambda, métodos de extensão, inferência de tipo (`var`) e árvores de expressão levaram ao LINQ.
  - Explicar a sintaxe de consulta e a sintaxe de método do LINQ, com exemplos executáveis.
  - Situar o LINQ frente à programação funcional e às consultas em SQL.
- Fontes a pesquisar: Notas de versão do C# 3.0, especificação do C# 3.0, artigos e palestras de Hejlsberg e Mads Torgersen sobre o LINQ.

### Capítulo 7. C# 4.0: dynamic, argumentos nomeados, variância

- Páginas: ~25. Cronograma: 22/03/2027 a 26/03/2027.
- Arquivo: `codigos-fontes/capitulos/07-csharp-4.qmd`
- Objetivos de aprendizagem:
  - Explicar `dynamic` e a motivação (interoperabilidade com COM e linguagens dinâmicas).
  - Mostrar argumentos nomeados e opcionais e a variância em generics, com exemplos.
  - Discutir o que `dynamic` mudou na identidade estática da linguagem.
- Fontes a pesquisar: Notas de versão do C# 4.0, especificação, artigos de Mads Torgersen e Eric Lippert sobre variância e `dynamic`.
- Fronteira: DLR só em remissão ao volume [a verificar].

### Capítulo 8. C# 5.0: async/await

- Páginas: ~30. Cronograma: 29/03/2027 a 09/04/2027.
- Arquivo: `codigos-fontes/capitulos/08-csharp-5.qmd`
- Objetivos de aprendizagem:
  - Explicar o problema do código assíncrono antes do C# 5 (callbacks, eventos, `IAsyncResult`).
  - Descrever `async`/`await` e a transformação feita pelo compilador em uma máquina de estados, com exemplo.
  - Registrar os erros comuns de uso (bloqueio de contexto, `async void`) e como os evitar.
- Fontes a pesquisar: Notas de versão do C# 5.0, especificação, artigos de Lucian Wischik, Stephen Toub e Mads Torgersen, blog do .NET.
- Fronteira: A biblioteca de tarefas (TPL) é só citada; seu detalhe é do volume [a verificar].

## Parte IV. Roslyn e a abertura (2014–2017)

### Capítulo 9. Roslyn, o compilador como serviço, e o C# 6

- Páginas: ~30. Cronograma: 03/05/2027 a 14/05/2027.
- Arquivo: `codigos-fontes/capitulos/09-roslyn-csharp-6.qmd`
- Objetivos de aprendizagem:
  - Contar a reescrita do compilador em C# (Roslyn) e por que o compilador virou uma plataforma.
  - Descrever a arquitetura em fases (sintaxe, semântica, geração) e a API pública, com um exemplo de analisador.
  - Apresentar os recursos do C# 6 (interpolação de strings, `?.`, `nameof`, entre outros) e a relação com o Roslyn.
- Fontes a pesquisar: Repositório dotnet/roslyn, documentação do Roslyn, notas de versão do C# 6, palestras da equipe do compilador.
- Fronteira: Roslyn é tratado em detalhe aqui; o volume [a verificar] só o cita como marco.

### Capítulo 10. O design em aberto: LDM, csharplang e propostas da comunidade

- Páginas: ~25. Cronograma: 17/05/2027 a 21/05/2027.
- Arquivo: `codigos-fontes/capitulos/10-design-em-aberto.qmd`
- Objetivos de aprendizagem:
  - Explicar como funciona o LDM (Language Design Meeting) e o ciclo de uma proposta em dotnet/csharplang.
  - Mostrar o caminho de uma proposta real da ideia até o lançamento, usando as notas públicas do LDM.
  - Discutir o papel da comunidade e os limites dele.
- Fontes a pesquisar: Repositório dotnet/csharplang (propostas e notas do LDM), blog do .NET, palestras de Mads Torgersen.

### Capítulo 11. C# 7.x: tuplas, pattern matching, ref e Span

- Páginas: ~30. Cronograma: 24/05/2027 a 04/06/2027.
- Arquivo: `codigos-fontes/capitulos/11-csharp-7.qmd`
- Objetivos de aprendizagem:
  - Explicar tuplas, desconstrução, funções locais e `out var`.
  - Descrever *pattern matching* (correspondência de padrões) na forma inicial do C# 7.
  - Explicar `ref` locais, `ref` de retorno e `Span<T>` e o ganho de desempenho que buscavam.
- Fontes a pesquisar: Notas de versão do C# 7.0 a 7.3, propostas em dotnet/csharplang, artigos sobre `Span<T>`.

## Parte V. C# moderno (2019 a dezembro de 2026)

### Capítulo 12. C# 8: tipos de referência anuláveis e async streams

- Páginas: ~30. Cronograma: 07/06/2027 a 18/06/2027.
- Arquivo: `codigos-fontes/capitulos/12-csharp-8.qmd`
- Objetivos de aprendizagem:
  - Explicar os tipos de referência anuláveis (*nullable reference types*), o problema que resolvem e como se adota em código existente.
  - Descrever `IAsyncEnumerable<T>` e `await foreach`, além de índices, intervalos e métodos de interface padrão.
  - Discutir a decisão de design de tornar a anulabilidade um aviso e não um erro.
- Fontes a pesquisar: Notas de versão do C# 8.0, propostas e notas do LDM, documentação de *nullable reference types*.

### Capítulo 13. C# 9 e 10: records, top-level statements, global usings

- Páginas: ~30. Cronograma: 21/06/2027 a 02/07/2027.
- Arquivo: `codigos-fontes/capitulos/13-csharp-9-10.qmd`
- Objetivos de aprendizagem:
  - Explicar *records* (registros), `init` e expressões `with`, e a igualdade por valor.
  - Descrever instruções de nível superior (*top-level statements*), `global using` e namespaces de escopo de arquivo.
  - Discutir a tendência de reduzir a cerimônia do código, com exemplos antes e depois.
- Fontes a pesquisar: Notas de versão do C# 9.0 e 10, propostas em dotnet/csharplang, notas do LDM.

### Capítulo 14. C# 11 e 12: raw strings, matemática genérica, primary constructors

- Páginas: ~30. Cronograma: 05/07/2027 a 16/07/2027.
- Arquivo: `codigos-fontes/capitulos/14-csharp-11-12.qmd`
- Objetivos de aprendizagem:
  - Explicar literais de string brutos (*raw string literals*) e membros estáticos abstratos em interfaces.
  - Descrever *generic math* (matemática genérica) e quando faz sentido usá-lo.
  - Apresentar construtores primários, expressões de coleção e as discussões que levaram a elas.
- Fontes a pesquisar: Notas de versão do C# 11 e 12, propostas e notas do LDM.

### Capítulo 15. C# 13, 14 e 15: o presente e o que está em discussão

- Páginas: ~25. Cronograma: 19/07/2027 a 23/07/2027.
- Arquivo: `codigos-fontes/capitulos/15-csharp-13-14-15.qmd`
- Objetivos de aprendizagem:
  - Registrar os recursos do C# 13, do C# 14 e do C# 15 conforme as notas de versão oficiais na data da escrita.
  - Mapear as propostas em discussão em dotnet/csharplang sem tratá-las como promessa.
  - Estabelecer a convenção para atualizar o capítulo a cada nova versão da linguagem.
- Fontes a pesquisar: Notas de versão do C# 13, 14 e 15, dotnet/csharplang (propostas em andamento), blog do .NET.
- Fronteira: Capítulo mais sujeito a mudança: conferir tudo na data da revisão final.

## Parte VI. Ao redor da linguagem

### Capítulo 16. Ferramentas: Visual Studio, VS Code, Rider, analyzers

- Páginas: ~25. Cronograma: 26/07/2027 a 30/07/2027.
- Arquivo: `codigos-fontes/capitulos/16-ferramentas.qmd`
- Objetivos de aprendizagem:
  - Contar a evolução das ferramentas de desenvolvimento em C# e o papel do Roslyn nelas.
  - Descrever analisadores, geradores de código-fonte e *code fixes*, com um exemplo simples.
  - Comparar os ambientes mais usados sem tomar partido.
- Fontes a pesquisar: Documentação do Visual Studio, do VS Code (C# Dev Kit) e do Rider, repositório dotnet/roslyn-analyzers.
- Fronteira: SDK e interface de linha de comando do .NET ficam no volume [a verificar].

### Capítulo 17. Pessoas e comunidade

- Páginas: ~20. Cronograma: 02/08/2027 a 06/08/2027.
- Arquivo: `codigos-fontes/capitulos/17-pessoas-comunidade.qmd`
- Objetivos de aprendizagem:
  - Apresentar as pessoas que moldaram a linguagem e o que cada uma fez.
  - Descrever a comunidade (eventos, blogs, projetos de código aberto) e como ela influenciou o design.
  - Registrar só fatos que tenham fonte pública.
- Fontes a pesquisar: Entrevistas, palestras, blogs oficiais, repositórios públicos; cada afirmação sobre pessoas com fonte.
- Fronteira: Cuidado com informações pessoais: usar apenas o que é público e relevante para a história.

### Capítulo 18. C# frente a Java, Kotlin, TypeScript e Rust

- Páginas: ~30. Cronograma: 09/08/2027 a 20/08/2027.
- Arquivo: `codigos-fontes/capitulos/18-comparacoes.qmd`
- Objetivos de aprendizagem:
  - Comparar C# com Java, Kotlin, TypeScript e Rust em recursos de linguagem equivalentes (generics, anulabilidade, assincronia, pattern matching).
  - Mostrar quem influenciou quem, com datas e fontes.
  - Evitar a comparação de desempenho sem medição reproduzível.
- Fontes a pesquisar: Especificações e notas de versão das quatro linguagens, propostas de design públicas.
- Fronteira: Comparações sempre com exemplo curto e executável em cada linguagem, com versão indicada.

### Capítulo 19. Lições de design e o futuro

- Páginas: ~20. Cronograma: 23/08/2027 a 27/08/2027.
- Arquivo: `codigos-fontes/capitulos/19-licoes-futuro.qmd`
- Objetivos de aprendizagem:
  - Extrair lições de design da história da linguagem, cada uma ligada a um episódio já contado.
  - Discutir os desafios abertos (compatibilidade, complexidade crescente) com base nas discussões públicas.
  - Fechar o livro sem fazer previsões que as fontes não sustentem.
- Fontes a pesquisar: Todos os capítulos anteriores, notas do LDM, entrevistas recentes da equipe de design.

## Apêndices (~30 páginas, 16/08/2027 a 31/08/2027)

Os apêndices A a D são de referência e fogem da estrutura dos capítulos: têm objetivos, conteúdo e resumo, sem exemplos nem exercícios.

- Apêndice A. Linha do tempo
- Apêndice B. Recursos por versão
- Apêndice C. Glossário
- Apêndice D. Fontes

Objetivos:
- Montar a linha do tempo da linguagem (apêndice A) a partir dos capítulos.
- Montar a tabela de recursos por versão do C#, com a versão da linguagem, a data, a plataforma e a fonte (apêndice B).
- Consolidar o glossário do livro (apêndice C) a partir de `documentacoes/glossario.md`.
- Consolidar as fontes e o `referencias.bib` (apêndice D).

Fontes: os capítulos escritos, `documentacoes/glossario.md` e `documentacoes/fontes-a-pesquisar.md`.

## Cronograma e esforço

Estimativa de 1,5 hora de trabalho por página (pesquisa, escrita, exemplos e exercícios), registrada em cada tarefa. A revisão do livro inteiro e a preparação do rascunho na KDP (capa, metadados, validação no Kindle Previewer) ficam em setembro de 2027, nas milestones v0.9.0 (revisão) e v1.2.0 (rascunho).

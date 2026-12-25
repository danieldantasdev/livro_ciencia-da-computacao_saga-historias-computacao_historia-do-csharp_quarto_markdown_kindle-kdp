# Plano das figuras

O livro não tem nenhuma figura no miolo. Este plano decide, capítulo a capítulo, o que vira figura e de que tipo, antes de desenhar (tarefa #159). As tarefas #160 a #164 desenham.

## Regras que valem para todas

- **Estilo:** o do [ADR002](registros-de-decisao-de-arquitetura/ADR002-estilo-dos-diagramas-da-saga.md): SVG (a fonte) e PNG na largura do SVG (1x), em `codigos-fontes/figuras/`, com o `gerar-figura.sh` do repositório central; legível em escala de cinza; legenda com a fonte; `fig-alt` em português; referência `@fig-...` no texto. O `codigos-fontes/figuras/README.md` traz o modelo de uso no capítulo.
- **Só o que o capítulo já afirma.** A figura redesenha fatos que o capítulo traz, com as `[@chave]` que ele já usa; não acrescenta fato, data nem fonte. Onde o capítulo recusa um nexo (por exemplo, "o Roslyn tornou o C# 6 possível"), a figura não desenha seta entre os dois.
- **Figura e tabela não repetem o conteúdo** (regra "Figuras" do [PADROES.md](../PADROES.md)). Quando a figura redesenha a tabela vizinha, a tabela sai, as `[@chave]` de cada linha vão para a legenda, ligadas ao item, e o que a figura não traz vira uma frase. Quem desenha a figura procura as remissões a essa tabela (`@tbl-...`, "tabela", "quadro", "coluna", "linha") no texto, nos objetivos, nos títulos, nos resumos, nos exercícios e nas convenções do capítulo 1.
- **Tipos:** diagrama (fluxo, camadas ou comparação); linha do tempo, só com datas que o capítulo traz com fonte; gráfico de barras, com eixo em zero, valor em cada barra e só com números que o capítulo cita. Sem pizza nem dispersão. Linha do tempo com poucos marcos fica como tabela.
- **Uma figura por ideia**, com até uns 12 elementos. Código C# e saída de programa ficam como código.
- **Linhas do tempo com o mesmo traço visual** em todos os capítulos, para o leitor reconhecê-las. O capítulo diz na legenda quando a escala não é proporcional, quando a data é a do comentário mais antigo ou quando é o estado de uma página numa data.
- **Nome do arquivo:** descritivo, em minúsculas, sem acento e com hífen, como no livro do .NET (`marcos-do-mono`); sem prefixo de capítulo.
- **Nome sem termo a evitar:** o nome do arquivo, que vira a referência `@fig-...`, não leva termo da coluna "Evitar" do [glossário](glossario.md), nem em minúscula (`pecas-da-consulta-integrada`, e não `pecas-do-linq`; `visao-sobre-um-vetor`, e não `span-sobre-um-vetor`; `anulaveis-por-adesao`, e não `nullable-por-adesao`). Os nomes que ainda estão neste plano foram conferidos com o `conferir-termos.sh`.
- **Datas contra a tabela vizinha:** antes de desenhar uma linha do tempo, ler a tabela do mesmo trecho; se ela fica, a figura não traz as datas que a tabela mantém, e o marco repetido sai da figura, conforme a regra de figura e tabela do [PADROES.md](../PADROES.md).
- **Decisão:** cada figura está em uma de três situações. **Fazer** entra na tarefa que a desenha. **Opcional** só entra se o Daniel quiser. **Não fazer** fica de fora, com o motivo.

## Resumo

| Capítulos | Tarefa | Fazer | Opcional |
| --- | --- | --- | --- |
| 1 a 3 | #160 | 3 | 1 |
| 4 a 8 | #161 | 7 | 3 |
| 9 e 10 | #162 | 4 | 0 |
| 11 a 15 | #163 | 10 | 1 |
| 16 a 19 | #164 | 8 | 2 |

São 32 figuras a fazer e 7 opcionais. Só uma é gráfico de barras (capítulo 13); as outras são diagramas e linhas do tempo, porque os capítulos não trazem série numérica que peça outro gráfico.

Tabelas que saem, por serem redesenhadas por uma figura: `tbl-linha` (cap. 2), `tbl-linha-csharp1` (cap. 4), `tbl-padroes-assincronos` (cap. 8), `tbl-fases-roslyn` e `tbl-linha-roslyn` (cap. 9), `tbl-etapas-proposta` e `tbl-linha-design` (cap. 10), `tbl-linha-csharp7` (cap. 11), `tbl-linha-csharp9-10` (cap. 13), `tbl-linha-csharp11-12` (cap. 14), `tbl-linha-csharp13-15` (cap. 15), `tbl-ambientes` e `tbl-linha-ferramentas` (cap. 16), esta última com a linha dos geradores de código-fonte (29 abr. 2020, `[@carter-2020-geradores]`) passada para uma frase. A `tbl-versoes-7` (cap. 11) fica sem a coluna de datas, e as tabelas `tbl-linha-pessoas`, `tbl-linha-licoes` e `tbl-linha-comparacoes` ficam inteiras, porque a figura do capítulo não repete as datas delas.

## Capítulo 1. Introdução

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `tres-numeros-de-versao` | Diagrama de comparação | Três caixas lado a lado: versão da linguagem (a sintaxe aceita, controlada por `LangVersion`), versão da plataforma (`net10.0`) e versão do SDK (a ferramenta que traz o compilador), com uma seta "padrão, se `LangVersion` não for fixada" da plataforma para a linguagem. Fim da seção "Três números que não se confundem" | `[@msl-versionamento]`, que sustenta a versão da linguagem e o padrão por plataforma; a versão da plataforma, a do SDK e "o SDK traz o compilador" são afirmações do livro, sem citação, e a legenda diz isso. A lista numerada encolhe para uma frase; a `tbl-padrao` fica, porque traz os pares plataforma e versão |

**Não fazer:**

- Linha do tempo das versões do C#: a `tbl-linha-tempo` já traz 16 linhas com datas, "Acompanhou" e "Destaque", passaria de 12 elementos, e o resumo e os exercícios 5 e 9 dependem das colunas dela.
- Mapa das seis partes (`tbl-partes`): é estrutura do próprio livro, sem fonte externa; a tabela basta.
- O programa de abertura e a fronteira com *A História do .NET*: código e duas frases.

## Capítulo 2. O mundo antes

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `linha-do-tempo-antes-do-csharp` | Linha do tempo | Doze marcos, em duas raias (C e C++, Java e a disputa com a Sun): 1969 a 1973 o C; 1978 o livro de Kernighan e Ritchie; out. 1979 o Cpre; dez. 1983 o nome C++; fim de 1989 o relatório do ANSI; 1991 o projeto Java; 23 mai. 1995 o anúncio; 23 jan. 1996 o Java 1.0; mar. 1996 o contrato; 1996 Hejlsberg na Microsoft; out. 1997 o processo; 23 jan. 2001 o acordo. Seção "Linha do tempo do capítulo" | `[@ritchie-1993-c]`, `[@stroustrup-1993-cpp]`, `[@sun-1998-java-inicio]`, `[@sun-1995-java]`, `[@javasoft-1996-java10]`, `[@ms-2001-acordo-sun]`, `[@msr-2005-hejlsberg]`, na legenda, ligadas a cada marco. A `tbl-linha` sai; os marcos que não cabem (verão de 1983, ANSI X3J11, out. 1985) viram uma frase, e o Exemplo 1 e o parágrafo de abertura da seção, que a citam, passam a citar a figura |

**Não fazer:**

- Linha do tempo só da disputa com a Sun: repete a figura acima.
- Colunas C, C++ e Java (`tbl-propostas`): são três linhas de texto, que a tabela mostra bem.
- Trajetória de Hejlsberg antes de 1996: as datas do Turbo Pascal não têm fonte, e a do Delphi vem de uma fonte interessada.
- Seta entre a disputa com a Sun e o C#: o capítulo diz que nenhuma fonte documenta essa relação.

## Capítulo 3. O projeto COOL

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `sistema-de-tipos-unificado` | Diagrama de comparação | Três caminhos lado a lado: tudo é objeto (custo de desempenho), primitivos e classes (como Java e C++) e o caminho do C# (tipos de valor eficientes que só viram objetos no *heap*, sob demanda, por *boxing* e *unboxing*). Parágrafo da decisão do sistema de tipos | `[@artima-2004-clr]`. O parágrafo fica só com o argumento, sem repetir a enumeração |

**Opcional:** `delegados-contra-interfaces-de-ouvintes` (comparação de dois fluxos: em Java o evento exige interface de ouvinte e adaptador; em C# basta a assinatura compatível, e a busca do método virtual é feita uma vez, na criação do delegado; `[@artima-2003-delegados]`). É mais fraca, porque o texto já separa bem os dois casos.

**Não fazer:**

- Linha do tempo de 2000 (comunicado, PDC, primeira implementação, TG2): quatro marcos em três meses, e as outras cinco linhas da `tbl-linha-cool` são datas de entrevistas; a tabela fica inteira.
- Equipe, reuniões e metas de design: listas de nomes e itens, sem estrutura; um organograma sugeriria hierarquia que a fonte não traz.
- COOL para C#: o capítulo declara que não há data nem fonte do nome.
- Herança entre C#, C++ e Java: o capítulo diz que não há fonte de época.

## Capítulo 4. C# 1.0

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `anuncio-ao-lancamento-do-csharp-1` | Linha do tempo | Sete marcos: 26 jun. 2000 o anúncio; jul. 2000 a primeira implementação; 11 jul. 2000 a PDC; set. 2000 os grupos da Ecma; dez. 2001 a 1ª edição do ECMA-334; jan. 2002 a versão final para assinantes do MSDN; 13 fev. 2002 o lançamento. Seção "Do anúncio ao lançamento" | `[@ms-2000-anuncio-csharp]`, `[@msl-especificacao-introducao]`, `[@ms-2000-pdc-ferramentas]`, `[@ecma-334-pagina]`, `[@msl-padroes-ecma]`, `[@ms-2002-lancamento-vsnet]`, `[@msl-historia-csharp]`. A `tbl-linha-csharp1` sai; dez. 2002, abr. 2003, a ISO/IEC 23270:2003 e a linha de set. 2000 sobre o TC39 e o TC49 viram uma frase (a `tbl-edicoes` já os traz) |

**Não fazer:**

- Três decisões frente a Java e C++ (virtual explícito, exceções, código nativo): é leitura das entrevistas de 2003, em prosa curta, e a figura viraria uma lista em caixas.
- Edições do ECMA-334 (`tbl-edicoes`) e correspondência V1 a V7: são datas e rótulos que a fonte não reconcilia; desenhar sugeriria uma ordem que ela não dá.
- Recursos do C# 1.0: lista de itens soltos.

## Capítulo 5. C# 2.0

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `genericos-em-tres-modelos` | Diagrama de comparação | Três faixas sobre quando o tipo é resolvido: C++ (instanciação antes de rodar), Java (apagamento de tipo, conversões inseridas) e C# (IL e metadados, instanciação em execução, versão especializada por tipo de valor). Seção "Genéricos", ao abrir a comparação | `[@artima-2004-generics]`, `[@msl-genericos-cpp]`, `[@oracle-tutorial-erasure]`, `[@oracle-tutorial-restricoes]`, `[@msl-genericos-tempo-execucao]`, com a fonte de cada célula na legenda. "C++ é macro" é fala de Hejlsberg, não afirmação do livro. A lista de diferenças do C++ vira uma frase se a faixa as trouxer |

**Opcional:** `iterador-e-execucao-adiada` (fluxo: chamar o método, `foreach` começar, corpo começar, `yield return` entregar; `[@msl-iteradores]`). A saída do programa já mostra a ordem.

**Não fazer:** "o que veio depois" (`tbl-depois`) e a linha do tempo (`tbl-linha-csharp2`): são relações de texto e datas espaçadas, que as tabelas mostram bem. Kennedy e Syme (2001), restrições `where` e recursos menores: o texto e o programa bastam.

## Capítulo 6. C# 3.0 e o LINQ

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `pecas-da-consulta-integrada` | Diagrama de camadas | O LINQ no alto, apoiado nas peças que o capítulo descreve, sem hierarquia entre elas: `var`, inicializadores, propriedades automáticas, tipos anônimos, métodos de extensão e expressões lambda, com as árvores de expressão. Seção "As peças por trás do LINQ" | `[@box-hejlsberg-2007-linq]`, `[@msl-recursos-linq]`, `[@msl-historia-csharp]`. A legenda diz "se apoia em", nunca "foi criado para": o capítulo trata a ordem de criação como leitura. As duas fontes de peças diferem (uma cita as árvores, a outra não), e a legenda cita as duas sem misturar. Sem "programação funcional" entre as peças |
| `delegado-ou-arvore-de-expressao` | Diagrama de fluxo | A mesma lambda `x => x * 2` bifurca em delegado `Func`, usado por `Enumerable.Select` (objetos e XML), e em `Expression<Func<...>>`, usado por `Queryable.Select` (bancos), que o provedor traduz para SQL. Seção "Delegados e árvores de expressão" | `[@msl-lambdas]`, `[@box-hejlsberg-2007-linq]` |

**Não fazer:** linha do tempo (`tbl-linha-csharp3`, quatro linhas) e "o que veio depois" (`tbl-depois-csharp3`): curtas, a tabela basta. Sintaxe de consulta contra sintaxe de método: equivalência de código. LINQ frente a SQL e à programação funcional: mistura fato e leitura do livro, e a figura teria de escolher um lado.

## Capítulo 7. C# 4.0

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `variancia-onde-vale` | Diagrama de comparação | Três blocos: *arrays* de tipo de referência (covariantes desde o C# 1.0, com verificação em execução), conversão de grupo de métodos para delegado (variância desde o C# 2.0) e interfaces e delegados genéricos (`out` e `in`, só tipos de referência, no C# 4.0), com um eixo de versões. Seção "Variância" | `[@lippert-variancia-2]`, `[@msl-variancia-csharp]`, `[@csharpfaq-variancia]`, `[@msl-variancia-genericos]` |

**Opcional:** `dynamic-compilacao-e-execucao` (fluxo: o compilador não confere, a resolução fica para a execução, o `dynamic` vira `object`, o erro só aparece em execução; `[@msl-tipo-dynamic]`, `[@msl-tipos-referencia]`). É a ideia mais curta do capítulo.

**Não fazer:** linha do tempo (`tbl-linha-csharp4`, três linhas; a data de Lippert vem de blog), motivação, argumentos nomeados e opcionais, as partes da série de Lippert e "o que o `dynamic` mudou na identidade" (leitura do livro).

## Capítulo 8. C# 5.0

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `bloqueio-de-contexto` | Diagrama de fluxo | O contexto de sincronização (interface gráfica ou ASP.NET) roda um trecho por vez; o chamador espera com `Wait` ou `Result`, ocupando o contexto; o `await` tenta retomar no mesmo contexto; cada lado espera o outro. Em console o contexto é o *thread pool*, e não há travamento. Parágrafo "O bloqueio de contexto", em "Erros comuns de uso" | `[@cleary-2013-boas-praticas]`, uma só fonte para todo o parágrafo |
| `tres-padroes-assincronos` | Diagrama de comparação | Três faixas: APM (`BeginRead` e `EndRead`, `IAsyncResult`), EAP (`ReadAsync` e o evento `ReadCompleted`) e TAP (`ReadAsync` que devolve `Task<int>`), os dois primeiros legados e o TAP recomendado, com um eixo da versão do .NET Framework (APM no 1.0, EAP no 2.0 e o tipo `Task` no 4.0, sem atribuir a versão ao padrão TAP). Seção "O código assíncrono antes do C# 5.0" | `[@msl-padroes-assincronos]`, `[@msl-apm]`, `[@msl-eap]`, `[@toub-2023-async]`. A `tbl-padroes-assincronos` sai, com a frase que a cita e a "Fonte da tabela"; o texto mantém a expansão de EAP (*Event-based Asynchronous Pattern*) e a de TAP, que hoje só estão na tabela e no resumo, porque o `conferir-siglas.sh` não lê legenda de figura, e a legenda leva o "em dezembro de 2026" da tabela |

**Opcional:** `maquina-de-estados-do-async` (três caixas com o significado dos valores de estado, -1, 0 ou mais e -2, sem setas de causa; `[@toub-2023-async]`). As transições seriam deduzidas, e o capítulo só dá o significado de cada valor.

**Não fazer:** linha do tempo (`tbl-linha-csharp5`: as datas de 2010 são as do comentário mais antigo, e uma figura sugeriria uma precisão que o capítulo recusa), tipos de retorno do `async`, Async CTP, `ConfigureAwait` e "assíncrono até o fim".

## Capítulo 9. Roslyn e o C# 6

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `fases-do-roslyn` | Diagrama de fluxo | Quatro caixas em fila, com o que o Roslyn expõe e o uso no Visual Studio: análise (árvore sintática; estrutura e formatação), declaração (tabela de símbolos; navegador de objetos e navegação), ligação (modelo semântico; refatorações e "ir para a definição") e emissão (API que produz IL; editar e continuar). As quatro camadas de API ficam na frase que já existe se a figura encher | `[@msl-roslyn-modelo]`. A `tbl-fases-roslyn` sai; a frase sobre o "editar e continuar" vai para o texto ou para a legenda |
| `linha-do-tempo-do-roslyn` | Linha do tempo | Seis marcos: até out. 2011 a visão prévia; 3 abr. 2014 Hejlsberg abre o código; 3 abr. 2014 a postagem "The Next Generation of .NET"; até nov. 2014 a postagem de Torgersen; 6 abr. 2015 a retrospectiva do primeiro ano; jul. 2015 o C# 6.0 com o Visual Studio 2015. Os dois marcos de 3 abr. 2014 ficam empilhados; "até" mantém a ressalva da data do comentário mais antigo | `[@somasegar-roslyn-ctp]`, `[@lippert-roslyn-preview]`, `[@green-2015-roslyn-ano-aberto]`, `[@dotnet-2014-proxima-geracao]`, `[@csharpfaq-csharp6]`, `[@msl-historia-csharp]`. A `tbl-linha-roslyn` sai |

**Não fazer:** a relação entre o Roslyn e o C# 6.0 (o capítulo diz que não há nexo comprovado, e qualquer seta sugeriria dependência), os recursos do C# 6 (`tbl-recursos-csharp6`, que liga cada recurso ao código), os quatro blocos de construção da árvore (lista de nomes), o verificador de `async void` (código) e a divergência entre as licenças MIT e Apache (texto).

## Capítulo 10. O design em aberto

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `ciclo-da-proposta` | Diagrama de fluxo | Cinco etapas em fila (proposta, patrocinada, triada, implementada, especificada no ECMA-334), com "rejeitada" fora da fila, saindo da patrocinada e da triada, e o marco `Likely Never`. "Especificada" aparece como estado final. Seção "O ciclo de uma proposta" | `[@csharplang-processo]`. A `tbl-etapas-proposta` sai; a coluna "O que acontece" vai para uma linha curta sob cada etapa, a coluna "Como termina" vira as setas (a patrocinada sai aprovada ou rejeitada; a triada, numa versão ou rejeitada), e o que não couber vira uma frase |
| `nameof-linha-do-tempo` | Linha do tempo | Oito marcos: 7 out. 2013 o LDM diz sim ao `nameof`; 7 mai. 2014 o LDM corta os parâmetros de campo; 21 mai. 2014 mantém o `nameof` com ambiguidades; 9 jul. 2014 detalhes fechados; out. 2014 a versão 5 da especificação; jul. 2015 o C# 6.0; 9 fev. 2017 as notas entram no `csharplang`; 5 out. 2026 as notas que adotam decisões simples por consentimento. Escala não proporcional (salto de 2017 para 2026), dita na legenda | `[@ldm-2013-10-07]`, `[@ldm-2014-05-07]`, `[@ldm-2014-05-21]`, `[@ldm-2014-07-09]`, `[@ldm-2014-10-15]`, `[@msl-historia-csharp]`, `[@csharplang-commit-notas-2017]`, `[@csharplang-processo]`. A `tbl-linha-design` sai. A legenda diz "do `nameof` e do processo", porque o marco dos parâmetros de campo não é do `nameof`; o rótulo "out. 2014" mantém a explicação do texto |

**Não fazer:** os quatro marcos de desenvolvimento (`tbl-marcos`: uma lista de definições, sem eixo nem fluxo; a tabela fica), as versões 1 a 4 da especificação, quem pode contribuir, o que o `nameof` ganhou depois do C# 6 (as datas dessas versões não têm fonte no capítulo), as funções locais e o `nameof` do C# 14 (código).

## Capítulo 11. C# 7.x

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `linha-do-tempo-do-csharp-7` | Linha do tempo | Seis marcos, só com a versão e a data: 24 ago. 2016 a postagem preliminar; 9 mar. 2017 a postagem final; mar. 2017 o C# 7.0 com o Visual Studio 2017; ago. 2017 o C# 7.1; nov. 2017 o C# 7.2; mai. 2018 o C# 7.3. Seção "As versões 7.x" | `[@torgersen-2016-csharp7-previa]`, `[@torgersen-2017-csharp7]`, `[@msl-historia-csharp]`. A `tbl-linha-csharp7` sai e a seção "Linha do tempo do capítulo" some. A `tbl-versoes-7` fica, sem a coluna de datas que a figura traz, com as novidades de cada versão e a ligação do C# 7.1, 7.2 e 7.3 com o Visual Studio 15.3, 15.5 e 15.7 (`[@csharplang-versoes]`); o parágrafo "Fonte da tabela" mantém a ressalva de que a lista é uma seleção do livro |
| `visao-sobre-um-vetor` | Diagrama | O vetor `numeros` depois de `Dobrar`, com seis caixas (1, 2, 6, 8, 10 e 6), e uma moldura de `Span<int>` sobre as posições 2 a 4 (`new Span<int>(numeros, 2, 3)`), com o rótulo "visão, sem cópia do buffer"; o vetor de antes fica na saída do programa. Seção "ref struct e Span<T>", depois do programa | `[@msl-memoria-spans]` e a saída do programa do capítulo |

**Não fazer:** `switch` com padrões, tuplas, desconstrução e `ref` de retorno (código e saída). O desempenho não tem número no capítulo, então não há gráfico.

## Capítulo 12. C# 8.0

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `contexto-de-nulos` | Diagrama de comparação | Grade de dois por dois: anotações (o `?` declara tipo anulável) e avisos (o compilador emite diagnósticos). `enable` tem as duas, `warnings` só avisos, `annotations` só anotações, `disable` nenhuma. Seção "Adotar em código existente" | `[@msl-anulaveis-migracao]`. O parágrafo que lista os quatro valores encolhe para uma frase sobre a propriedade `Nullable` e a diretiva `#nullable` |
| `indices-e-intervalos` | Diagrama | Um vetor de dez posições em faixa única, com só os índices 3 a 6 marcados em cima e `^7` a `^4` embaixo; `inicio=3` e `fim=^4` (índice 6); o trecho 3, 4 e 5, com início inclusivo e fim exclusivo. O `numeros[^1]` fica para uma frase. Seção "Índices e intervalos" | `[@msl-indices-intervalos]`, `[@torgersen-2018-construindo-csharp-8]` e a saída do programa. Até 12 elementos, contados com os rótulos |

**Não fazer:** linha do tempo (três marcos, a tabela basta), os quatro compromissos de "aviso e não erro", falso positivo e falso negativo, fluxos assíncronos e interface padrão.

## Capítulo 13. C# 9 e 10

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `antes-e-depois-em-linhas` | Gráfico de barras horizontais agrupadas | Linhas dos programas do capítulo, antes e depois dos recursos de C# 9 e 10: `Program.cs` (20 e 8), `Mensagens.cs` (12 e 9), `GlobalUsings.cs` (0 e 2) e total (32 e 19). Barra preenchida para o antes e só contorno para o depois; eixo em zero; valor em cada barra. Lugar do parágrafo "A medida da redução", que vira uma frase com `@fig-` | `[@msl-historia-csharp]` para o tema "remover a cerimônia"; os números são contagens de linhas dos programas do capítulo e não têm chave, e a legenda diz isso. O resumo mantém 32 e 19 em prosa |
| `registros-with-e-igualdade` | Diagrama | `ana` = (Ana, Silva); `outra` = `ana with { Sobrenome = "Souza" }` = (Ana, Souza); `igual` = `outra with { Sobrenome = "Silva" }` = (Ana, Silva); `ana == igual` dá `True` (valor) e `ReferenceEquals(ana, igual)` dá `False` (objetos distintos). Depois do programa dos registros | `[@torgersen-2020-csharp-9]` e a saída do programa. Sem herança, que o capítulo só descreve em uma frase |
| `linha-do-tempo-do-csharp-9-e-10` | Linha do tempo | Cinco marcos: 20 mai. 2020 `data class`; 10 nov. 2020 `record`; nov. 2020 o C# 9; 8 nov. 2021 a postagem do C# 10; nov. 2021 o C# 10. A troca de `data class` para `record` fica visível sem explicar o motivo, que o capítulo diz não conhecer | `[@torgersen-2020-csharp-9-previa]`, `[@torgersen-2020-csharp-9]`, `[@msl-historia-csharp]`, `[@dollard-2021-csharp-10]`. A `tbl-linha-csharp9-10` sai |

**Não fazer:** `init`, `record struct`, instruções de nível superior e `global using` (código).

## Capítulo 14. C# 11 e 12

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `matematica-generica-antes-e-depois` | Diagrama de comparação | Antes: `Add(int, int)`, `Add(float, float)` e outras sobrecargas, uma por tipo. Depois: um método genérico restrito a `INumber<T>`, que serve a `int` e a `double`, com a nota de que os tipos numéricos do .NET implementam as interfaces de `System.Numerics`. Depois do parágrafo da matemática genérica | `[@msl-matematica-generica]`, `[@torgersen-2022-csharp-11]` e a saída do programa |
| `linha-do-tempo-do-csharp-11-e-12` | Linha do tempo | Oito marcos em escala proporcional, de 2020 a 2023: 4 mai. 2020, 10 ago. 2021, 18 abr. 2022, 8 nov. 2022, 22 fev. 2023, 11 abr. 2023, 25 set. 2023 e 14 nov. 2023, com rótulos curtos que separam as reuniões de design (LDM) das postagens | `[@ldm-2020-05-04]`, `[@gooding-2021-matematica-generica]`, `[@dollard-2022-csharp-11-previa]`, `[@torgersen-2022-csharp-11]`, `[@ldm-2023-02-22]`, `[@dollard-2023-csharp-12-previa]`, `[@ldm-2023-09-25]`, `[@dollard-2023-csharp-12]`. A `tbl-linha-csharp11-12` sai |

**Não fazer:** literais brutos, UTF-8, construtores primários e expressões de coleção (código ou prosa curta); um comparativo de classe e registro, que repetiria o Exemplo 3; as discussões do LDM de 2020 e 2023 (argumento).

## Capítulo 15. C# 13, 14 e 15

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `linha-do-tempo-do-csharp-13-a-15` | Linha do tempo | Sete marcos: 9 jul. 2024 a postagem do C# 13; nov. 2024 o C# 13; 17 nov. 2025 a postagem do C# 14; nov. 2025 o C# 14; 2 abr. 2026 a postagem das uniões; nov. 2026 o C# 15; 18 dez. 2026 o estado do Roslyn. Cada versão leva o rótulo .NET 9, .NET 10 e .NET 11 | `[@dollard-2024-csharp-13-previa]`, `[@wagner-2025-csharp-14]`, `[@wagner-2026-unioes-csharp-15]`, `[@roslyn-estado-recursos]`, `[@msl-historia-csharp]`, `[@csharplang-versoes]` (este, para os rótulos .NET, que a tabela do capítulo não traz). A legenda diz "estado de 18 de dezembro de 2026". A `tbl-linha-csharp13-15` sai |

**Opcional:** `extensoes-em-tres-nomes` (cadeia de três fases: *roles and extensions*, antes *shapes*; *extension types*, adiados para o C# 14; membros de extensão, no C# 14; `[@ldm-2023-02-22]`, `[@dollard-2024-csharp-13-previa]`, `[@msl-csharp-14]`). É a figura mais frágil: a legenda tem de dizer que a ligação entre as fases "é leitura do livro, não fato registrado", e, se não deixar isso claro, é melhor cortar.

**Não fazer:** os recursos do C# 13, 14 e 15 (listas em prosa e código), as nove propostas do Roslyn (só caixas com nomes) e a contradição entre páginas da Learn (texto).

## Capítulo 16. Ferramentas

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `roslyn-e-as-ferramentas` | Diagrama de camadas | Quatro camadas, de baixo para cima: o Roslyn, lançado com o C# 6.0 em jul. 2015; o modelo de código que só o compilador constrói; os recursos do ambiente (IntelliSense, refatoração, renomeação inteligente, busca de referências e navegação, numa caixa só); as extensões do compilador (analisadores, correções de código e geradores), que são leitura do livro. Os sublinhados, a lista de erros, a lâmpada e a prévia das correções do Visual Studio ficam numa frase. Depois do parágrafo que liga as ferramentas ao Roslyn | `[@msl-historia-csharp]`, `[@msl-roslyn-sdk]`, `[@msl-tutorial-analisador]`. Sem o Roslyn no Rider nem no VS Code, que as fontes não descrevem |
| `analisador-correcao-e-gerador` | Diagrama de comparação | Três colunas: o analisador (detecta práticas a corrigir, por análise estática, sem executar o código), a correção de código (oferece correções ao que analisadores ou compilador apontam) e o gerador (recebe a `Compilation` e gera arquivos que entram nela). Fim da seção "Geradores de código-fonte" | `[@msl-roslyn-sdk]`, `[@carter-2020-geradores]` |
| `tres-ambientes` | Diagrama de comparação | Visual Studio, VS Code com C# Dev Kit e Rider, com o mesmo peso (o texto diz que o livro não os ordena), o fabricante e o marco de cada um: Visual Studio com o C# 1.0 em jan. 2002 e o C# 6.0 em jul. 2015; C# Dev Kit em prévia em 6 jun. 2023 e disponível em 4 out. 2023; Rider 2017.1 em 3 ago. 2017 | `[@msl-historia-csharp]`, `[@heuer-2023-csharp-dev-kit]`, `[@breiding-2023-csharp-dev-kit]`, `[@jetbrains-2017-rider]`, ligadas a cada item. A `tbl-ambientes` sai, e a `tbl-linha-ferramentas` também (as outras cinco datas dela estão nesta figura e na do Roslyn); "o marco do Visual Studio é o do C#" continua no texto |

**Não fazer:** linha do tempo à parte (as datas já estão nas figuras dos ambientes e do Roslyn), os programas e as saídas, o prefixo `CA` e `IDE`, a licença do C# Dev Kit e os números de inspeções do Rider.

## Capítulo 17. Pessoas e comunidade


**Sem figura a fazer.** As tabelas `tbl-pessoas` e `tbl-linha-pessoas` ficam. A recomendação de uma figura de papéis (`papeis-na-data-da-fonte`) é **opcional**, porque ela é quase a `tbl-pessoas` redesenhada e o ganho é pequeno: seis cartões com pessoa, papel e data da fonte (Hejlsberg, Torgersen, Dollard, Toub, Gooding e Carter), até 12 elementos se cada cartão levar só o nome e o papel, com as datas e as chaves na legenda (`[@green-2015-roslyn-ano-aberto]`, `[@torgersen-2016-csharp7-previa]`, `[@torgersen-2022-csharp-11]`, `[@dollard-2021-csharp-10]`, `[@dollard-2024-csharp-13-previa]`, `[@toub-2023-async]`, `[@gooding-2021-matematica-generica]`, `[@carter-2020-geradores]`); se for feita, a `tbl-pessoas` sai e a `tbl-linha-pessoas` perde as linhas que a figura traz.

**Não fazer:** linha do tempo do Mono e da fundação (cinco marcos que a `tbl-linha-pessoas`, de oito linhas, já traz), "blogs e artigos", influência no design e eventos (argumento e ressalva), o número de espectadores da .NET Conf (uma barra só) e a lista dos 24 projetos da fundação, que o texto não traz inteira.

## Capítulo 18. Comparações

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `exaustividade-nos-padroes` | Diagrama de comparação | Como cada linguagem fecha os casos: C# com `record` abstrato e braço `_` (e a classe `closed` do C# 15 dispensa o braço); Java com `sealed` e `permits` e `switch` com padrões; Kotlin com `sealed interface` e `when`; TypeScript com união discriminada e `never`; Rust com `enum` e `match` que cobre tudo. Fim de "Correspondência de padrões" | `[@msl-csharp-15]`, `[@jep-409-seladas]`, `[@jep-441-padroes-no-switch]`, `[@jep-395-registros]`, `[@jep-440-padroes-de-registro]`, `[@kotlin-classes-seladas]`, `[@typescript-estreitamento]`, `[@rust-livro-match]` |
| `ausencia-de-valor` | Diagrama de comparação | Cinco linhas, com o mecanismo e a marca no programa: C# (tipo de referência anulável, `string?` e `??`, no C# 8.0, set. 2019); Java (`Optional`, desde a 1.8); Kotlin (`String?` e `?:`); TypeScript (união com `undefined`, na 2.0, 22 set. 2016); Rust (o `enum` `Option<T>`). Fim de "Anulabilidade" | `[@msl-historia-csharp]`, `[@java-optional]`, `[@kotlin-nulidade]`, `[@typescript-2016-versao-2-0]`, `[@rust-livro-enum]` |
| `quem-cita-o-csharp` | Diagrama de setas | Três setas rotuladas "cita": a proposta das corrotinas do Kotlin, a documentação dos genéricos do Kotlin (sobre `in` e `out`) e a RFC 2394 do Rust (30 mar. 2018) com o anúncio de 7 nov. 2019, que citam o C# como precedente. TypeScript e Java em caixa tracejada: "as fontes do capítulo não citam o C#". Seção "Quem influenciou quem" | `[@kotlin-keep-corrotinas]`, `[@kotlin-genericos]`, `[@rust-rfc-2394]`, `[@rust-2019-async-await]`. A seta é "cita", nunca "influenciou", como manda o capítulo |
| `formas-de-genericos` | Diagrama de comparação | Quatro linhas: C# (o tipo genérico existe em tempo de execução), Java (apagamento de tipo), Kotlin (verificação em compilação e apagamento em execução) e Rust (monomorfização em compilação). O TypeScript fica fora, porque o texto só diz que ele limita o tipo a `number` ou `string`. Fim de "Genéricos" | `[@msl-genericos-tempo-execucao]`, `[@oracle-tutorial-erasure]`, `[@kotlin-genericos]`, `[@rust-livro-genericos]` |

Se for preciso cortar, a ordem de valor é: exaustividade, ausência de valor, quem cita o C# e formas de genéricos.

**Não fazer:** linha do tempo da adoção de `async` e `await` (três pontos que a `tbl-linha-comparacoes` já traz; a tabela fica), as versões das linguagens (`tbl-versoes`, dado exato), os cinco programas e a saída, e o desempenho (o capítulo recusa a comparação, e não há número com eixo em zero).

## Capítulo 19. Lições de design e o futuro

| Arquivo | Tipo | O que mostra e onde entra | Fontes e tabela |
| --- | --- | --- | --- |
| `seis-licoes-e-episodios` | Diagrama de comparação | Seis caixas, uma por lição, cada uma com um rótulo curto do episódio e sem datas: contrato publicado (métodos virtuais e exceções de 2003, interfaces padrão); recurso geral (o LINQ); design em aberto (`nameof`, `record`, tipos de extensão); premissa que envelhece (o `dynamic`); corrigir um erro antigo (o `null`); abrir o compilador (o Roslyn). Seção "Como o capítulo extrai lições", onde o texto diz "as lições são seis" | `[@artima-2003-virtual]`, `[@artima-2003-excecoes]`, `[@msl-interfaces-padrao]`, `[@ms-2005-pdc-anuncio]`, `[@register-2016-torgersen-campbell]`, `[@ldm-2014-10-15]`, `[@torgersen-2020-csharp-9]`, `[@dollard-2024-csharp-13-previa]`, `[@msl-historia-csharp]`, `[@green-2015-roslyn-ano-aberto]`, na legenda, ligadas a cada caixa. A `tbl-linha-licoes` fica, porque traz as datas que a figura não traz. A legenda diz que a ligação entre lição e episódio é leitura do livro; "a leitura do livro é que" continua no texto |

**Opcional:** `anulaveis-por-adesao` (fluxo de quatro passos: 2016, o `null` como arrependimento; set. 2019, o C# 8.0; o compilador aplica por avisos; adoção por contexto com `Nullable` e `#nullable`; `[@register-2016-torgersen-campbell]`, `[@msl-historia-csharp]`, `[@torgersen-2017-referencias-anulaveis]`, `[@msl-anulaveis-migracao]`). Pode ser dispensada se a figura das seis lições já cobrir a quinta lição.

**Não fazer:** gráfico de barras dos recursos por versão (C# 13 com 10, C# 14 com 9 e C# 15 com 7): sugeriria uma tendência decrescente que o capítulo não afirma, e a ressalva de que os números medem ritmo e não complexidade dificilmente cabe na legenda. Também o exemplo de compatibilidade (código), a compatibilidade e o fechamento (argumento).

## Para quem desenha

- Cada tarefa abre pelos capítulos da sua faixa: relê o capítulo, confirma cada fato da figura contra o texto e contra a entrada do `referencias.bib`, e só então desenha.
- A tarefa que tira uma tabela faz o `grep` de remissões da regra de figuras e atualiza objetivos, resumos e exercícios no mesmo PR. O `conferir-citacoes.sh` não conta a legenda de figura, e o CI falha se uma `@tbl-...` ficar sem alvo.
- As tarefas #161, #163 e #164 têm sete, dez e nove figuras a fazer, mais do que as estimativas de horas da tarefa previam; se a estimativa não couber, a tarefa se divide em duas por faixa de capítulos.
- O termo "figura" está no glossário de trabalho e na lista `codigos-fontes/scripts/glossario-so-do-projeto.txt`, como no livro do .NET. "Linha do tempo" não foi registrada: no livro do .NET o termo é o diagrama de arquitetura, e aqui o livro também a usa como tipo de figura; se a confusão aparecer, a tarefa de figuras a registra.
- A figura cuja legenda cite uma tabela que fica, ou o contrário, confere as datas das duas: a tabela que fica ao lado de uma figura não repete as datas dela.

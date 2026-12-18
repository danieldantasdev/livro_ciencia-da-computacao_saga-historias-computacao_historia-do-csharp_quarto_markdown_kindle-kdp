# Padrões

As regras que este repositório segue. O agente lê este arquivo antes de mudar algo, e o `revisor-de-codigo` confere o diff contra ele. Uma regra nova entra aqui quando a mesma correção aparece duas vezes (skill `github-fazer-retrospectiva`). Os termos seguem o [glossário](documentacoes/glossario.md).

## Régua de qualidade

| O que | Exigência |
| --- | --- |
| Código ou conteúdo que vai para a `main` | Produção: testado, revisado e coerente com o glossário |
| Protótipo ou experimento | Fica fora da `main`, numa branch própria; a decisão que ele tomou vira tarefa ou ADR, e o resto é apagado |

## Regras

Cada regra vale para os capítulos, os apêndices e o prefácio, e o `revisor-de-texto` confere o diff contra elas. A estrutura do capítulo (objetivos, conteúdo, exemplos, resumo e exercícios) vale para os capítulos; a dos apêndices A a D está na seção "Estrutura do capítulo".

### Código e testes

| Regra | Como conferir |
| --- | --- |
| Todo exemplo de código do livro, em `codigos-fontes/codigo/`, tem teste em `testes/integracoes/ExemplosDoLivro.Testes/`, em xUnit; o teste copia o exemplo para uma pasta temporária, roda o `dotnet` de verdade e confere cada linha de saída que o capítulo mostra | `dotnet test testes/integracoes/ExemplosDoLivro.Testes` passa, e cada pasta de `codigos-fontes/codigo/` aparece em um teste |
| O teste não confere o que muda de máquina para máquina (sistema operacional, versão de correção do runtime, data de hoje); o `ExecutorDeExemplos` roda o `dotnet` com a cultura `pt_BR`, a do texto (vírgula decimal), e com as mensagens do compilador em inglês, para a saída ser a mesma na máquina local e no CI | Ler o teste e o `ExecutorDeExemplos.cs` e procurar valor que mude em outra máquina |
| Quando o capítulo afirma que uma versão da linguagem recusa um recurso, o teste confere o código de erro do compilador (por exemplo, `CS9058` com `LangVersion` 11.0) | Ler o teste do capítulo ao lado da frase |
| Quando o capítulo diz que um exemplo cabe em uma versão da linguagem (por exemplo, "compila no modo do C# 1"), o teste compila o exemplo com essa `LangVersion`; se o exemplo usa sintaxe mais nova, o texto diz isso | Procurar no capítulo "compila no modo", "cabe no C#" e conferir o teste |
| O texto diz que o exemplo "compila no modo de linguagem do C# X", e não que "só usa recursos do C# X", quando o `.csproj` não fixa o `LangVersion`: o teste prova a compilação nessa versão, não a versão com que o exemplo roda nem que todos os recursos dele são dessa versão | `sh codigos-fontes/scripts/conferir-versoes.sh` (acha "só usa recursos" e variantes) sai com 0, ou cada ocorrência tem o `LangVersion` fixado no `.csproj` do exemplo |
| O texto sobre um modo de linguagem que recusa recursos diz só o erro que o compilador aponta no teste (código e mensagem); não generaliza para os demais recursos da versão nova, e a afirmação mais ampla vira outro teste | Ler a frase ao lado do teste e conferir que cada recurso citado tem o seu código de erro conferido |
| O bloco de código que o capítulo mostra é igual ao arquivo executado em `codigos-fontes/codigo/`, salvo os comentários, que podem ficar de fora | Comparar o bloco com o `Program.cs` do exemplo, linha a linha, sem os comentários |
| Exemplo em outra linguagem (C, C++), sem projeto .NET, só entra no capítulo depois de compilado e executado à mão, com as versões do compilador no texto; o que não puder ser executado fica de fora, e o exercício pede ao leitor | Conferir as versões do compilador no texto |
| A documentação de uma checagem (no `CLAUDE.md` e no `PADROES.md`) diz o que ela não pega: as pastas que ela não lê, as formas que ela não vê e o que ela não confere (por exemplo, que a data é a da leitura) | Em cada script de `codigos-fontes/scripts/`, comparar o cabeçalho com o parágrafo dele no `CLAUDE.md`: as pastas que não lê, as formas que não vê e o que não confere constam nos dois |

### Fontes e afirmações

| Regra | Como conferir |
| --- | --- |
| Toda afirmação sobre o que aconteceu (data, número, nome, causa) tem fonte lida e citada com `[@chave]`, e a chave existe em `referencias.bib`; fonte que não foi lida não entra no `.bib` | Toda chave citada existe no `.bib`; revisão do diff do `.bib` |
| A citação cobre só o que a fonte diz: fala de um entrevistador não vai para o entrevistado, e o que a fonte permite concluir mas não afirma é escrito como interpretação; datas de um documento diferentes das de outro aparecem como a data de cada fonte, sem unir as duas | Para cada `[@chave]`, ler o trecho da fonte que sustenta a frase |
| Frase com duas ou mais chaves `[@chave]` separa o que cada uma sustenta: cada chave fica junto da parte que ela cobre, e a frase não junta o que uma fonte diz com o que a outra diz | Para cada frase com mais de uma chave, ler cada fonte contra a sua parte |
| Fonte lida só em parte (trecho da busca, página incompleta, artigo longo com trecho não lido) só sustenta o que está na parte lida; o resto vira frase de lacuna no capítulo ("O capítulo não leu X."), e o `note` do `.bib` diz o que a fonte é, sem relato da leitura | Para cada fato do capítulo, achar o trecho lido que o sustenta |
| Fonte lida por subagente volta com o trecho que apoia cada fato, o autor e a data tirados da página; fato sem trecho de apoio não entra no capítulo | Pedir o trecho na leitura e conferir o campo `note` do `.bib` |
| Toda entrada do `.bib` tem `author` (ou `editor`; `organization`, quando a página não traz o autor) e, se for `@online`, `urldate` | `sh codigos-fontes/scripts/conferir-fontes.sh` sai com 0 |
| O campo `note` do `.bib` descreve a fonte (tipo, idioma, o que a página não traz), não como ela foi lida | Ler os `note` e procurar relato de processo |
| Fonte sem autor na página, identificada só pelo endereço (blog), leva a ressalva na primeira menção do autor, antes de qualquer outra frase que use o nome, e no `note` do `.bib` | Procurar no texto o nome do autor sem a ressalva |
| Nome de método, tipo ou variável citado no texto é igual ao do código do capítulo | Procurar no `.qmd` os nomes do `Program.cs` e comparar |
| Citação literal só na língua original, com `[@chave]`, no máximo uma por capítulo e com até 15 palavras; tradução, paráfrase e resposta de exercício vão sem aspas, e o termo estrangeiro vai em itálico. Aspas continuam permitidas em frase discutida no enunciado de exemplo ou exercício, em título de obra ou de página, em marca e em termo mencionado (como "escolas") | `sh codigos-fontes/scripts/conferir-aspas.sh` sai com status 0 (o CI o roda em cada PR); o que ele não separa, como a frase discutida em prosa, o revisor classifica na leitura |
| Quando nenhuma fonte documenta um fato, ou a fonte não foi lida, o texto diz isso ao leitor em frase direta, com o sujeito no começo ("O capítulo não leu X."), só com o que falta e o tipo de fonte; o relato da busca vai no PR. O livro não traz a marca `[a verificar: ...]`, que fica só nos documentos de planejamento (`documentacoes/fontes-a-pesquisar.md` e `documentacoes/sumario.md`), nem marca de processo ("subagente", "prompt", "retornou erro", "foi bloqueada"). O resumo do capítulo diz o que o capítulo não afirma, sem lista de pendências | `grep -rn "\[a verificar" codigos-fontes/capitulos codigos-fontes/apendices codigos-fontes/index.qmd codigos-fontes/referencias.bib` volta vazio, e `grep -rniE "subagente\|prompt\|retornou erro\|bloquead\|403" codigos-fontes/capitulos codigos-fontes/apendices codigos-fontes/index.qmd` também; ler cada frase "não leu" contra o que a pesquisa deixou de ler |
| Fonte da própria empresa (blog do produto, comunicado, página do fabricante) é dita assim na primeira citação ("a Embarcadero, que é fonte interessada"), e não só no `note` do `.bib` | `grep -rnE "fonte interessada|da própria empresa" codigos-fontes/capitulos` e, para cada citação de blog ou comunicado de empresa, ver se a frase diz de quem é a fonte |
| Texto de decisão judicial ou de documento lido em cópia de terceiros é dito assim na primeira citação ("cópia do texto num site de terceiros") | `grep -rnE "cópia do texto|site de terceiros" codigos-fontes/capitulos` e, para cada decisão citada, ver onde o texto foi lido |
| Citação traduzida que traz advérbio ou modal ("reasonably", "mandate", "successor versions", "may", "must") é conferida palavra por palavra contra o original, e a tradução não solta o advérbio nem amplia o alcance | Revisão, não grep: reler cada paráfrase de texto jurídico ou de especificação ao lado do trecho em inglês |
| Data de acervo, de catálogo ou de arquivo (fabricação de um objeto, carimbo de arquivo, data de um registro) não vale como data de lançamento, e o texto diz o que a data é ("fabricado em 1983; o registro data o objeto, não o lançamento") | `grep -rnE "fabricad|acervo|catálogo|carimbo" codigos-fontes/capitulos` e ver se a frase diz o que a data é |
| Proposta, nota de reunião ou arquivo de repositório citado (csharplang, roslyn) leva a data da leitura e a nota de que não tem data própria, quando a página não traz uma | `grep -rn "sem data própria" codigos-fontes/capitulos` e, para cada citação de proposta, nota ou arquivo de repositório, achar a data da leitura |
| Palavra de tempo relativo ("hoje", "atualmente", "atual", "recente", "até pouco tempo") traz a data da leitura ("em dezembro de 2026"), no corpo, nos títulos, nos objetivos, no resumo e na linha do tempo; data tirada de comentário de código ou de página vai marcada como tal no texto, no resumo e na linha do tempo | `sh codigos-fontes/scripts/conferir-versoes.sh` acusa a palavra sem ano na mesma frase; conferir à mão que a data é a da leitura ("agora" em instrução de exercício e "atual" de código, como "a compilação atual", ficam de fora) |
| No capítulo 15 e em qualquer capítulo sobre versões da linguagem, o mês de lançamento de uma versão se cita só à página de histórico de versões da Learn, nunca à página de novidades da versão; toda afirmação sobre o estado de uma versão traz a data do estado; quando duas páginas se contradizem, o texto mostra o que cada uma diz e diz que há contradição | Procurar `[@msl-csharp-` ao lado de "lançado em" e as frases sobre estado sem data |
| Um intervalo de versões (por exemplo, "C# 7.0 a 7.3") não é a data de um recurso: o texto data o recurso pela versão em que ele entrou, e o intervalo só descreve o grupo de versões | `grep -rnE -e "[0-9]+\.[0-9]+ a [0-9]+\.[0-9]+" -e "[0-9]+\.x" -e "C# [0-9]+ a [0-9]+" codigos-fontes/capitulos codigos-fontes/apendices` e ler cada ocorrência: título e tabela que descrevem o grupo de versões passam, e o intervalo usado como data de um recurso não |
| O título de uma seção só afirma o que a fonte sustenta; o nexo causal entre dois fatos (um recurso por causa de outro) vai no corpo, como "A leitura do livro é que…", e não no título | Ler cada título de seção `###` contra a fonte citada no primeiro parágrafo dela |

### Figuras

| Regra | Como conferir |
| --- | --- |
| Toda figura do miolo é um diagrama no estilo do [ADR002](documentacoes/registros-de-decisao-de-arquitetura/ADR002-estilo-dos-diagramas-da-saga.md): SVG (fonte) e PNG na largura do SVG (1x, com `width` e `height` pares) em `codigos-fontes/figuras/`, legível em escala de cinza, centralizado com a legenda no EPUB por `codigos-fontes/templates/epub.css` | `ls codigos-fontes/figuras`, ver cada figura em cinza e `grep -n "quarto-float-fig" codigos-fontes/templates/epub.css` |
| Toda figura tem legenda com a fonte, `fig-alt` em português e referência `@fig-...` no texto, e só redesenha o que o capítulo já afirma | `grep -rn "fig-alt" codigos-fontes/capitulos` lista uma por figura; conferir fonte, `@fig-` e fatos contra o capítulo |
| Gráfico de dados é só de barras (horizontais ou agrupadas): eixo começando em zero, valor escrito em cada barra e, havendo duas séries, uma em barra preenchida e outra em barra só com contorno; sem pizza nem dispersão | Abrir cada gráfico de `codigos-fontes/figuras/` em escala de cinza e conferir os valores contra o capítulo e a fonte |
| Figura e tabela não repetem o mesmo conteúdo: se a figura redesenha a tabela vizinha, fica só a figura, com as fontes na legenda; a tabela só fica se trouxer dado que a figura não traz (por exemplo, datas exatas ou a ideia central de cada item); ao tirar uma tabela, as `[@chave]` de cada linha vão para a legenda, ligadas ao item, e os fatos sem figura vão para uma frase | Antes de inserir uma figura, ler a tabela do mesmo trecho e conferir que cada coluna traz algo a mais; `grep -rn "tabela acima\|tabela anterior\|linha da tabela" codigos-fontes/capitulos codigos-fontes/apendices codigos-fontes/index.qmd` não pode achar remissão a tabela removida, nem no `fig-alt`; procurar também "quadro", "tabela", "coluna" e "linha" nos objetivos, nos títulos de seção, nas convenções do capítulo 1 e nos resumos |

### Estrutura do capítulo

| Regra | Como conferir |
| --- | --- |
| Cada objetivo corresponde a uma seção ou a um exemplo que o capítulo entrega, e os objetivos prometem só isso | Ler cada objetivo e achar a seção ou o exemplo que o cumpre |
| Todo exemplo resolvido traz a resposta, e todo exercício traz gabarito; resposta que é um fato cita a fonte, e resposta aberta ("Resposta livre") não precisa | Contar os `### Exemplo` e as linhas `Resposta:` de cada capítulo |
| Número no enunciado (quantos termos, quantas linhas) e linhas de saída conferem com o gabarito, a tabela e o código | Reler cada exercício contra o gabarito e a saída do teste |
| Os exercícios cobram o conteúdo do capítulo; nenhum pergunta como o autor pesquisou ou conferiu, nem o resultado do teste automatizado; o texto não traz relato de processo como "fonte lida" ou "fontes lidas" (a expressão certa é "fontes do capítulo") | Pergunta de revisão: algum exercício trata do método de pesquisa? `grep -niE "fontes? lidas?" codigos-fontes/capitulos codigos-fontes/apendices codigos-fontes/index.qmd` volta vazio |
| Exercício não pergunta o código de erro do compilador nem o `LangVersion` que o livro usa nos testes, e o gabarito não traz resultado de teste do autor (versão do SDK, número de linhas medido, "foi conferido por teste automatizado"); exercício que manda rodar um exemplo tem como resposta só a saída que o capítulo mostra; pedir ao leitor que mude o `LangVersion` é permitido, perguntar qual versão o livro usa, não |  `sh codigos-fontes/scripts/conferir-versoes.sh` acusa código de erro, "teste automatizado" e `LangVersion` sem instrução ao leitor nas seções de exercícios e de gabarito |
| Parágrafo tem uma ideia principal e até três chaves `[@chave]`; com mais de uma ideia ou mais de três chaves, divide-se | `sh codigos-fontes/scripts/conferir-citacoes.sh` sai com 0; ler os parágrafos com mais de cinco linhas |
| Os apêndices A a D dispensam exemplos e exercícios; o glossário do apêndice C traz só a definição e a grafia do termo para quem lê, sem instrução de quem escreve ("depois da primeira ocorrência", "só em remissão") | `sh codigos-fontes/scripts/conferir-glossario.sh` confere os termos do apêndice C contra o glossário; `grep -n "^## " codigos-fontes/apendices/*.qmd` mostra só Objetivos, Conteúdo e Resumo; `grep -nE -e "depois da primeira" -e "só em remissão" -e "No texto," -e "em itálico" -e "só ao citar" codigos-fontes/apendices/c-glossario.qmd` volta vazio |
| Remissão a outro capítulo confere com `documentacoes/sumario.md` | Comparar cada "capítulo N" do texto com o sumário |
| Sobre o outro volume da saga só há remissão ("fica para o volume 2"), nunca afirmação do que ele contém; enquanto ele não for publicado, a primeira menção de cada capítulo diz "previsto e ainda não publicado", e as seguintes podem dizer só "volume 2" | `grep -rn "volume 2"` nos capítulos, apêndices e prefácio |

### Termos e língua

| Regra | Como conferir |
| --- | --- |
| Sigla e termo em inglês vêm com a expansão ou a tradução na primeira ocorrência em texto corrido de cada capítulo (SDK, CLR, XML, DLL, API, LINQ, PDC, MSDN, JNI), sem exceção por capítulo anterior; a expansão fica no texto, e só o termo que o livro define entra no glossário; termo em inglês vai em itálico | `sh codigos-fontes/scripts/conferir-siglas.sh` sai com 0; primeira ocorrência de cada sigla fora de tabela, título e bloco de código, por arquivo; os Objetivos contam como primeira ocorrência, e o título de capítulo ou de seção é isento; o script confere a forma da expansão, e a leitura do que ela diz continua na revisão |
| "Ecma" para a organização; "ECMA" só nos números dos padrões (o ECMA-334, no masculino) e no título de documento citado | `grep -rnP "\bECMA\b(?!-)" codigos-fontes/capitulos codigos-fontes/apendices codigos-fontes/index.qmd` só acha título de documento |
| Os termos seguem o [glossário](documentacoes/glossario.md); termo novo entra primeiro no glossário; termo da coluna "Evitar" não aparece no texto | `sh codigos-fontes/scripts/conferir-termos.sh` sai com status 0 (o CI o roda em cada PR); os termos com condição entre parênteses são conferidos na leitura |
| Português do Brasil, norma culta, sem anglicismo desnecessário | Leitura do capítulo |
| Tabela de capítulo tem até quatro colunas (o `sumario.md` é exceção) | Contar as colunas da linha separadora (`\| --- \|`) |

## Diagramas

| Regra | Como conferir |
| --- | --- |
| O diagrama de arquitetura do projeto é Mermaid, em arquivo `.md` de `documentacoes/diagramas/<tipo>/`; as figuras do miolo do livro seguem o ADR002 e ficam fora desta regra | `ls documentacoes/diagramas`: só as pastas de tipo (`contexto`, `conteineres`, `processos`, `sequencias`, `estados`, `dados`, `linhas-do-tempo`) e o `README.md` |
| Cada arquivo traz o título, a pergunta que o diagrama responde, o bloco Mermaid, a legenda e a linha "Última conferência: AAAA-MM-DD"; os rótulos seguem o glossário (os termos de diagrama estão no glossário do repositório central) e ficam em português | A regra 8 de arquitetura (`testes-de-livro/regra-08-diagramas.sh`, do repositório central) confere a linha da data e o índice; ler os rótulos contra o glossário |
| Todo diagrama está no `README.md` de `documentacoes/diagramas/`, na tabela por assunto | A regra 8 de arquitetura |
| O diagrama descreve o estado do repositório, e o que é plano usa "será" ou "ainda não" com a data ("em dezembro de 2026"); frase de legenda ou de caixa com "hoje", "ainda não" ou "já" no sentido de tempo, sem data, não passa (condição de fluxo, como "a versão já tem tag", fica de fora) | Ler as legendas e as caixas procurando tempo relativo sem ano; o `sh codigos-fontes/scripts/conferir-versoes.sh` acusa "ainda não", "hoje", "atual" e afins sem ano na mesma frase (o bloco Mermaid e a linha "Última conferência", que traz a data completa, ficam de fora, e a frase em duas linhas é vista em partes); "já" é de revisão, porque a palavra tem muito uso que não é tempo |
| O diagrama é visto renderizado antes do PR, e a legenda só afirma o que o desenho mostra (por exemplo, "toda seta é horizontal ou vertical" só vale se o desenho saiu assim); diagrama de contêineres que sai torto no C4 vira `flowchart` com `subgraph` | `sh codigos-fontes/scripts/renderizar-diagramas.sh` abre todos no navegador, com o `mermaid.min.js` do Quarto e sem serviço externo, e diz quantos têm erro de sintaxe; o GitHub usa o seu próprio Mermaid, e por isso confira também na página do arquivo |
| Mudou a arquitetura ou o processo que um diagrama mostra: o mesmo PR atualiza o diagrama e a data | O item "Diagramas conferidos" do corpo do PR; o `revisor-de-codigo` lê o diff contra a lista de diagramas |

## Portas sem volta

Mudanças que não se desfazem com um revert pedem revisão atenta e são marcadas no PR, com o rótulo `revisão: porta sem volta` e a seção "Porta sem volta". Os tipos estão na tabela da skill `github-planejar-qa`; aqui ficam só os exemplos deste repositório (preencher; por exemplo: migração de dados, publicação de uma versão ou de um livro).

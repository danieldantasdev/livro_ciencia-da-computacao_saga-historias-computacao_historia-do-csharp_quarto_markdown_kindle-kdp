# Glossário

Uma palavra para cada ideia. O agente usa estes termos em código, textos, tarefas e PRs, e a skill `documentacao-manter-glossario` registra os novos. Um termo novo entra quando uma entrevista ou uma revisão o fixa; um termo trocado fica em "Evitar". Os termos comuns a todos os repositórios (tarefa, spec, entrevista, retrospectiva) estão no [glossário do repositório central](https://github.com/danieldantasdev/claude-code-vertical_marketplace-skills-agents-hooks_personal-toolkit_github-actions_posix-sh-2024/blob/main/documentacoes/glossario.md).

| Termo | O que é | Evitar |
| --- | --- | --- |
| C# | A linguagem de programação do livro. Grafia sempre `C#` (nunca "C Sharp" nem "CSharp" no texto; em nome de arquivo e código, `csharp`) | C Sharp, CSharp, C-Sharp |
| *COOL* (linguagem orientada a objetos tipo C) | Nome de projeto da linguagem antes de se chamar C#. Grafia `COOL`, em itálico na primeira ocorrência, com a tradução. Segundo Hejlsberg (entrevista de 2009), expande-se *C-style Object Oriented Language*; a data do nome a verificar | Cool, C-O-O-L |
| .NET | A plataforma, assunto do volume [a verificar]. Aqui só entra em remissão para o volume [a verificar]. Grafia `.NET`; `.NET Framework` e `.NET` (moderno) são nomes distintos e sempre se escreve qual | DotNet, dot net |
| CLR (*Common Language Runtime*, ambiente de execução comum de linguagens) | Ambiente de execução do .NET. Só remissão ao volume [a verificar]; este livro não detalha o CLR | máquina virtual do .NET (sem explicar a diferença) |
| Roslyn | O compilador do C# (e do Visual Basic) escrito em C#, aberto como plataforma de serviços de compilador. Detalhado no capítulo 9 | compilador novo, compilador nativo |
| *LDM* (*Language Design Meeting*, reunião de design da linguagem) | Reunião da equipe de design do C#; as notas ficam públicas no `csharplang`. Sigla LDM depois da primeira ocorrência | reunião de design (sem a sigla) |
| `csharplang` | O repositório dotnet/csharplang, onde ficam propostas e notas do LDM. Sempre em código | repo do C# |
| *LDT* (*Language Design Team*, equipe de design da linguagem) | Equipe que desenha o C#, no `csharplang`. Sigla LDT depois da primeira ocorrência | time de design (sem a sigla) |
| *champion* (patrocinador) | Membro da LDT que decide patrocinar uma ideia e levá-la a um LDM. *Champion* em itálico, com a tradução, na primeira ocorrência | campeão |
| proposta | Documento que descreve uma mudança possível na linguagem, no `csharplang`. A proposta não é promessa | feature request, RFC (como sinônimo) |
| versão da linguagem | O número do C# (por exemplo, 8.0), distinto do número do compilador e do da plataforma. Sempre dizer qual versão se quer dizer | versão do C# sem dizer da linguagem |
| `LangVersion` | Propriedade do arquivo de projeto que fixa a versão da linguagem aceita pelo compilador (por exemplo, `<LangVersion>11.0</LangVersion>`). Sempre em código | versão do compilador (como sinônimo) |
| versão da plataforma | O número do .NET ao qual o programa se destina (por exemplo, `net10.0`). Distinta da versão da linguagem e da do SDK | versão do framework (sem dizer qual) |
| *SDK* (*software development kit*, kit de desenvolvimento de software) | Conjunto de ferramentas instalado na máquina, com o compilador e o comando `dotnet`. Sigla SDK depois da primeira ocorrência; "versão do SDK" é o número dessa ferramenta (por exemplo, 10.0.202) | versão do compilador (como número do que se instala) |
| versão pontual | Versão intermediária da linguagem, como o C# 7.1, 7.2 e 7.3, lançadas entre duas versões principais | patch, minor (em inglês) |
| C++ | A linguagem derivada do C com classes inspiradas no Simula. Grafia `C++`; em nome de arquivo, `cpp` | CPP, C plus plus |
| Java | A linguagem e o ambiente de execução da Sun, anunciados em 1995. Grafia `Java` | JAVA |
| Visual J++ | A ferramenta de desenvolvimento Java da Microsoft, da qual Hejlsberg foi arquiteto. Grafia `Visual J++` | VJ++, J++ (sozinho) |
| Turbo Pascal | Ambiente integrado de desenvolvimento da Borland, de que Hejlsberg foi o autor original. Só o ano de 1983 consta em fonte consultada, o do disquete do Computer History Museum (capítulo 2) | Turbo-Pascal |
| Delphi | Ambiente e linguagem da Borland que sucedeu o Turbo Pascal, com Hejlsberg como arquiteto-chefe. Lançado em 14 de fevereiro de 1995, segundo a Embarcadero, que é fonte interessada (capítulo 2) | Delphi Pascal (como nome do Delphi) |
| *generics* (genéricos) | Parâmetros de tipo em classes, métodos e interfaces (`List<T>`). No texto, "genéricos" depois da primeira ocorrência | templates (só ao comparar com C++) |
| *LINQ* (*Language-Integrated Query*, consulta integrada à linguagem) | Conjunto de recursos para consultar coleções na própria linguagem. Sigla LINQ depois da primeira ocorrência | Linq, linq |
| expressão lambda | Função anônima escrita com `=>`. Plural: expressões lambda | lambdas |
| método de extensão | Método estático que se chama como se fosse da instância. Plural: métodos de extensão | extension method |
| *async/await* (assíncrono/aguardar) | Par de palavras-chave para programação assíncrona. Grafia `async`/`await` em código; "programação assíncrona" no texto corrido | assincronismo, async-await |
| *nullable reference types* (tipos de referência anuláveis) | Recurso do C# 8.0 que distingue referências que podem ser nulas das que não podem. Chamar de "tipos de referência anuláveis"; sigla NRT só em tabelas | tipos nuláveis, nulabilidade |
| *async streams* (fluxos assíncronos) | Sequências produzidas e consumidas de forma assíncrona, com `IAsyncEnumerable<T>`, `await foreach` e `yield return` em método `async`, do C# 8.0. Chamar de "fluxos assíncronos" no texto corrido | fluxos async, streams assíncronos |
| método de interface padrão | Membro de interface com corpo, do C# 8.0, que permite acrescentar membros a uma interface publicada. Plural: métodos de interface padrão | default interface method, DIM |
| índice e intervalo | Os tipos `Index` e `Range` e os operadores `^` e `..`, do C# 8.0. No texto corrido, "índices e intervalos" | ranges, slices |
| Ecma (*Ecma International*) | Organização de padrões que mantém o ECMA-334 (C#) e o ECMA-335 (CLI), pelo comitê TC49 (antes TC39). Grafia `Ecma` para a organização, `ECMA-334` só no número do padrão | ECMA (para a organização) |
| *Fast-Track* (via rápida) | Processo pelo qual a ISO/IEC JTC 1 adota um padrão já aprovado pela Ecma. Capítulo 4 | via expressa |
| exceção verificada (*checked exception*) | Exceção que o compilador obriga a declarar e tratar, como em Java. O C# não as tem. Capítulo 4 | exceção checada |
| método virtual | Método que uma classe derivada pode sobrescrever. No C# exige `virtual` na base e `override` na derivada. Capítulo 4 | método polimórfico |
| propriedade | Membro de uma classe que se usa como campo e se executa como método (`get` e `set`). Decisão de design do C# 1.0, capítulo 3. Grafia `propriedade`, não "property" | atributo (outro conceito em C#), property |
| delegado (*delegate*) | Tipo que representa uma referência a um método com uma assinatura. Base dos eventos no C#. Grafia `delegado`, com *delegate* em itálico na primeira ocorrência | ponteiro de função (só como comparação) |
| evento (*event*) | Membro que permite a uma classe avisar assinantes por meio de um delegado. Grafia `evento` | event |
| *boxing* e *unboxing* (empacotamento e desempacotamento) | Conversão de um tipo de valor para `object`, que o coloca no *heap*, e a conversão de volta. Capítulo 3 | encaixotamento |
| *record* (registro) | Tipo com igualdade por valor e sintaxe curta, do C# 9. "registro" no texto, `record` em código | struct de dados (como sinônimo) |
| *pattern matching* (correspondência de padrões) | Recurso para testar a forma de um valor (`is`, `switch`). "correspondência de padrões" no texto corrido | casamento de padrões |
| expressão `switch` | Expressão com `switch` e braços `=>` que devolve um valor, do C# 8.0. "expressão `switch`" no texto | switch expression |
| instrução `switch` | Instrução com `switch` e cláusulas `case`, desde o C# 1.0. "instrução `switch`" no texto | comando switch, declaração switch |
| *top-level statements* (instruções de nível superior) | Programa sem classe `Main` explícita, do C# 9. "instruções de nível superior" no texto | comandos de topo |
| diretiva `global using` | Diretiva `using` que vale para o projeto inteiro, do C# 10. "diretiva `global using`" no texto | using global, usings globais |
| *namespace* de escopo de arquivo | Declaração `namespace X;` sem chaves, que vale para o arquivo inteiro, do C# 10. Em itálico na primeira ocorrência | namespace de arquivo |
| literal de texto bruto | Literal delimitado por três ou mais aspas duplas, sem escapes, do C# 11. Em itálico (*raw string literal*) na primeira ocorrência | raw string, literal de string bruto |
| membro estático abstrato | Membro `static abstract` de uma interface, chamado por um parâmetro de tipo, do C# 11 | membro virtual estático (como termo geral) |
| matemática genérica | Algoritmos numéricos escritos uma vez para vários tipos, com as interfaces de `System.Numerics`. Em itálico (*generic math*) na primeira ocorrência | generic math |
| construtor primário | Parâmetros do construtor declarados na própria declaração do tipo, do C# 12 (nos registros desde o C# 9) | primary constructor |
| expressão de coleção | Sintaxe com colchetes que cria coleções, com o elemento de espalhamento `..`, do C# 12 | collection expression |
| `params` de coleções | O `params` aceitando qualquer tipo reconhecido como coleção, do C# 13. Em itálico (*params collections*) na primeira ocorrência | params collections |
| membro de extensão | Membro declarado num bloco `extension`, do C# 14, que inclui propriedades e membros estáticos. "método de extensão" continua valendo para o método estático | extension member |
| união | Tipo declarado com `union`, de valor de um entre vários tipos de caso, do C# 15. Em itálico (*union type*) na primeira ocorrência | union type, discriminated union |
| hierarquia fechada | Classe com o modificador `closed`, que só se deriva no *assembly* que a declara, do C# 15 | closed hierarchy |
| tupla | Agrupamento leve de valores, do C# 7. Plural: tuplas | tuple |
| `Span<T>` | Tipo que representa uma região contígua de memória e precisa ficar na pilha; os tipos `ref struct`, do C# 7.2, permitem tipos assim. Sempre em código | span |
| analisador | Componente que examina o código em busca de problemas, sobre o Roslyn. "analisador" no texto, *analyzer* só ao citar a ferramenta | analyzer (sem tradução) |
| *source generator* (gerador de código-fonte) | Componente que gera código durante a compilação, sobre o Roslyn | gerador de código (sem "-fonte") |
| árvore sintática | Representação em árvore do texto do código, produzida pela fase de análise do compilador; no Roslyn guarda todo o texto e não muda depois de criada. *Syntax tree* só ao citar o tipo `SyntaxTree` | árvore de sintaxe, AST |
| modelo semântico | O que o Roslyn responde sobre o significado do código (símbolos e tipos), a partir de uma compilação com as referências. `SemanticModel` só ao citar o tipo | modelo de semântica |
| ECMA-334 | Padrão da Ecma para a linguagem C#. Grafia `ECMA-334`; a organização é `Ecma` | ECMA 334 |
| ISO/IEC 23270 | Padrão ISO para a linguagem C#. Grafia `ISO/IEC 23270` | ISO 23270 |
| parâmetro de tipo | O nome que um tipo ou método genérico recebe no lugar de um tipo (o `T` de `List<T>`); o tipo escolhido no uso é o argumento de tipo | tipo genérico (para o parâmetro) |
| restrição (*constraint*) | Condição que o C# exige de um argumento de tipo, escrita com `where` (por exemplo, `where T : IComparable<T>`) | limite |
| apagamento de tipo (*type erasure*) | Técnica do Java em que o compilador tira os parâmetros de tipo e usa `Object` no bytecode; o C# não faz isso | eliminação de tipo |
| iterador | Método com `yield return` que produz uma sequência de valores, um de cada vez, e só executa quando alguém a percorre | gerador (outro nome, de outras linguagens) |
| tipo de valor anulável | Tipo `T?` sobre um tipo de valor (`int?`), do C# 2.0, instância do *struct* genérico `System.Nullable<T>`. Não confundir com tipo de referência anulável (C# 8.0) | nullable (sem tradução), tipo anulável (para o recurso do C# 2.0) |
| método anônimo | Bloco escrito com `delegate` e convertido em um delegado, sem nome próprio; as expressões lambda são a forma recomendada a partir do C# 3.0 | função anônima |
| classe parcial | Classe declarada com `partial`, cuja definição se divide em dois ou mais arquivos e se junta na compilação | classe dividida |
| expressão de consulta | Consulta escrita na sintaxe de consulta do C# (`from`, `where`, `select`), traduzida pelo compilador em chamadas de métodos | consulta LINQ (como termo geral) |
| sintaxe de consulta e sintaxe de método | As duas formas de escrever uma consulta LINQ: com `from ... select` ou com chamadas encadeadas (`Where`, `Select`) | *query syntax*, *method syntax*, *fluent* |
| árvore de expressão | Estrutura de dados em que cada nó é uma expressão, montada pelo compilador a partir de uma expressão lambda atribuída a `Expression<...>` | *expression tree* |
| tipo anônimo | Tipo sem nome escrito no código, criado pelo compilador a partir de `new { ... }`, com propriedades somente de leitura | classe anônima |
| execução adiada | A consulta só é avaliada quando se percorre o resultado, e de novo a cada percurso | *lazy*, execução preguiçosa |
| inferência de tipo | O compilador deduz o tipo de uma variável local declarada com `var` a partir da expressão de inicialização | tipagem dinâmica (outro conceito) |
| argumento nomeado | Argumento que associa o valor ao nome do parâmetro, e não à posição | parâmetro nomeado |
| argumento opcional | Argumento que se pode omitir porque o parâmetro tem valor padrão; os parâmetros opcionais ficam no fim da lista | parâmetro opcional (só no código) |
| `dynamic` | Tipo estático do C# 4.0 cujas operações não são conferidas pelo compilador e se resolvem na execução | tipo dinâmico |
| variância | Regra sobre quando um tipo genérico construído com um tipo pode ser usado no lugar de outro construído com um tipo relacionado | *variance* |
| covariância e contravariância | Os dois sentidos da variância: preservar ou inverter a relação entre os tipos; no C# 4.0, marcadas com `out` e `in` | covariante e contravariante (adjetivos) |
| COM | Sigla de *Component Object Model* (modelo de objetos de componentes), tecnologia de componentes do Windows; sigla COM depois da primeira ocorrência | |
| DLR | Sigla de *Dynamic Language Runtime* (ambiente de execução de linguagens dinâmicas); só em remissão ao volume [a verificar] | |
| método assíncrono | Método marcado com `async`, que pode usar `await` e devolve em geral `Task` ou `Task<TResult>` | método async |
| máquina de estados | Estrutura que o compilador gera para o método assíncrono, com o estado de cada `await` e os locais do método | *state machine* |
| contexto de sincronização | Objeto (`SynchronizationContext`) que decide em que linha de execução o código continua depois de um `await` | *sync context* |
| `async void` | Método assíncrono que devolve `void`, usado só em tratadores de evento, porque o chamador não o aguarda nem pega a exceção dele | |
| APM, EAP e TAP | Os três padrões assíncronos do .NET: modelo com `IAsyncResult`, padrão baseado em eventos e padrão baseado em tarefas; o TAP é o recomendado | |
| linha de execução (*thread*) | Sequência de execução de um programa; no texto, a primeira ocorrência traz as duas formas (*thread* em itálico) e depois se usa "linha de execução" | |
| correção de código | Sugestão que corrige o problema que um analisador ou o compilador aponta; costuma vir no mesmo projeto do analisador. *Code fix* em itálico só ao citar o termo da fonte | *code fix* fora de itálico |
| *incremental generator* (gerador incremental) | Forma do *source generator* que divide a geração em etapas pequenas e reaproveita resultados; no estado de 18 de dezembro de 2026, o documento do Roslyn diz que substitui a primeira forma | gerador de código incremental |
| *.NET Foundation* (fundação .NET) | Organização independente anunciada em 3 de abril de 2014 para estimular o desenvolvimento aberto das tecnologias de código aberto do .NET, segundo a postagem de Somasegar. *.NET Foundation* em itálico, com a tradução, na primeira ocorrência | .NET Fundação |
| monomorfização (*monomorphization*) | Técnica do Rust em que o compilador troca o código genérico por código específico, com os tipos concretos usados no programa. Capítulo 18 | monomorphization (sem tradução) |
| corrotina (*coroutine*) | Mecanismo do Kotlin para computações que se suspendem e retomam, usado para programação assíncrona e geradores. Capítulo 18 | coroutine (sem tradução) |
| união discriminada (TypeScript) | União de tipos do TypeScript em que todos os membros têm uma propriedade comum de tipo literal, o que permite estreitar o tipo. Não é a *union* do C# 15. Capítulo 18 | discriminated union |
| traço (*trait*) | Conjunto de comportamentos que um tipo do Rust implementa. Capítulo 18 | trait (sem tradução) |
| interpolação de cadeias de caracteres | Sintaxe `$"..."` do C# 6.0, que põe o valor de expressões dentro de uma cadeia de caracteres | interpolação de texto, interpolação de string |
| *heap* (área de memória dinâmica) | Área de memória em que os objetos são alocados. *Heap* em itálico, com a tradução na primeira ocorrência | área de memória gerenciada |
| *assembly* (unidade compilada) | Arquivo que resulta da compilação de um projeto .NET e que outros projetos referenciam. *Assembly* em itálico, com a tradução na primeira ocorrência | montagem (para o *assembly*) |
| vetor (*array*) | Sequência de elementos do mesmo tipo e de tamanho fixo (`int[]`). "vetor" no texto, *array* em itálico só na primeira ocorrência | *arrays* (depois da primeira ocorrência) |
| CLI (*Common Language Infrastructure*, infraestrutura comum de linguagens) | Especificação do formato dos programas compilados e do ambiente que os executa, padronizada pelo ECMA-335. Só essa ideia leva a sigla; o comando `dotnet` é "interface de linha de comando" | CLI (para a interface de linha de comando) |
| fonte consultada | A fonte que o livro abriu e conferiu antes de citar; o texto dá a data da consulta ("consultada em"). A lacuna sai como "Nenhuma fonte do capítulo documenta X." ou "O capítulo não consultou X.". O livro não conta que leu a fonte | fonte lida, fontes lidas, não leu, não lido, não lida, não lidos, não lidas, foi lido em, foi lida em, foram lidos em, foram lidas em |
| Figura | Imagem do miolo do livro (SVG e PNG, com legenda, fonte e texto alternativo), no estilo do ADR002; pode ser um diagrama, uma linha do tempo ou um gráfico de barras. Grafia: figura | diagrama de arquitetura (esse é o de `documentacoes/diagramas/`) |
| Faixa da saga | A linha da capa com o nome da saga, entre o bloco de código e o nome do autor; o número do volume fica na linha do autor. Grafia: faixa da saga. | "cabeçalho da capa" |
| Cor do volume | O tom de destaque que cada volume da saga usa na capa (filetes, trechos de código em destaque e faixa da saga), dentro da paleta da saga; no volume [a verificar], o lilás `#B794F6`. Grafia: cor do volume. | "cor da série", "tema" |

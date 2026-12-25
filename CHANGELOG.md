# Histórico de mudanças

Todas as mudanças relevantes deste projeto ficam registradas aqui. O formato segue a ideia do [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/), e as versões seguem o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

Cada versão corresponde a uma milestone `vX.Y.Z · Tema` e a uma release no GitHub. Seções usadas: **Adicionado**, **Alterado**, **Corrigido**, **Removido**, **Obsoleto** e **Segurança**.

## [Não lançado]

### Adicionado

- Plano de lançamento (`documentacoes/plano-de-lancamento.md`): o que falta fazer antes, no dia e depois da publicação (tarefa #270).
- Tocar numa citação leva à entrada dela na lista de referências, no EPUB e no PDF (tarefa #254).
- Contatos do autor na página "Sobre o autor" (tarefa #251).
- Dois diagramas: o mapa do fluxo de ponta a ponta e a verificação semanal de links (tarefa #241).
- EPUB com a capa dentro, só para ler em qualquer leitor: `quarto render --to epub -M epub-cover-image:capa/volume-1/capa.jpg --output-dir _book/com-capa` (dentro de `codigos-fontes/`) o gera, com o mesmo nome do EPUB da KDP, só em `_book/com-capa/`. O EPUB que vai à KDP continua sem a capa dentro, e o `publicacao-kdp.md` diz qual dos dois enviar. A CI e a release geram o mesmo arquivo pela entrada `capa-do-epub` do modelo central, com `-com-capa` no nome, e o anexam à release ao lado do EPUB e do PDF (tarefas #204, #206 e #208).

### Alterado

- O livro liga os capítulos que tratam do mesmo assunto (genéricos, operadores em interfaces e construtores primários), o apêndice A ganha os marcos da Ecma e da ISO, o capítulo 17 diz quando cada fonte dá o cargo de uma pessoa, porque o do blog do .NET vem do perfil atual do autor, e o capítulo 6 diz o que Erik Meijer escreveu sobre a base do LINQ (tarefa #276).
- A geração das figuras e as conferências dos apêndices e das referências cruzadas passam a usar os scripts do repositório central, no lugar das cópias do livro (tarefa #272).
- O livro passa à saga Histórias das Linguagens de Programação, com o número do volume por definir ("[a verificar]"), e as remissões ao livro do .NET citam o volume dele, também por definir (tarefa #267).
- Os Agradecimentos ficam mais completos e ligam aos capítulos que contam o que se agradece (tarefa #265).
- A seção "Sobre o autor" detalha a atuação em análise, arquitetura e desenvolvimento, a trajetória e a formação (tarefa #263).
- A palavra e o número de uma referência ("capítulo 3", "Tabela 2.1") são um link só, no EPUB e no PDF; em listas ("capítulos 2 e 3"), cada número continua sendo o seu link (tarefa #253).
- O documento de publicação traz a descrição da série e a do livro como estão no painel da KDP (tarefa #249).
- O livro e os textos do painel citam o volume 2 sem dizer que ele ainda não foi publicado (tarefa #245).
- Diagramas do livro conferidos contra o repositório: sete corrigidos ou completados (tarefa #241).
- A publicação passa a reprovar quando o EPUBCheck aponta erro num dos EPUBs, como já acontece nos PRs (tarefa #237).
- O sumário do PDF agrupa os capítulos nas seis partes do livro, como no volume 2, e cada parte ganha uma página de abertura; o índice do EPUB ganha as partes pela tarefa #231 (tarefa #222).
- O CI passa a renderizar com o `mmdc` cada diagrama Mermaid de `documentacoes/diagramas/` e reprova o PR em que um diagrama tem sintaxe que o Mermaid não aceita (tarefa #220).
- O CI passa a reprovar o PR em que o `gerar-capa.sh` do livro difere do script do repositório central, que é a fonte única da capa (ADR013; tarefa #218).
- O `gerar-capa.sh` passa a ser a cópia do script do repositório central (ADR013): o `dados.env` deixa de ser executado e passa a ser validado, e a capa gerada é a mesma. De dentro de `capa/`, o comando é `sh gerar-capa.sh volume-1` (tarefas #212 e #214).
- A conferência de termos a evitar passa a ler também os documentos de `documentacoes/` e os arquivos de `codigos-fontes/capa/`, e não só os capítulos, os apêndices e o prefácio; os termos achados lá foram corrigidos (tarefa #210).

### Corrigido

- Achados da leitura do livro inteiro: a data da primeira parte da série de Lippert é a mesma em todo o livro, as remissões entre capítulos levam ao que o capítulo citado conta, a expressão `switch` é explicada antes de ser usada, e cada termo tem uma só tradução (tarefa #273).
- Os links do PDF (sumário, referências, citações e endereços) saem na cor roxa (tarefa #260).
- Os marcadores do PDF mostram o título inteiro: três exemplos perdiam o número da tabela ou da figura (tarefa #259).
- Toda menção a capítulo e a apêndice usa a referência automática, que vira link, e uma conferência reprova número digitado (tarefa #252).
- No EPUB, as figuras ocupam a largura toda da tela, para a letra ser legível no celular (tarefa #244).
- Revisão final do livro: título de seção do capítulo 9, gabarito sobre variância no capítulo 7, datas, contagens do apêndice D, a retirada da ISO/IEC 23270:2018, o arquivamento do repositório `roslyn-analyzers` e correções de redação (tarefa #243).
- No painel de marcadores do PDF, Prefácio, Agradecimentos, Sobre o autor e Referências passam a abrir a página de cada um; antes abriam o item anterior (tarefa #239).
- O Exemplo 2 do capítulo 10 volta a mostrar os resultados da pauta de 7 de outubro de 2013, que sumiam no PDF e deixavam o EPUB inválido; o erro do EPUBCheck passa a reprovar o PR (tarefa #235).
- O índice do EPUB passa a mostrar as seis partes do livro, com os capítulos dentro, como o sumário do PDF (tarefa #231).
- No índice do PDF, Prefácio, Agradecimentos e Sobre o autor passam a abrir a página de cada um (antes levavam à capa), e Referências deixa de abrir o trecho anterior (tarefa #230).
- A conferência da palavra repetida antes de referência deixa de acusar, depois de uma palavra no singular, a referência seguinte, que é de outra frase; a lista de referências só continua com a palavra no plural, como no repositório central (tarefa #227).
- As tabelas dos apêndices passam a ser numeradas pela letra de cada um (A.1, B.1, D.1); antes o EPUB as numerava como se fossem do capítulo 19, e o PDF recomeçava do 1 em cada apêndice. As seções dos apêndices também ganham a letra (A.1, A.2), e o PDF deixa de pôr um ponto depois do número de tabelas, figuras e seções (tarefa #226).
- O texto deixa de repetir a palavra antes das referências a capítulos e tabelas ("capítulo Capítulo 6" passa a ser "capítulo 6") (tarefa #224).
- A grafia do nome da esposa do autor na seção de agradecimentos: o certo é Evellin (tarefa #216).

## [1.4.0] · Rascunho na KDP - 2026-12-20

### Adicionado

- Capas alternativas do volume 1 em `codigos-fontes/capa/alternativas/`, lado a lado para a escolha: o "Olá, C#" em código real (clara e em índigo e lilás), o mesmo programa em C# 1.0 e C# 9, o trocadilho com `C`, `C++` e `C++++` (os quatro sinais de mais formam o sustenido; a escolhida é o programa que imprime os três, em índigo e lilás), o desenho técnico do código à execução (clara e escura) e a capa atual guardada; o `gerar-capa.sh` passa a gerar a prévia de uma alternativa (`sh gerar-capa.sh alternativas/NOME`), com a fonte JetBrains Mono (licença OFL 1.1) em `capa/fontes/`; a capa em uso não muda (tarefa #199).
- PDF: o arquivo passa a abrir com a capa do volume em página inteira, antes da folha de rosto, e fica com uma página a mais; as demais páginas, a numeração e o sumário não mudam, e o EPUB continua sem a capa dentro (tarefa #197).
- Conferência do sumário: o `conferir-status.sh` reprova a milestone do `documentacoes/sumario.md` que o README não lista (e o contrário), com tema diferente ou em outra ordem, para a versão e o tema não ficarem desencontrados entre os documentos (tarefa #190).
- Regra no `PADROES.md` para o PR que só faz parte de uma tarefa: ele usa `Refs` ou `Relacionado a` e sai de uma branch não ligada à tarefa, porque a branch ligada por `gh issue develop` fecha a tarefa no merge; só o PR que a conclui leva `Closes` (tarefa #192).
- Conferência do `url` das fontes lidas por cópia: o `conferir-fontes.sh` reprova a entrada cuja nota diz que a leitura foi numa cópia do Internet Archive e cujo `url` aponta para o site original (tarefa #189).
- O CI do livro cancela a execução anterior do mesmo PR quando um commit novo chega (`concurrency` no `livro.yml`), para não gastar a cota de GitHub Actions; a publicação no merge não é cancelada (tarefa #191).
- Regras de figura no `PADROES.md` e no plano das figuras: o nome do arquivo não leva termo da coluna "Evitar" do glossário, o `fig-alt` descreve só o que o SVG desenha e a figura não traz a data que uma tabela vizinha mantém (tarefa #185).
- Conferência da tabela de status do `README.md`: o `conferir-status.sh` reprova a versão "lançada" sem seção no `CHANGELOG.md`, a versão fechada que o README ainda dá como em andamento ou a fazer, a seção do CHANGELOG sem linha no README e a versão em andamento que o `ROADMAP.md` não lista em "Agora" (tarefa #186).

### Alterado

- Documento da publicação na KDP (`documentacoes/publicacao-kdp.md`) atualizado para o rascunho: as regras de palavras-chave e de conteúdo gerado por IA foram relidas na página da KDP, as palavras-chave "Microsoft e Sun" e "compilador Roslyn" saíram (a KDP manda evitar marca que o autor não possui), os trechos desatualizados (autor, figuras, agradecimentos, tamanho da descrição) foram corrigidos e as decisões foram registradas: Amazon.com.br, todos os territórios, KDP Select, DRM, sem ISBN, preço e declaração de texto, capa e figuras como gerados por IA (tarefa #28).
- A capa do volume 1 passa a ser o trocadilho em forma de programa, em índigo e lilás (ADR003, tarefa #200): um `for` em C# que imprime `C`, `C++` e `C++++`, com os quatro sinais de mais da última saída em destaque, no lugar dos degraus das versões; o `modelo.svg` e o `gerar-capa.sh` passam a ter o mesmo código do volume 2 (só o exemplo de uso do script é do volume 1), a `forma.svg` dá lugar ao `codigo.svg` e o `dados.env` ganha as cores; a capa anterior fica guardada como alternativa `d-degraus-das-versoes`; o PDF abre com a nova capa, o EPUB segue sem a capa dentro e o glossário ganha "Faixa da saga" e "Cor do volume".
- A fonte "Java Technology: The Early Years" (`sun-1998-java-inicio`), da Sun, passa a apontar para a cópia de agosto de 2003 do Internet Archive, a que a nota já dizia ter sido lida; o endereço original saiu do ar (tarefa #189).
- No plano das figuras, a figura opcional `nullable-por-adesao` passa a `anulaveis-por-adesao`, porque o `conferir-termos.sh` acusa "nullable" até no nome do arquivo e na referência (tarefa #185).

## [1.3.0] · Alinhamento com o .NET - 2026-12-19

### Adicionado

- Figuras das versões 7 a 15 da linguagem: a linha do tempo do C# 7.x e a visão do `Span<int>` sobre um vetor (capítulo 11), o que cada valor de `Nullable` liga e os índices e intervalos (capítulo 12), o gráfico de linhas antes e depois, os registros com `with` e a linha do tempo do C# 9 e 10 (capítulo 13), a matemática genérica e a linha do tempo do C# 11 e 12, esta em escala proporcional ao tempo (capítulo 14), e a linha do tempo do C# 13, 14 e 15 (capítulo 15); as quatro tabelas de marcos dos capítulos 11, 13, 14 e 15 saem, no lugar das figuras, e a figura opcional das extensões não entrou (tarefa #163).
- Figuras das versões 1 a 5 da linguagem: do anúncio ao lançamento do C# 1.0 (capítulo 4, no lugar da tabela de marcos), os três modelos de genéricos (capítulo 5), as peças do LINQ e os dois destinos da expressão lambda (capítulo 6), onde o C# aceita variância (capítulo 7) e o bloqueio de contexto e os três padrões assíncronos (capítulo 8, estes no lugar da tabela dos padrões); as três figuras opcionais do plano das figuras não entraram (tarefa #161).
- Regras de texto do volume 2 no `PADROES.md`: o bloco que mostra parte do arquivo vem anunciado como "trecho", o texto de apresentação só afirma o que está nos capítulos, o apêndice C traz a mesma definição do glossário e a sigla não leva expansão em nome de produto nem dentro de parênteses (tarefa #166).
- Tabela de status no `README.md`, como no volume 2: as partes do livro com a versão e a situação, e as versões de v0.9.0 a v1.5.0 até a publicação (tarefa #167).
- Figuras de ferramentas, pessoas e futuro: do Roslyn às ferramentas, o analisador, a correção e o gerador, e os três ambientes (capítulo 16, no lugar de duas tabelas); a exaustividade nos padrões, a ausência de valor, quem cita o C# e as formas de genéricos (capítulo 18); e as seis lições (capítulo 19), em SVG e PNG, com legenda, fonte e texto alternativo (tarefa #164); o capítulo 17 segue sem figura.
- Figuras do Roslyn e do design aberto: as fases do compilador e a linha do tempo do Roslyn (capítulo 9), o ciclo de uma proposta e a linha do tempo do `nameof` (capítulo 10), no lugar de quatro tabelas, em SVG e PNG, com legenda, fonte e texto alternativo (tarefa #162).
- Figuras da Parte I: os três números de versão (capítulo 1), a linha do tempo do mundo antes do C# (capítulo 2, no lugar da tabela de marcos) e os três caminhos do sistema de tipos (capítulo 3), em SVG e PNG, com legenda, fonte e texto alternativo (tarefa #160).
- Plano das figuras (`documentacoes/plano-das-figuras.md`): o que vira figura em cada um dos 19 capítulos (32 a fazer, 7 opcionais), de que tipo, com que fonte, que tabela sai e o que fica de fora; as tarefas #160 a #164 desenham (tarefa #159).
- Exemplos de porta sem volta do livro no `PADROES.md` (enviar à KDP, fechar uma versão, trocar a capa já enviada, renomear a chave de uma referência citada e renumerar uma milestone com tag), no lugar do marcador "preencher" (tarefa #157).
- Páginas "Agradecimentos" e "Sobre o autor" no começo do livro, depois do prefácio, como no volume 2; o texto é um rascunho vindo do volume 2, que o Daniel revisa no PR (tarefa #156).
- Acabamento do PDF e do EPUB como no volume 2: código longo quebra a linha no PDF, o rodapé leva o número da página, e, no EPUB, a tabela e a imagem ocupam 100% da largura, o cabeçalho da tabela ganha borda de baixo e os títulos usam fonte com serifa; o autor nos metadados dos dois formatos passa a ser "Daniel Dantas", no lugar do nome de usuário (tarefa #155).
- Documento `documentacoes/publicacao-kdp.md`: os dados que vão ao painel da Amazon KDP (metadados, descrição da página e da série, palavras-chave e categorias propostas, direitos), o roteiro de envio e as decisões do Daniel que faltam, no molde do volume 2 e sem preço nem notas do painel, porque o repositório é público (tarefa #154).
- Ajuste do EPUB para a KDP: depois de cada `quarto render`, o `ajustar-epub.sh` acrescenta ao EPUB o marco "Início da leitura", completa o endereço do índice e tira o `alt` das `div` das figuras, o que a KDP e o Kindle Previewer pediram no volume 2; fica registrado que o EPUB sai sem a capa dentro, e que a capa vai à parte no painel (tarefa #153).

### Alterado

- A tabela das versões 7.x do C# (capítulo 11) troca a coluna de datas, que a linha do tempo traz, pela versão do Visual Studio de cada versão do C# (tarefa #163).
- A lacuna de fonte e a data da consulta seguem o texto do volume 2: o livro diz "Nenhuma fonte do capítulo documenta X", "O capítulo não consultou X" e "consultada em", e não mais "O capítulo não leu X", "fonte lida" ou "lido em"; o glossário ganha o termo "fonte consultada" (e o apêndice C, o verbete), e o `conferir-termos.sh` passa a acusar a forma antiga (tarefa #158).
- Os conferidores de siglas, de chaves de citação, de apêndices e de glossário seguem os do volume 2: a sigla em negrito com a expansão entre parênteses vale, a legenda de figura não entra na contagem de chaves por parágrafo, a coluna "Entradas" do apêndice D é achada pelo nome, e o glossário aceita uma lista de termos só do projeto (`glossario-so-do-projeto.txt`, vazia por enquanto); cada mudança tem um caso de teste que falha sem ela (tarefa #165).

### Corrigido

- O teste do Kotlin do capítulo 18, que falhava de vez em quando no CI, mostra agora o código de saída e as últimas linhas da saída do `docker` quando falha, e o `Dockerfile` do exemplo tenta de novo cada download, porque a causa mais provável, não confirmada, é uma queda de rede na construção da imagem (tarefa #169).
- O verbete Delphi do apêndice C passa a dar o lançamento de 14 de fevereiro de 1995, segundo a Embarcadero, como o capítulo 2 e o glossário; antes dizia que não havia data confirmada (tarefa #166).
- A frase do capítulo 1 sobre a plataforma deixa de pôr a expansão do CLR dentro de outro parêntese (tarefa #166).

## [1.2.0] · Verificação de links - 2026-12-19

### Adicionado

- O CI reprova o PR quando o `quarto render` acusa uma citação que não é entrada do `referencias.bib` (`Citeproc: citation ... not found`), pelo input `citacao-nao-resolvida-reprova` que o modelo central trouxe na versão 2.10.0; cobre a citação sem colchete que o `conferir-citacoes.sh` não vê (tarefa #148).
- O CI reprova o PR quando o `quarto render` acusa uma referência cruzada sem alvo (`Unable to resolve crossref`), pelo input `referencia-nao-resolvida-reprova` que o modelo central trouxe na versão 2.9.0 (tarefa #145).
- Verificação semanal dos links do `referencias.bib`, pelo workflow `verificar-links` do repositório central: cada link quebrado vira uma tarefa, e os que não dá para julgar ficam só no resumo da execução (tarefa #77, primeira parte).
- Regra no `PADROES.md`: toda normalização de um script de conferência (pontuação, zero à esquerda, espaço, maiúscula, endereço, chave de citação, `-x` da lista de capítulos com aviso) tem um teste que falha sem ela; mais de quarenta mutações nas normalizações dos oito scripts mostraram as que nenhum teste pegava, e cada uma ganhou teste nos `testar.sh` dos scripts de conferência (tarefa #138).
- Script `conferir-apendices.sh`, que o CI roda em cada PR, e o teste dele: acusa o número de entradas, a contagem por tipo e a soma das famílias do apêndice D diferentes do `referencias.bib`, o número de linhas do apêndice A diferente das tabelas e a chave de uma linha do apêndice A que não aparece no capítulo da linha (tarefa #136).
- Casos de entrada vazia nos testes dos scripts `conferir-aspas`, `conferir-citacoes`, `conferir-glossario`, `conferir-siglas`, `conferir-termos` e `conferir-versoes` (o `conferir-fontes` e o `renderizar-diagramas` já os tinham), e duas regras no `PADROES.md` da retrospectiva da v1.0.0: o auxiliar dos testes de integração fixa cultura e idioma e silencia a saída das ferramentas, e todo teste de script de conferência cobre a entrada vazia (tarefa #134).
- O `conferir-fontes.sh` passa a acusar, no `referencias.bib`, a chave repetida e a entrada que nenhum texto cita, com teste unitário, e o `PADROES.md` ganha as regras da retrospectiva da v0.9.0: linha em branco antes da tabela com remissão, busca do valor antigo ao corrigir um fato, milestones iguais nos dois livros, `CHANGELOG.md` em ordem decrescente e o nome "Rascunho na KDP" da v1.2.0 (tarefa #130).

### Corrigido

- O link da fonte `javasoft-1996-java10` (comunicado de imprensa da JavaSoft de 23 de janeiro de 1996), que o Tech Insider tirou do ar, passa a apontar para a cópia do Internet Archive de 16 de fevereiro de 2026, que a nota da entrada já citava como origem da leitura (tarefa #142).
- O link da fonte `sun-1995-java` (comunicado de imprensa da Sun de 23 de maio de 1995), que o Tech Insider tirou do ar, passa a apontar para a cópia do Internet Archive de 26 de novembro de 2024, que a nota da entrada já citava como origem da leitura (tarefa #141).

### Alterado

- Versões reordenadas, para o rascunho e a publicação na KDP ficarem por último e na mesma ordem do volume 2: a Verificação de links passa a ser a 1.2.0 (era a 1.3.0), nasce a 1.3.0 · Alinhamento com o .NET (sem tarefas por ora), o Rascunho na KDP passa a ser a 1.4.0 (era a 1.2.0) e a Publicação em produção a 1.5.0 (era a 1.4.0). Nenhuma tag existente muda: a reordenação só afeta as versões da 1.2.0 em diante. O diagrama `milestones-e-versoes` e o processo `do-epub-ao-painel-da-kdp` mostram as versões novas (tarefa #151).
- Versões do livro na mesma ordem e com os mesmos nomes do volume 2, com a Parte VI (0.7.0) e os apêndices (0.8.0) em versões separadas e os Testes (1.0.0) com tag e release: a Revisão geral passa a 0.9.0, os Diagramas a 1.1.0, o Rascunho na KDP a 1.2.0, a Verificação de links a 1.3.0 e a Publicação em produção a 1.4.0 (tarefa #132).
- Versão 1.2.0 (antes 1.1.0, Publicação KDP) renomeada para Rascunho na KDP, nos dois livros, porque ela só deixa o livro como rascunho no painel; a publicação de fato é a da 1.4.0. A milestone acompanha o nome novo (tarefa #128).

## [1.1.0] · Diagramas - 2026-12-18

### Adicionado

- Diagramas de arquitetura do projeto: nove diagramas em Mermaid em `documentacoes/diagramas/` (contexto, contêineres, processos, sequências, estados e a linha do tempo dos dois livros), com índice e a data da última conferência de cada um, e a regra de diagramas no `PADROES.md` (tarefas #72 e #101). As figuras do miolo seguem como estavam.
- O `conferir-siglas.sh` acusa, no CI, a sigla sem expansão na primeira ocorrência do arquivo, com a lista `siglas-dispensadas.txt` e teste unitário (tarefa #79).
- O `conferir-citacoes.sh` acusa, no CI, o parágrafo com mais de três chaves de citação e a chave que não está no `referencias.bib`, com teste unitário (tarefa #80).
- Script `conferir-glossario.sh`, que o CI roda em cada PR, e o teste dele: acusa termo que está só no glossário de trabalho ou só no apêndice C e a contagem errada de termos no resumo do apêndice (tarefa #83).
- Regra no `PADROES.md`: o intervalo de versões não é a data de um recurso (tarefa #84).
- Regra no `PADROES.md`: o título de seção só afirma o que a fonte sustenta.
- Regra no `PADROES.md`: os apêndices A a D dispensam exemplos e exercícios, e o glossário do apêndice C não carrega instrução editorial; a introdução das regras remete à seção "Estrutura do capítulo".

### Alterado

- As milestones passam a seguir a mesma lista do volume 2, com a versão da publicação na Amazon KDP renumerada junto (tarefas #101 e #103).
- O capítulo 2 deixa de ter marcas "a verificar", e com ele nenhum capítulo do livro as traz: o texto passa a citar o acervo do Computer History Museum e a Embarcadero para o Turbo Pascal e o Delphi, a liminar de 1998 do caso Sun contra Microsoft e o relatório da Sun à SEC sobre o acordo de 2001, e o que não foi lido fica dito como lacuna. O apêndice D passa a 213 fontes e a nenhuma marca (tarefa #91).
- Os capítulos 5 a 8 deixam de ter marcas "a verificar": o texto passa a citar a postagem sobre a especificação do C# 2.0, o JSR 14, o artigo "The LINQ Project" de setembro de 2005, o texto de Erik Meijer sobre Haskell e o LINQ, a série de Lippert, a postagem de Burrows sobre o `dynamic`, a postagem de Toub sobre o anúncio do Async CTP e o artigo de Torgersen na MSDN Magazine, e o que não foi lido fica dito como lacuna. O apêndice D passa a 3 marcas e 209 fontes (tarefa #93).
- Os capítulos 9 a 11 deixam de ter marcas "a verificar": o texto passa a citar as postagens de Somasegar e Lippert sobre o compilador em C++, a notícia do InfoQ sobre a licença Apache do Roslyn, o artigo da MSDN Magazine sobre a prévia do C# 6.0, a nota de design de Torgersen de janeiro de 2015, o histórico de versões do `csharplang` e o anúncio do .NET Core 2.1, e o que não foi lido fica dito como lacuna. O apêndice D passa a 12 marcas e 201 fontes (tarefa #94).
- Os capítulos 12 a 15 deixam de ter marcas "a verificar": o histórico de versões do `csharplang`, as propostas de registros, estruturas de registro, literais brutos, membros estáticos abstratos e expressões de coleção e as notas do LDM de 14 de maio de 2018 e de 13 de janeiro de 2021 passam a sustentar o texto, e o que não foi lido fica dito como lacuna. O apêndice D passa a 18 marcas e 197 fontes (tarefa #95).
- Os capítulos 3 e 4 deixam de ter marcas "a verificar": o comunicado da Microsoft de 11 de julho de 2000 sustenta o que a PDC distribuiu, o prefácio da 4ª edição do ECMA-334 sustenta o vínculo dessa edição com o ISO/IEC 23270:2006, e as lacunas que nenhuma fonte fechou (a função de cada integrante da equipe nos primeiros anos, as datas do COOL e as influências de C, C++ e Java) ficam ditas no texto. O apêndice D passa a 23 marcas e 190 fontes (tarefa #92).
- Doze siglas que apareciam sem expansão na primeira ocorrência dos capítulos 1, 2, 3, 5, 7, 8 e 19 e do apêndice B ganharam a expansão (JDK, ANSI, ISO, ISO/IEC, ACM, PDC, CLR, EAP, APM, TAP, SDK e API), e o capítulo 2 passou a nomear a conferência HOPL-II depois da ACM (tarefa #79).
- Sete parágrafos dos capítulos 2, 4, 6, 7 e 8 com mais de três chaves de citação foram divididos em dois, sem mudar o que dizem (tarefa #80).
- O `conferir-fontes.sh` passa a acusar também a entrada do `referencias.bib` sem autor, editor ou organização e a entrada `@online` sem data de acesso, e o teste dele cobre os dois casos (tarefa #81).
- Os scripts `conferir-termos.sh`, `conferir-aspas.sh` e `conferir-versoes.sh` passam a ler também os apêndices e o prefácio (`index.qmd`), com o apêndice C de fora do de termos, e os testes deles cobrem a leitura sem argumento; os três saem com 2 quando não acham arquivo (tarefa #82).
- Os comandos de conferência do `PADROES.md` ("a verificar", marcas de processo, "fontes lidas", "ECMA" e referências a tabela) passam a incluir os apêndices e o prefácio.
- O apêndice C passa a trazer só a definição e a grafia para quem lê, sem a instrução de quem escreve ("depois da primeira ocorrência", "só em remissão"), e o resumo dele conta 96 termos (tarefa #83).
- O sumário passa a pedir, no apêndice B, a versão da linguagem, a data e a plataforma, e não a versão do compilador, e diz que os apêndices não têm exemplos nem exercícios.

## [1.0.0] · Testes - 2026-12-18

### Adicionado

- Testes: o `livro.yml` roda os testes unitários, de integração e de arquitetura em cada PR, pelo `modelo-testes-livro.yml` do repositório central (SDK do .NET 10); os `testar.sh` dos scripts de conferência deixam o job `termos` e passam a rodar nos unitários.

### Alterado

- Os testes dos exemplos de código passam de `testes/unitarios/` para `testes/integracoes/`, e o `ExecutorDeExemplos.cs` passa a seguir o do volume 2: copia as subpastas do exemplo, desliga o servidor e o reúso de nós do MSBuild, para o teste não ficar pendurado, e roda o `dotnet` com a cultura `pt_BR` e as mensagens do compilador em inglês.

## [0.9.0] · Revisão geral - 2026-12-18

### Adicionado

- Dois termos no glossário, "expressão `switch`" e "instrução `switch`", com as formas a evitar, e a regra do `PADROES.md` de que a documentação de uma checagem diz o que ela não pega, com os limites dos scripts de conferência registrados no `CLAUDE.md`.
- Script `conferir-versoes.sh`, que o CI roda em cada PR, e o teste dele: acusa tempo relativo sem data, "só usa recursos do C# X" e código de erro, `LangVersion` ou "teste automatizado" em exercício e gabarito.
- Prefácio do livro, em primeira pessoa: a pergunta que o livro responde, por que foi escrito, o que o volume cobre e a remissão ao volume 2, a regra das fontes e como ler (tarefa #118).
- Capa do volume 1 (`codigos-fontes/capa/volume-1/`): degraus das versões do C# em âmbar sobre o fundo índigo da saga, gerada do mesmo modelo do volume 2 e exportada em JPEG de 1600 x 2560 px para enviar à parte, na etapa de capa do painel da KDP; as fontes Source Serif 4 e Inter e as licenças OFL ficam em `codigos-fontes/capa/fontes/` e não vão para a KDP (tarefa #49).
- O `conferir-versoes.sh` passa a ler também os diagramas de `documentacoes/diagramas/`: acusa "hoje", "atual", "ainda não" e afins sem ano na mesma frase da legenda ou do texto, com o teste correspondente, e a regra do tempo relativo nos diagramas no `PADROES.md` passa a citar o script (tarefa #107).
- Regras no `PADROES.md` que a retrospectiva da versão 1.1.0 mostrou faltar: a lacuna dita em frase direta no lugar da marca "a verificar" (que fica só nos documentos de planejamento), a fonte interessada ou a cópia de terceiros dita na primeira citação, a citação traduzida com advérbio ou modal conferida palavra por palavra, a data de acervo que não vale como lançamento, a data de leitura de proposta de repositório e o diagrama sem tempo relativo sem data. Os capítulos 12 a 15 e a entrada do `referencias.bib` que ainda não cumpriam foram acertados, e a coluna "Marcas" saiu do apêndice D, porque era sempre zero (tarefa #106).
- Script `renderizar-diagramas.sh`, que abre no navegador todos os diagramas de `documentacoes/diagramas/` renderizados com o Mermaid do Quarto, sem serviço externo, e mostra o erro de sintaxe de cada um; com teste unitário e a regra no `PADROES.md` (tarefa #108).

### Corrigido

- Revisão técnica das datas, versões, números e citações dos 19 capítulos contra as fontes: a chave `msl-anulaveis` deixa de apontar para duas páginas, a postagem de 12 de novembro de 2018, a contagem das linhas do conjunto de trabalho do Roslyn, o cargo de Bill Wagner, o papel do `Start` no `async`, a data da especificação do C# 2.0 e outras imprecisões; o `params` do capítulo 15 passa a citar a proposta do C# 13 (tarefa #115).

### Alterado

- Milestones, tags e releases do livro alinhados com os do volume 2, na mesma ordem e com a versão acompanhando a milestone: a Parte VI e os apêndices passam a versões separadas (0.7.0 e 0.8.0), a Revisão geral é a 0.9.0, os Testes a 1.0.0, os Diagramas a 1.1.0, o Rascunho na KDP a 1.2.0, a Verificação de links a 1.3.0 e a Publicação em produção a 1.4.0 (tarefa #124).
- A frase do capítulo 7 sobre o DLR passa a dizer só o que a página da Learn diz: que ele acrescenta objetos dinâmicos ao C# e ao Visual Basic e faz parte do .NET (tarefa #124).
- Revisão da didática dos 19 capítulos: o resumo passa a cobrir todos os objetivos, os exemplos respondem a todas as linhas da saída, cada capítulo tem pelo menos um exercício de aplicar, e saem os exercícios que cobravam resultado de teste, conta de datas sem relação com o conteúdo ou o que o texto não ensinou; o capítulo 18 diz que o programa em Java não espera os dez milissegundos dos outros (tarefa #114).
- Fronteira com o volume 2: o capítulo 4 passa a dizer que a padronização da CLI fica para o volume 2, o capítulo 1 deixa de dizer como o volume 2 trata o Roslyn, e o capítulo 9 perde uma frase redundante sobre o volume 2 (tarefa #116).
- Revisão de português e de termos dos capítulos 1 a 19, dos apêndices A a D e do glossário: a versão do C# passa a ter ".0" do C# 1 ao C# 8 e não do C# 9 em diante, as remissões a tabela levam artigo feminino, "maio" vai por extenso, o termo "linha de execução (*thread*)" vale no glossário e no apêndice C, os capítulos 2 e 3 ganham a seção "Resumo", e saem o verbete "a verificar" do apêndice C e o relato das marcas do apêndice D (tarefa #113).
- O miolo do EPUB e do PDF passa a usar o roxo da saga (#5B3BB0) em títulos e links, e o EPUB também nas linhas das tabelas (só a cor da borda muda, sem mexer no layout); o texto corrido e o código não mudam, e a capa continua fora do EPUB (tarefa #49).
- Os diagramas `da-fonte-ao-livro` e `testes` passam de C4 para `flowchart` com `subgraph`, porque o C4 saía com setas em diagonal e rótulos sobrepostos; as legendas deixam de dizer que toda seta é horizontal ou vertical (tarefa #108).

## [0.8.0] · Apêndices - 2026-12-18

### Adicionado

- Apêndices A a D em `codigos-fontes/apendices/`: a linha do tempo reúne os marcos das tabelas dos capítulos, com capítulo e fonte (A); os recursos de cada versão do C#, de 1.0 a 15, com data, plataforma e fonte (B); o glossário consolida os termos de `documentacoes/glossario.md` (C); e as fontes agrupam por família as entradas do `referencias.bib`, com as marcas "a verificar" que restam por capítulo (D).

## [0.7.0] · Parte VI - 2026-12-18

### Adicionado

- Capítulo 19 (Lições de design e o futuro): seis lições de design, cada uma ligada a um episódio já contado e a uma fonte (contrato publicado, recurso geral, design aberto, premissa que envelhece, correção do `null` por adesão e abertura das ferramentas), os desafios abertos da compatibilidade e da complexidade crescente, o fechamento sem previsões e a linha do tempo dos episódios
- Exemplo do capítulo 19 em `codigos-fontes/codigo/cap19-compatibilidade` e testes em `Capitulo19Testes`, que mostram o aviso do compilador com a anulabilidade ligada e a ausência dele com ela desligada
- Três fontes novas no `referencias.bib`: a página da estratégia do C#, a página de mudanças incompatíveis do Roslyn para o .NET 10 e a entrevista de 2016 com Mads Torgersen e Dustin Campbell
- Capítulo 18 (C# frente a Java, Kotlin, TypeScript e Rust): um mesmo programa nas cinco linguagens, com versão indicada, para comparar genéricos, anulabilidade, programação assíncrona e correspondência de padrões, o que as fontes dizem de influência entre as linguagens (a RFC 2394 do Rust, a proposta das corrotinas e a documentação dos genéricos do Kotlin citam o C#), a razão de o livro não comparar desempenho e a linha do tempo dos marcos de cada linguagem
- Exemplos do capítulo 18 em `codigos-fontes/codigo/cap18-*` e testes em `Capitulo18Testes`, com o C# rodando pelo SDK do .NET e o Java, o Kotlin, o TypeScript e o Rust rodando em contêineres do Docker (`ExecutorDeContainers`)
- Vinte e duas fontes novas no `referencias.bib` (Java, Kotlin, TypeScript e Rust) e os termos "monomorfização", "corrotina", "união discriminada" e "traço" no glossário
- Capítulo 17 (Pessoas e comunidade): as regras do livro para falar de pessoas (fonte pública, cargo na data da página, sem informação pessoal), os papéis que as fontes dão a Hejlsberg, Torgersen, Dollard, Wagner, Toub, Gooding e Carter, os blogs e artigos como fonte do porquê dos recursos, o Mono, a .NET Foundation, o repositório do padrão, os eventos e o que as fontes dizem e não dizem da influência da comunidade no design.
- Quatro fontes novas no `referencias.bib` (postagem de 2014 sobre a .NET Foundation, mensagem de 2003 sobre o início do Mono, repositório do padrão e site da .NET Conf) e um termo no glossário (.NET Foundation).
- Capítulo 16 (Ferramentas): a evolução das ferramentas de C# com o Roslyn, os analisadores e as correções de código, os geradores de código-fonte (a primeira prévia e o gerador incremental) e a comparação entre o Visual Studio, o Visual Studio Code com o C# Dev Kit e o Rider, sem tomar partido, com o SDK e a CLI do .NET remetidos ao volume 2.
- Dois exemplos de código do capítulo 16 em `codigos-fontes/codigo/cap16-analisador/` (analisador e correção de código rodados por uma compilação) e `codigos-fontes/codigo/cap16-gerador/` (gerador incremental rodado por um `GeneratorDriver`) e os testes deles, que incluem a compilação no modo C# 14.
- Catorze fontes novas no `referencias.bib` (páginas da Microsoft Learn, três postagens de blog da Microsoft, uma da JetBrains e dois documentos do GitHub) e dois termos no glossário (correção de código e gerador incremental).

## [0.6.0] · Parte V - 2026-12-18

### Adicionado

- Duas checagens novas no CI, com testes: `conferir-aspas.sh`, que acusa a segunda citação literal do capítulo e a tradução entre aspas, e `conferir-fontes.sh`, que acusa a mesma URL em duas chaves do `referencias.bib`.
- Quatro regras de texto no `PADROES.md`, da retrospectiva da v0.5.0: o exercício não pergunta código de erro, `LangVersion` nem resultado de teste; o exemplo "compila no modo de linguagem do C# X" em vez de "só usa recursos do C# X"; o tempo relativo traz a data da leitura; cada objetivo corresponde a uma seção ou a um exemplo.
- Capítulo 15 (C# 13, 14 e 15): os recursos de cada versão conforme as notas oficiais em dezembro de 2026, os tipos de extensão que viraram membros de extensão, as uniões e as hierarquias fechadas do C# 15, as propostas em andamento no Roslyn sem tratá-las como promessa e a convenção para atualizar o capítulo, com linha do tempo, três exemplos e dez exercícios com gabarito.
- Dois exemplos de código do capítulo 15 em `codigos-fontes/codigo/cap15-csharp-13/` e `codigos-fontes/codigo/cap15-csharp-14/` e os testes deles, que incluem a compilação nos modos C# 13 e C# 14 e a recusa nos modos anteriores.
- Nove fontes novas no `referencias.bib` (três postagens do blog do .NET, três páginas da Microsoft Learn, o documento de estado de recursos do Roslyn e duas propostas do `csharplang`) e quatro termos no glossário.
- Regra no `PADROES.md`: o mês de lançamento de uma versão da linguagem se cita só à página de histórico, e o estado de uma versão vai sempre com a data.
- Capítulo 14 (C# 11 e 12): os literais de texto brutos e os literais de texto UTF-8, os membros estáticos abstratos em interfaces, a matemática genérica e quando usá-la, os construtores primários, as expressões de coleção e as discussões do LDM que levaram a elas, com linha do tempo, três exemplos e dez exercícios com gabarito.
- Três exemplos de código do capítulo 14 em `codigos-fontes/codigo/cap14-textos-brutos/`, `codigos-fontes/codigo/cap14-matematica-generica/` e `codigos-fontes/codigo/cap14-construtores-colecoes/` e os testes deles, que incluem a compilação nos modos C# 11 e C# 12 e a recusa nos modos anteriores.
- Nove fontes novas no `referencias.bib` (quatro postagens do blog do .NET sobre o C# 11 e o C# 12, uma sobre a prévia da matemática genérica, uma página da Microsoft Learn e três notas do LDM) e cinco termos no glossário.
- Capítulo 13 (C# 9 e 10): as propriedades `init`, os registros com a expressão `with` e a igualdade por valor, a passagem de `data class` a `record`, as estruturas de registro, as instruções de nível superior, as diretivas `global using` e os *namespaces* de escopo de arquivo, com um programa antes e depois, linha do tempo, três exemplos e dez exercícios com gabarito.
- Três exemplos de código do capítulo 13 em `codigos-fontes/codigo/cap13-registros/`, `codigos-fontes/codigo/cap13-nivel-superior/` e `codigos-fontes/codigo/cap13-antes/` e os testes deles, que incluem a compilação nos modos C# 9 e C# 10 e a recusa nos modos anteriores.
- Cinco fontes novas no `referencias.bib` (três postagens do blog do .NET sobre o C# 9 e o C# 10 e duas páginas da Microsoft Learn) e dois termos no glossário.
- Capítulo 12 (C# 8): os tipos de referência anuláveis, com o problema do `null`, a decisão de aplicar por avisos e não por erros e a adoção em código existente, os fluxos assíncronos, os índices e intervalos e os membros de interface padrão, com linha do tempo, três exemplos e dez exercícios com gabarito.
- Três exemplos de código do capítulo 12 em `codigos-fontes/codigo/cap12-anulaveis/`, `codigos-fontes/codigo/cap12-async-streams/` e `codigos-fontes/codigo/cap12-indices-interfaces/` e os testes deles, que incluem a compilação no modo C# 8 e a recusa no modo C# 7.3.
- Oito fontes novas no `referencias.bib` (duas postagens de Mads Torgersen sobre o C# 8 e seis páginas da Microsoft Learn) e três termos no glossário.

### Alterado

- O capítulo 6 passa a dizer só o que o teste confirma sobre o modo do C# 2 (propriedades automáticas e métodos de extensão).
- Os capítulos 11 e 15 usam "instrução `switch`" e "expressão `switch`", e o apêndice C traz os dois termos.
- O capítulo 13 deixa de ligar a data da postagem de 10 de novembro de 2020 ao lançamento do C# 9, que a página de histórico dá em novembro de 2020.
- Os cabeçalhos dos scripts de conferência e os parágrafos deles no `CLAUDE.md` passam a trazer os mesmos limites, nos quatro scripts.
- Os capítulos 2 e 8 trocam três palavras de tempo relativo sem data ("atuais" e "hoje") por "então existentes" e "em dezembro de 2026", para passar no `conferir-versoes.sh`.
- O `conferir-termos.sh` passa a conferir os termos do glossário que levavam "(solto)" ou "(sozinho)" na coluna "Evitar" e ignora o texto em itálico; as demais condições entre parênteses (como "como sinônimo" e o "J++ (sozinho)") continuam com o revisor; a fonte repetida `msl-declaracoes` virou a chave `msl-var`.
- Capítulos 1 a 11 ajustados às regras novas: exercícios e gabaritos sem código de erro nem resultado de teste, data ao lado de "hoje" e "atual" e "compila no modo de linguagem do C# X" no lugar de "só usa recursos".

## [0.5.0] · Parte IV - 2026-12-17

### Adicionado

- Capítulo 11 (C# 7.x): variáveis `out` na chamada, tuplas e desconstrução, funções locais, a forma inicial da correspondência de padrões, `ref` locais e de retorno, `ref struct` e `Span<T>`, com a série de versões 7.0 a 7.3, linha do tempo, três exemplos e dez exercícios com gabarito.
- Dois exemplos de código do capítulo 11 em `codigos-fontes/codigo/cap11-csharp-7/` e `codigos-fontes/codigo/cap11-span/` e os testes deles, que incluem a compilação nos modos C# 7.0 e C# 7.2 e a recusa nos modos anteriores.
- Nove fontes no `referencias.bib` (as duas postagens de Mads Torgersen sobre o C# 7.0 e sete páginas da Microsoft Learn).
- Capítulo 10 (o design em aberto): o LDM e as notas públicas, o ciclo de uma proposta no `csharplang`, o caminho do `nameof` da ideia de 2013 à evolução até o C# 14 e o papel da comunidade e os limites dele, com linha do tempo, três exemplos e dez exercícios com gabarito.
- Exemplo de código do capítulo 10 em `codigos-fontes/codigo/cap10-nameof/` e os testes dele, que incluem a recusa do `nameof(List<>)` no modo C# 13 (`CS9260`).
- Nove fontes novas no `referencias.bib` (README e processo do `csharplang` e notas do LDM de 2013 e 2014) e dois termos no glossário.
- Capítulo 9 (Roslyn e C# 6): a visão prévia de 2011, a abertura do código em 2014, as fases do compilador e a API de sintaxe e de semântica, e os recursos do C# 6.0, com linha do tempo, três exemplos e dez exercícios com gabarito.
- Dois exemplos de código do capítulo 9 em `codigos-fontes/codigo/cap09-csharp-6/` e `codigos-fontes/codigo/cap09-roslyn-analisador/` e os testes deles, que incluem a compilação no modo C# 6 e a recusa dos recursos no modo C# 5 (`CS8026`).
- Quinze fontes no `referencias.bib` (documentação do SDK do Roslyn, páginas do C# 6, postagens de 2011, 2014 e 2015 e o repositório dotnet/roslyn) e dois termos no glossário (árvore sintática e modelo semântico).
- Regras de figura iguais às do volume 2: o ADR002 (estilo dos diagramas) e o ADR001 (identidade visual da saga) em `documentacoes/registros-de-decisao-de-arquitetura/`, uma seção "Figuras" no `PADROES.md` com as quatro regras, o `gerar-figura.sh` e o `README.md` de `codigos-fontes/figuras/`, a fonte Inter em `codigos-fontes/capa/fontes/` e a centralização das figuras no `epub.css` (#46).
- Checagem dos termos que a coluna "Evitar" do glossário manda não usar: o script `codigos-fontes/scripts/conferir-termos.sh`, o teste dele em `testes/unitarios/conferir-termos/` e um job `termos` no workflow `livro`, que falha o PR se um capítulo usar um desses termos (#44).
- Seis regras de texto no `PADROES.md` da retrospectiva da v0.4.0: frase com várias chaves, fonte lida em parte, texto sobre modo de linguagem, parágrafo com uma ideia e até três chaves, exercício e texto sem relato de processo, e siglas dos Objetivos como primeira ocorrência (#43).

### Alterado

- Capítulos 2, 3, 5 e 6: "fontes lidas" vira "fontes do capítulo"; capítulos 3, 4 e 6: siglas COOL, ISO/IEC e SQL expandidas nos Objetivos; capítulo 5: chaves da comparação com o Java ao lado de cada parte; capítulo 6: dois parágrafos divididos (#43).

## [0.4.0] · Parte III - 2026-12-17

### Adicionado

- Capítulo 5 (C# 2.0): genéricos frente aos *templates* do C++ e aos *generics* do Java, iteradores, tipos de valor anuláveis, métodos anônimos e classes parciais, com o que veio depois de cada um, linha do tempo, exercícios e gabarito (#9).
- Exemplo de código do capítulo 5 em `codigos-fontes/codigo/cap05-recursos-do-csharp-2/` e os testes dele, que incluem a compilação no modo C# 2 (`ISO-2`) e a recusa da lambda nesse modo.
- Onze fontes lidas no `referencias.bib` (uma entrevista de Hejlsberg, o artigo de Kennedy e Syme, duas páginas do tutorial do Java e sete da Microsoft Learn) e sete termos no glossário.
- Capítulo 6 (C# 3.0 e o LINQ): o anúncio de 2005, as peças por trás do LINQ (inferência de tipo, tipos anônimos, métodos de extensão, expressões lambda e árvores de expressão), sintaxe de consulta e de método, execução adiada, o LINQ frente ao SQL e à programação funcional, linha do tempo, exercícios e gabarito (#10).
- Exemplo de código do capítulo 6 em `codigos-fontes/codigo/cap06-linq-e-csharp-3/` e os testes dele, que incluem a compilação no modo C# 3 e a recusa das propriedades automáticas e dos métodos de extensão no modo C# 2 (`CS8023`).
- Doze fontes lidas do capítulo 6 no `referencias.bib` (comunicado de 2005, duas postagens de blog da época, o artigo de Box e Hejlsberg e oito páginas da Microsoft Learn) e seis termos no glossário.
- Capítulo 7 (C# 4.0): a motivação do COM e das linguagens dinâmicas, argumentos nomeados e opcionais, o tipo `dynamic`, a variância dos tipos genéricos (arrays, interfaces e delegados) e o que o `dynamic` mudou na identidade estática da linguagem, com linha do tempo, exercícios e gabarito (#11).
- Exemplo de código do capítulo 7 em `codigos-fontes/codigo/cap07-dynamic-e-csharp-4/` e os testes dele, que incluem a compilação no modo C# 4 e a recusa do parâmetro opcional no modo C# 3 (`CS8024`).
- Quatorze fontes lidas do capítulo 7 no `referencias.bib` (sete páginas da Microsoft Learn, cinco postagens da série de Lippert sobre variância, o FAQ do C# e a postagem sobre o whitepaper do C# 4.0) e sete termos no glossário.
- Capítulo 8 (C# 5.0): o código assíncrono antes do C# 5 (APM, EAP e Task), o anúncio do Async CTP, `async` e `await`, a máquina de estados que o compilador gera e os erros comuns (`async void` e bloqueio de contexto), com linha do tempo, exercícios e gabarito (#12).
- Exemplo de código do capítulo 8 em `codigos-fontes/codigo/cap08-async-e-csharp-5/` e os testes dele, que incluem a compilação no modo C# 5 e a recusa da função assíncrona no modo C# 4 (`CS8025`).
- Treze fontes lidas do capítulo 8 no `referencias.bib` (sete páginas da Microsoft Learn, quatro postagens do Async CTP, o artigo de Cleary na MSDN Magazine e o artigo de Toub) e cinco termos no glossário.
- Regras de texto no `PADROES.md`, agrupadas em código e testes, fontes e afirmações, estrutura do capítulo e termos, cada uma com a forma de conferir (#37).

### Alterado

- Capítulos 1 a 4 ajustados às regras novas: sem aspas em tradução nem em resposta de exercício, siglas expandidas na primeira ocorrência, remissões ao volume 2 com "previsto e ainda não publicado", respostas nos exemplos que não tinham e a frase do comunicado da JavaSoft atribuída a Alan Baratz sem o slogan entre aspas (#37).
- No capítulo 5, "lambdas" passa a "expressões lambda", como manda o glossário (#10).
- Regra nova no `PADROES.md`: o campo `note` do `.bib` descreve a fonte, não como ela foi lida (#10).
- Regra nova no `PADROES.md`: fonte sem autor na página leva ressalva na primeira menção do autor e no `note` do `.bib` (#11).
- Duas regras novas no `PADROES.md`: a ressalva de autor vem antes de qualquer frase que use o nome, e os nomes citados no texto são iguais aos do código (#12).

## [0.3.0] · Parte II - 2026-12-17

### Adicionado

- Capítulo 3 (O projeto COOL): a equipe original de design, o codinome COOL e a escolha do nome C#, e quatro decisões iniciais de design (sistema de tipos unificado, propriedades, eventos e delegados), com linha do tempo, exercícios e gabarito (#7).
- Exemplo de código do capítulo 3 em `codigos-fontes/codigo/cap03-decisoes-iniciais/` e o teste dele em `testes/unitarios/ExemplosDoLivro.Testes/`.
- Sete fontes lidas no `referencias.bib` (quatro entrevistas, o comunicado de 2000, a introdução da especificação e um post de Gunnerson) e quatro termos no glossário.
- Capítulo 4 (C# 1.0, o anúncio de 2000 e a padronização): os recursos do C# 1.0, três decisões de design frente a Java e C++, o caminho do anúncio ao lançamento do Visual Studio .NET e a padronização na Ecma e na ISO, com linha do tempo, exercícios e gabarito (#8).
- Exemplo de código do capítulo 4 em `codigos-fontes/codigo/cap04-recursos-do-csharp-1/` e os testes dele, que incluem a compilação no modo C# 1 (`ISO-1`).
- Sete fontes lidas no `referencias.bib` (a página do ECMA-334, a do comitê TC49, a especificação, o comunicado de 2002 e três entrevistas) e quatro termos no glossário.

### Alterado

- Capítulo 1: a data do C# 1.0 deixa de ser "a verificar" e passa a citar o comunicado de 13 de fevereiro de 2002.

## [0.2.0] · Parte I - 2026-12-17

### Adicionado

- Capítulo 1 (Introdução): o que o livro cobre, a fronteira com o volume 2, a diferença entre versão da linguagem, da plataforma e do compilador, a linha do tempo do C# de 2002 a 2026, o mapa do livro e as convenções, com exercícios e gabarito (#5).
- Exemplo de código do capítulo 1 em `codigos-fontes/codigo/cap01-versao-da-linguagem/`, testado com o SDK 10.0.202.
- Capítulo 2 (O mundo antes): C, C++, Java, Delphi, Hejlsberg e a disputa entre Sun e Microsoft até o acordo de 2001, com linha do tempo, exercícios e gabarito (#6).
- Exemplo de código do capítulo 2 em `codigos-fontes/codigo/cap02-mesmo-programa-em-tres-linguagens/`, o mesmo programa em C, C++ e C#.
- Testes automatizados dos exemplos de código dos capítulos 1 e 2 em `testes/unitarios/ExemplosDoLivro.Testes/` (xUnit), com a conferência da recusa do `LangVersion` 11.0 (`CS9058`) e regras de teste no `PADROES.md` (#30).
- Decisões do capítulo 1: sem figura (tabelas bastam) e capítulo 15 ampliado para cobrir o C# 13, o 14 e o 15 (#31).
- Cinco fontes lidas no `referencias.bib` (Microsoft Learn e `dotnet/csharplang`) e três termos no glossário (`LangVersion`, versão da plataforma e versão pontual). O capítulo 2 acrescenta oito fontes e cinco termos (C++, Java, Visual J++, Turbo Pascal e Delphi).

## [0.1.0] · Estrutura inicial - 2026-12-14

### Adicionado

- Estrutura inicial do repositório: README, CLAUDE.md, licença, guias de contribuição, conduta, segurança, suporte e governança, modelos de issue e de PR, e proteção local da `main`.
- Título do livro e posição na série (Biblioteca de Computação › Ciência da Computação › Histórias da Computação, volume 1) nos metadados do Quarto e no README.
- Sumário detalhado do livro (19 capítulos em seis partes, mais apêndices), com objetivos de aprendizagem, páginas estimadas e cronograma, em `documentacoes/sumario.md`.
- Lista de fontes a pesquisar, sem citações, em `documentacoes/fontes-a-pesquisar.md`.
- Termos centrais do livro e a grafia adotada no glossário.
- Comandos de compilação, pré-visualização e validação do EPUB no `CLAUDE.md`.
- Workflows do livro na versão 2 do repositório central: o `livro` gera o EPUB e o PDF em cada PR, o `publicar` cria a tag e o release com os dois arquivos depois do merge na `main`, e o `changelog` chama o modelo compartilhado.


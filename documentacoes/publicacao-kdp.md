# Publicação na Amazon KDP

Dados que vão ao painel da KDP para o volume [a verificar], *A História do C#*. A versão 1.4.0 · Rascunho na KDP (tarefa #28) deixa o livro como **rascunho** no painel, sem enviá-lo para a revisão da Amazon; a publicação em produção é a tarefa #69, na versão 1.5.0. O documento segue o molde do [livro do .NET](https://github.com/danieldantasdev/livro_ciencia-da-computacao_saga-historias-plataformas_historia-do-dotnet_quarto_markdown_kindle-kdp/blob/main/documentacoes/publicacao-kdp.md), que já passou pelo painel.

**O repositório é público hoje (20/12/2026)**, por causa da cota do GitHub Actions, e voltará a ser privado. Por decisão do Daniel de 20/12/2026, o preço e o plano de royalties ficam registrados aqui, como no livro do .NET, mesmo com o repositório público. Continuam fora do arquivo as notas do painel e o ASIN de um rascunho: o Daniel os anota fora do repositório. O que está aqui são os campos, o que o livro já permite preencher e o que falta decidir. Onde a tabela diz "A decidir", o valor é do Daniel.

## Regras vigentes

As regras abaixo foram lidas para o livro do .NET nas páginas de ajuda da KDP em 16/12/2026. Para este livro, em 20/12/2026, foram lidas de novo as de palavras-chave e de conteúdo gerado por IA; as demais seguem como o livro do .NET as leu. Antes de enviar, conferir de novo no painel, porque a KDP muda as regras.

- **Título e subtítulo:** juntos, menos de 200 caracteres; só o título que está na capa. Título, subtítulo e autor principal não mudam depois da publicação ([metadados](https://kdp.amazon.com/en_US/help/topic/G201097560)).
- **Palavras-chave:** até sete palavras ou expressões curtas (lida em 20/12/2026; a página não traz mais a recomendação de duas a três palavras, e diz que palavras soltas e específicas funcionam melhor que frases); não repetir o título, o autor nem o nome de categoria, não usar aspas, nome de programa da Amazon nem marca que o autor não possui ou não está autorizado a usar; podem ser trocadas depois ([palavras-chave](https://kdp.amazon.com/en_US/help/topic/G201298500)).
- **Categorias:** até três, conforme o conteúdo e o público; podem ser trocadas depois ([categorias](https://kdp.amazon.com/en_US/help/topic/G200652170)).
- **Capa:** JPEG ou TIFF, 1600 x 2560 px, RGB, menos de 50 MB ([critérios da capa](https://kdp.amazon.com/en_US/help/topic/G200645690)).
- **Conteúdo gerado por IA (relida em 20/12/2026, sem mudança):** a KDP exige informar texto, imagens (incluindo a capa) e traduções "gerados por IA", isto é, criados por uma ferramenta de IA, mesmo com edição substancial depois; texto que a pessoa criou e só melhorou com IA é "assistido por IA" e não precisa ser informado ([diretrizes de conteúdo](https://kdp.amazon.com/en_US/help/topic/G200672390)).
- **Links dentro do livro (lida em 22/12/2026):** link externo só quando melhora a experiência do leitor, e a página cita como exemplo a rede social do livro ou do autor; são proibidos, entre outros, lojas de e-book que não sejam a Amazon e formulários que peçam dados do cliente. A seção "Onde me encontrar", em "Sobre o autor", traz o e-mail, o LinkedIn, o GitHub e o Medium do autor (tarefa #251); a Amazon pode remover links ([diretrizes de hiperlinks](https://kdp.amazon.com/en_US/help/topic/GQ6JQ7FM6C72HE4X)).
- **Royalties, preço e KDP Select:** o livro do .NET registra as regras da KDP para o plano de 35% ou 70%, a faixa de preço na Amazon.com.br e os 90 dias de exclusividade do KDP Select. Ler lá, e conferir no painel antes de decidir.

## Metadados

| Campo | Valor |
| --- | --- |
| Título | A História do C# |
| Subtítulo | da Origem ao Presente |
| Série e volume | Histórias das Linguagens de Programação, volume [a verificar] (detalhes na seção "Série") |
| Autor | Daniel Dantas |
| Idioma | Português (Brasil) |
| Edição | 1ª edição |
| Capa | `codigos-fontes/capa/volume-a-verificar/capa.jpg` |
| Arquivo | EPUB gerado por `quarto render --to epub` |

Título e subtítulo são os da capa ("A História do C#" e "da Origem ao Presente"), porque a KDP exige que a capa e os metadados coincidam; juntos têm 37 caracteres. O título do `_quarto.yml` ("A História do C#: da Origem ao Presente") e o subtítulo longo dele ("Origens, versões, decisões de design, ecossistema e pessoas") ficam só no livro; o subtítulo longo pode entrar na descrição. O campo `author` do `_quarto.yml` é "Daniel Dantas" (tarefa #155), e vai para os metadados do EPUB e do PDF.

## Descrição da página

Texto a colar no painel. É um rascunho do texto, a revisar com o Daniel; tem cerca de 2.580 caracteres (conferido em 22/12/2026), sem os sinais de menor e maior, que o painel lê como HTML, e o painel mostra o limite de 4.000. Os títulos das seções ("O que você vai encontrar", "O que o livro faz de diferente" e "Para quem é") vão em negrito pela barra de formatação do campo.

> Quem escreve em C# usa, todo dia, decisões que alguém tomou antes: a sintaxe que parece natural, os recursos que chegaram versão após versão, o compilador que aceita ou recusa o que se digita. Poucas vezes a pessoa pergunta por que o C# é assim. Este livro faz essa pergunta e responde a ela com fontes, do mundo que existia antes da linguagem até o presente.
>
> O que você vai encontrar
>
> Parte I, Antes do C#. O mundo de C, C++, Java e Delphi, a trajetória de Anders Hejlsberg, o Visual J++ e a disputa com a Sun.
>
> Parte II, Nascimento. O projeto COOL, a equipe e as primeiras decisões de design, o C# 1.0, o anúncio de 2000 e a padronização na Ecma e na ISO.
>
> Parte III, A linguagem amadurece. O C# 2.0 a 5.0: genéricos, iteradores, tipos de valor anuláveis, LINQ, expressões lambda, métodos de extensão, `dynamic`, argumentos nomeados, variância e programação assíncrona (`async` e `await`).
>
> Parte IV, Roslyn e a abertura. O compilador como serviço, o C# 6, o design em aberto no GitHub (as reuniões de design da linguagem, o repositório `csharplang` e as propostas da comunidade) e o C# 7.x: tuplas, correspondência de padrões, `ref` e `Span`.
>
> Parte V, C# moderno. Do C# 8 ao C# 15: tipos de referência anuláveis, fluxos assíncronos, registros, instruções de nível superior, literais de texto bruto, matemática genérica, construtores primários e o que está em discussão.
>
> Parte VI, Ao redor da linguagem. As ferramentas (Visual Studio, VS Code, Rider e analisadores), as pessoas e a comunidade, a comparação com Java, Kotlin, TypeScript e Rust, e as lições de design e o futuro.
>
> Quatro apêndices reúnem a linha do tempo, os recursos por versão, o glossário e a lista de fontes, para consulta rápida.
>
> O que o livro faz de diferente
>
> As datas, os números e as afirmações sobre o que aconteceu vêm de fontes citadas no próprio texto. Onde nenhuma fonte documenta algo, o livro diz que há uma lacuna em vez de preencher o vazio, e a interpretação vem sempre avisada. O que as pessoas pensavam ou queriam só aparece quando elas mesmas o disseram em público.
>
> São 19 capítulos, todos com objetivos, resumo e exercícios com gabarito, e os exemplos de código foram executados.
>
> Para quem é
>
> Para quem programa em C# e quer saber por que a linguagem é como é, e para quem estuda ou ensina computação e procura uma narrativa com fontes. Você não precisa conhecer o C# para acompanhar a história, mas ela fica mais viva se você já escreveu algumas linhas nele. O livro conta a história da linguagem; não ensina a programar.
>
> Este é o volume [a verificar] da saga Histórias das Linguagens de Programação.

Envelhece com o tempo: a menção ao C# 15 na Parte V. A contagem de capítulos (19) confere com o `_quarto.yml`. Este texto não cita as 32 figuras do livro (em 18 capítulos, tarefas #159 a #164); o Daniel decide se vale citá-las na descrição.

O rascunho salvo no painel em 20/12/2026 é anterior à troca de saga (ADR004): antes de publicar, enviar a capa de novo, colar a descrição nova e criar a série com o nome novo.

## Série

Configuração no painel, em Biblioteca, "Criar série":

| Campo | Valor |
| --- | --- |
| Idioma | Português (Brasil) |
| Nome da série | Histórias das Linguagens de Programação |
| Ordem de leitura | Ordenada (mostra o número junto ao título, como o "Vol. [a verificar]" da capa) |
| Imagem da série | Automática, a partir das capas |
| Relação do livro com a série | Conteúdo principal |
| Número do livro | [a verificar] |

A série é nova no painel: a que existe lá ("Histórias da Computação", criada por causa do livro do .NET) não é a deste livro. O número do livro está por definir e tem de ser inteiro: resolver o "[a verificar]" daqui, da capa e do livro antes de publicar.

Descrição da série (o painel mostra o limite de 4.000). Os três títulos ("O que a saga faz de diferente", "Os volumes" e "Para quem é") vão em negrito se o campo da série oferecer formatação; se não oferecer, ficam como linhas soltas.

> Histórias das Linguagens de Programação é uma saga que conta de onde vêm as linguagens de que quem programa depende todo dia. Em vez de ensinar a usar uma tecnologia, a saga pergunta por que ela é como é: quem tomou as decisões, em que contexto, o que existia antes e o que mudou depois.
>
> O que a saga faz de diferente
>
> As datas, os números e as afirmações sobre o que aconteceu vêm de fontes citadas no próprio texto. Quando nenhuma fonte documenta algo, o texto diz que há uma lacuna em vez de preencher o vazio, e quando interpreta, avisa que é interpretação. O que as pessoas pensavam ou queriam só aparece quando elas mesmas o disseram em público.
>
> Cada capítulo abre com objetivos, fecha com um resumo e traz exercícios com gabarito, e os exemplos de código foram executados. A linha do tempo, o glossário e a lista de fontes ficam reunidos nos apêndices, para consulta rápida.
>
> Neste volume
>
> A História do C#, da Origem ao Presente. Conta o mundo anterior à linguagem (C, C++, Java, Delphi e a disputa com a Sun), o projeto COOL e o C# 1.0, o amadurecimento do C# 2.0 ao 5.0, o Roslyn e o design em aberto, o C# moderno até o C# 15, e as ferramentas, as pessoas e a comparação com Java, Kotlin, TypeScript e Rust.
>
> Para quem é
>
> Para quem programa e quer entender a história por trás das ferramentas que usa, e para quem estuda ou ensina computação e precisa de uma narrativa com fontes. A saga conta a história das linguagens; não ensina a programar.

## Palavras-chave (proposta; as trocas das palavras 2 e 4 estão decididas)

Sete palavras-chave propostas, na ordem sugerida para o painel; o Daniel confere e troca o que quiser:

1. projeto COOL
2. disputa entre linguagens
3. Anders Hejlsberg
4. compilador como serviço
5. recursos por versão
6. design de linguagens
7. evolução da linguagem

Várias passam de três palavras; a página da KDP lida em 20/12/2026 não tem mais essa recomendação, mas diz que palavras soltas e específicas funcionam melhor que frases, e o livro do .NET usou o mesmo critério, e o painel aceitou. **Decidido (20/12/2026):** a segunda palavra-chave deixou de ser "Microsoft e Sun" e passou a "disputa entre linguagens", porque a página da KDP manda evitar marca que o autor não possui, e a quarta, "compilador Roslyn", passou a "compilador como serviço", pelo mesmo motivo (o nome do produto). Ficam "projeto COOL" e "Anders Hejlsberg": o primeiro é o nome de um projeto histórico e o segundo, o de uma pessoa que é assunto do livro, e nenhum é marca a vender; se o painel recusar algum, a troca é livre. Podem ser trocadas depois da publicação.

## Categorias (proposta, a decidir)

O painel mostra os caminhos com a loja principal escolhida; conferir lá. Candidatas, pelos caminhos que o painel mostrou ao livro do .NET na Amazon.com.br:

1. Livros Kindle › Computação, Informática e Mídias Digitais › Ciência da computação
2. Livros Kindle › Computação, Informática e Mídias Digitais › Programação e desenvolvimento de software
3. A escolher no painel, entre os caminhos de linguagens de programação

Podem ser trocadas depois da publicação.

## Direitos, citações e imagens (conferir antes de enviar)

| Item | Situação |
| --- | --- |
| Texto | A `LICENSE` do repositório reserva todos os direitos a Daniel Dantas; a declaração de IA (texto como gerado por IA) está na seção "Decisões do Daniel" |
| Figuras e imagens no miolo | 32 figuras em 18 capítulos (SVG e PNG, em `codigos-fontes/figuras/`, tarefas #159 a #164), desenhadas no repositório, sem fotografia nem imagem de terceiros; declaradas como geradas por IA (seção "Decisões do Daniel") |
| Capa | Gerada de um modelo próprio em SVG (`codigos-fontes/capa/`), sem imagem de terceiros nem logotipo da linguagem ou da plataforma; o `modelo.svg` e o `codigo.svg` do volume [a verificar] não referenciam arquivo externo; o programa mostrado (`maisMais`, `nome`, `C`, `C++`, `C++++`) é original, escrito para a capa |
| Fontes da capa | Source Serif 4, Inter e JetBrains Mono, licença SIL OFL 1.1, que permite o uso comercial; as licenças estão em `codigos-fontes/capa/fontes/` |
| Citações literais | O `conferir-aspas.sh` acusa a segunda citação literal do mesmo capítulo; a leitura de cada citação contra a fonte continua sendo revisão humana |
| Código de exemplo | Escrito para o livro e guardado em `codigos-fontes/codigo/`, com testes; não copia trechos de terceiros |
| Nomes de produtos e empresas | Citados pelo nome, sem uso de marca, logotipo ou aparência de produto oficial |

Ficou sem conferir: o código de exemplo contra licenças de terceiros, trecho a trecho, e a leitura das citações uma a uma contra as fontes; a leitura final do livro cobre as duas.

## Página do autor

O texto da página do autor é um só para os livros do autor: o da seção "Página do autor" do [documento do livro do .NET](https://github.com/danieldantasdev/livro_ciencia-da-computacao_saga-historias-plataformas_historia-do-dotnet_quarto_markdown_kindle-kdp/blob/main/documentacoes/publicacao-kdp.md). A biografia vem dos dados pessoais que o Daniel passou ao livro do .NET e não é repetida aqui; a #28 abre o texto lá e cola no painel o que o Daniel aprovar. Para este livro, muda a parte sobre os livros: em "Por que escrevi este livro", sai o motivo do .NET e entra o do C# (o Daniel escreve ou aprova), e o texto cita os dois livros pelo título, cada um na sua saga. O livro tem o prefácio, e a tarefa #156 acrescenta a seção "Sobre o autor".

## Roteiro de envio no painel da KDP

Passos que cabem ao Daniel, na ordem; a ordem dos campos no painel não foi verificada. Os valores a colar estão nas seções acima; o que depende do painel fica marcado.

**Antes de abrir o painel**

1. Gerar o EPUB final (`cd codigos-fontes && quarto render --to epub`); o `ajustar-epub.sh` roda sozinho, como `post-render`, e o arquivo sai em `codigos-fontes/_book/`; é esse que sobe ao painel, e nunca o de `_book/com-capa/`, que tem o mesmo nome e leva a capa dentro. Se o arquivo vier da release, é o EPUB sem `-com-capa` no nome. O PDF não vai para o painel; o workflow `publicar` o gera e o anexa ao release.
2. Abrir o EPUB no Kindle Previewer (o fluxo está no diagrama [do EPUB ao painel da KDP](diagramas/processos/do-epub-ao-painel-da-kdp.md)) e corrigir os avisos; no livro do .NET, o aviso "Cover not specified" foi o esperado, porque a capa vai à parte, e ainda não se sabe se vale neste livro.
3. Terminar a leitura final do livro. A grafia do nome citado nos agradecimentos foi corrigida na tarefa #216; o EPUB enviado ao painel antes dela tem a grafia antiga e precisa ser enviado de novo, gerado depois do merge da #216.

**No painel (Kindle eBook)**

1. Criar a série (seção "Série"), se ainda não existir. Preencher título, subtítulo, série e volume (conteúdo principal, número 1), autor, idioma, edição, descrição, direitos de publicação, palavras-chave e categorias (seções acima).
2. Declaração de IA: responder conforme a decisão da seção "Decisões do Daniel" (texto, capa e figuras como gerados por IA); a capa conta como imagem.
3. Conteúdo: marcar o DRM (gestão de direitos digitais) conforme a decisão da seção "Decisões do Daniel" (com DRM) e conferir na tela se a escolha pode ser desfeita depois da publicação; enviar o EPUB, que não leva a capa dentro, e a capa `codigos-fontes/capa/volume-a-verificar/capa.jpg` à parte, na etapa de capa; ISBN conforme a decisão da seção "Decisões do Daniel" (sem ISBN, a KDP atribui o ASIN).
4. Prévia: conferir no visualizador do painel.
5. Loja principal, territórios e KDP Select: marcar conforme a seção "Decisões do Daniel", com a loja principal escolhida primeiro, porque o preço das outras lojas parte da principal. Preço (R$ 31,99) e plano de royalties: conforme a seção "Decisões do Daniel".
6. Salvar como rascunho e **não enviar** para revisão: a v1.4.0 termina com o rascunho completo.

**Fechar a versão 1.4.0 (rascunho)**

1. Conferir no painel que o rascunho está completo e que nada foi enviado para revisão.
2. Abrir o PR que fecha a #28 (`Closes #28`). Antes de mesclá-lo, a skill `github-mesclar-pr` fecha a versão na branch com `changelog-versao --fechar v1.4.0 --tema "Rascunho na KDP"`; depois do merge, o workflow `publicar` cria a tag, o release e a milestone fechada.

**Depois da publicação (v1.5.0, tarefa #69)**

1. Conferir a página no ar e anotar o link e o ASIN.
2. Anotar o link e o ASIN no `README.md` e no `CHANGELOG.md`, no mesmo PR que fecha a #69, para não precisar de outro depois do merge.
3. Ao mesclar o PR que fecha a #69, a skill `github-mesclar-pr` fecha a versão com `changelog-versao --fechar v1.5.0 --tema "Publicação em produção"`; depois do merge, o workflow `publicar` cria a tag e o release.

## Decisões do Daniel

O preço e o plano de royalties entram aqui por decisão de 20/12/2026; as notas do painel e o ASIN de um rascunho ficam fora do repositório. Esta tabela diz o que está decidido ou o que falta.

| Decisão | Situação |
| --- | --- |
| Título e subtítulo | Os da capa (`codigos-fontes/capa/volume-a-verificar/dados.env`): "A História do C#" e "da Origem ao Presente"; o Daniel confirma |
| Série | Proposta, a confirmar: "Histórias das Linguagens de Programação", ordenada, este livro como conteúdo principal, com o número [a verificar] |
| Loja principal | **Decidido (20/12/2026): Amazon.com.br**, a mesma do livro do .NET |
| Territórios | **Decidido (20/12/2026): todos os territórios** (direitos mundiais); o preço das outras lojas parte da loja principal e se confere no painel |
| Participação no KDP Select | **Decidido (20/12/2026): participar.** O livro fica exclusivo da Amazon por 90 dias, a cada período de inscrição, e entra no Kindle Unlimited (regra como o livro do .NET a leu, não relida para este livro); a renovação automática e a data de fim da exclusividade se conferem no painel |
| Royalties | **Decidido (20/12/2026): 70%**, como no livro do .NET. O 70% nas vendas a clientes do Brasil exige o KDP Select, que está decidido, e o preço dentro da faixa do plano (no livro do .NET, até R$ 31,99, conferido lá em 18/12/2026); a entrega custa R$ 0,30 por MB (cerca de R$ 1,04 com os 3,46 MB do EPUB convertido, tamanho que o painel mostrou em 20/12/2026) |
| Preço | **Decidido (20/12/2026): R$ 31,99** na Amazon.com.br, o mesmo do livro do .NET, onde esse valor é o teto do plano de 70% e a coluna "Taxa" do painel mostrou 70% em 18/12/2026. Neste livro, conferir a coluna "Taxa" depois de salvar o rascunho; o preço pode ser trocado depois no painel |
| Declaração de IA | **Decidido (20/12/2026): declarar texto, capa e figuras do miolo como gerados por IA**, como no livro do .NET, porque foram criados com uma ferramenta de IA sob a direção do autor (a KDP chama de "gerado por IA" o que uma ferramenta de IA criou, mesmo com edição depois). Traduções: nenhuma. As respostas dadas no painel ficam fora deste arquivo |
| DRM | **Decidido (20/12/2026): com DRM.** Conferir na tela do painel se a escolha pode ser desfeita depois da publicação; essa regra não foi relida e se confere no painel |
| ISBN | **Decidido (20/12/2026): sem ISBN no e-book**; a KDP atribui o ASIN |
| Rascunho na v1.4.0 | A versão do rascunho (tarefa #28) termina com o livro completo no painel, sem enviar para revisão; a publicação em produção é a tarefa #69, na milestone `v1.5.0 · Publicação em produção` |
| Capa no EPUB | **Decidido (tarefa #153), seguindo o livro do .NET:** o EPUB sai sem a capa dentro (sem `epub-cover-image` no `_quarto.yml`), porque a KDP não converteu o EPUB do livro do .NET com a capa e converteu o mesmo arquivo sem ela; a capa é o `capa.jpg` enviado à parte. **Só o EPUB sem capa vai à KDP.** Para ler com a capa, a linha de comando `quarto render --to epub -M epub-cover-image:capa/volume-a-verificar/capa.jpg --output-dir _book/com-capa` (tarefa #206, que trocou o perfil da #204) gera um segundo EPUB com o mesmo nome do primeiro, só em `_book/com-capa/`. Na CI e na release (tarefa #208), a entrada `capa-do-epub` do modelo central gera o mesmo arquivo com `-com-capa` no nome e o anexa à release, ao lado do EPUB da KDP. O EPUB com capa é só para leitura e nunca é enviado ao painel. Neste livro o EPUB sem capa subiu e foi convertido pelo painel no rascunho de 20/12/2026 |
| Capa no PDF | **Decidido (20/12/2026, tarefa #197), seguindo o livro do .NET (tarefa #241, PR 242):** o PDF abre com a capa do volume em página inteira, antes da folha de rosto (`\AtBeginDocument` no `include-in-header` do `_quarto.yml`, com a capa centrada por `tikz` e ajustada pela altura da página sobre o fundo `#1A0F3D`, a parada do meio do degradê da capa de então; desde a tarefa #200 é o fundo liso da capa de código real, ADR003; o `include-before-body` do Quarto a poria depois do `\maketitle`, na página 2). O PDF fica com uma página a mais (427 contra 426) e cerca de 0,3 MB maior (3,8 MB contra 3,5 MB), o texto das 426 páginas do livro e a numeração não mudam, e o EPUB segue sem a capa dentro. Como o A5 é mais largo que a capa, sobram faixas nas laterais, na cor do fundo; a aparência é do Daniel |
| Capa de código real | **Decidido (20/12/2026, tarefa #200), seguindo o livro do .NET (tarefa #245, ADR003):** a capa troca os degraus das versões por um bloco de código sobre fundo índigo liso `#1A0F3D`, com o título no alto, a faixa da saga e o autor no pé; o programa é o `for` que imprime `C`, `C++` e `C++++` (trocadilho com os quatro sinais de mais que formam o sustenido de `C#`), em índigo e lilás, escolhido pelo Daniel entre as variantes de `codigos-fontes/capa/alternativas/` (tarefa #199). O arquivo a enviar na etapa de capa do painel continua sendo `codigos-fontes/capa/volume-a-verificar/capa.jpg` (1600 x 2560 px). A miniatura de 200 x 320 px foi vista; a da loja só aparece no painel, e a versão clara (`b5`) é a troca à mão. A declaração de IA da capa segue na linha "Declaração de IA" |
| Pré-venda e lançamento | **Decidido (22/12/2026): sem pré-venda, o lançamento é direto.** A data está a decidir e depende do fim da leitura final e do prazo de revisão da KDP; o passo a passo está no [plano de lançamento](plano-de-lancamento.md) |

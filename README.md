# A História do C#: da Origem ao Presente

Livro da saga Histórias das Linguagens de Programação, volume [a verificar]: a história completa e detalhada da linguagem C#, da origem às versões atuais, com as decisões de design, o ecossistema, as pessoas e o contexto de mercado.

## Lugar na série

| Nível | Nome |
| --- | --- |
| Categoria | Ciência da Computação |
| Saga | Histórias das Linguagens de Programação |
| Volume | [a verificar] |

Livro em português do Brasil, escrito em Quarto (Markdown) e publicado como e-book Kindle (Amazon KDP). A série tem identidade própria e não reproduz a marca nem a identidade visual de nenhuma editora.


## Status

As partes do livro, na ordem das versões:

| Parte | Capítulos | Versão | Situação |
| --- | --- | --- | --- |
| I. Antes do C# | 1 e 2 | v0.2.0 | escrita |
| II. Nascimento | 3 e 4 | v0.3.0 | escrita |
| III. A linguagem amadurece | 5 a 8 | v0.4.0 | escrita |
| IV. Roslyn e a abertura | 9 a 11 | v0.5.0 | escrita |
| V. C# moderno | 12 a 15 | v0.6.0 | escrita |
| VI. Ao redor da linguagem | 16 a 19 | v0.7.0 | escrita |
| Apêndices | A a D | v0.8.0 | escrita |

As versões depois do texto escrito, até a publicação:

| Versão | Tema | Situação |
| --- | --- | --- |
| v0.9.0 | Revisão geral | lançada |
| v1.0.0 | Testes | lançada |
| v1.1.0 | Diagramas | lançada |
| v1.2.0 | Verificação de links | lançada |
| v1.3.0 | Alinhamento com o .NET | lançada |
| v1.4.0 | Rascunho na KDP | lançada |
| v1.5.0 | Publicação em produção | em andamento |

A v1.4.0 só deixa o livro como rascunho no painel da Amazon KDP, sem publicar; a única publicação de fato é a v1.5.0. Os apêndices são a linha do tempo, os recursos por versão, o glossário e as fontes. A situação "lançada" é a das versões com tag e seção no [CHANGELOG](CHANGELOG.md); "em andamento" é a versão que está em "Agora" no [ROADMAP](ROADMAP.md), onde está o plano completo.

## Fluxo de trabalho

1. Toda mudança começa por uma tarefa (issue) no GitHub Project deste repositório.
2. A branch segue `{tipo}/{resumo}/{número-da-issue}`.
3. Commits no formato `{tipo}({escopo}): mensagem no presente`.
4. O PR leva `Closes #N`.

Detalhes em [CONTRIBUTING.md](CONTRIBUTING.md).

## Documentação do projeto

| Arquivo | Para quê |
| --- | --- |
| [CONTRIBUTING.md](CONTRIBUTING.md) | Como contribuir: tarefa, branch, commit, PR e merge |
| [CODE_OF_CONDUCT.md](CODE_OF_CONDUCT.md) | Código de conduta |
| [SECURITY.md](SECURITY.md) | Como relatar falhas de segurança |
| [SUPPORT.md](SUPPORT.md) | Onde pedir ajuda |
| [GOVERNANCE.md](GOVERNANCE.md) | Como as decisões são tomadas |
| [MAINTAINERS.md](MAINTAINERS.md) | Quem mantém o projeto |
| [ROADMAP.md](ROADMAP.md) | Direção do projeto |
| [CHANGELOG.md](CHANGELOG.md) | Histórico de mudanças por versão |
| [documentacoes/diagramas](documentacoes/diagramas/README.md) | Os diagramas de arquitetura do projeto, em Mermaid |
| [documentacoes/registros-de-decisao-de-arquitetura](documentacoes/registros-de-decisao-de-arquitetura/README.md) | Registros de decisão de arquitetura |
| [documentacoes/sumario.md](documentacoes/sumario.md) | Sumário, objetivos por capítulo, páginas e cronograma |
| [documentacoes/publicacao-kdp.md](documentacoes/publicacao-kdp.md) | Os dados que vão ao painel da Amazon KDP, o roteiro de envio e as decisões que faltam |
| [documentacoes/plano-de-lancamento.md](documentacoes/plano-de-lancamento.md) | O que falta fazer antes, no dia e depois da publicação |
| [documentacoes/plano-das-figuras.md](documentacoes/plano-das-figuras.md) | O que vira figura em cada capítulo, de que tipo, com que fonte e que tabela sai |
| [documentacoes/fontes-a-pesquisar.md](documentacoes/fontes-a-pesquisar.md) | Onde procurar as fontes do livro |
| [documentacoes/glossario.md](documentacoes/glossario.md) | Os termos do projeto, uma palavra por ideia |
| [PADROES.md](PADROES.md) | A régua de qualidade e as regras de código ou de texto |
| [LICENSE](LICENSE) | Licença |

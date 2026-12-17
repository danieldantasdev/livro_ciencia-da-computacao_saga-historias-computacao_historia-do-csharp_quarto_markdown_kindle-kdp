# Histórico de mudanças

Todas as mudanças relevantes deste projeto ficam registradas aqui. O formato segue a ideia do [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/), e as versões seguem o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

Cada versão corresponde a uma milestone `vX.Y.Z · Tema` e a uma release no GitHub. Seções usadas: **Adicionado**, **Alterado**, **Corrigido**, **Removido**, **Obsoleto** e **Segurança**.

## [Não lançado]

### Adicionado

- Capítulo 3 (O projeto COOL): a equipe original de design, o codinome COOL e a escolha do nome C#, e quatro decisões iniciais de design (sistema de tipos unificado, propriedades, eventos e delegados), com linha do tempo, exercícios e gabarito (#7).
- Exemplo de código do capítulo 3 em `codigos-fontes/codigo/cap03-decisoes-iniciais/` e o teste dele em `testes/unitarios/ExemplosDoLivro.Testes/`.
- Sete fontes lidas no `referencias.bib` (quatro entrevistas, o comunicado de 2000, a introdução da especificação e um post de Gunnerson) e quatro termos no glossário.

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


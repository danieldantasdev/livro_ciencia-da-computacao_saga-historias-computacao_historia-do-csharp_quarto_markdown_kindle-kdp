# Histórico de mudanças

Todas as mudanças relevantes deste projeto ficam registradas aqui. O formato segue a ideia do [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/), e as versões seguem o [Versionamento Semântico](https://semver.org/lang/pt-BR/).

Cada versão corresponde a uma milestone `vX.Y.Z · Tema` e a uma release no GitHub. Seções usadas: **Adicionado**, **Alterado**, **Corrigido**, **Removido**, **Obsoleto** e **Segurança**.

## [Não lançado]

## [0.1.0] · Estrutura inicial - 2026-12-14

### Adicionado

- Estrutura inicial do repositório: README, CLAUDE.md, licença, guias de contribuição, conduta, segurança, suporte e governança, modelos de issue e de PR, e proteção local da `main`.
- Título do livro e posição na série (Biblioteca de Computação › Ciência da Computação › Histórias da Computação, volume 1) nos metadados do Quarto e no README.
- Sumário detalhado do livro (19 capítulos em seis partes, mais apêndices), com objetivos de aprendizagem, páginas estimadas e cronograma, em `documentacoes/sumario.md`.
- Lista de fontes a pesquisar, sem citações, em `documentacoes/fontes-a-pesquisar.md`.
- Termos centrais do livro e a grafia adotada no glossário.
- Comandos de compilação, pré-visualização e validação do EPUB no `CLAUDE.md`.
- Workflows do livro na versão 2 do repositório central: o `livro` gera o EPUB e o PDF em cada PR, o `publicar` cria a tag e o release com os dois arquivos depois do merge na `main`, e o `changelog` chama o modelo compartilhado.


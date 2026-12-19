# Milestones e versões dos dois livros

- **Pergunta que responde:** que versões de cada livro da saga já saíram, e quais milestones vêm depois?
- **Tipo:** linha do tempo
- **Assunto:** publicação
- **Descreve:** o `CHANGELOG.md`, o `ROADMAP.md` e as milestones deste repositório (volume 1, *A História do C#*) e do volume 2 (*A História do .NET*) no GitHub
- **Última conferência:** 2026-12-18

```mermaid
timeline
    title Milestones e versões dos dois livros
    section .NET, lançadas
        14 de dezembro de 2026 : v0.1.0 Estrutura inicial : v0.2.0 Parte I
        15 de dezembro de 2026 : v0.3.0 Parte II : v0.4.0 Parte III : v0.5.0 Parte IV : v0.6.0 Parte V
        16 de dezembro de 2026 : v0.7.0 Apêndices : v0.8.0 Revisão geral
        18 de dezembro de 2026 : v0.9.0 Testes : v1.0.0 Diagramas : v1.1.0 Rascunho na KDP
    section .NET, planejadas
        31 de agosto de 2027 : v1.2.0 Verificação de links
        30 de setembro de 2027 : v1.3.0 Publicação em produção
    section C#, lançadas
        14 de dezembro de 2026 : v0.1.0 Estrutura inicial
        17 de dezembro de 2026 : v0.2.0 Parte I : v0.3.0 Parte II : v0.4.0 Parte III : v0.5.0 Parte IV
        18 de dezembro de 2026 : v0.6.0 Parte V : v0.7.0 Parte VI : v0.8.0 Apêndices : v0.9.0 Revisão geral : v1.0.0 Testes : v1.1.0 Diagramas
    section C#, planejadas
        30 de setembro de 2027 : v1.2.0 Rascunho na KDP
        31 de outubro de 2027 : v1.3.0 Verificação de links
        30 de novembro de 2027 : v1.4.0 Publicação em produção
```

**Legenda:** cada coluna é uma data; nas seções "lançadas" é o dia em que o `CHANGELOG.md` fechou a versão e o `publicar.yml` criou a tag, e nas seções "planejadas" é a data de entrega da milestone no GitHub. A versão acompanha a milestone: toda versão lançada tem uma milestone com o mesmo número e o mesmo tema, em cada livro. Os dois livros têm os mesmos nomes na mesma ordem, e até a Parte V os números são iguais; a partir da Parte VI o C# fica um número acima do .NET, porque tem a Parte VI e os apêndices em versões separadas. A versão do rascunho completo no painel da KDP (v1.1.0 no .NET e v1.2.0 no C#) não é livro à venda, e a publicação em produção é a última versão de cada livro (tarefa #188 no .NET e #69 no C#). Fica de fora o calendário do C#, que é o apêndice A do livro, e não este diagrama.

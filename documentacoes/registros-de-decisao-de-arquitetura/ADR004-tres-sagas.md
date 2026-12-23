# ADR004: três sagas em Ciência da Computação

- **Situação:** Aceito
- **Data:** 2026-12-23
- **Tarefa:** #267

## Contexto

A saga Histórias da Computação tinha como volume 1 o livro do C# e como volume 2 o do .NET. O nome e o número prometem o começo da história da computação, que nenhum dos dois conta, e nenhum deles foi publicado.

## Decisão

São três sagas:

1. **Histórias da Computação:** os fundamentos (matemática, lógica, Turing, computador, algoritmos e estruturas de dados).
2. **Histórias das Linguagens de Programação:** as linguagens, em ordem cronológica. O livro do C# é dela.
3. **Histórias das Plataformas e Frameworks:** o livro do .NET é dela.

Os volumes são numerados. Enquanto o número de um livro não é definido, o texto, a capa e o documento de publicação trazem "[a verificar]".

## Consequências

- O número tem de estar definido antes da publicação (tarefa #69): a série da KDP pede um número inteiro.
- O ADR001 e o ADR002 continuam valendo para a identidade visual e o estilo das figuras; o nome de saga que citam é o da época.
- O nome do repositório não muda por esta decisão.
- Na capa, o número do volume passa para a linha do autor, para o nome da saga caber numa linha só; o `modelo.svg` deixa de ser idêntico ao do livro do .NET até ele receber a mesma mudança.
- A pasta da capa passa de `capa/volume-1/` para `capa/volume-a-verificar/`, e muda de novo quando o número for definido.
- "Biblioteca de Computação" deixa de aparecer na capa, nos dados do livro e no repositório: a hierarquia começa em Ciência da Computação.

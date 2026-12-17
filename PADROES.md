# Padrões

As regras que este repositório segue. O agente lê este arquivo antes de mudar algo, e o `revisor-de-codigo` confere o diff contra ele. Uma regra nova entra aqui quando a mesma correção aparece duas vezes (skill `github-fazer-retrospectiva`). Os termos seguem o [glossário](documentacoes/glossario.md).

## Régua de qualidade

| O que | Exigência |
| --- | --- |
| Código ou conteúdo que vai para a `main` | Produção: testado, revisado e coerente com o glossário |
| Protótipo ou experimento | Fica fora da `main`, numa branch própria; a decisão que ele tomou vira tarefa ou ADR, e o resto é apagado |

## Regras

- Todo exemplo de código do livro, em `codigos-fontes/codigo/`, tem teste em `testes/unitarios/ExemplosDoLivro.Testes/`, em xUnit. O teste copia o exemplo para uma pasta temporária, roda o `dotnet` de verdade e confere a saída que o capítulo mostra.
- Quando o capítulo afirma que uma versão da linguagem recusa um recurso, o teste confere o código de erro do compilador (por exemplo, `CS9058` com `LangVersion` 11.0).
- Exemplo em outra linguagem (C, C++), sem projeto .NET, só entra no capítulo depois de compilado e executado à mão, com as versões do compilador no texto. O que não puder ser executado fica de fora, e o exercício pede ao leitor.

## Portas sem volta

Mudanças que não se desfazem com um revert pedem revisão atenta e são marcadas no PR, com o rótulo `revisão: porta sem volta` e a seção "Porta sem volta". Os tipos estão na tabela da skill `github-planejar-qa`; aqui ficam só os exemplos deste repositório (preencher; por exemplo: migração de dados, publicação de uma versão ou de um livro).

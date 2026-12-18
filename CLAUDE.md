# livro_ciencia-da-computacao_saga-historias-computacao_historia-do-csharp_quarto_markdown_kindle-kdp

Biblioteca de Computação › Ciência da Computação › Saga Histórias da Computação, vol. 1: A História do C#: da Origem ao Presente (Quarto, Kindle KDP, pt-BR)

GitHub Project: 20 (Project próprio deste repositório; os comandos do plugin o encontram sozinhos pelo vínculo com o repositório)

As convenções de tarefa, branch, commit e PR vêm do plugin `base@danieldantasdev` (skills `github-criar-tarefa`, `git-criar-branch`, `git-criar-commit` e `github-criar-pr`). Este arquivo guarda só o que é específico deste repositório.

As regras de código ou de texto ficam no [PADROES.md](PADROES.md) e os termos do projeto no [glossário](documentacoes/glossario.md). Ler os dois antes de mudar algo.

## Comandos

Todos os comandos rodam dentro de `codigos-fontes/`, onde fica o `_quarto.yml`. Requer o [Quarto](https://quarto.org/docs/get-started/) (a versão estável mais recente) e, para o PDF, o TinyTeX (`quarto install tinytex`).

```sh
cd codigos-fontes
quarto preview                 # pré-visualiza no navegador, com recarga automática
quarto render --to epub        # gera o EPUB (Kindle) em _book/
quarto render --to pdf         # gera o PDF em _book/
```

Num projeto `book`, cada `quarto render` limpa o `_book/`. Para ter os dois formatos, copie o arquivo de um antes de gerar o outro, como faz o workflow.

**Build automático.** O `.github/workflows/livro.yml` roda em cada PR e chama o workflow reutilizável do repositório central (`modelo-livro-quarto.yml@v2`), que executa `quarto render --to epub` e `quarto render --to pdf` em `codigos-fontes/`, confere que cada formato gerou o seu arquivo e anexa o resultado como artefato. O `.github/workflows/publicar.yml` roda depois do merge na `main`: quando o CHANGELOG tem uma versão fechada sem tag, cria a tag `vX.Y.Z` e o release, fecha a milestone e anexa o EPUB e o PDF.

**Validar o EPUB.** Antes de qualquer upload na Amazon KDP, abra o `.epub` gerado no [Kindle Previewer](https://kdp.amazon.com/pt_BR/help/topic/G202131170) e confira a conversão, o sumário e as figuras em tela pequena. Erros do Previewer viram tarefa com o rótulo `área: publicação-kdp`.

**Termos a evitar.** O `codigos-fontes/scripts/conferir-termos.sh` procura nos capítulos os termos da coluna "Evitar" do glossário (sem blocos de código nem código em linha) e falha se achar algum; o `.github/workflows/livro.yml` o roda em cada PR. Termo com condição entre parênteses fica de fora, e uma palavra comum do português vai em `codigos-fontes/scripts/termos-ignorados.txt`. Um capítulo que ainda não cumpre pode ficar em `codigos-fontes/scripts/capitulos-com-aviso.txt`, onde só avisa. O teste do script é `sh testes/unitarios/conferir-termos/testar.sh`.

**Testes.** Os exemplos de código do livro ficam em `codigos-fontes/codigo/` e os testes deles em `testes/unitarios/ExemplosDoLivro.Testes/` (xUnit). Para rodar: `dotnet test testes/unitarios/ExemplosDoLivro.Testes`. Requer o SDK do .NET 10.

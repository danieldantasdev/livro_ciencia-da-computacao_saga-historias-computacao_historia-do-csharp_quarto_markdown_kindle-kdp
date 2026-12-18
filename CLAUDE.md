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

**Termos a evitar.** O `codigos-fontes/scripts/conferir-termos.sh` procura nos capítulos os termos da coluna "Evitar" do glossário (sem blocos de código nem código em linha) e falha se achar algum; o `.github/workflows/livro.yml` o roda em cada PR, no job `termos` (o teste dele roda no job `testes`). Termo com condição entre parênteses fica de fora, e uma palavra comum do português vai em `codigos-fontes/scripts/termos-ignorados.txt`. Um capítulo que ainda não cumpre pode ficar em `codigos-fontes/scripts/capitulos-com-aviso.txt`, onde só avisa. O teste do script é `sh testes/unitarios/conferir-termos/testar.sh`. O texto em itálico (`*termo*`) não é conferido, porque o termo estrangeiro em itálico é a forma permitida na primeira ocorrência. O script só lê `codigos-fontes/capitulos/`: apêndices e prefácio ficam fora (o apêndice C cita de propósito os termos a evitar), e ele não vê a forma errada que o glossário não lista, como "gerador de código" em vez de "gerador de código-fonte".

Por isso o glossário não traz mais "(solto)" nem, em geral, "(sozinho)" na coluna "Evitar"; as outras condições entre parênteses ("como sinônimo", "sem tradução", o "J++ (sozinho)") seguem com o revisor.

**Aspas e fontes duplicadas.** O `codigos-fontes/scripts/conferir-aspas.sh` acusa, em prosa (fora de código, tabela, título e das seções de exemplos, exercícios e gabarito), a segunda citação literal do capítulo (trecho entre aspas de quatro palavras ou mais, seguido de `[@chave]`, sem contar título de obra ou de página) e a tradução entre aspas posta entre parênteses logo depois de um termo em itálico (tradução entre aspas sem o itálico antes, ou citação que atravessa duas linhas, o script não vê). O `codigos-fontes/scripts/conferir-fontes.sh` acusa a mesma URL em duas chaves do `referencias.bib`; não vê a mesma página com outra grafia da URL (parâmetro de consulta, maiúscula no caminho, redirecionamento) nem confere se a URL abre. Os dois só leem `codigos-fontes/capitulos/`; apêndices e prefácio ficam fora. O de fontes conta o fragmento (`#...`) como parte da URL e ignora o esquema, o `www.` e a barra final. Os dois rodam no job `termos` do `.github/workflows/livro.yml` (os testes deles, no job `testes`), o das aspas respeita a lista `capitulos-com-aviso.txt`, e os testes são `sh testes/unitarios/conferir-aspas/testar.sh` e `sh testes/unitarios/conferir-fontes/testar.sh`.

**Tempo relativo, "só usa recursos" e exercício com código de erro.** O `codigos-fontes/scripts/conferir-versoes.sh` acusa nos capítulos três deslizes: uma frase com "hoje", "atualmente", "atual", "recente" ou "até pouco tempo" e sem um ano de quatro dígitos (a citação `[@chave]` não conta, e "atual" depois de um termo de código, como "a compilação atual", fica de fora); as variantes de "só usa recursos do C# X"; e, nas seções Exercícios e Gabarito, código de erro `CS` e quatro dígitos, "teste automatizado" e `LangVersion` (este só passa no exercício que manda o leitor mudá-lo). Roda no job `termos` do `.github/workflows/livro.yml` (o teste dele, no job `testes`), respeita a lista `capitulos-com-aviso.txt`, e o teste é `sh testes/unitarios/conferir-versoes/testar.sh`. O tempo relativo vale em prosa, título e tabela. Só lê `codigos-fontes/capitulos/`: apêndices e prefácio ficam fora. A frase que atravessa duas linhas é vista em partes, e a data de outra frase não vale para a palavra. A data da frase tem de ser a da leitura, o que o script não confere.

**Testes.** Os exemplos de código do livro ficam em `codigos-fontes/codigo/` e os testes deles em `testes/integracoes/ExemplosDoLivro.Testes/` (xUnit); são testes de integração, porque rodam o `dotnet` de verdade, usam o NuGet e, no capítulo 11, sobem um servidor. Para rodar: `dotnet test testes/integracoes/ExemplosDoLivro.Testes`. Requer o SDK do .NET 10. Os exemplos do capítulo 18 em Java, Kotlin, TypeScript e Rust rodam em contêineres do Docker, pelo `ExecutorDeContainers.cs`, e por isso esses testes também exigem o Docker (as imagens são `eclipse-temurin:25-jdk`, `node:26` e `rust:1.100.1`, e a do Kotlin é construída pelo `Dockerfile` do exemplo).

Os três tipos de teste rodam em cada PR pelo job `testes` do `.github/workflows/livro.yml`, que chama o `modelo-testes-livro.yml` do repositório central: os unitários (os `testar.sh` de `testes/unitarios/`, que testam os scripts de conferência), os de integração (`testes/integracoes/`, com o SDK do .NET 10) e os de arquitetura (regras do repositório central, que não ficam copiadas aqui). O job `termos` continua ao lado, porque roda os scripts de conferência nos capítulos e no `referencias.bib`, que o modelo central não conhece. Para rodar tudo na máquina local, de um clone do repositório central: `sh <clone-do-central>/codigos-fontes/testes-de-livro/executar-todos.sh .`. O auxiliar `ExecutorDeExemplos.cs` segue o do volume 2: copia as subpastas do exemplo (sem `bin/` e `obj/`), desliga o servidor e o reúso de nós do MSBuild, para o processo não segurar o pipe de saída, e roda o `dotnet` com a cultura `pt_BR` (vírgula decimal, igual na máquina local e no CI). Neste livro o auxiliar também fixa o idioma das mensagens do compilador em inglês (`DOTNET_CLI_UI_LANGUAGE`, `VSLANG` e `PreferredUILang`), porque os testes conferem o texto em inglês das mensagens de recusa.

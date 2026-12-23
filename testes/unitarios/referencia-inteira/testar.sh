#!/bin/sh
# Testa codigos-fontes/templates/referencia-inteira.lua com árvores do Pandoc, como o Quarto as entrega ao filtro.
# Uso, a partir da raiz do repositório: sh testes/unitarios/referencia-inteira/testar.sh (precisa do pandoc ou do quarto).
# Sem nenhum dos dois o teste é pulado, porque o job de unitários do modelo central não os tem; o job `termos` do livro.yml
# instala o Quarto e o roda com EXIGIR_PANDOC=1, e aí a falta deles reprova.

filtro=codigos-fontes/templates/referencia-inteira.lua
if command -v pandoc >/dev/null 2>&1; then p() { pandoc "$@"; }
elif command -v quarto >/dev/null 2>&1; then p() { quarto pandoc "$@"; }
elif [ -n "$EXIGIR_PANDOC" ]; then echo "FALHOU: sem pandoc nem quarto para testar o filtro"; exit 1
else echo "pulado: sem pandoc nem quarto para testar o filtro"; exit 0; fi
falhas=0

caso() { # descrição, formato de saída, trecho esperado, árvore de um parágrafo
  saida=$(printf '[ Para [ %s ] ]\n' "$4" | p -f native -t "$2" --wrap=none --lua-filter="$filtro" 2>&1)
  case "$saida" in
    *"$3"*) echo "ok: $1" ;;
    *) echo "FALHOU: $1 (saída: $saida)"; falhas=$((falhas + 1)) ;;
  esac
}
elo() { printf 'Link ( "" , [ "quarto-xref" ] , [] ) [ Str "%s" ] ( "#%s" , "" )' "$1" "$2"; }
ref() { printf 'RawInline (Format "latex") "\\\\ref{%s}"' "$1"; }

caso "EPUB: capítulo e número num link só" plain 'capítulo' "Str \"capítulo\" , Space , $(elo 3 sec-a)"
saida=$(printf '[ Para [ Str "(Capítulo" , Space , %s ] ]\n' "$(elo 3 sec-a)" | p -f native -t html --wrap=none --lua-filter="$filtro")
case "$saida" in *'(<a href="#sec-a"'*'>Capítulo 3</a>'*) echo "ok: EPUB junta e deixa o parêntese fora" ;; *) echo "FALHOU: parêntese ($saida)"; falhas=$((falhas + 1)) ;; esac
caso "EPUB: apêndice com letra" html '>apêndice B</a>' "Str \"apêndice\" , Space , $(elo B apx-b)"
caso "EPUB: plural continua só com o número" html 'capítulos <a href="#sec-a" class="quarto-xref">2</a>' "Str \"capítulos\" , Space , $(elo 2 sec-a)"
caso "EPUB: outra palavra não entra" html 'item <a href="#sec-a" class="quarto-xref">2</a>' "Str \"item\" , Space , $(elo 2 sec-a)"
caso "PDF: capítulo entra no hyperref" latex '\hyperref[sec-a]{capítulo~\ref*{sec-a}}' "Str \"capítulo\" , Space , $(ref sec-a)"
caso "PDF: Tabela com espaço não separável" latex '\hyperref[tbl-x]{Tabela~\ref*{tbl-x}}' "Str \"Tabela\" , Str \"\\160\" , $(ref tbl-x)"
caso "PDF: plural continua só com o número" latex 'capítulos \ref{sec-a}' "Str \"capítulos\" , Space , $(ref sec-a)"

caso "quebra de linha entre a palavra e o número" latex '\hyperref[sec-a]{capítulo~\ref*{sec-a}}' "Str \"capítulo\" , SoftBreak , $(ref sec-a)"
caso "EPUB: número de apêndice com ponto (A.1)" html '>tabela A.1</a>' "Str \"tabela\" , Space , $(elo A.1 tbl-a)"
caso "EPUB: link que já traz a palavra não a repete" html 'capítulo <a href="#sec-a" class="quarto-xref">Capítulo 3</a>' "Str \"capítulo\" , Space , $(elo 'Capítulo 3' sec-a)"
caso "PDF: comando em formato tex" latex '\hyperref[sec-a]{seção~\ref*{sec-a}}' "Str \"seção\" , Space , RawInline (Format \"tex\") \"\\\\ref{sec-a}\""

titulo() { # formato, trecho esperado, descrição
  saida=$(printf '[ Header 2 ( "t" , [] , [] ) [ Str "Tabela" , Space , %s ] ]\n' "$2" | p -f native -t "$1" --wrap=none --lua-filter="$filtro" 2>&1)
  case "$saida" in *"$3"*) echo "ok: $4" ;; *) echo "FALHOU: $4 (saída: $saida)"; falhas=$((falhas + 1)) ;; esac
}
titulo latex "$(ref tbl-x)" 'Tabela \ref{tbl-x}' "PDF: título fica como está"
titulo html "$(elo 2 tbl-x)" '>Tabela 2</a>' "EPUB: título junta"

# Entrada vazia: parágrafo sem texto passa sem erro.
if printf '[ Para [] ]\n' | p -f native -t html --lua-filter="$filtro" >/dev/null 2>&1; then echo "ok: parágrafo vazio"; else echo "FALHOU: parágrafo vazio"; falhas=$((falhas + 1)); fi

[ "$falhas" -eq 0 ] && echo "todos os testes passaram" || { echo "$falhas falha(s)"; exit 1; }

#!/bin/sh
# Testa codigos-fontes/scripts/conferir-aspas.sh com capítulos de exemplo.
# Uso, a partir da raiz do repositório: sh testes/unitarios/conferir-aspas/testar.sh

script=codigos-fontes/scripts/conferir-aspas.sh
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
falhas=0

verificar() { # descrição, status esperado, status obtido
  if [ "$2" = "$3" ]; then echo "ok: $1"; else echo "FALHOU: $1 (esperado $2, obtido $3)"; falhas=$((falhas + 1)); fi
}
contem() { # descrição, saída, trecho
  case "$2" in *"$3"*) echo "ok: $1" ;; *) echo "FALHOU: $1"; falhas=$((falhas + 1)) ;; esac
}

mkdir "$tmp/cap"
: >"$tmp/vazio.txt"

# Uma citação literal com chave é permitida; título, termo mencionado, tabela, código e exercício também.
printf '%s\n' '# Capítulo' \
  'O autor diz "the notes are not minutes at all" [@chave].' \
  'A página "What is new in C#" [@outra] descreve o recurso.' \
  'O menu "ir para a definição" aparece.' \
  '| coluna |' '| "uma frase com muitas palavras" [@x] |' \
  '`"código com muitas palavras" [@x]`' \
  '## Exercícios' \
  '1. Explique "uma frase discutida com muitas palavras" [@y].' >"$tmp/cap/01.qmd"
sh "$script" "$tmp/cap" "$tmp/vazio.txt" >/dev/null; status=$?
verificar "uma citação literal e os usos permitidos passam" 0 "$status"

# Aspas curvas, título longo e trecho curto.
printf '%s\n' '# Capítulo' \
  'Dizem “the notes are not minutes at all” [@chave].' \
  'A série "The Design and Evolution of the C# Language Today" [@outra] existe.' \
  'A frase "muito curta aqui" [@x] não conta.' >"$tmp/cap/04.qmd"
saida=$(sh "$script" "$tmp/cap" "$tmp/vazio.txt"); status=$?
verificar "uma citação curva, um título longo e um trecho curto passam" 0 "$status"
printf '%s\n' '# Capítulo' \
  'Dizem “the notes are not minutes at all” [@chave].' \
  'E também “another quote with enough words” [@chave2].' >"$tmp/cap/04.qmd"
saida=$(sh "$script" "$tmp/cap" "$tmp/vazio.txt"); status=$?
verificar "segunda citação com aspas curvas falha" 1 "$status"
contem "aponta a citação curva" "$saida" '04.qmd:3: segunda citação literal'
rm "$tmp/cap/04.qmd"

# A segunda citação literal é achado.
printf '%s\n' '# Capítulo' \
  'O autor diz "the notes are not minutes at all" [@chave].' \
  'E também "another quote with enough words" [@chave2].' >"$tmp/cap/02.qmd"
saida=$(sh "$script" "$tmp/cap" "$tmp/vazio.txt"); status=$?
verificar "segunda citação literal falha" 1 "$status"
contem "aponta o arquivo e a linha da segunda citação" "$saida" '02.qmd:3: segunda citação literal'
case "$saida" in *01.qmd*) echo "FALHOU: não acusa o capítulo com uma citação"; falhas=$((falhas + 1)) ;; *) echo "ok: não acusa o capítulo com uma citação" ;; esac

# Tradução entre aspas, logo depois do termo em itálico, é achado.
rm "$tmp/cap/02.qmd"
printf '%s\n' '# Capítulo' 'O termo *collection expression* ("expressão de coleção") fica errado.' >"$tmp/cap/03.qmd"
saida=$(sh "$script" "$tmp/cap" "$tmp/vazio.txt"); status=$?
verificar "tradução entre aspas falha" 1 "$status"
contem "aponta a tradução entre aspas" "$saida" '03.qmd:2: tradução entre aspas'

# Capítulo da lista com aviso só avisa.
echo "03.qmd" >"$tmp/avisos.txt"
saida=$(sh "$script" "$tmp/cap" "$tmp/avisos.txt"); status=$?
verificar "capítulo da lista com aviso não falha" 0 "$status"
contem "marca o achado como aviso" "$saida" "[aviso]"

[ "$falhas" -eq 0 ] && echo "todos os testes passaram" || { echo "$falhas falha(s)"; exit 1; }

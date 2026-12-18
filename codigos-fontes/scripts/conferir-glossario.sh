#!/bin/sh
# Confere que o apêndice C traz os mesmos termos do glossário de trabalho e a contagem certa no resumo.
# Uso: conferir-glossario.sh [glossário] [apêndice-c]
# Quatro achados, que falham (status 1):
#  - termo no documentacoes/glossario.md que falta no apêndice C;
#  - termo no apêndice C que não está no glossário;
#  - o número de "São N termos" no resumo do apêndice diferente da quantidade de verbetes;
#  - o resumo do apêndice sem a linha "- São N termos".
# O termo é a primeira coluna da tabela do glossário e o texto em negrito de cada verbete do apêndice; a
# comparação ignora asteriscos, sublinhados, crases e maiúsculas. Só confere o nome do termo: a definição do
# apêndice é escrita para quem lê e pode diferir da coluna "O que é" do glossário de trabalho. Termo com " | " no nome
# e letra acentuada em maiúscula (o tr só trata ASCII) não são tratados, e o glossário não tem nenhum.

glossario=${1:-documentacoes/glossario.md}
apendice=${2:-codigos-fontes/apendices/c-glossario.qmd}
[ -f "$glossario" ] || { echo "glossário não encontrado: $glossario" >&2; exit 2; }
[ -f "$apendice" ] || { echo "apêndice não encontrado: $apendice" >&2; exit 2; }

tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
normalizar() { tr -d '*_`' | tr 'A-Z' 'a-z' | sed 's/^ *//; s/ *$//'; }

awk -F' [|] ' '/^\| / && !/^\| ---/ && !/^\| Termo \|/ { t = $1; sub(/^\| /, "", t); print t }' "$glossario" | normalizar | sort >"$tmp/glossario.txt"
sed -n 's/^\*\*\(.*\)\*\*$/\1/p' "$apendice" | normalizar | sort >"$tmp/apendice.txt"

status=0
faltam=$(comm -23 "$tmp/glossario.txt" "$tmp/apendice.txt")
sobram=$(comm -13 "$tmp/glossario.txt" "$tmp/apendice.txt")
if [ -n "$faltam" ]; then printf '%s\n' "$faltam" | sed 's/^/termo do glossário que falta no apêndice C: /'; status=1; fi
if [ -n "$sobram" ]; then printf '%s\n' "$sobram" | sed 's/^/termo do apêndice C que não está no glossário: /'; status=1; fi

total=$(wc -l <"$tmp/apendice.txt" | tr -d ' ')
declarado=$(sed -n 's/^- São \([0-9][0-9]*\) termos.*/\1/p' "$apendice")
if [ -z "$declarado" ]; then
  echo "o resumo do apêndice C não traz a linha \"- São N termos\""
  status=1
elif [ "$declarado" != "$total" ]; then
  echo "o resumo do apêndice C diz $declarado termos, e há $total verbetes"
  status=1
fi
exit $status

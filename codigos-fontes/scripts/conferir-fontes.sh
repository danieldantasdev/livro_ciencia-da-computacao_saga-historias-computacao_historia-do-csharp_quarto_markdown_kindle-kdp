#!/bin/sh
# Acusa a mesma URL em duas chaves do referencias.bib: a fonte é uma só e leva uma chave só.
# Uso: conferir-fontes.sh [referencias.bib]
# Compara a URL sem o esquema (http ou https), sem "www." e sem a barra final; maiúsculas e minúsculas contam.
# Duplicata falha (status 1). O fragmento (#...) conta, porque aponta outra parte da página.

bib=${1:-codigos-fontes/referencias.bib}
[ -f "$bib" ] || { echo "bibliografia não encontrada: $bib" >&2; exit 2; }

duplicadas=$(awk '
  /^@[A-Za-z]+\{/ { chave = $0; sub(/^@[A-Za-z]+\{/, "", chave); sub(/,.*/, "", chave); next }
  /^[ \t]*url[ \t]*=/ {
    u = $0; sub(/^[^{]*\{/, "", u); sub(/\}.*$/, "", u)
    sub(/^https?:\/\//, "", u); sub(/^www\./, "", u); sub(/\/+$/, "", u)
    if (u in dono) print u ": " dono[u] " e " chave; else dono[u] = chave
  }
' "$bib")

if [ -n "$duplicadas" ]; then
  echo "$duplicadas" | sed 's/^/URL repetida em duas chaves: /'
  exit 1
fi
exit 0

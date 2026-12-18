#!/bin/sh
# Confere o referencias.bib: a fonte é uma só e leva uma chave só, e toda entrada diz quem a escreveu e quando foi lida.
# Uso: conferir-fontes.sh [referencias.bib]
# Três achados, que falham (status 1):
#  - a mesma URL em duas chaves (compara a URL sem o esquema, sem "www." e sem a barra final; maiúsculas e
#    minúsculas contam; o fragmento #... conta, porque aponta outra parte da página);
#  - entrada sem autor nem organização (campo author, editor ou organization; a fonte sem autor na página leva só
#    a organização, e a ressalva vai no texto e no campo note);
#  - entrada @online sem data de acesso (campo urldate).
# Vê os campos em qualquer posição da linha e ignora linha de comentário (%), @comment, @string e @preamble. Campo vazio
# conta como ausente. Não vê o campo com o valor numa linha à parte do nome nem o nome do campo dentro de um note de
# várias linhas. A organização vale como autor sem o script saber se é o autor ou só o nome do site.
# Não confere se a URL abre, se a data de acesso tem o formato AAAA-MM-DD nem se o autor é o da página.

bib=${1:-codigos-fontes/referencias.bib}
[ -f "$bib" ] || { echo "bibliografia não encontrada: $bib" >&2; exit 2; }

achados=$(awk '
  function fechar() {
    if (chave == "") return
    if (!autor) print "entrada sem autor nem organização (author, editor ou organization): " chave
    if (tipo == "online" && !data) print "entrada online sem data de acesso (urldate): " chave
  }
  # Campo com valor não vazio, em qualquer posição da linha: nome, "=", abre chave ou aspas e ao menos um caractere.
  function campo(linha, nome) {
    return match(linha, "(^|[ \t,{])" nome "[ \t]*=[ \t]*[{\"]+[ \t]*[^ \t{}\"]")
  }
  /^@[A-Za-z]+[ \t]*\{/ {
    fechar()
    tipo = tolower($0); sub(/^@/, "", tipo); sub(/[ \t]*\{.*/, "", tipo)
    if (tipo == "comment" || tipo == "string" || tipo == "preamble") { chave = ""; next }
    chave = $0; sub(/^@[A-Za-z]+[ \t]*\{[ \t]*/, "", chave); sub(/[ \t]*,.*/, "", chave)
    autor = 0; data = 0
  }
  chave == "" { next }
  /^[ \t]*%/ { next }
  {
    if (campo($0, "author") || campo($0, "editor") || campo($0, "organization")) autor = 1
    if (campo($0, "urldate")) data = 1
    if (match($0, /(^|[ \t,{])url[ \t]*=[ \t]*\{[^}]*\}/)) {
      u = substr($0, RSTART, RLENGTH); sub(/^[^{]*\{/, "", u); sub(/\}$/, "", u)
      sub(/^https?:\/\//, "", u); sub(/^www\./, "", u); sub(/\/+$/, "", u)
      if (u in dono) print "URL repetida em duas chaves, " u ": " dono[u] " e " chave; else dono[u] = chave
    }
  }
  END { fechar() }
' "$bib")

if [ -n "$achados" ]; then
  printf '%s\n' "$achados"
  exit 1
fi
exit 0

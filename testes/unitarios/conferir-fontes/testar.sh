#!/bin/sh
# Testa codigos-fontes/scripts/conferir-fontes.sh com bibliografias de exemplo.
# Uso, a partir da raiz do repositório: sh testes/unitarios/conferir-fontes/testar.sh

script=codigos-fontes/scripts/conferir-fontes.sh
tmp=$(mktemp -d)
trap 'rm -rf "$tmp"' EXIT
falhas=0

verificar() { # descrição, status esperado, status obtido
  if [ "$2" = "$3" ]; then echo "ok: $1"; else echo "FALHOU: $1 (esperado $2, obtido $3)"; falhas=$((falhas + 1)); fi
}
contem() { # descrição, saída, trecho
  case "$2" in *"$3"*) echo "ok: $1" ;; *) echo "FALHOU: $1"; falhas=$((falhas + 1)) ;; esac
}

cat >"$tmp/boa.bib" <<'BIB'
@online{a,
  title = {Primeira},
  url   = {https://exemplo.org/pagina-um},
}
@online{b,
  title = {Segunda},
  url   = {https://exemplo.org/pagina-dois},
}
@online{c,
  title = {Terceira, com fragmento},
  url   = {https://exemplo.org/pagina-um#secao},
}
BIB
sh "$script" "$tmp/boa.bib" >/dev/null; status=$?
verificar "URLs diferentes, ainda que com fragmento, passam" 0 "$status"

cat >"$tmp/repetida.bib" <<'BIB'
@online{a,
  url   = {https://exemplo.org/pagina-um},
}
@online{b,
  url   = {http://www.exemplo.org/pagina-um/},
}
BIB
saida=$(sh "$script" "$tmp/repetida.bib"); status=$?
verificar "mesma URL em duas chaves falha" 1 "$status"
contem "nomeia as duas chaves" "$saida" "a e b"

cat >"$tmp/tres.bib" <<'BIB'
@online{a,
  url={https://exemplo.org/x}
}
@online{b,
  url={https://exemplo.org/x},
}
@online{c,
  url = {https://exemplo.org/x},
}
BIB
saida=$(sh "$script" "$tmp/tres.bib"); status=$?
verificar "mesma URL idêntica em três chaves falha" 1 "$status"
contem "acusa a segunda chave" "$saida" "a e b"
contem "acusa a terceira chave" "$saida" "a e c"

sh "$script" "$tmp/nao-existe.bib" >/dev/null 2>&1; status=$?
verificar "bibliografia ausente dá status 2" 2 "$status"

[ "$falhas" -eq 0 ] && echo "todos os testes passaram" || { echo "$falhas falha(s)"; exit 1; }

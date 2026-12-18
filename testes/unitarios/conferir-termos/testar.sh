#!/bin/sh
# Testa codigos-fontes/scripts/conferir-termos.sh com um glossário e capítulos de exemplo.
# Uso, a partir da raiz do repositório: sh testes/unitarios/conferir-termos/testar.sh

script=codigos-fontes/scripts/conferir-termos.sh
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
cat >"$tmp/glossario.md" <<'GLO'
| Termo | O que é | Evitar |
| --- | --- | --- |
| expressão lambda | Função anônima | lambdas, extension method |
| restrição | Condição de tipo | limite |
| tupla | Agrupamento | tuple (sozinho) |
GLO
printf '%s\n' '# Capítulo' 'Usamos lambdas aqui.' >"$tmp/cap/01.qmd"
printf '%s\n' '# Capítulo' 'Usamos expressões lambda.' '`lambdas` em código em linha.' '```' 'lambdas em bloco' '```' 'O extension methods não casa.' 'Um tuple sozinho fica de fora.' >"$tmp/cap/02.qmd"
: >"$tmp/vazio.txt"

saida=$(sh "$script" "$tmp/glossario.md" "$tmp/cap" "$tmp/vazio.txt" "$tmp/vazio.txt"); status=$?
verificar "termo proibido em capítulo falha" 1 "$status"
contem "aponta o arquivo e a linha" "$saida" '01.qmd:2: termo a evitar "lambdas" [erro]'
case "$saida" in *02.qmd*) echo "FALHOU: ignora código, palavra parcial e termo com condição"; falhas=$((falhas + 1)) ;; *) echo "ok: ignora código, palavra parcial e termo com condição" ;; esac

echo "01.qmd" >"$tmp/avisos.txt"
saida=$(sh "$script" "$tmp/glossario.md" "$tmp/cap" "$tmp/avisos.txt" "$tmp/vazio.txt"); status=$?
verificar "capítulo da lista com aviso não falha" 0 "$status"
contem "marca o achado como aviso" "$saida" "[aviso]"

echo "limite" >"$tmp/ignorados.txt"
printf '%s\n' 'O limite aparece.' >"$tmp/cap/03.qmd"; rm "$tmp/cap/01.qmd"
sh "$script" "$tmp/glossario.md" "$tmp/cap" "$tmp/vazio.txt" "$tmp/vazio.txt" >/dev/null; status=$?
verificar "termo comum fora da lista de ignorados falha" 1 "$status"
sh "$script" "$tmp/glossario.md" "$tmp/cap" "$tmp/vazio.txt" "$tmp/ignorados.txt" >/dev/null; status=$?
verificar "termo da lista de ignorados passa" 0 "$status"

sh "$script" "$tmp/nao-existe.md" "$tmp/cap" >/dev/null 2>&1; status=$?
verificar "glossário ausente dá status 2" 2 "$status"

# Termo estrangeiro em itálico é a forma permitida; o mesmo termo solto é achado.
cat >"$tmp/glossario-italico.md" <<'GLO'
| Termo | O que é | Evitar |
| --- | --- | --- |
| união | Tipo de valor de um entre vários tipos | union type, discriminated union |
GLO
mkdir "$tmp/cap-italico"
printf '%s\n' '# Capítulo' 'A união (*union type*) vem em itálico.' 'Aqui o union type aparece solto.' >"$tmp/cap-italico/01.qmd"
saida=$(sh "$script" "$tmp/glossario-italico.md" "$tmp/cap-italico" "$tmp/vazio.txt" "$tmp/vazio.txt"); status=$?
verificar "termo solto falha mesmo com o termo em itálico em outra linha" 1 "$status"
contem "aponta só a linha do termo solto" "$saida" '01.qmd:3: termo a evitar "union type" [erro]'
case "$saida" in *01.qmd:2:*) echo "FALHOU: ignora o termo em itálico"; falhas=$((falhas + 1)) ;; *) echo "ok: ignora o termo em itálico" ;; esac

# Negrito não apaga o termo, e asterisco de lista ou de multiplicação não abre itálico.
mkdir "$tmp/cap-negrito"
printf '%s\n' '# Capítulo' '**union type**' '* item union type *x*' '2 * 3 * 4 union type' >"$tmp/cap-negrito/01.qmd"
saida=$(sh "$script" "$tmp/glossario-italico.md" "$tmp/cap-negrito" "$tmp/vazio.txt" "$tmp/vazio.txt"); status=$?
verificar "termo em negrito, em item de lista ou perto de multiplicação falha" 1 "$status"
contem "aponta o negrito" "$saida" '01.qmd:2: termo a evitar "union type"'
contem "aponta o item de lista" "$saida" '01.qmd:3: termo a evitar "union type"'
contem "aponta a multiplicação" "$saida" '01.qmd:4: termo a evitar "union type"'

[ "$falhas" -eq 0 ] && echo "todos os testes passaram" || { echo "$falhas falha(s)"; exit 1; }

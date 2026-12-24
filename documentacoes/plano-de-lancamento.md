# Plano de lançamento

O que falta fazer antes, no dia e depois da publicação. Cada item diz quem faz e de que decisão depende. As decisões da publicação (metadados, preço, DRM) ficam no [publicacao-kdp.md](publicacao-kdp.md), que também diz o que nunca se escreve neste repositório. O que depende de recurso da KDP ou da Amazon é conferido na fonte antes, porque muda.

Decidido em 22/12/2026: não há pré-venda, o lançamento é direto, e este livro sai antes do livro do .NET. A data do anúncio está a decidir.

## Antes de enviar o livro

| Passo | Quem | Depende de |
| --- | --- | --- |
| Definir o número do volume e trocar a marca no livro e na capa | autor | #269 |
| Leitura final do livro, também no Kindle Previewer | autor | #69 |
| Preencher o painel com os textos do [publicacao-kdp.md](publicacao-kdp.md) | autor | #269; título e subtítulo, série e categorias a confirmar |
| Marcar a declaração de IA, o KDP Select e o DRM no painel | autor | decididos em 20/12/2026: declarar texto, capa e figuras como gerados por IA, participar do KDP Select e usar DRM |
| Conferir a prévia no painel e enviar para revisão | autor | livro lido e prévia sem erro |

A KDP revisa o livro antes de publicar: conferir no painel o prazo informado e não marcar data de divulgação antes da publicação.

## No dia da publicação

1. Abrir a página do livro na loja e conferir título, subtítulo, capa, descrição, preço e categorias com o [publicacao-kdp.md](publicacao-kdp.md).
2. Baixar a amostra pelo aplicativo Kindle e olhar a capa em tela pequena.
3. Anotar o link da página no `README.md` e no `CHANGELOG.md`, sem o ASIN.
4. Fechar a versão da milestone no último PR dela (skill `github-mesclar-pr`), o que dispara a tag e o release com o EPUB e o PDF.
5. Começar a divulgação.

## Divulgação

- **Mensagem única:** a decidir. Nada de afirmação que o livro não sustente.
- **Canais:** a decidir.
- **Publicações:** a decidir (a do lançamento e as seguintes, cada uma com a fonte que o capítulo usa).
- **Anúncio pago:** a decidir (se haverá; havendo, o teto de gasto, a plataforma e como se mede se compensa).
- **Promoção e preço de lançamento:** a decidir.

## Página do autor e avisos aos leitores

- **Página do autor:** o texto é um só para os livros do autor (seção "Página do autor" do [publicacao-kdp.md](publicacao-kdp.md)). A parte sobre este livro e o modo de ligar a página ao livro estão a decidir.
- **Outros livros do autor:** a decidir onde pôr o link entre este livro e o do .NET quando os dois estiverem à venda.
- **Atualizações:** o livro vai até o C# 15. Se haverá nova edição, a decidir.

## Depois do lançamento

- Olhar o painel e as avaliações nas primeiras semanas; erro apontado por leitor vira tarefa com o rótulo `origem: leitor`.
- Rodar a retrospectiva da milestone (skill `github-fazer-retrospectiva`).
- Trocar palavras-chave e categorias se a busca mostrar que não funcionam.

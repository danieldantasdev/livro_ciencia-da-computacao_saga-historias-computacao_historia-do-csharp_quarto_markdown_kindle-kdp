-- Faz a palavra e o número da referência cruzada ("capítulo 3") virarem um link só, no EPUB e no PDF.
-- Roda depois do Quarto (`at: post-quarto` no _quarto.yml), quando a referência já é um Link (EPUB) ou um \ref (PDF).
-- No PDF, título fica como está: o marcador descarta o LaTeX, e a palavra sumiria junto com o número.
-- Só o singular: na lista ("capítulos 2 e 3"), cada número continua sendo o seu próprio link.

local NBSP = "\194\160"
local PALAVRAS = {
  ["capítulo"] = true, ["apêndice"] = true, ["seção"] = true, ["tabela"] = true, ["figura"] = true,
}

local function palavra(texto)
  -- separa a pontuação que vem colada antes, como em "(capítulo"
  local antes, p = texto:match("^([%(%[\"']*)(.-)$")
  if p == "" then return nil end
  if PALAVRAS[p:sub(1, 1):lower() .. p:sub(2)] then return antes, p end
  return nil
end

local function espaco(e)
  return e and (e.t == "Space" or e.t == "SoftBreak" or (e.t == "Str" and e.text == NBSP))
end

-- devolve o identificador quando o elemento é uma referência cruzada só com o número
local function alvo(e)
  if not e then return nil end
  if e.t == "Link" and e.classes:includes("quarto-xref") then
    local t = pandoc.utils.stringify(e.content)
    if t:match("^%d") or t:match("^%u$") or t:match("^%u%.") then return e.target end
  end
  if e.t == "RawInline" and (e.format == "latex" or e.format == "tex") then
    return e.text:match("^\\ref{([%w%-_:.]+)}$")
  end
  return nil
end

local function juntar(inlines)
  local saida = pandoc.List()
  local i, mudou = 1, false
  while i <= #inlines do
    local e, antes, p = inlines[i], nil, nil
    if e.t == "Str" then antes, p = palavra(e.text) end
    local ref = p and espaco(inlines[i + 1]) and alvo(inlines[i + 2])
    if ref then
      mudou = true
      if antes ~= "" then saida:insert(pandoc.Str(antes)) end
      local r = inlines[i + 2]
      if r.t == "Link" then
        r.content = pandoc.List({ pandoc.Str(p), pandoc.Str(NBSP) }) .. r.content
        saida:insert(r)
      else
        saida:insert(pandoc.RawInline("latex", "\\hyperref[" .. ref .. "]{" .. p .. "~\\ref*{" .. ref .. "}}"))
      end
      i = i + 3
    else
      saida:insert(e)
      i = i + 1
    end
  end
  if mudou then return saida end
end

local function titulo(h)
  if FORMAT:match("latex") then return h, false end
end

return { { traverse = "topdown", Header = titulo, Inlines = juntar } }

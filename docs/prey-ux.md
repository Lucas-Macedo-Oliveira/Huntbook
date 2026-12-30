# Prey: os slots dentro da gaveta (redesenho)

Escopo: só o conteúdo de `#preyBody`, dentro da gaveta da Nova hunt (600 px, padding 20 → **560 px úteis**). Cabeçalho (`Prey · {char}`, selo `● Alterado`, `Voltar ao de dd/mm`) e rodapé (`Fechar`) **ficam como estão**. Os dados não mudam: `{creature, bonus, stars}`, bonus ∈ `Damage Boost | Damage Reduction | Bonus XP | Improved Loot`, stars 1–10 (padrão 10), até 3 slots. Nenhum número do jogo (% por estrela) aparece na tela.

---

## 1. Diagnóstico: por que está feio

1. **A hierarquia está invertida.** O estandarte (82 px de altura, saturado, com brilho colorido) é o maior e mais colorido elemento do card, maior que o sprite (64) e que o nome. O olho vai para um enfeite, não para o dado (qual criatura).
2. **O bônus aparece 3 vezes:** o estandarte grande, o rótulo colorido (`Bonus XP`) e o estandarte pequeno pressionado. É redundância, não ênfase.
3. **O seletor de bônus não se lê.** São 4 estandartes de 32 px a 45 % de opacidade, sem texto. Dá para distinguir só pela cor, e o nome só aparece no `title`. O selecionado se distingue por opacidade e por uma borda cinza, não pela borda vermelha que todo o site usa para o selecionado.
4. **A cor quebra o sistema.** Roxo, verde, azul e vermelho no brilho e no rótulo, mais o dourado das estrelas: 5 matizes numa interface preta que, no resto, só usa o vermelho no selecionado. Isso fere a regra "nada chamativo".
5. **A pixel art fica borrada.** O estandarte é um recorte de 44×91 px de um print, exibido a 82 px e a 32 px. A escala não é inteira (fica borrada) e o drop-shadow cria um halo. Isso fere a regra dos sprites em escala inteira.
6. **A densidade está no eixo errado.** São 3 colunas de ~178 px, apertadas na horizontal, e tudo empilha: cada card tem ~290 px de altura. Abaixo deles sobram ~350 px vazios. As estrelas, quebradas em 2 fileiras de 5, obrigam a contar entre fileiras para ler "7 de 10". Nomes longos (`Undead Elite Gladiator`) não cabem.
7. **O alinhamento está solto.** O sprite fica à esquerda (64 px) e o estandarte à direita, pendurado a −6 px por cima da borda, com outra altura. O sublinhado do nome não alinha com nada.
8. **O × é ambíguo.** Ele fica no fim da fileira de estandartes e parece parte do seletor ("limpar o bônus?"), não "remover o slot".
9. **O vazio pesa tanto quanto o cheio.** Cada slot vazio é um card tracejado de 290 px. Com 1 prey, 2/3 da área são caixas tracejadas. O número do slot (1, 2, 3) não tem significado para a hunt.

Conclusão: **o estandarte é o principal problema.** Ele gera os problemas 1, 2, 3, 4, 5 e 7. Sai por completo, junto com o brilho e as cores por bônus.

---

## 2. Direções

### A. Linhas de prey (lista vertical)
Cada prey é uma linha de largura total, com ~100 px de altura. O sprite fica à esquerda. Na 1ª linha estão o nome (como título editável) e o bônus num `.seg sm` com as palavras do próprio jogo. Na 2ª linha ficam as 10 estrelas numa fileira só e `Remover`. Só aparecem os preys que existem, mais um `+ Adicionar prey`, igual à gaveta de Charms.

```
560 px ─────────────────────────────────────────────────────────────
┌──────────────────────────────────────────────────────────────────┐
│ ┌──────┐  Wyrm                     [Boost|Reduction|▐XP▌|Loot]   │
│ │ 🐉64 │  ★★★★★★★☆☆☆                                   Remover   │
│ └──────┘                                                         │
└──────────────────────────────────────────────────────────────────┘
┌──────────────────────────────────────────────────────────────────┐
│ ┌──────┐  Vicious Squire           [Boost|Reduction|XP|▐Loot▌]   │
│ │  64  │  ★★★★★★★★★★                                   Remover   │
│ └──────┘                                                         │
└──────────────────────────────────────────────────────────────────┘
+ Adicionar prey
```

### B. Três cards enxutos (colunas, sem estandarte)
São os mesmos 3 cards de ~178 px, sem enfeite: sprite em cima, nome, bônus em grade 2×2 de botões de texto e estrelas em 2×5. É o menor salto a partir do atual.

```
┌────────────────┐ ┌────────────────┐ ┌ ─ ─ ─ ─ ─ ─ ─ ─┐
│ [64]           │ │ [64]           │
│ Wyrm           │ │ Vicious Squ…   │ │ + Adicionar    │
│ [Boost][Reduc…]│ │ [Boost][Reduc…]│      prey
│ [▐XP▌][Loot ]  │ │ [XP  ][▐Loot▌] │ │                │
│ ★★★★★          │ │ ★★★★★          │
│ ★★☆☆☆  Remover │ │ ★★★★★  Remover │ │                │
└────────────────┘ └────────────────┘ └ ─ ─ ─ ─ ─ ─ ─ ─┘
```

### C. Resumo + editor (acordeão)
São 3 linhas compactas de 56 px (sprite 32, nome, `XP ★7`). O clique abre o editor da linha logo abaixo, no padrão do editor de slot do Equipamento.

```
┌──────────────────────────────────────────────────────────────────┐
│ [32] Wyrm                                         XP  ★7      ›  │
├──────────────────────────────────────────────────────────────────┤
│ [32] Vicious Squire                               Loot ★10    ⌄  │
│   ┌ Criatura [Vicious Squire        ]                         ┐  │
│   │ Bônus    [Boost|Reduction|XP|▐Loot▌]   ★★★★★★★★★★         │  │
│   └                                             Remover        ┘  │
└──────────────────────────────────────────────────────────────────┘
```

### Escolha: **A**
- **Ele usa o eixo certo.** A gaveta é alta e estreita. 3 linhas de 100 px ocupam ~330 px sem rolar a 1280×800, e cada campo tem largura de sobra (o nome tem ~214 px, e o nome mais longo que testei ocupa 170).
- **Tudo fica à vista, sem cliques extras.** São só 3 itens, então o acordeão de C cobra um clique a cada edição sem ganhar nada em troca. B mantém o aperto horizontal, o nome cortado e as estrelas em 2 fileiras.
- **Ele lê como uma frase:** *criatura → bônus → estrelas*, na ordem do Tab.
- **Ele é coerente com o resto do site:** `.seg sm` para escolha única, `.txt` para ação secundária, o vazio de Charms ("Nenhum charm. Adicione…") e o input "fantasma" do `#charSel`.

---

## 3. Especificação (direção A)

### 3.1 Estrutura
```
#preyBody
  p.empty#preyEmpty            só com 0 preys
  div.prey-list                flex column, gap 12
    div.prey  (×3, [hidden] quando fechado)   role="group"  aria-label="Prey 1: Wyrm"
      div.prey-pic             64×64
      div.cbx.prey-name > input
      div.seg.sm.prey-bonus    role="radiogroup"  (4 × label>input[type=radio]+span)
      div.stars                starsWidget() existente
      button.txt.prey-del      "Remover"
      p.hint.prey-miss         [hidden] salvo quando não há sprite
  button.txt#addPrey           "+ Adicionar prey"  (some com 3 preys visíveis)
```
Somem: `.prey-cards .pcard .pin .pflag .pban .ppic .pmeta .pcrea .pblabel .pfoot .pbpick .padd`, `BONUS_ACC`, o uso de `bonusBanner` na gaveta e as regras de prey do `@media (max-width:639px)`.

### 3.2 Linha preenchida
| Elemento | Spec |
|---|---|
| `.prey` | `display:grid; grid-template-columns:64px minmax(0,1fr) auto; grid-template-rows:36px 24px auto; column-gap:16px; row-gap:8px; align-items:center; padding:16px; border:1px solid var(--line); border-radius:var(--r-md); background:var(--surface); box-shadow:inset 0 1px 0 rgba(255,255,255,.03)`. Altura: **102 px** (sem a dica). |
| `.prey:focus-within` | `border-color:var(--line-strong)`: marca a linha em edição sem usar cor. |
| `.prey-pic` | `grid-row:1/3; width:64px; height:64px; display:flex; align-items:center; justify-content:center; background:var(--bg); border:1px solid var(--line); border-radius:8px; overflow:hidden`. O sprite fica em **1×** (`width/height:auto`, sem `max-*` que reescale, `image-rendering:pixelated`). Criaturas 2×2 (64 px) cabem em 1×. Trocar o `creaturePic(c, pic, 60)` por `64`. |
| `.prey-name input` | Input "fantasma": `height:36px; padding:0 8px; margin-left:-8px; font-size:16px; font-weight:600; color:var(--text-1); background:transparent; border:1px solid transparent; border-radius:var(--r-sm)`. Hover: `border-color:var(--line-strong)`. Foco: as regras de input que já existem (borda e anel `--text-1`). Vazio: `:placeholder-shown { border-color:var(--line-strong) }`, ou seja, parece campo enquanto não tem nome e parece título depois. Combobox `combo()` igual ao de hoje. |
| `.prey-bonus` | `.seg.sm` que já existe (28 px de altura, 12 px). Cada `span`: `min-width:48px; justify-content:center`. Rótulos visíveis: **`Boost` · `Reduction` · `XP` · `Loot`** (a palavra própria de cada nome do jogo). O `input` tem `value` = nome completo e `aria-label` = nome completo (`Damage Boost`…). O `label` tem `title` = nome completo. Largura ≈ 220 px. O selecionado usa o estado de `.seg`: borda `--accent` e fundo `--surface-2`. **É o único vermelho da gaveta.** |
| `.stars` | Uma fileira de 10: `display:flex; gap:0; margin-left:-4px` (alinha o 1º glifo com o texto do nome). `.star`: `width:24px; height:24px`, glifo de 16 px. Ligada: `#e8b84a` preenchida (o único dourado do site, mantido). Desligada: contorno `var(--line-strong)`. Total: 240 px. |
| Prévia no hover | `.stars:hover .star { color:#e8b84a }` + `.stars .star:hover ~ .star { color:var(--line-strong) }` + `.stars .star:hover ~ .star.on svg { fill:none }`: ao passar o mouse, o contorno mostra o valor que o clique vai dar. Desligada com `:disabled`. |
| `.prey-del` | `.txt` de 13 px, `grid-column:3; justify-self:end`. Cor `--text-2`, e `--text-1` no hover. **Não é vermelho:** remover é reversível (`Voltar ao de dd/mm`). |
| `.prey-miss` | `grid-column:2/4; margin:0; font-size:12px; color:var(--text-3)`. |

### 3.3 Estados do sprite (caixa de 64)
| Estado | Visual |
|---|---|
| Sem nome (linha recém-aberta) | Caixa vazia, borda **tracejada** `--line-strong`. |
| Carregando | Caixa vazia, borda sólida `--line`. Sem spinner. |
| Encontrado | Sprite em 1×, centralizado. |
| Não encontrado (`wikiImg` falhou) | Caixa com a **inicial** do nome (`16px/600`, `--text-3`, mesmo padrão do `.mono`) e a dica `Sem imagem para esse nome. Confira a grafia.` na 3ª linha da grade (+20 px). **Não é erro:** sem `aria-invalid`, não conta no selo `n erros` e não bloqueia o salvar (pode ser uma criatura própria do Rubinot). A dica some no próximo `change` com sprite. |

### 3.4 Vazio e adicionar
- **0 preys:** `<p class="empty" id="preyEmpty">Nenhum prey. Adicione os que estavam ativos na hunt.</p>` + `+ Adicionar prey`. É a mesma frase e o mesmo botão da gaveta de Charms. Não há caixas tracejadas.
- **`+ Adicionar prey`:** `.txt`, `margin-top:8px` (como `#addCharm`). Abre o 1º slot fechado e **o coloca no fim da lista** (`list.append(card)`), para a linha nova nunca surgir no topo. O foco vai para o nome. A linha nova vem com `Boost` (1º de `LISTS.preyBonus`, como hoje) e 10 estrelas.
- **3 preys visíveis:** o botão some (`hidden`). Nada o substitui.
- **Linha aberta e deixada sem nome:** não é salva (`preyBody` já filtra) e volta a fechar ao reabrir a gaveta.
- **Ordem salva = ordem na tela:** `preyBody()` percorre os `.prey` visíveis na ordem do DOM.

### 3.5 Remover
- Esvazia o nome, fecha a linha (`hidden`) e **o foco vai para `+ Adicionar prey`**, que sempre existe depois de uma remoção.
- Sem confirmação e sem toast: o selo vira `● Alterado` e `Voltar ao de dd/mm` desfaz tudo.
- Os rótulos `Prey n` são renumerados pela posição na tela em `refreshPrey()`.

### 3.6 Teclado e ARIA
- Ordem do Tab por linha: **nome → bônus (o rádio marcado) → estrelas (a estrela atual, roving) → Remover**. Depois vem a próxima linha e, no fim, `+ Adicionar prey` → `Fechar`. A ordem do DOM é a ordem visual (Z: nome, bônus / estrelas, Remover).
- Bônus: rádios nativos (←/→ trocam e marcam), `role="radiogroup"`, `aria-label="Bônus do prey 1"`. Cada rádio tem o nome acessível completo, por exemplo `Damage Boost`. O texto visível ("Boost") está contido nele (WCAG 2.5.3).
- Estrelas: `starsWidget` como hoje (←/→/↑/↓, Home/End, um único tab stop), `aria-label="Estrelas do prey 1"`. Cada estrela: `7 estrelas`.
- Nome: `aria-label="Criatura do prey 1"`. Remover: `aria-label="Remover prey 1 (Wyrm)"`, que contém o texto visível.
- Linha: `role="group"`, `aria-label="Prey 1: Wyrm"`, atualizado no `change`.
- Foco: anel branco `:focus-visible` que já existe em tudo. Alvos: estrelas 24×24, seg 28 de altura, `Remover` 32 de altura, todos ≥ 24 px.

### 3.7 Microcopy
| Onde | Texto |
|---|---|
| Vazio | `Nenhum prey. Adicione os que estavam ativos na hunt.` |
| Botão | `+ Adicionar prey` |
| Placeholder | `Nome da criatura` |
| Bônus (visível / tooltip e leitor) | `Boost` / `Damage Boost` · `Reduction` / `Damage Reduction` · `XP` / `Bonus XP` · `Loot` / `Improved Loot` |
| Sem sprite | `Sem imagem para esse nome. Confira a grafia.` |
| Remover | `Remover` |

### 3.8 Medidas de conferência (560 px)
Coluna de conteúdo: 560 − 2 (borda) − 32 (padding) − 64 (sprite) − 16 (gap) = **446 px**. Linha 1: bônus ≈ 220 + gap 16 → **nome ≈ 210 px**. `Undead Elite Gladiator` em 16 px semibold mede ≈ 170 px, então cabe. Linha 2: estrelas 240 + `Remover` ≈ 60, com folga. Três linhas: 3 × 102 + 2 × 12 = **330 px**, contra ~640 px disponíveis a 1280×800.

### 3.9 Fora da gaveta (ficou inconsistente)
- **A peça Prey do loadout** (`pieceBody('prey')`, `.pm .st`) ainda mostra a mini-bandeira (91 → 14 px, borrada). Proposta: trocar `bonusBanner` pela palavra curta (`XP`, `Loot`, `Boost`, `Reduction`) em 11 px `--text-2` numa linha e `★7` (estrela `#e8b84a`) na de baixo. O `.pm` sobe para 64 px de largura (3 × 64 + 2 × 10 = 212 cabem nos ~244 px da peça), mas é preciso conferir a altura fixa de 132 px da peça. O `title` traz o nome completo.
- Depois disso `bonusBanner`, `BONUS_ACC` e `img/prey-*.png` ficam sem uso. As imagens foram recortadas pelo usuário, então a decisão de apagar é dele.
- O detalhe do Histórico (`Wyrm · Bonus XP ★7`) usa o nome completo, que continua sendo o valor salvo, então está coerente.

---

## 4. Testes de aceitação (a 1280×800 e a 1920×1080; a gaveta tem 600 px nos dois)

1. Gaveta com 0 prey: aparecem só `Nenhum prey. Adicione os que estavam ativos na hunt.` e `+ Adicionar prey`. Nenhuma caixa tracejada.
2. `+ Adicionar prey`: surge 1 linha, o foco vai para o nome (placeholder `Nome da criatura`, borda visível), a caixa do sprite fica tracejada, `Boost` marcado e 10 estrelas douradas.
3. Escolher `Wyrm` no combo: o sprite aparece nítido em 1× (o `naturalWidth` é igual à largura renderizada), a borda da caixa fica sólida e o input passa a parecer título (sem borda até o hover).
4. Digitar um nome sem imagem (ex.: `Xyzzy`): a caixa mostra `X` e a dica aparece. O selo **não** mostra `1 erro` e o salvar funciona.
5. Com 3 preys: o conjunto tem ≤ 340 px de altura, o corpo da gaveta não rola e `+ Adicionar prey` some.
6. `Undead Elite Gladiator` aparece inteiro, sem reticências.
7. Bônus: clicar em `Loot` deixa a borda vermelha só em `Loot`. O tooltip diz `Improved Loot`, o leitor de tela anuncia `Improved Loot` e ←/→ trocam o bônus. O payload salvo traz `"bonus":"Improved Loot"`.
8. Estrelas: clicar na 7ª deixa 7 preenchidas e 3 em contorno, numa fileira só. O hover mostra a prévia em contorno dourado. ←/→/Home/End funcionam com um único tab stop. Salva `"stars":7`.
9. Tab a partir do cabeçalho: nome → bônus → estrelas → Remover (×n linhas) → `+ Adicionar prey` → `Fechar`. Anel branco em todos.
10. `Remover` na linha do meio: a linha some, o foco vai para `+ Adicionar prey`, os rótulos viram `Prey 1`/`Prey 2` e o selo vira `● Alterado`. `Voltar ao de dd/mm` restaura os 3.
11. Remover a 1ª linha e adicionar de novo: a linha nova aparece **embaixo**. Salvar e reabrir mantém a ordem da tela.
12. Na aba Network, com a gaveta aberta, nenhum `img/prey-*.png` é pedido.
13. Cores: na gaveta só aparecem tokens + `#e8b84a`. Vermelho só no bônus marcado. Nenhum brilho nem cor por bônus. Nenhuma porcentagem na tela.
14. Todos os alvos ≥ 24 px (estrelas 24×24).
15. Esc com o combo aberto fecha só o combo, e o Esc seguinte fecha a gaveta (como hoje).

---

## Decisão do Diretor de UX (29/12): **APROVADO com ajustes (direção A)**
O diagnóstico está certo: o estandarte é a causa da maior parte dos problemas. Sai, junto com o brilho e as cores por bônus. A direção A fica: linhas de largura total, que usam o eixo alto da gaveta e não custam cliques.

### Decisões
- **(a) Rótulos do bônus: `Damage · Reduction · XP · Loot`.**
  - Sai `Boost`: sozinho, ele lembra o "XP Boost" da loja e não diz "dano".
  - Entra `Damage`, que está contido em `Damage Boost`, como pede o WCAG 2.5.3. "Defense" não serviria, porque não está em "Damage Reduction".
  - `Reduction`, `XP` e `Loot` ficam.
  - O nome completo continua no `title`, no `aria-label` e no valor salvo.
  - Medida: seg ≈ 245 px e nome ≈ 185 px. `Undead Elite Gladiator` (≈170) ainda cabe. Refazer o teste 6.
- **(b) Peça Prey da Nova hunt: entra.** A mini-bandeira de 14 px é uma escala não inteira (borrada) e a única cor por bônus que sobra no site.
  - O `.pm` passa a ter 64 px de largura, com o slot de hoje e duas linhas embaixo: a palavra curta (11 px, text-2) e `★7` (11 px, estrela `#e8b84a`, número text-2). O `title` traz `Wyrm · Bonus XP · 7 estrelas`.
  - Se não couber nos 132 px a 1280, a peça passa a `min-height:132px`. A linha da grade já iguala as alturas. Não cortar texto.
- **(c) `img/prey-*.png`: só deixar de usar.** Apagar fica com o usuário. Avisá-lo na entrega, com a lista dos arquivos.

### Ajustes
- **P2. Rótulos:** conforme (a). Atualizar a §3.2 (`.prey-bonus`), a §3.7 e o teste 7.
- **P3. Sprites maiores que 64 px** (alguns bosses): com `naturalWidth > 64`, mostrar a **0,5×** (escala inteira para baixo), centralizado, em vez de cortar com `overflow:hidden`.
- **P3. Estrelas douradas:** aprovadas. Uma fileira de 10 por linha é a leitura do jogo. O dourado fica restrito às estrelas ligadas; as desligadas usam o contorno `--line-strong`.
- **Teste extra (16):** com 3 preys, a peça Prey na Nova hunt mostra 3 × (slot, palavra, ★n) nítidos a 1280 e a 1920, sem bandeira, e nenhum `img/prey-*.png` é pedido em lugar algum do app.

### Implementation review (29/12): **APPROVED**
The coordinator reported the 1280 and 1920 measurements and tests 1–16: all OK. The prey-*.png images were deleted with the user's authorization, and a copy is in versoes/.

### Ajuste "caixa grande / Crape Man deslocado" (29/12): **APROVADO com 1 P2**
- O input com `field-sizing:content` (16ch até a coluna, 32 px, 15/600) está aprovado. Navegadores sem suporte, como o Firefox, voltam à largura da coluna, o que é aceitável (o site é desktop/Chrome).
- `centerSprite` pela caixa de alfa real, com cache e fallback, está aprovado. Na linha da gaveta, 1× (½ acima de 64) fica como está.
- **P2. Peça do loadout:** "escala exata para 34 px" é uma escala não inteira e borra a pixel art (fere a regra dos sprites em escala inteira, diagnóstico §1.5).
  - Na caixa de 40 px, recortar pela caixa de alfa e mostrar a **1×** se o recorte couber em 40×40.
  - Senão, mostrar a **½×**, sempre centralizado e `pixelated`.
  - Criaturas de 32 px (a maioria, como o Crape Man com 36×38) ficam a 1×, nítidas. As de 64 px, como o Wyrm, ficam a ½.

### P2 applied (29/12): **APPROVED**
Integer scale everywhere (1× or ½), fit 38 in the piece.

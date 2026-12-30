# Revisão de UX: index.html (implementação da ux-spec)

**Como testei:** no navegador, em http://localhost:5080.
- **Larguras:** 1280×800, 375×812 e o painel em ~278px (que serviu de teste extra de tela estreita).
- **Fluxo:** colar o analyzer de exemplo → Ctrl+Enter sem criatura → escolher pelo teclado → talismã e instância parcial 45% → busca "lion w"+Enter e "coif"+Enter → tier e imbuement → "Salvar como" + Enter → Ctrl+Enter na busca → expandir no histórico com Enter → excluir + Desfazer → recarregar.
- **Dados:** antes do teste, `GET /api/hunts` e `GET /api/presets` estavam vazios (`[]`). No fim, apaguei a hunt e o preset "Review Test" que criei. Os dois voltaram a `[]`.

**Funcionou:**
- Ctrl+V → escolher → Ctrl+Enter.
- Dica de abates (`Automático: 612 (dragon lords).`) e linha de minutos (`45% de 1h30 = 40min em instância, 50min fora.`).
- Busca com destaque e Enter, com o foco ficando na busca.
- Selo "modificado", "Salvar como" com Enter, Desfazer por PUT.
- Base vinda da última hunt e preset selecionado ao recarregar.
- Os contrastes reais do CSS batem com a spec: tokens idênticos; placeholder padrão `#757575` = 4,6:1 no preto.

---

## P1: corrigir antes de entregar

### P1-1. O foco "brasa" se confunde com o erro (o risco que eu tinha apontado se confirmou)
**O que vi:** depois de Ctrl+Enter sem criatura, o foco vai para o 1º chip. O chip fica com a borda `--danger` (#f28b82) e o anel `--focus` (#c8785a) por fora. São dois contornos avermelhados quase iguais, e parece "selecionado" ou "erro" ao mesmo tempo. O mesmo acontece em qualquer campo inválido que recebe foco.

**Correção:** o foco volta a ser neutro, e a brasa fica só no logo e no estado selecionado.
```css
:root { --focus: var(--text-1); }                              /* era var(--accent); 17,9:1 */
input:focus, textarea:focus { border-color: var(--text-1); }   /* era var(--accent) */
```
Os usos da brasa ficam: logo, chip/rádio selecionado, slot selecionado do boneco e barra da opção ativa no combobox.

### P1-2. O toast escondido continua no Tab, com um "Desfazer" velho ativo
**O que vi:** depois de fechar ou expirar, `#toast` fica com `opacity:0`, mas a `visibility` continua `visible` e `#toastX.tabIndex = 0`. Pelo teclado, o usuário cai em botões invisíveis. Pior: o `#toastAct` mantém o `onclick` antigo, e um Enter acidental pode restaurar uma hunt já excluída minutos depois.

**Correção:**
```css
#toast { visibility: hidden; transition: opacity 120ms var(--ease), visibility 0s linear 120ms; }
#toast.on { visibility: visible; transition: opacity 160ms var(--ease), transform 160ms var(--ease), visibility 0s; }
```
E em `hideToast()`, acrescente `$('toastAct').onclick = null;`.

### P1-3. Equipamento vira um boneco de inventário (pedido do usuário)
O boneco substitui a busca única e a lista de linhas da seção Equipamento. A barra de presets e o resto da seção continuam como estão.

**Arte:** própria e minimalista, só com traço. **Não use sprites nem imite a arte ou a moldura de inventário do Tibia.** Nada de fundo de pedra, metal, bordas chanfradas nem ícones de itens reais. Os ícones abaixo são genéricos, desenhados para este app.

#### 3.1 Estrutura e arranjo
```html
<div class="doll" role="group" aria-label="Equipamento por slot">
  <svg class="doll-fig" aria-hidden="true">…silhueta…</svg>
  <button type="button" class="slot" data-slot="neck" aria-describedby="slot-neck-v">…</button>
  … (9 botões)
</div>
<div class="slot-ed" id="slotEd" hidden>…editor do slot selecionado…</div>
<div class="loose" id="looseGear" hidden>…itens sem slot…</div>
```

A grade tem 3 colunas e 4 linhas, na ordem do corpo, e é a mesma em todas as larguras:
```
          col 1        col 2         col 3
linha 1   Amuleto      Cabeça        Extra
linha 2   Arma         Armadura      Mão secundária
linha 3   Anel         Pernas        ·
linha 4   ·            Botas         ·
```
```css
.doll { position: relative; display: grid; grid-template-columns: repeat(3, 1fr); gap: 12px;
        grid-template-areas: "neck head extra" "weapon armor offhand" "ring legs ." ". feet ."; margin-top: 16px; }
.slot[data-slot=head]    { grid-area: head; }    /* …idem para as 9 chaves */
```

**Ordem do Tab e do DOM:** a ordem visual, linha por linha: amuleto, cabeça, extra, arma, armadura, mão secundária, anel, pernas, botas. No DOM, os botões entram nessa ordem.

**Nomes dos slots** (os rótulos da interface ficam em PT-BR; as chaves continuam em inglês):

| chave | rótulo | placeholder da busca |
|---|---|---|
| head | Cabeça | `Buscar capacete, ex.: falcon coif` |
| neck | Amuleto | `Buscar amuleto` |
| armor | Armadura | `Buscar armadura` |
| weapon | Arma | `Buscar arma, ex.: lion wand` |
| offhand | Mão secundária | `Buscar escudo, spellbook ou quiver` |
| legs | Pernas | `Buscar calça` |
| feet | Botas | `Buscar botas` |
| ring | Anel | `Buscar anel` |
| extra | Extra | `Buscar item do extra slot` |

**Silhueta de fundo:** só decorativa. Fica atrás da coluna 2, em `stroke: var(--line)` (#1f1f1f) e `stroke-width: 1.5`, sem preenchimento, `pointer-events: none` e `z-index: 0` (os slots ficam em `z-index: 1`). O desenho é uma cabeça circular sobre um tronco arredondado e duas pernas, numa só path:
```html
<svg class="doll-fig" viewBox="0 0 100 220" preserveAspectRatio="xMidYMid meet" fill="none" stroke="currentColor" stroke-width="1.5" aria-hidden="true">
  <circle cx="50" cy="22" r="14"/>
  <path d="M30 48q20-10 40 0l6 62h-12l-4 104H52l-2-80-2 80H40l-4-104H24z"/>
</svg>
```
```css
.doll-fig { position: absolute; left: 50%; top: 0; height: 100%; transform: translateX(-50%); color: var(--line); z-index: 0; pointer-events: none; }
```

#### 3.2 O botão de slot (estados)
- **Tamanho:**
  - Desktop: altura **64px**, largura 1fr (~190px na coluna direita a 1280px).
  - Abaixo de 640px: altura **72px**.
  - Raio `--r-sm`, padding 8px 10px.
- **Layout interno:** grid `24px 1fr`, gap 10px.
  - À esquerda, o ícone de 24px.
  - À direita, 2 linhas:
    - **Linha 1:** o rótulo do slot (11px, `--text-3`), com os badges alinhados à direita.
    - **Linha 2:** o nome do item (13px, `--text-1`, uma linha, reticências, `title` = nome completo).
- **Vazio:**
  - `border: 1px dashed var(--line-strong)` (3,3:1), fundo transparente.
  - Ícone em `--text-3`. Na linha 2, `Vazio` em `--text-3`.
- **Preenchido:**
  - `border: 1px solid var(--line-strong)`, fundo `--surface-2`.
  - Ícone em `--text-2`.
  - Badges (11px, raio 999px, borda `--line-strong`, `--text-2`, padding 0 6px, line-height 16px):
    - `T3`, só se o tier não for null;
    - `2 imb`, só se houver imbuements.
- **Hover:** borda `--text-3`. **Selecionado** (o slot aberto no editor): borda `--accent` e `aria-expanded="true"`. **Foco:** o anel padrão (P1-1).
- **Nome acessível:** `aria-label` = `Arma: Lion Wand, tier 3, 1 imbuement` ou `Arma: vazio`.
- **Ícones de slot:** SVG inline, `viewBox="0 0 24 24" fill="none" stroke="currentColor" stroke-width="1.5" stroke-linecap="round" stroke-linejoin="round" aria-hidden="true"`. São formas genéricas:

| slot | path |
|---|---|
| head | `<path d="M5 15a7 7 0 0 1 14 0v2H5z"/><path d="M9 17v3M15 17v3"/>` |
| neck | `<path d="M6 4c0 6 3 9 6 9s6-3 6-9"/><circle cx="12" cy="17" r="3"/>` |
| armor | `<path d="M8 4 4 7v5h3v8h10v-8h3V7l-4-3c-1 2-2.5 3-4 3s-3-1-4-3z"/>` |
| weapon | `<path d="M20 4 10 14"/><path d="M7 11l6 6"/><path d="M9 15l-4 4"/>` |
| offhand | `<path d="M12 3l7 3v5c0 5-3 8-7 10-4-2-7-5-7-10V6z"/>` |
| legs | `<path d="M7 3h10l-1 18h-3l-1-11-1 11H8z"/>` |
| feet | `<path d="M8 4v9l-3 3v3h13v-2c0-2-2-3-4-3l-1-1V4z"/>` |
| ring | `<circle cx="12" cy="15" r="5"/><path d="M10 8l2-3 2 3-2 2z"/>` |
| extra | `<rect x="5" y="5" width="14" height="14" rx="3"/><path d="M12 9v6M9 12h6"/>` |

#### 3.3 Interação
- **Abrir:** clique, Enter ou Espaço num slot abrem o **editor do slot** (`#slotEd`), um só para todos, logo abaixo do boneco.
  - Clicar no slot que já está aberto fecha o editor (toggle).
  - Abrir outro slot troca o conteúdo do editor.
- **Editor de slot vazio:** fundo `--surface-2`, raio `--r-md`, padding 16px, margem superior 12px.
  - Título: `Arma` (13px/600).
  - Embaixo, o combobox de busca com **foco automático**: label `Item`, placeholder da tabela acima.
- **Editor de slot preenchido:**
  - Título `Arma · Lion Wand`. À direita, o botão de texto **`Limpar`** em `--danger`.
  - **Linha 1:** `Trocar item` (combobox, vazio, mesmo placeholder) e `Tier` (select `T—`, `T0`…`T10`, 88px).
  - **Linha 2:** `Imbuements`, com 3 pares `Nível`/`Tipo` (os mesmos selects e padrões de hoje, nível `Powerful`, tipo `Nenhum`).
  - Ao abrir pelo mouse, o foco vai para o `Tier`. Ao abrir pelo teclado, também vai para o `Tier`. O combobox "Trocar item" vem logo antes, pelo Shift+Tab.
- **Busca filtrada:**
  - A fonte é `itens-slots.json[slot]`, com o mesmo ranking e o mesmo limite de 8.
  - Se a busca filtrada não tiver resultado, uma linha **selecionável** no fim diz `Buscar "lion wnad" em todos os 1.752 itens`. Ela troca a fonte do combobox para `itens.json` até o editor fechar, e o placeholder vira `Buscando em todos os itens`.
- **Escolher um item:**
  - Preenche o slot. Se for uma troca, mantém o tier e os imbuements só quando o item é o mesmo; senão, zera os dois.
  - O slot pisca (`.flash`), o editor mostra o estado "preenchido" e o foco vai para o `Tier`.
- **Limpar:** esvazia o slot, mantém o editor aberto no estado vazio, com foco na busca, e mostra o toast `Arma limpa. [Desfazer]`. O Desfazer restaura nome, tier e imbuements.
- **Atalhos:**
  - **Esc** no editor fecha e devolve o foco ao slot.
  - **Delete** com o foco num slot preenchido limpa o slot, com o mesmo toast.
  - Ctrl+Enter continua salvando a hunt.
- **Resumo da seção fechada:** `Preset "Mage Soft" · 7/9 slots` · `Preset "Mage Soft" (modificado) · 7/9 slots` · `7/9 slots` · vazio: `Nenhum item`.

#### 3.4 Itens sem slot (hunts e presets antigos)
- Ao carregar o gear (última hunt ou preset), cada item com `slot` vai para o slot dele.
- Item com `slot: null` (ou texto livre do campo `equipment` antigo, já casado com `itens.json`):
  - procure o nome em `itens-slots.json`;
  - se ele estiver em exatamente um slot **e esse slot estiver livre**, coloque o item lá;
  - senão, ele vai para a lista **`Itens sem slot`**.
- **`Itens sem slot`** fica abaixo do boneco, com o título 12px `--text-3`:
  - Cada linha tem o nome, o select `Mover para…` (os 9 rótulos, com os ocupados marcados `(ocupado, substitui)`) e `×`.
  - Mover para um slot ocupado manda o item que estava lá para esta lista. Nada se perde.
  - Dica: `Vieram de uma hunt antiga, sem slot. Escolha onde cada um fica.`
  - A lista some quando fica vazia.
- **POST/PUT:** os itens sem slot vão com `slot: null`. O servidor só exige um item por slot.

#### 3.5 Presets e o boneco
- O "modificado" compara `[slot, name, tier, imbuements]`, ordenado por slot.
- Carregar um preset troca o boneco inteiro. Os slots que o preset não tem ficam vazios. Quando o boneco anterior era diferente, aparece o toast de desfazer de hoje.
- Salvar ou atualizar envia os 9 slots preenchidos e os itens sem slot.

#### 3.6 Tela estreita (< 640px)
- A grade continua 3×4, com `gap: 8px` e slots de 72px.
- O ícone fica 20px e **some quando o slot está preenchido**, para sobrar espaço ao nome.
- O nome usa até 2 linhas (`-webkit-line-clamp: 2`, 12px). Os badges vão para a linha do rótulo.
- Em 375px, cada slot tem ~104px de largura.
- O editor ocupa a largura toda. Os pares de imbuement usam o grid `40px 1fr 1fr`, como hoje.
- A silhueta fica escondida (`display: none`): não há espaço.

#### 3.7 Histórico
O bloco "Equipamento" da linha expandida mostra uma linha por slot preenchido, na ordem da grade: `Arma: Lion Wand T3`, com os imbuements embaixo em `--text-2`. Depois vêm os itens sem slot, com o prefixo `Sem slot:`. As hunts antigas com `equipment` em texto continuam como `pre`.

#### 3.8 Aceite do P1-3
- [ ] Os 9 slots aparecem na grade 3×4 acima, com ícones de traço originais e a silhueta só como decoração.
- [ ] Clicar na Arma e digitar "lion wand" mostra só itens do slot de arma. Enter preenche o slot e o foco vai para o Tier.
- [ ] Um termo que não existe no slot oferece a opção "Buscar … em todos os itens".
- [ ] O slot preenchido mostra o nome, `T3` e `1 imb`. `Limpar` e Delete têm Desfazer.
- [ ] Esc fecha o editor e devolve o foco ao slot. Todos os slots são alcançáveis pelo Tab, na ordem visual.
- [ ] Um preset ou hunt antiga sem `slot` não perde itens: ou vão para o slot certo, ou para "Itens sem slot".
- [ ] Em 375px, não há rolagem horizontal e os nomes ficam legíveis em 2 linhas.

---

## P2: deveria corrigir

### P2-1. A mensagem de erro da barra de salvar não some depois de corrigido
**O que vi:** `Falta: criatura da task.` continuou em `#status` depois de escolher a criatura, até o próximo salvamento.

**Correção:** no listener global de `input` e de `change`, acrescente `if ($('status').className === 'neg') { $('status').textContent = ''; $('status').className = ''; }`.

### P2-2. Chips do resumo parecem botões, mas não são
**O que vi:** os `.chip` do resumo têm o mesmo formato (pílula, borda, 32px) dos chips de escolha `.pick`, que são clicáveis. Isso quebra a semelhança da Gestalt. Em tela estreita, eles ainda ocupam ~150px antes da task.

**Correção:**
```css
.chips { gap: 4px 16px; }
.chip { border: 0; padding: 0; min-height: 0; border-radius: 0; }
```

### P2-3. Espaço entre a barra de presets e o conteúdo da seção
**O que vi:** hoje "Adicionar item" encosta nos botões do preset. Com o boneco, o mesmo aconteceria com a grade.

**Correção:** `.doll { margin-top: 16px; }` (já está em P1-3) e `#saveAsBar + * { margin-top: 16px; }`.

### P2-4. O dropdown esconde a linha "+ N resultados"
**O que vi:** com "wand", a lista tem 8 opções + a linha de informação. O `max-height: 264px` corta a última linha e cria uma barra de rolagem.

**Correção:** `.lb { max-height: none; }`, porque o limite de 8 já existe no JS.

### P2-5. Setas no select de preset trocam o equipamento a cada tecla, e o Desfazer só volta um passo
**O que vi (no código):** no Chrome/Windows, ↑/↓ num `<select>` fechado disparam `change` a cada tecla. Cada `change` substitui o equipamento, e o `before` guarda só o estado anterior. Se o usuário percorrer 3 presets com as setas, a edição manual se perde.

**Correção:**
```js
let gearAtFocus = null, selAtFocus = '';
$('presetSel').addEventListener('focus', () => { selAtFocus = $('presetSel').value; gearAtFocus = cloneGear(gear); });
// no change: before = gearAtFocus, beforeSel = selAtFocus; changed = gearKey(gearAtFocus) !== gearKey(p.gear)
```

### P2-6. Resumos das seções ilegíveis em telas estreitas
**O que vi:** em 375px e abaixo, os resumos ficam cortados em `Não preenc…`, `Nenhum ch…` e `Nenh…`.

**Correção:**
```css
@media (max-width:639px) {
  details.sec > summary { height: auto; min-height: 48px; flex-wrap: wrap; padding: 12px 20px; row-gap: 2px; }
  summary .sum { margin-left: 20px; padding-left: 0; flex-basis: 100%; white-space: normal; }
}
```

### P2-7. Barra de salvar quebra o botão em tela estreita
**O que vi:** em ~280px, "Salvar hunt" quebra em 2 linhas e o status vira uma coluna de 3 linhas.

**Correção:**
```css
.primary { white-space: nowrap; }
.savebar { flex-wrap: wrap; }
@media (max-width:639px) { .savebar > kbd { display: none; } #status { flex-basis: 100%; margin-left: 0; text-align: left; } }
```

---

## P3: acabamento

### P3-1. Mensagem de histórico vazio fora da tela no celular
Em 375px aparece só `Nenhuma hunt salva ainda.` cortado.

**Correção:** `td.center { text-align: left; position: sticky; left: 0; }`

### P3-2. Talismã vazio vira 0 sem avisar
Na primeira hunt, os campos vazios vão como `0`.

**Correção:** `placeholder="0"` em `#dmg`, `#leech`, `#mloot` e `#best`.

### P3-3. Foco duplo nos campos de texto
A borda muda e ainda há o outline de 2px com offset. Fica pesado.

**Correção:** `input:focus-visible, textarea:focus-visible { outline: none; border-color: var(--text-1); box-shadow: 0 0 0 1px var(--text-1); }`

### P3-4. Barra de presets mal distribuída em telas estreitas
**Correção:**
```css
@media (max-width:639px) { .pbar .spacer { display: none; } .pbar select { flex: 1 1 100%; max-width: none; } }
```

### P3-5. "Instância" com valor sem analyzer
Depois de salvar, o resumo mostra só `45%`.

**Correção:** acrescente ` · cole o analyzer para ver em minutos` só quando `!A.session && modo === 'partial'`.

### P3-6. Detalhe do histórico: preset sem aviso de diferença
A hunt salva com o preset modificado mostra `Preset "X"` mesmo com o gear diferente.

**Correção:** em `detailRow`, se o preset existir e `gearKey(h.gear) !== gearKey(preset.gear)`, mostre `Preset "X" (modificado)`.

---

**Contagem:** P1 = 3 (P1-3 é o boneco) · P2 = 7 · P3 = 6

**O que não verifiquei:**
- Leitor de tela real: só confirmei os atributos ARIA.
- O P2-5 foi deduzido do código, porque havia só 1 preset.
- O visual fino em 1280px: o painel reduz a captura para ~278px. Os números de layout (colunas 470/658px, analyzer sticky, sem rolagem horizontal em 375px) vieram do JS.

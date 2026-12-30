# Revisão de UX 3: Weapon Proficiency (perks da arma)

## Veredito: **APROVADO COM AJUSTES**
Não há P1 que bloqueie: o editor funciona, salva só o que é válido (`perkList` filtra os níveis bloqueados e os vazios) e é acessível pelo teclado. Os ajustes P2 são sobre **densidade** e **feedback**, e devem entrar antes de liberar.

**Como testei:**
- **Navegador:** http://localhost:5080 em 375×812 e 1280×800, com a Lion Wand no slot da arma.
- **Passos:** Nível da arma = 3 → Nível 1 e Nível 2 em Perk Shaping (Armor Penetration, rank 7) → Nível 3 em "Outro".
- **Resultado:** o 3º Perk Shaping fica desabilitado, os Níveis 4 e 5 ficam "Bloqueado" e a dica de rank aparece.
- **Dados:** nada foi salvo. `/api/hunts` e `/api/presets` continuam `[]`.

**O que está bom:**
- Opções reais da árvore da arma, com reconhecimento em vez de memória.
- Bloqueio pelo nível da arma.
- Limite de 2 Perk Shapings aplicado na própria opção (prevenção de erro).
- Escape "Outro" para o Rubinot divergente.
- O foco volta ao select depois de re-renderizar.

---

## P1
Nenhum.

## P2: aplicar antes de liberar

### P2-1. O editor da arma ficou alto demais (888px a 1280, sendo 604px só de perks)
**O problema:**
- O editor do slot da arma empurra Personagem e o botão de salvar para longe.
- Os perks mudam raramente, mas são revistos a cada hunt.
- O usuário só quer conferir.

**Correção (revelação progressiva):** os perks ficam num `<details>` fechado, com um resumo de uma linha.
```js
// em perkEditor(g): troque  const box = el('div', 'perks')  e  box.append(el('div','lbl','Weapon Proficiency'))  por:
const box = el('details', 'perks'); box.open = perksOpen;            // let perksOpen = false; (global)
box.addEventListener('toggle', () => perksOpen = box.open);
const sm = el('summary'), done = (g.perks || []).filter((x, i) => x.text && (g.prof == null || i + 1 <= g.prof)).length;
sm.append(el('span', 't', 'Weapon Proficiency'),
  el('span', 'sum', [g.prof != null ? `Nível ${g.prof}` : 'Nível —', `${done} ${done === 1 ? 'perk' : 'perks'}`].join(' · ')));
box.append(sm);
```
```css
details.perks > summary { list-style:none; display:flex; align-items:center; gap:8px; min-height:32px; cursor:pointer; font-size:13px; }
details.perks > summary::-webkit-details-marker { display:none; }
details.perks > summary .sum { margin-left:auto; color:var(--text-2); }
details.perks[open] > summary .sum { display:none; }
```
O `perksOpen` global mantém o estado aberto entre os `renderSlotEd()`. Sem ele, cada `change` fecharia o bloco.

### P2-2. A linha de Perk Shaping empilha 3 selects
**O problema:** perk, rank e dica ocupam ~120px por nível.

**Correção:** o perk e o rank ficam na mesma linha, e a dica embaixo.
```css
.prow { grid-template-columns:64px minmax(0,1fr) 96px; }
.prow > select:first-of-type { grid-column:2 / -1; }           /* select do nível ocupa as duas colunas */
.prow > [aria-label^="Perk Shaping"] { grid-column:2; }
.prow > [aria-label^="Refine rank"] { grid-column:3; }
.prow > input, .prow > .hint { grid-column:2 / -1; }
@media (max-width:639px) { .prow { grid-template-columns:52px minmax(0,1fr) 84px; } }
```
Apague `.prow > :nth-child(n+3) { grid-column:2; }`, que esta regra substitui.

### P2-3. O badge `P3` some no celular e não vai para o leitor de tela
**Onde:** `renderDoll()`, linha 1131. O badge usa a classe `ib`, que fica `display:none` abaixo de 640px (a regra era só para "N imb"). O `aria-label` do slot também não cita a proficiency.

**Correção:**
```js
if (g.prof != null) bd.append(el('span', 'pf', `P${g.prof}`));   // classe própria, sempre visível
b.setAttribute('aria-label', `${s.label}: ${g.name}` + (g.tier != null ? `, tier ${g.tier}` : '')
  + (n ? `, ${n} ${n === 1 ? 'imbuement' : 'imbuements'}` : '') + (g.prof != null ? `, proficiency ${g.prof}` : ''));
```

### P2-4. Depois de "Outro (digitar)…", o foco fica no select, não no campo novo
**O problema:** o usuário escolhe "Outro", começa a digitar e as teclas vão para o select, que troca de opção.

**Correção:** em `sel.onchange`, troque `$(id).focus()` por:
```js
const t = document.querySelector(`[aria-label="Perk do nível ${l}"]`), sp = document.querySelector(`[aria-label="Perk Shaping do nível ${l}"]`);
(v === OTHER_PERK ? t : v === SHAPE ? sp : $(id)).focus();
```

### P2-5. Perk Shaping sem perk escolhido "gasta" uma das 2 vagas
**O problema:**
- O Nível 2 em "Perk Shaping…" com "Escolha o perk…" vazio bloqueia o shaping no Nível 3.
- Na hora de salvar, esse nível some (o `x.text` está vazio).
- O usuário fica travado por algo que nem é salvo.

**Correção:** conte só os níveis com shaping preenchido e desbloqueado, e explique na própria opção.
```js
const shapedUsed = () => g.perks.filter((x, i) => x.shaped && x.text && (g.prof == null || i + 1 <= g.prof)).length;
// na criação da opção:
const full = !x.shaped && shapedUsed() >= 2;
const shapeOpt = new Option(full ? 'Perk Shaping… (já usado em 2 níveis)' : 'Perk Shaping…', SHAPE); shapeOpt.disabled = full;
```
E no `sp.onchange`, chame `renderSlotEd(false)` depois de `refreshAll()`, para os outros níveis reavaliarem a opção. Depois, devolva o foco a esse `sp`.

## P3: acabamento

### P3-1. "Bloqueado (acima do nível da arma)" fica cortado a 375px
O texto aparece como "Bloqueado (acima do níve".

**Correção:** use `Bloqueado` e ponha a explicação no `title` do select: `sel.title = 'Suba o nível da arma para liberar'`.

### P3-2. "Nível 1…5" e "Nível da arma" usam a mesma palavra
**Correção:** troque o rótulo das linhas para `Perk ${l}` (`lab.textContent`). O histórico continua `N1:`, que já é curto.

### P3-3. Ordem do editor da arma
Os perks vêm depois dos imbuements. Mantenha. Com o P2-1 fechado, eles viram uma linha só no fim, que é onde o olho termina a conferência.

---

## Resposta ao revisor independente (ux-review-2-independente.md)

Li o parecer inteiro. As medições dele estão certas, e as minhas larguras de estrela estavam erradas: eu não descontei o padding do `.pin` nem o caso dos 3 cards entre 960 e 1140px.

| # | Ponto | Resposta |
|---|---|---|
| 1 | Estrelas 2×5 fluidas em todas as larguras | **CONCORDO.** Com `gap:4px`, a exceção de espaçamento do 2.5.8 cobre os casos abaixo de 24px. Aplique exatamente o código dele e **remova** a regra mobile `repeat(10, 28px)` (e o `.star{width:28px;height:32px}` do media query). Uma regra só é melhor (Nielsen #4). |
| 2 | "Abates pedidos" + 3 colunas a partir de 640px | **CONCORDO.** Com a seção "Recompensa da task" como contexto, "Abates pedidos" basta. Mantenha "Abates nesta hunt" na Bounty Task, que é onde a ambiguidade existia. 3+2 é melhor que 4+1 órfão. |
| 3 | Aviso de level em cor neutra + "corrigir level" | **CONTRAPROPOSTA (pequena).** Concordo em tirar o `--danger` e com o botão. Mas o ⚠ **não** deve usar `--accent`: a regra do P1-1 (ux-review) reserva a brasa para logo, foco de seleção e estado selecionado, e colocá-la num aviso volta a misturar "selecionado" com "atenção". Código abaixo. |
| 4 | `aria-describedby` só na frase do Elite | **CONCORDO.** Use o HTML dele (`#elite-desc`) e a regra `.hint .txt` inline, para a linha não pular. |
| 5 | Abrir Personagem sozinho quando o level estiver vazio | **CONCORDO**, só na 1ª hunt (sem histórico), como ele escreveu. Com a última hunt carregada, o level já vem e a seção fica fechada. |

**Código da contraproposta 3:**
```css
#reward-warn { color:var(--text-1); }
#reward-warn::before { content:"⚠ "; color:var(--text-2); }
.hint .txt { min-height:0; padding:0; font-size:12px; color:var(--text-2); text-decoration:underline; }
```
```js
// em refreshReward(), depois de montar o texto do aviso:
const fix = el('button', 'txt', 'corrigir level'); fix.type = 'button';
fix.onclick = () => { $('secChar').open = true; $('lvl').focus(); $('lvl').select(); };
w.append(' ', fix);
```
O texto do aviso continua: `No Tibia, Expert pede level 150; você está no 120.`

---

**Contagem (perks):** P1 = 0 · P2 = 5 · P3 = 3

**O que não verifiquei:**
- Leitor de tela real.
- Se a correspondência entre o nível da arma e os perks (níveis 6 a 9 sem linha de perk em árvores de 5) bate com o Rubinot: é um dado do jogo, não de UX.

---

## Aprovação final

**Veredito: APROVADO COM 2 AJUSTES P2.** São de CSS e JS, pequenos, e não precisam de nova revisão: aplique e libere.

**Como testei:**
- Testei em 1280×800 e 375×812, com a Lion Wand em proficiency 4, Perk 1 com "+3 hit points on hit" e Perk 2 em Perk Shaping (Armor Penetration, rank 3).
- Não salvei nada: `/api/hunts` e `/api/presets` continuam `[]`.

**Itens que conferi e estão OK:**
- **Aplicações anteriores:** P2-1 a P2-5, P3-1 e P3-2. O resumo fechado mostra `Nível 4 · 2 perks`. O `aria-label` do slot diz `Arma: Lion Wand, proficiency 4`. "Bloqueado" cabe no campo.
- **Os 5 itens da resposta ao revisor:** estrelas fluidas 2×5, `elite-desc`, aviso neutro com ⚠ e "corrigir level".
- **Ícones dos perks:**
  - O ícone do perk escolhido e o do Shaping carregam.
  - O nível vazio ou bloqueado mostra o quadro vazio.
  - O `aria-hidden` está certo, porque o select já diz o perk.
  - Se a imagem falha, o quadro fica vazio, sem ícone quebrado.
- **Layout:**
  - A grade 34 | 48 | 1fr | 96 se alinha.
  - No celular, a 2ª linha do Shaping começa sob o rótulo, sem rolagem horizontal a 375px.
  - Os nomes do pool sem "Spell Augment " ficaram mais limpos.

### Ajuste A (P2): as linhas de perk encostam umas nas outras
**O que vi:** o `.perks` virou `<details>` e perdeu o `display:flex; gap:8px` da `div` antiga. Agora os quadros de 34px do Perk 1 e do Perk 2 se tocam, e o select "Nível da arma" encosta no Perk 1, nos dois tamanhos de tela. Visualmente fica uma coluna de ícones colados.
```css
details.perks[open] > :not(summary) { margin-top:8px; }
details.perks[open] > .field { margin-top:4px; }
```

### Ajuste B (P2): "Weapon Proficiency" fechado não parece clicável
**O que vi:** o resumo fechado é só texto em negrito com `Nível 4 · 2 perks` à direita. Ele não tem o chevron que as outras seções usam (Jakob e consistência). Ao ler o editor da arma, parece um rótulo estático.
```js
// em perkEditor(g), no início do summary:
sm.append(el('span', 'chev', '▸'), el('span', 't', 'Weapon Proficiency'), el('span', 'sum', /* igual a hoje */ ...));
sm.firstChild.setAttribute('aria-hidden', 'true');
```
```css
details.perks[open] > summary .chev { transform:rotate(90deg); }
```
A classe `.chev` já existe e já tem `transition` e cor `--text-3`.

### Observações (P3, não bloqueiam)
- **Quadro do nível bloqueado:** fica igual ao vazio. Para reforçar, use `.prow:has(select:disabled) .pico { opacity:.45; }`.
- **Imagens externas:** os ícones vêm de `static.wikia.nocookie.net`, como as imagens de criaturas e itens. Offline, os quadros ficam vazios e nada quebra. O brief original pedia tudo offline, mas esse padrão já foi aceito para as outras imagens. Se um dia for preciso, copie os PNGs para `wwwroot/img/perks/` e troque `PERKS.img`.

# Revisão de UX 2: veredito do diretor de UX

## Veredito: **APROVADO COM AJUSTES**
Pode ir para o usuário depois que os **3 P1** forem aplicados. Os P2 entram na mesma rodada, se der; os P3 podem ficar para depois.

**Como testei:**
- **Navegador:** http://localhost:5080 em 375×812 e 1280×800, com o analyzer de exemplo colado, Elite marcado, Expert + Gold, level 120 e um prey Dragon Lord com troca de bônus.
- **O que medi via JS:** larguras, alvos de clique e contraste.
- **Estandartes:** analisei os 4 PNGs pixel a pixel, com Pillow.
- **Dados:** nada foi salvo. `/api/hunts` e `/api/presets` continuaram `[]`.

**O que está bom:**
- **Prey:** o card ficou com a cara do site; o estandarte pendurado é um ótimo marcador.
- **Revelação progressiva:** Elite BP e Forge Dust só aparecem quando o Elite está marcado.
- **Talismã:** o stepper funciona com mouse e com as setas.
- **Estrelas:** são um radiogroup com roving tabindex, ←/→/Home/End.
- **Resumos:** os de "Recompensa" e "Personagem" estão certos.
- **Contraste do rótulo colorido do bônus:** 4,7:1 (Damage Boost, o pior) até ~6:1, todos AA.

---

## P1: obrigatório antes de liberar

### P1-1. O estandarte de Damage Reduction tem franja clara do fundo do print
**Onde:** `wwwroot/img/prey-damage-reduction.png`.

**O que medi:** os pixels da borda externa (os opacos que encostam no transparente) têm brilho médio de **115** e p90 de **142**. Nos outros estandartes: Boost 98/108, XP 94/111 e Loot 112/121. É o resto do fundo claro do print que o usuário viu como "esquícios brancos". O escudo branco do meio é parte do desenho e deve ficar.

**Correção:** tirar 1px de alpha da borda. Testei numa cópia: o brilho da borda caiu para 86/103, igual aos outros.
```bash
cd "D:/Bounty Task Rubinot/wwwroot/img"
python -I -c "from PIL import Image, ImageFilter as F; f='prey-damage-reduction.png'; im=Image.open(f).convert('RGBA'); im.putalpha(im.getchannel('A').filter(F.MinFilter(3))); im.save(f)"
```
Depois, recarregue com Ctrl+F5 e confira no card e nos mini-estandartes.

### P1-2. Os placeholders "Tibia: X" parecem valores já preenchidos
**Onde:** `#bp`, `#ebp` e `#killsReq` (`refreshReward()`, linhas 1307–1309).

**O problema:**
- Em cinza dentro do campo, `Tibia: 64` e `200–400` parecem valores que serão salvos.
- Se o usuário deixa o campo vazio achando que já está certo, salva `null`.
- O placeholder some ao digitar, então a referência some quando ela mais ajuda.
- Leitores de tela tratam placeholder de forma inconsistente.

**Correção:** o campo fica vazio e a referência vai para uma linha de dica própria, com um botão "usar" opcional.
```html
<div class="field"><label class="lbl" for="bp">Bounty Points</label>
  <input id="bp" type="number" min="0" step="1" aria-describedby="bp-ref">
  <p class="hint ref" id="bp-ref"></p></div>
<!-- idem para killsReq (killsReq-ref) e ebp (ebp-ref) -->
```
```js
// em refreshReward(): troque as 3 linhas de placeholder por
const ref = (id, v) => { const p = $(id + '-ref'); p.replaceChildren();
  if (v == null) return;
  p.append(`Ref. Tibia: ${v}`);
  if (/^\d+$/.test(String(v)) && $(id).value === '') { const b = el('button', 'txt', 'usar'); b.type = 'button';
    b.setAttribute('aria-label', `Usar ${v} em ${$(id).labels[0].textContent}`);
    b.onclick = () => { $(id).value = v; $(id).dispatchEvent(new Event('input', { bubbles: true })); $(id).focus(); }; p.append(' · ', b); } };
['killsReq', 'bp', 'ebp'].forEach(id => $(id).placeholder = '');
ref('killsReq', d && d.kills); ref('bp', d && d.bp * m); ref('ebp', d && d.ebp);
```
```css
.hint.ref .txt { min-height:0; padding:0; font-size:12px; color:var(--text-2); text-decoration:underline; }
```
Mude também a frase final do `#reward-hint` para: `"Ref. Tibia" é do Tibia oficial, só para comparar. Digite o que o Rubinot te deu.`

### P1-3. O aviso de level pinta a dica inteira de vermelho
**Onde:** `#reward-hint` (`h.classList.add('warn')`, linha 1312).

**O problema:** com level 120 e Expert, a frase neutra "Os números cinza são do Tibia…" também fica em `--danger`. Parece um erro que bloqueia, mas não é.

**Correção:** separe o aviso numa linha própria.
```html
<p class="hint warn" id="reward-warn" hidden></p>
<p class="hint" id="reward-hint"></p>
```
```js
const w = $('reward-warn'); w.hidden = !(d && lvl && lvl < d.lvl);
if (!w.hidden) w.textContent = `No Tibia, ${radioVal('diff')} pede level ${d.lvl}; você está no ${lvl}.`;
// remova o push do aviso em msg e o h.classList.add/remove('warn')
```

---

## P2: deveria corrigir nesta rodada

### P2-1. A ordem das seções mistura o que muda a cada hunt com o que quase não muda
**Hoje:** Task → Recompensa → **Personagem** → Talismã → Instância → Prey → Charms → Equipamento.

**Regra:** do mais variável para o mais estável, porque o usuário cansado preenche de cima para baixo e para quando a base já serve. Personagem (o level muda devagar) não deve ficar entre a recompensa e a instância.

**Nova ordem no HTML:** Task → Recompensa da task → Instância → Prey → Charms → Talismã → Equipamento → **Personagem**. É só mover os blocos `<details id="secInst">`, `secPrey`, `secCharms` para logo depois de `secReward`, e `secChar` para logo depois de `secGear`. Nada no JS depende da ordem.

### P2-2. Dois campos de "kills" com nomes que confundem
**O problema:** "Abates" (Bounty Task) e "Kills pedidos" (Recompensa) misturam dois idiomas e não dizem a diferença.

**Correção:**
- `label[for=kills]`: `Abates nesta hunt`.
- `label[for=killsReq]`: `Abates pedidos pela task`.
- O resumo e o histórico usam `Pedidos: 300`, no lugar de `Kills pedidos: 300` (linha ~1475).

### P2-3. Estrelas do prey com alvo de 17×24px no desktop
**O que medi:** a 1280px, cada card tem 197px e as 10 estrelas ficam espremidas em 167px, com 17px por estrela e gap 0. Isso fica abaixo de WCAG 2.5.8 (24×24) e é fácil errar o clique por uma estrela.

**Correção:** 2 linhas de 5, com 28px. A leitura continua "10 estrelas": 5+5 é chunking.
```css
.stars { display:grid; grid-template-columns:repeat(5, 28px); gap:2px 4px; }
.star { width:28px; height:28px; }
.star svg { width:18px; height:18px; }
```
No `@media (max-width:639px)`, use `.stars { grid-template-columns:repeat(10, 28px); gap:0; }`: o card ocupa a largura toda e cabe numa linha (280px).

### P2-4. Estrela apagada com contraste 2,2:1
**Onde:** `.star { color:#4a4a4a }` sobre `--surface`. A estrela apagada é o indicador do valor, e WCAG 1.4.11 pede ≥3:1.

**Correção:** `.star { color:#6b6b6b; }` (3,7:1).

### P2-5. O aviso Elite é longo demais e fica longe do checkbox
**Onde:** `#elite-hint`, que fica embaixo do grid inteiro e tem 3 linhas a 375px. Ele empurra os abates e a seção seguinte para baixo justamente quando o usuário está com pressa.

**Correção do texto:** `Elite: no Tibia paga +100% de XP, Forge Dust e Elite Bounty Points.` Depois vem o botão de texto `Preencher recompensa`, que faz `$('secReward').open = true; $('ebp').focus();`.

Tire a frase "O Rubinot não publicou…": ela já está, com outras palavras, no `#reward-hint`.

### P2-6. O mini-estandarte com foco fica com opacidade de 45%
**Onde:** `.pbpick button { opacity:.45 }`. O anel de foco herda a opacidade e cai para ~3,9:1. Ele continua visível, mas fica fraco perto do resto da página.

**Correção:** `.pbpick button:focus-visible { opacity:1; }`

---

## P3: acabamento

### P3-1. Talismã com 12 paradas de Tab
Cada um dos 4 campos tem −, campo e +. Como ↑/↓ no campo já sobem e descem o nível, tire os botões do Tab: no `talStepper`, `minus.tabIndex = plus.tabIndex = -1;`. O mouse continua igual, e a dica do campo pode citar o teclado: `Use + / − ou as setas ↑ ↓ para subir ou descer um nível.`

### P3-2. Dificuldade e raridade não dão para desmarcar
Depois de escolhida, uma das 4 opções fica marcada para sempre.

**Correção:** no `change` de `input[name=diff]` e `input[name=rar]`, guarde o valor. No `click`, se o rádio clicado já era o marcado, desmarque (`r.checked = false`) e chame `refreshAll()`.

### P3-3. Espaço entre os grupos de Recompensa
"Raridade" encosta nos botões de Dificuldade, e o grid de campos encosta em Raridade.

**Correção:** `#secReward .body > * + * { margin-top:16px; }`

### P3-4. Estandarte de Improved Loot no limite
A borda dele está com brilho médio de 112, perto do limite. Se o usuário reclamar dele também, aplique o mesmo comando do P1-1 em `prey-improved-loot.png` (testado: cai para 103/121).

### P3-5. Level fora da tabela do histórico
O level só aparece nos detalhes. Acrescente um `title` na célula da data: `Level 120 · Sorcerer`. Não acrescente uma coluna nova, para não pesar a tabela.

---

**Contagem:** P1 = 3 · P2 = 6 · P3 = 5

**O que não verifiquei:**
- Leitor de tela real.
- O visual fino em 1280px: o painel reduz a captura para ~278px, então medi por JS.
- Se os valores de referência do Tibia e o texto da Elite estão corretos: não conferi as fontes.

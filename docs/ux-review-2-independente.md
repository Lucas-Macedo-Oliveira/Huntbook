# Revisão de UX 2: segunda opinião independente

## Veredito: **concordo com a direção, mas 3 ajustes estão com bug e 1 eu mudaria**
- O diretor acertou o diagnóstico em quase tudo.
- Três ajustes, como foram aplicados, **não funcionam** em situações comuns:
  - **P2-3 + P2-4, estrelas:** cortam a 360px e a 1024px.
  - **P3-2, desmarcar:** não funciona com o mouse.
  - **P3-3, espaçamento:** separa duas linhas de dica que andam juntas.
- O alinhamento do talismã tem uma causa real que não estava no parecer.
- Ao mudar o rótulo, o **P2-2** criou um desalinhamento no grid da recompensa.

**Como testei:**
- **Onde:** http://localhost:5080, no navegador do app, com viewports de 320, 360, 375, 400, 660, 1024 e 1280.
- **O que medi via JS:** `getBoundingClientRect`.
- **Correções:** testei todas injetando um `<style>` temporário só na minha aba. `index.html` e as imagens **não foram alterados**.
- **Estandartes:** medi as bordas dos PNGs com Pillow.
- **Dados:** nada foi salvo. `/api/hunts` e `/api/presets` continuam `[]`.

---

## Parecer por ajuste

| Ajuste | Parecer | Verificado no navegador |
|---|---|---|
| P1-1 erosão do PNG de Damage Reduction | CONCORDO COM RESSALVA | OK |
| P1-2 "Ref. Tibia" fora do campo | CONCORDO | OK |
| P1-3 `#reward-warn` separado | CONCORDO COM RESSALVA | OK |
| P2-1 nova ordem das seções | CONCORDO COM RESSALVA | OK |
| P2-2 rótulos de abates | CONCORDO COM RESSALVA | **bug de layout** |
| P2-3/P2-4 estrelas 2×5 / 10 numa linha / #6b6b6b | **DISCORDO** (do mobile e do tamanho fixo) | **bug: cortadas** |
| P2-5 aviso Elite curto + "Preencher recompensa" | CONCORDO COM RESSALVA | OK |
| P2-6 opacidade 1 no foco | CONCORDO | OK (linha 209) |
| P3-1 −/+ do talismã fora do Tab | CONCORDO | OK |
| P3-2 clicar de novo desmarca | CONCORDO COM RESSALVA | **bug: não funciona no mouse** |
| P3-3 espaçamento 16px | CONCORDO COM RESSALVA | **separa dicas irmãs** |
| P3-5 `title` com level na data | CONCORDO COM RESSALVA | pelo código (o histórico está vazio) |

### P1-1. Erosão de 1px no estandarte de Damage Reduction: CONCORDO COM RESSALVA
- **Medição de agora:** o brilho da borda do DR caiu para **84/101** (média/p90). Os outros estão em Boost 102/115, XP 105/118 e Loot 110/120. A franja sumiu.
- **Ressalva 1, tamanho:** o DR tem **47×92px** e os outros **44×91**. Como `.pban` fixa `width:40px`, o DR aparece com ~78px de altura e os outros com ~83px. Fica um estandarte visivelmente mais curto que os demais no mesmo lugar (Gestalt, similaridade).
  - **Correção:** dimensionar pela altura: `.pban { width:auto; height:82px; }` e `.pbpick img { width:auto; height:32px; }`.
- **Ressalva 2, conflito com o briefing:** os 4 PNGs são recortes de print do jogo (comentário da linha 845). O `ux-brief.md` diz "é proibido recortar prints do jogo". Pelo comentário, o usuário mandou o print, então a decisão é dele. Mas o briefing precisa ser atualizado, para os próximos agentes não "corrigirem" isso.

### P1-2. Referência fora do campo: CONCORDO
- Atende Nielsen #1 (visibilidade do estado) e o WCAG 3.3.2: placeholder não substitui rótulo nem dica.
- Funciona. O "usar" some quando o campo tem valor, e o foco volta para o input mesmo depois do `refreshAll` recriar o botão.
- **Nota:** o "usar" mede **22×18px**, abaixo dos 24×24 do WCAG 2.5.8. Como está dentro de uma linha de texto, cai na exceção "inline", então eu manteria.

### P1-3. Aviso separado: CONCORDO COM RESSALVA
- Separar está certo.
- **Ressalva:** o aviso continua em `--danger`, a mesma cor dos erros que impedem salvar (`.err`, `aria-invalid`). Nielsen #9 e a consistência pedem que aviso não use a cor de erro. Além disso, o level que o aviso cita agora mora na **última** seção (P2-1), e corrigir exige rolar tudo.
- **Proposta:**
  ```css
  #reward-warn { color:var(--text-1); }
  #reward-warn::before { content:"⚠ "; color:var(--accent); }
  ```
  ```js
  // em refreshReward(), depois de w.textContent = ...
  const fix = el('button', 'txt', 'corrigir level'); fix.type = 'button';
  fix.onclick = () => { $('secChar').open = true; $('lvl').focus(); $('lvl').select(); };
  w.append(' ', fix);
  ```
  (Reaproveite a regra `.hint.ref .txt` para o botão: `.hint .txt { min-height:0; padding:0; font-size:12px; text-decoration:underline; }`.)

### P2-1. Ordem das seções: CONCORDO COM RESSALVA
- A regra "do mais variável ao mais estável" está certa (Hick e progressive disclosure), e a ordem no HTML ficou como o diretor pediu.
- **Ressalva:** o usuário acabou de pedir o "level atual" e a "classe" como dados importantes. Personagem pode ficar por último, porque vem da última hunt. Mas, como o level alimenta o aviso da Recompensa, o atalho "corrigir level" do P1-3 é o que liga as duas pontas.
- **Na 1ª hunt** (sem histórico): abrir `secChar` se `lvl` estiver vazio, para não ficar escondido.
  ```js
  // depois de carregar a última hunt
  if (!$('lvl').value) $('secChar').open = true;
  ```

### P2-2. Rótulos de abates: CONCORDO COM RESSALVA (bug de layout)
- O rótulo "Abates pedidos pela task" tem ~135px. No grid `.tal`, com 4 colunas, a coluna tem **117px a 1024px** e o rótulo **quebra em 2 linhas**. Medido: o input dele fica em top 563 e os vizinhos em 545, então os campos da mesma linha ficam **18px desalinhados**. A 320px acontece o mesmo, com 2 colunas.
- **Proposta, em duas partes:**
  1. Rótulo `Abates pedidos`. A seção já se chama "Recompensa da task" e o histórico usa "Pedidos: 300", então o contexto desfaz a dúvida que o P2-2 queria resolver.
  2. Recompensa com 3 colunas a partir de 640px. São 5 campos com Elite, o que dá 3+2 em vez de 4+1 órfão.
  ```css
  @media (min-width:640px) { #secReward .tal { grid-template-columns:repeat(3, minmax(0,1fr)); } }
  ```
  **Testado:** a 1024px, os 3 inputs da 1ª linha ficam no mesmo top.

### P2-3 / P2-4. Estrelas: DISCORDO (das 10 numa linha no mobile e do tamanho fixo de 28px)
- **O que concordo:** subir o alvo para ≥24px (WCAG 2.5.8) e apagar com `#6b6b6b`. Medi 3,7:1 sobre `--surface`, o que atende o WCAG 1.4.11.
- **Bug (a), mobile:** `repeat(10, 28px)` = 280px fixos. O miolo do card mede `W − 104` (wrap 24+24, body 12+12, bordas, `.pin` 14+14), então só cabe com **W ≥ 384px**.
  - **A 360px** (o Android mais comum): a 10ª estrela termina em x=332, mas o card termina em 323. Como `.pcard` tem `overflow:hidden`, ela **fica cortada**, e confirmei no print.
  - **A 375px:** cabe, mas invade o padding.
  - O diretor disse que "cabe a 375". Não cabe com folga, e abaixo de 370px não cabe.
- **Bug (b), desktop estreito (≈960–1140px):** com 3 cards lado a lado, o miolo do card cai para ~121–136px e as 5 colunas de 28px (156px) não cabem. **A 1024px**, a 5ª estrela termina em 630 e o card em 620, então **a 5ª coluna fica cortada**.
- **Alternativa:** 2×5 em **todas** as larguras (consistência, Nielsen #4, e uma regra só) e colunas fluidas com teto de 28px.
  ```css
  /* substitui as linhas 213–215 */
  .stars { display:grid; grid-template-columns:repeat(5, minmax(0, 28px)); gap:4px; }
  .star { width:100%; height:auto; aspect-ratio:1; padding:0; background:none; border:0; cursor:pointer; color:#6b6b6b; border-radius:3px; }
  .star svg { width:18px; height:18px; display:block; margin:auto; fill:none; }
  ```
  E **apague a linha 327** (`.stars { grid-template-columns:repeat(10, 28px); gap:0; }`) dentro do `@media (max-width:639px)`.
- **Testado:**
  - 320px: estrelas de 28px, 2×5, sem corte.
  - 375px: idem.
  - 1024px: estrelas de 22,8px, 10ª em 605, dentro do card.
  - 1280px: 28px.
- **WCAG 2.5.8 abaixo de 24px:** com `gap:4px`, os centros ficam a ≥24,8px um do outro, então passa pela exceção de espaçamento. Com o `gap:0` do mobile antigo não passaria.

### P2-5. Aviso Elite: CONCORDO COM RESSALVA
- O texto ficou curto (2 linhas a 375px) e o botão leva direto ao `#ebp`. Funciona.
- **Ressalva 1:** o checkbox tem `aria-describedby="elite-hint"`, então o leitor de tela lê também "Preencher recompensa" como parte da descrição. Melhor envolver só a frase num span e apontar o describedby para ele.
  ```html
  <p class="hint" id="elite-hint" hidden><span id="elite-desc">Elite: no Tibia paga +100% de XP, Forge Dust e Elite Bounty Points.</span> <button type="button" class="txt" id="eliteGo">Preencher recompensa</button></p>
  ```
  E troque no checkbox para `aria-describedby="elite-desc"`.
- **Ressalva 2:** o `.txt` tem `min-height:32px`, e isso faz a linha da dica ter 32px. Use a mesma regra inline do P1-3 (`.hint .txt {…}`) para a dica não "pular" ao marcar o Elite.

### P2-6. Foco do mini-estandarte: CONCORDO
Está aplicado (`.pbpick button:focus-visible { opacity:1; }`) e é suficiente.

### P3-1. −/+ fora do Tab: CONCORDO
- Reduz as paradas de Tab de 12 para 4. O teclado usa ↑/↓, e o mouse e o toque continuam com os botões.
- A dica do campo já cita as setas.

### Talismã desalinhado: causa confirmada e CSS proposto
**O que medi:** a geometria dos 4 `.tstep` está alinhada (mesmo top e altura de 36px). A sensação de "desalinhado" vem de 4 causas:
1. **Número fora do centro:** o input tem `text-align:center`, mas `padding: 0 28px 0 10px` (o `.suf` reserva 28px à direita para o "%"). O número fica deslocado ~9px para a esquerda e o "%" flutua longe dele.
2. **Campo estreito demais no desktop:** com 4 colunas, a **1024px** o input tem **45px**. Tirando 38px de padding e 2px de borda, sobram **~5px** para o texto, então "2,5" é cortado. A 1280px sobram 33px, e "12,25" tem 25px, então passa no limite. A 660px sobram 22px, e "12,25" não cabe.
3. **"−" desabilitado:** como todos os campos começam no mínimo (2,5 / 5), **todos os "−" aparecem a 40% de opacidade** e os "+" a 100%. Os pares ficam assimétricos e parecem quebrados.
4. **Spinner nativo do Chrome:** o `type=number` mostra o spinner ao passar o mouse e ele cai em cima do "%" (`::-webkit-inner-spin-button` está `inline-block`).

**CSS, testado a 320, 375, 1024 e 1280px.** A 1024px o input passa a ter 186px. A 320px tem 57px (31px de texto, o "12,25" cabe).
```css
/* depois da linha 185 */
#secTal .tstep { grid-template-columns:28px minmax(0,1fr) 28px; gap:2px; }
#secTal .tstep .suf input { padding:0 18px 0 6px; appearance:textfield; -moz-appearance:textfield; }
#secTal .tstep .suf::after { right:6px; }
#secTal .tstep input::-webkit-inner-spin-button,
#secTal .tstep input::-webkit-outer-spin-button { -webkit-appearance:none; margin:0; }
#secTal .tstep button:disabled { opacity:1; color:var(--text-3); background:transparent; border-color:var(--line); }
@media (max-width:1199px) { #secTal .tal { grid-template-columns:1fr 1fr; } }
```
- **Por que 2×2 abaixo de 1200px:** abaixo disso, 4 colunas não dão a largura mínima de ~132px por stepper.
- **Por que o disabled ficou assim:** o botão continua com a mesma caixa, e só o glifo e a borda ficam apagados. O WCAG isenta controle desabilitado de contraste.

### P3-2. Desmarcar dificuldade/raridade: CONCORDO COM RESSALVA (bug)
- **Bug confirmado com clique real:** cliquei em "Expert" duas vezes e ele **continuou marcado**.
- **Causa:** o `pointerdown` está no `<input>`, que é invisível (1×1px, `opacity:0`). O usuário clica no `<span>`, e o `pointerdown` sobe para o `<label>`, nunca para o input. `dataset.was` nunca vira `"true"`.
- **Correção** (testada na minha aba: o 2º clique desmarca e o 3º marca de novo):
  ```js
  // linha 1309: trocar r.addEventListener('pointerdown', …) por
  r.closest('label').addEventListener('pointerdown', () => { r.dataset.was = String(r.checked); });
  ```
- **Ressalva:** desmarcar um rádio vai contra a convenção (lei de Jakob), e pelo teclado não há como. Acrescente Delete/Backspace no rádio focado:
  ```js
  r.addEventListener('keydown', e => { if ((e.key === 'Delete' || e.key === 'Backspace') && r.checked) { e.preventDefault(); r.checked = false; refreshAll(); } });
  ```

### P3-3. Espaçamento: CONCORDO COM RESSALVA
- `#secReward .body > * + * { margin-top:16px }` também afasta **#reward-warn** de **#reward-hint** em 16px (medido: 707→725 e depois 741). São duas dicas do mesmo grid, e a proximidade de Gestalt pede que fiquem juntas.
- **Correção:**
  ```css
  #secReward .body > .hint + .hint { margin-top:4px; }
  ```

### P3-5. `title` com level na data: CONCORDO COM RESSALVA
- O código está certo (linha 1467): sem personagem, não há `title`.
- **Ressalva:** `title` não aparece no toque nem no foco do teclado. O dado continua acessível nos detalhes ("Recompensa e personagem"), então serve como bônus. Como o usuário pediu level e classe como dados importantes, se depois quiserem na tabela, prefira uma 2ª linha discreta na célula da data (`<small class="muted">Lv 120 · MS</small>`) a uma coluna nova.

---

## Outros achados (fora da lista do diretor)
1. **Instância a ≤375px:** o `.seg` com `flex-wrap` quebra "Parcial" (e "Sim, 100%" a 320px) para a 2ª linha. As bordas arredondadas ficam erradas: o 1º item da 2ª linha não tem canto esquerdo e o último da 1ª linha não tem canto direito.
   - **Correção barata no mobile:**
     ```css
     .seg { display:grid; grid-template-columns:1fr 1fr; gap:4px; }
     .seg span { border-radius:var(--r-sm) !important; margin-left:0 !important; justify-content:center; }
     ```
     Coloque dentro do `@media (max-width:639px)`.
2. **Tamanhos diferentes dos estandartes:** ver P1-1, ressalva 1.

---

**Resumo dos bugs encontrados:**
1. Estrelas cortadas abaixo de ~370px e entre ~960 e 1140px.
2. Clicar de novo não desmarca a dificuldade/raridade com o mouse.
3. Input do talismã com ~5px úteis a 1024px; número fora do centro, "−" apagado e spinner nativo em cima do "%".
4. Rótulo "Abates pedidos pela task" quebra e desalinha os inputs em 18px.
5. 16px entre aviso e dica da recompensa.
6. Estandarte de DR menor que os outros.

**O que não verifiquei:**
- Leitor de tela real.
- Firefox e Safari (testei só no Chromium do app).
- O histórico com hunts reais: não salvei nada, então o P3-5 foi conferido só pelo código.

# Tier list de Bounty Task × suas hunts

## Request (voice, 29/12)
> "importar essa tier list pro nosso site porém… fazer uma relação dela com… o histórico de hunt do usuário… Essa hunt tá no tier S, você costuma bater X por hora, ou você ainda não tem dados dessa hunt… uma hunt que eu mato Exotic Cave Spider e Exotic Bat… por mais que a task fosse de Exotic Cave Spider, como tem Exotic Bat, também faça relação e mostre no ranking… Por ser a mesma hunt. O que não pode é… o Exotic Bat se repete em outra hunt, e ele faz um somado… Isso não pode… criar algo bonito."
> "o crédito pode tirar… essa tier list é algo público."
> "O esforço é alto… lembra do UX."

## Data (already imported)
- `wwwroot/tierlist.json`: 616 creatures, tiers S 19 / A 59 / B 126 / C 199 / D 141 / E 72, matching the source.
- Each creature is stored as `[nome, tier, classe, hp, xp, [[local, cidade, level], …]]`.
- 360 places; 246 of them are shared by 2 or more creatures; 139 creatures have no place.
- **Classe → task levels** (checked on the source): 2 = Beginner/Adept, 3 = Adept/Expert, 4 = Expert/Master (inferred from the pattern), 5 = Master.
- No author credit (the user's request). There is one Rubinot note: "Classificação geral do Tibia; no Rubinot pode variar. Os seus números são do Rubinot." This is about accuracy, not credit (critical memory rule: never present Tibia as Rubinot).

## Core rule: which place each hunt belongs to (no double counting)
For each saved hunt:
1. Read the kills from the analyzer and map each name to its official name (`creatureName`).
2. Candidates are the places of the **task creature** (`bounty.creature`).
3. Each candidate scores the sum of the kills of the creatures in that place.
4. The hunt goes to **one** place, the one with the highest score. If the top score is tied (for example a hunt that only killed Wyrms, and Wyrm has 4 places), the hunt goes to **"Local não identificado"**. No guessing.
5. The hunt **relates to every creature of that place that was killed in it**. Exotic Cave: an Exotic Cave Spider task that also killed Exotic Bats shows up on both. A creature of the place with 0 kills in the hunt is not related.
6. **Numbers are always per creature AND per place, never summed across places.** If Exotic Bat appears in another place, those hunts form a separate group. The task creature with no place, or with "não identificado", gets a group of its own that never spreads to other creatures.
7. The numbers are **the whole hunt's**: Raw XP/h, Balance/h and Pontos/h, weighted by time (`wavg`), the same as the Dashboard. The analyzer does not split XP by creature, and the screen says "números da hunt inteira".

## Where: a new view "Tier list"
Nav: Nova hunt · Histórico · Dashboard · **Tier list** · Loot Split · Perfil. Desktop at 1280 and 1920.

### Header and filters (the same pattern as the Dashboard)
- h2 "Tier list de Bounty Task". Meta: "616 criaturas · você tem dados de 12".
- Visão **Minhas | Geral** (`vwSeg`, as in Histórico and Dashboard). Geral uses public hunts.
- **Nível da task:** Todas | Beginner | Adept | Expert | Master (filters by class).
- **Buscar** creature or place (search input, 240 px).
- **Só com dados** checkbox.
- A tier index S A B C D E (compact buttons that scroll to the band). The bar is sticky at the top while scrolling.
- Rubinot note (`.hint`) under the bar.

### Bands S → E
- Each band: a tier letter in a 48 px block on the left, plus the creature count. **Neutral colours:**
  - S uses --text-1 on --surface-2 with a --line-strong border;
  - the letters fade from S to E (text-1 → text-3);
  - there are none of the source's rainbow colours ("nada chamativo", black brand).
- To the right of the letter, a grid of **creature tiles** (`repeat(auto-fill, minmax(112px, 1fr))`, gap 8). Each tile is 112×112:
  - sprite 64 at 1× via `centerSprite` (the same as Prey);
  - name 12/16, up to 2 lines with ellipsis;
  - **with data:** a third line "**2,1kk** XP/h" (11px, text-1, 600) and a 1 px line-strong ring on the tile;
  - **without data:** nothing extra. The tile stays quiet, with the sprite at 0.85 opacity.
- Hover/focus: border line-strong; the tile is a `button`.
- The S tier with 19 creatures takes 2 rows at 1280 (9 per row) and about 2 at 1920 (12 per row).

### Detail (drawer on the right, the same `.drawer` as Prey)
- Header: sprite 64 · name (h2) · "Tier S" tag · "1.500 HP · 1.200 XP" · task levels ("Adept · Expert").
- **"Seus números"** (or "Números públicos" in Geral), one block per place:
  ```
  Exotic Cave · Rascacoon · level 100          3 hunts · 2h10
  Raw XP/h 2,1kk   Balance/h 180k   Pontos/h 12,4
  Também nesta hunt: [sprite] Exotic Cave Spider (B)      ← clicking switches the drawer
  Ver as hunts →  (#historico filtered by creature; the hunt ids go in the link)
  ```
  - Places with no data are listed below in text-3: "Hatchery · Quirefang · level 50 — sem hunts suas".
  - "Local não identificado": a block with the same numbers plus the hint "Hunts desta criatura que batem com mais de um local."
  - With no data at all: "Você ainda não tem hunts de {criatura}." plus the places list.
  - Confidence: the Dashboard's `confTag(confOf(n, min))` on each block.
- Esc and close return focus to the tile.

### Summary at the top (only with data, Minhas)
A row of 3 cards (`.kpis` with 3 columns), above the bands:
- "Melhor tier que você caça: S (Exotic Bat)";
- "Criaturas com dados: 12 de 616";
- "Seu melhor XP/h na lista: 2,1kk (Exotic Cave)".

These give the page a strong first glance, with no extra screen and no chart.

## Accessibility
- Tiles are `button`s with an aria-label of "Exotic Bat, tier S, Raw XP/h 2,1kk em 3 hunts" or "…, sem hunts suas".
- Each band is a `section` with aria-labelledby on its letter.
- The tier index buttons are "Ir para o tier S".
- The search results count is announced with `role=status` ("19 criaturas").

## Performance
616 tiles with lazy sprites (IntersectionObserver, as in the avatar grid). The hunt→place matching runs once per render (O(hunts × places of the task creature)).

## Questions for the director
(a) Should a new top-level nav item be added, or should this live inside the Dashboard as a sub-tab?
(b) When a hunt is ambiguous, should Nova hunt show a "Onde foi?" select? It would only appear when the hunt matches more than one place, and would let the user resolve it. This spec leaves it out (v1 = "não identificado").
(c) Are neutral tier colours (light text-1 → dim text-3) acceptable, or does the tier need some coding beyond the letter?

## Acceptance tests
1. 616 tiles under "Todas". "Master" shows only classes 4 and 5. Searching "exotic" shows both, and searching "Rascacoon" shows the creatures of the Exotic Cave.
2. An Exotic Cave Spider task hunt with kills of spiders and bats → both tiles show the same XP/h, and the drawer for each shows the "Exotic Cave" block with the other creature under "Também nesta hunt".
3. A Wyrm-only hunt (4 places) → "Local não identificado" on the Wyrm tile; no Wyrm place block gets data.
4. Two hunts in different places for the same creature → two separate blocks; the numbers are not summed.
5. 1280 and 1920: no horizontal scroll, the sticky filters work, and every sprite is centred at 1×.
6. Keyboard: Tab through the filters → tier index → tiles. Enter opens the drawer; Esc returns focus to the tile.

---

## Decisão do Diretor de UX (29/12): **APROVADO com ajustes (1 P1)**
A regra de um local por hunt, o empate virando "não identificado" e a regra de nunca somar entre locais respondem exatamente ao pedido ("o Exotic Bat se repete em outra hunt… faz um somado… isso não pode"). As faixas S→E neutras, os tiles e a gaveta ficam.

### Decisões
- **(a) Item próprio na nav:** `Nova hunt · Histórico · Dashboard · Tier list · Loot Split · Perfil`. É uma consulta com identidade própria ("algo bonito"), não um recorte do Dashboard. 6 itens cabem a 1280.
- **(b) "Onde foi?" na Nova hunt:** **não** no v1. Hunts só de Wyrm seriam ambíguas toda vez e poriam um campo a mais no caminho de rotina. Ele também se confundiria com o combo "Hunt" da Instância, que tem outra lista. Próximo passo, se "não identificado" crescer: um `Definir local` na **página da hunt**, depois de salvar, só nas hunts não identificadas.
- **(c) Cores neutras:** aprovadas. A letra, a posição da faixa e o esmaecimento S→E bastam. Nada de arco-íris.

### P1: limiar para relacionar criaturas
Hoje uma criatura do local com **1 abate** recebe a XP/h da hunt inteira. No próprio analyzer do usuário, por exemplo, 4 Blood Priest num total de 569 abates ganhariam um "2kk XP/h" falso.
- **Regra:** a hunt se relaciona com a criatura da task **sempre**, e com as outras criaturas do local **só se** elas tiverem **≥ 10 % dos abates da hunt**.
- A pontuação do local continua usando todos os abates.
- Teste novo (7): na hunt de Vicious Squire com 4× Blood Priest (< 10 %), o tile do Blood Priest **não** ganha dados.

### P2
1. **Qual número o tile mostra quando há vários blocos:** o do bloco com **mais tempo de hunt**, por ser o mais confiável. Com mais de um bloco, entra a linha `+1 local`. O `aria-label` diz isso.
2. **Fatia da criatura em cada bloco da gaveta:** `Exotic Bat: 38 % dos abates nestas hunts`. Isso deixa claro que o XP/h é da hunt inteira, e não de cada criatura.
3. **Pontos/h:** só aparece no bloco quando a criatura era **a da task** nessas hunts. Para criaturas relacionadas ("Também nesta hunt"), mostrar `—`, com o `title` "A task era de Exotic Cave Spider".

### P3
1. **Classe 4 = Expert/Master** foi inferida. Conferir na fonte antes de ativar o filtro "Nível da task". Se não houver confirmação, o rótulo da classe 4 no cabeçalho da gaveta leva `(estimado)`.
2. **Card "Seu melhor XP/h na lista":** considera só blocos com confiança Média ou Alta (≥ 1 h). Uma hunt curta isolada não vira destaque.
3. **"Só com dados" começa desmarcado.** A lista completa também é consulta. O resumo no topo já mostra os dados do usuário.

### Implementation review (29/12): **APPROVED**
The P1, P2 and P3 items were applied and tested on real public hunts (read only). Decisions accepted: up to 5 direct links per block (the Histórico filter does not cover related creatures), and the tier letter at the top of the band. P3: with more than 5 hunts in the block, add the text "+N hunts" after the links.

### Abates/h na gaveta + números públicos (29/12): **APROVADO com 1 P2**
- 4 células (Abates/h, Pontos/h, Raw XP/h, Balance/h), "Task de N abates em ~X min neste ritmo." e "Números públicos" quando faltam dados seus: aprovado. O levantamento está certo: só faltava aqui.
- **P2.** O `.tl-st .v.neg` sai de `--danger` e vai para `--text-2`, mantendo o sinal "−". Prejuízo é dado, não erro: mesma regra do Por dia e dos gráficos.
- **P3.** O título "Números públicos" ganha o sufixo " · outros jogadores", para não ser confundido com os seus.
- O tile continua com XP/h, sem seletor. O pedido era a informação ao clicar, e a gaveta agora começa por Abates/h.

### 3 KPI cards removed (29/12): **APPROVED**
The user called them useless. The screen exists to choose a creature, and the header meta ("N criaturas · hunts em X") is enough. No replacement: "algo divertido" there would just be one more number to ignore. If it is ever wanted, the candidate is a "Sua próxima task?" strip based on the Dashboard recommendations. That is not for now.

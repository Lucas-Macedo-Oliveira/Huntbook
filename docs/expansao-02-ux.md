# Expansão 02: especificação de UX/UI (abas, histórico, dashboard, loot split)

Diretor de UX, 28/12/2026. A base é `expansao-01-criativo.md`, que continua valendo onde este documento não fala.
Fiz tudo sozinho, sem agentes auxiliares, para as decisões ficarem coerentes entre si. O mockup do Dashboard está em `docs/mockups/dashboard.html`: abra no navegador, ele é estático e não depende do app.

## 0. Revisão do plano criativo

Concordo com a estrutura: 4 abas, as seções Melhores e Recomendadas dentro do Dashboard, o Loot Split como calculadora que não salva nada, médias ponderadas pelo tempo, confiança escrita em texto e nenhuma nota combinada.

**Ajustes:**

| # | Decisão | Por quê |
|---|---|---|
| A1 | As abas viram **links** (`<nav><a href="#historico" aria-current="page">`), não `role=tablist`. | Cada aba é uma tela com URL própria, então é navegação. Voltar, nova aba e Tab funcionam de graça. Um tablist exige setas e roving tabindex, ou seja, mais código para um resultado pior. Por isso não há navegação por setas. |
| A2 | O `Ctrl+Enter salva` sai do header. | A barra de salvar já mostra o `<kbd>`. |
| A3 | O filtro de criatura no Histórico é um `<select>`, não um combo. | São poucas criaturas, então não precisa digitar. |
| A4 | O eixo X do gráfico avança **uma hunt por passo**, não por tempo. | Hunts do mesmo dia ficariam empilhadas. A data aparece só nos rótulos. |
| A5 | Os pontos do gráfico não recebem foco. O SVG tem `role="img"` e um `aria-label` com o resumo. | Seriam mais de 30 paradas de Tab. Pelo teclado, o mesmo dado está nas barras e no Histórico. |
| A6 | A tabela da party do Loot Split fica sem Damage e Healing. | Esses números não entram na divisão. |
| A7 | Recomendadas: faixa, level, hunts e tempo vão na 2ª linha da célula. | Com 9 colunas, não cabe. |
| A8 | Cortado: o "Comparar opções do Task Board" e a "XP da task/h". Mantido como P2: "Sua média em X". | A XP da task pode já estar dentro do analyzer (`xpInAnalyzer`), então somar seria contar duas vezes. |
| A9 | O aviso de Loot Type usa a classe `.banner`, que já existe, sem `role=alert`. | É o padrão de aviso que o app já tem. |
| A10 | Loot Split: **sem "Copiar tudo"**. Uma linha por transferência e um Copiar por linha. Depois de copiar, a linha fica marcada como copiada. | O banco aceita um comando por vez (FATOS #46). Também não há resumo para o chat: ele seria confundido com um comando. |
| A11 | Entra a métrica **Pontos/h** em Melhores hunts e em Recomendadas (seção 5.0). | Pedido do usuário. É só aritmética com os dados dele. |

**Regra do vermelho:**
- `--accent` (#cf2329) aparece só em três lugares: o sublinhado da aba ativa, a borda ou o fundo de algo "selecionado" (seg, pick, slot) e o `.primary`.
- Nunca em texto, linha, barra ou ícone de gráfico.
- `--danger` fica para erro, aviso e número negativo (`.neg`).
- Os gráficos são só em cinza.

## 1. Header e navegação

```html
<header class="top wrap">
  <div class="brand"><img class="logo" …><div><h1>Bounty Task Rubinot</h1><p class="sub">…</p></div></div>
  <nav class="nav" aria-label="Seções"><a href="#hunt">Nova hunt</a><a href="#historico">Histórico</a><a href="#dashboard">Dashboard</a><a href="#loot">Loot Split</a></nav>
</header>
```

**CSS:**
- `header.top`: `height:64px; padding-block:0; align-items:stretch`. A borda de baixo fica como está.
- `.brand`: `display:flex; align-items:center; gap:12px`.
- `.nav`: `display:flex; margin-left:40px`.
- `.nav a`: `display:flex; align-items:center; padding:0 16px; color:var(--text-2); font-weight:600; text-decoration:none; border-bottom:2px solid transparent; margin-bottom:-1px`.
- `.nav a:hover`: `color:var(--text-1)`.
- `.nav a[aria-current=page]`: `color:var(--text-1); border-bottom-color:var(--accent)`.
- Foco: `outline-offset:-2px`.

**Comportamento:**
- Com hash vazio ou desconhecido, `history.replaceState` grava `#hunt`.
- No `hashchange`, o app faz quatro coisas:
  - mostra só a `<section id="v-hunt|v-historico|v-dashboard|v-loot">` da aba e põe `hidden` nas outras;
  - move o `aria-current` para o link da aba;
  - rola a página para o topo;
  - troca o título: `document.title = "Histórico · Bounty Task Rubinot"`. Em Nova hunt o título é só `Bounty Task Rubinot`.
- Cada painel abre com um `<h2 class="sr-only">` com o nome da aba.
- O foco continua no link clicado.
- A barra de salvar e o `Ctrl+Enter` existem só em `#hunt`.
- O banner de erro de carregamento fica fora dos painéis.

**Abaixo de 640px:**
- `header.top`: `height:auto; flex-wrap:wrap`.
- `.brand`: altura de 56px.
- `.nav`: `flex-basis:100%; margin:0 -16px; overflow-x:auto`.
- `.nav a`: `flex:1; justify-content:center; height:44px; padding:0 8px; white-space:nowrap`.
- Em 375px cada aba fica com cerca de 85px, e as 4 cabem.

**Página:** `.wrap` com largura máxima de 1200px e padding de 24px, que cai para 16px abaixo de 640px. Os breakpoints continuam em 960 e 640.

## 2. Nova hunt (`#hunt`)

É a tela de hoje, sem a `<section class="hist">`.
- **Depois de salvar:** o toast diz `Hunt salva.` e tem a ação `Ver no histórico`. A ação limpa os filtros, abre `#historico`, expande a hunt, rola até ela com `scrollIntoView({block:'center'})` e a destaca com `flashHuntId`.
- **P2:** uma linha `.hint` no resumo: `Sua média em Lion Hydra: 2,1 mi Raw XP/h (4 hunts).`

## 3. Componentes comuns

**Números e tempo:**
- `fmtShort` (KPIs, eixos, barras e tooltip):
  - acima de 1 milhão: `2,1 mi`;
  - acima de mil: `310 mil`;
  - abaixo disso, o número inteiro.
- As tabelas e o Loot Split usam `fmt`.
- Duração: `9h40`, ou `0h30` quando passa de meia hora.

**Filtros** (`.filters`):
- Contêiner: `display:flex; flex-wrap:wrap; gap:12px; align-items:flex-end; margin-bottom:16px`.
- Cada filtro é um `.field` de 180px com `label.lbl` e um `<select>`.
- Rótulos: `Personagem`, `Vocação`, `Criatura` e `Período`. A primeira opção é `Todos` (em Criatura, `Todas`).
- O período é um `.seg` com `7 dias | 30 dias | 90 dias | Tudo`.
- Um filtro só aparece se tiver 2 ou mais opções.
- O botão `.txt` `Limpar filtros` só aparece quando algum filtro está fora do padrão.
- Abaixo de 640px:
  - cada `.field` vira `flex:1 1 140px`;
  - o `.seg` ocupa a linha toda.

**Cabeçalho ordenável:**
- O `<th>` da coluna ativa recebe `aria-sort="descending|ascending"`. As outras colunas não recebem o atributo.
- Dentro do `<th>` vai um `<button class="sort">`: `background:none; border:0; padding:0; font:inherit; color:inherit; height:40px; display:inline-flex; align-items:center; gap:4px; cursor:pointer`.
- Coluna ativa: texto em text-1 e seta `↓` ou `↑` de 11px.
- Em `.num`, a seta fica **antes** do texto.
- O 1º clique ordena do maior para o menor (em Data, do mais novo para o mais antigo). O 2º inverte.

**Estados:**
- `.empty`: um `.card` com `padding:48px 24px; text-align:center`. Dentro, um `<p>` de 14px em text-2 com `margin:0 0 16px` e um `.btn`.
- Carregando: `<p class="muted">Carregando hunts…</p>`, sem skeleton.
- Erro de carregamento: o `.banner` global que já existe. As abas ficam vazias e sem botão.

## 4. Histórico (`#historico`)

Ordem na tela: `.filters`, o resumo e a tabela de hoje, em largura total.
- **Resumo** (`p.hist-sum`, 13px, text-2): `12 hunts · 9h40 · Raw XP/h médio 2,1 mi · Balance/h médio 310 mil`. Com uma hunt só: `1 hunt · …`.
- **Ordenação:**
  - colunas ordenáveis: Data, Duração, Abates, Abates/h, Raw XP/h, Balance/h e Balance;
  - o padrão é Data, da mais nova para a mais antiga;
  - trocar de aba mantém a ordem e os filtros, e recarregar a página reseta.
- **Sem hunts:** `Nenhuma hunt salva ainda.` e o botão `Registrar a primeira hunt`, que leva para `#hunt`.
- **Filtro sem resultado:** `Nenhuma hunt com esses filtros.` e o botão `Limpar filtros`.

## 5. Dashboard (`#dashboard`): referência visual no mockup

### 5.0 Pontos/h (Bounty Points por hora)

- Os Bounty Points saem por task, e uma task pode levar várias hunts. Por isso, **cada hunt conta só a fração da task que fez nela**:
  `pontos da hunt = BP × abates ÷ abates pedidos`.
- `Pontos/h = Σ pontos da hunt ÷ Σ horas`. Com uma hunt só, isso dá `BP × abates/h ÷ abates pedidos`, que é a conta proposta pelo coordenador.
- Só entram hunts com `bountyPoints`, `killsRequired` e `kills` preenchidos e com `sessionMinutes` maior que 0.
- Elite BP não é somado, porque é outra moeda.
- Não há fórmula do Tibia aqui: são só os números que o próprio usuário digitou.
- **Hint**, que aparece sempre que a métrica Pontos está ativa: `Pontos/h: cada hunt conta a parte da task que fez (abates ÷ abates pedidos × Bounty Points), dividida pelo tempo.`

### Layout

**Grid**, todos os blocos com `gap:16px`:
- `.filters`;
- `.kpis`;
- `.dash-row`, com o gráfico e Melhores hunts lado a lado em `7fr 5fr`;
- o card Recomendadas.

Abaixo de 960px, `.dash-row` fica numa coluna só.

**Cards do dashboard** (`.dcard`): `background:var(--surface); border:1px solid var(--line); border-radius:12px; padding:20px 24px`. Abaixo de 640px, o padding cai para `16px`.

**Cabeçalho do card** (`.dhead`):
- `display:flex; align-items:baseline; gap:12px; margin-bottom:16px`.
- `h2`: 15px, peso 600.
- `.meta`: 12px em text-3.
- Controle à direita, com `margin-left:auto`.

**Filtros:** Personagem, cujo padrão é o da última hunt, e Período, cujo padrão é 30 dias.
- **Sem hunts:** `O dashboard aparece depois da primeira hunt salva.` e o botão `Nova hunt`.
- **Período vazio:** `Nenhuma hunt de Dimensian nos últimos 30 dias.` e o botão `Ver tudo`.

**KPIs** (`.kpis`):
- Grid: `repeat(4,minmax(0,1fr)); gap:16px`. Abaixo de 960px são 2 colunas.
- Cada `.kpi` é um `.dcard`. Dentro:
  - `.k`: 12px, text-2, `letter-spacing:.02em`;
  - `.v`: 32px, peso 600, `letter-spacing:-.02em; line-height:1.1; margin:8px 0 6px`. Abaixo de 640px, cai para 24px;
  - `.s`: 12px, text-3.

| .k | .v | .s |
|---|---|---|
| Raw XP/h | `2,1 mi` | `média de 12 hunts` |
| Balance/h | `310 mil` | `total 3,4 mi` |
| Horas caçadas | `9h40` | `48 min por hunt` |
| Hunts | `12` | `3.204 abates` |

Valor negativo recebe `.neg`. Não há setas de tendência nem comparação entre períodos, porque o criativo cortou.

### 5.1 Gráfico "Raw XP/h por hunt"

**Cabeçalho:** `h2` `Raw XP/h por hunt` e `.meta` `últimas 30 hunts`. O gráfico mostra no máximo 30 pontos.

**Tamanho e desenho:**
- O SVG é desenhado em JS com a largura medida e redesenhado com `ResizeObserver`. Não usar viewBox escalado, porque o texto encolheria.
- Altura: 240px, ou 180px abaixo de 640px.
- Margens internas: esquerda 48, direita 12, topo 16, base 28.

**Elementos:**
- **Y:**
  - escala de 0 até um teto arredondado;
  - 4 linhas de grade, `stroke:var(--line)` 1px;
  - rótulos com `fmtShort` em 11px, `fill:var(--text-3)`, alinhados à direita;
  - sem linha de eixo e sem grade vertical.
- **X:** rótulos `dd/mm` da 1ª, da do meio e da última hunt, em 11px text-3.
- **Área:** um `path` fechado sob a linha, com `fill:url(#g)`. O `linearGradient` vertical vai de `#ededed` com opacidade .10 em cima até opacidade 0 na base.
- **Linha:**
  - `stroke:var(--text-1)` de 1.5px, `stroke-linejoin:round; stroke-linecap:round`;
  - segmentos retos, sem suavizar, para não inventar valores entre as hunts.
- **Pontos:** `r=3`, `fill:var(--bg)`, `stroke:var(--text-1)` 1.5. O último ponto fica cheio (`fill:var(--text-1)`), marcando a hunt mais recente.
- **Média:**
  - linha `stroke:var(--text-3)` 1px com `stroke-dasharray:3 4`;
  - rótulo `média 2,1 mi` à direita, 6px acima da linha, em 11px text-3.
- **Hover:**
  - o ponto mais próximo no X fica ativo;
  - aparece uma guia vertical `stroke:var(--line-strong)` 1px;
  - o ponto ativo cresce para `r=5` com `fill:var(--text-1)`;
  - o cursor vira `pointer`.
- **Tooltip** (`.tip`):
  - `background:var(--surface-2); border:1px solid var(--line-strong); border-radius:8px; padding:8px 12px; font-size:12px; box-shadow:0 8px 24px rgba(0,0,0,.5); pointer-events:none`;
  - preso dentro do card e posicionado 12px acima do ponto;
  - 1ª linha: `Lion Hydra · 28/12`, em text-2;
  - 2ª linha: `4,2 mi`, 14px, peso 600, text-1, seguido de ` Raw XP/h · 0h30` em text-3.
- **Clique:** abre a hunt no Histórico, do mesmo jeito que o toast.
- **Acessibilidade:** `role="img"`, com `aria-label="Raw XP/h de 12 hunts, de 01/12 a 28/12. Média 2,1 mi. Melhor: 4,2 mi em 28/12, Lion Hydra."`.
- **Menos de 3 hunts:** `<p class="muted">Salve pelo menos 3 hunts para ver a evolução.</p>`, centrado, com altura mínima de 180px.

### 5.2 Melhores hunts

**Cabeçalho:** `h2` `Melhores hunts` e, à direita, um `.seg.sm` com `XP | Lucro | Pontos`.
- `.seg.sm`: altura de 28px e fonte de 12px.
- O padrão é XP.
- As métricas são Raw XP/h, Balance/h e Pontos/h.

**Lista:** até 5 `<button class="bar">`, em `display:block; width:100%; background:none; border:0; text-align:left; padding:8px 10px; border-radius:8px`. Cada uma tem duas linhas:
- Linha 1, em flex:
  - à esquerda: `.rk` com `1` (12px, text-3, 16px de largura), depois `Lion Hydra` em 13px text-1, depois ` · 28/12 · 0h30` em text-3. O texto é cortado com reticências se não couber.
  - à direita: o valor em `fmtShort`, 13px, peso 600.
- Linha 2: a barra.

**Barra** (`.bt`):
- `height:6px; border-radius:3px; margin-top:6px; background:var(--line-strong)`.
- Largura: valor ÷ máximo da lista.
- A 1ª barra fica em `var(--text-2)` para dar destaque ao topo, sem cor nova.
- Valor negativo: largura 0 e número com `.neg`.

**Interação:**
- Hover e foco na linha: `background:var(--surface-2)`.
- Clique: abre a hunt no Histórico.

**Rodapé** (`.hint`):
- `Hunts com menos de 15 min ficam de fora.`
- Na métrica Pontos, o hint do 5.0 vem antes desse texto.

**Vazios:**
- XP e Lucro: `Nenhuma hunt de 15 min ou mais no período.`
- Pontos: `Nenhuma hunt com Bounty Points e Abates pedidos no período. Preencha os dois em "Recompensa da task" ao salvar.`

### 5.3 Tarefas recomendadas

**Cabeçalho:**
- `h2` `Tarefas recomendadas`.
- `.meta` `todo o histórico de Dimensian`.
- À direita, `.seg.sm` com `Priorizar` (o `.lbl` do grupo, visível) e as opções `XP | Lucro | Pontos`.

**Tabela:** 6 colunas, linhas de 60px.

| Coluna | Conteúdo |
|---|---|
| Criatura | Nome em text-1 + `.tag` `Elite`. Na 2ª linha, em 12px text-3: `4 hunts · 3h10 · lvl 480–512 · última 27/12`. |
| Raw XP/h | `.num`. O valor e, na 2ª linha, a faixa `1,8–2,4 mi` em 12px text-3. |
| Balance/h | Mesmo formato da coluna Raw XP/h. |
| Pontos/h | `.num`. Mostra `—` quando nenhuma hunt da criatura tem os dados. |
| Abates/h | `.num`. |
| Confiança | `.tag`: `Alta` com texto text-1 e borda text-2, `Média` no padrão, `Baixa` com texto text-3 e borda `--line`. |

**Coluna priorizada:**
- O `th` fica em text-1.
- No lugar da faixa, a 2ª linha da célula mostra uma barra (`display:block; height:4px; width:N%; max-width:96px; margin:6px 0 0 auto; border-radius:2px; background:var(--line-strong)`).
- A faixa vai para o `title` da célula.

**Ordem:** decrescente pela métrica priorizada. Na métrica Pontos, criaturas sem o dado vão para o fim.

**Pouca amostra:** um `<details>` abaixo da tabela, com summary `Pouca amostra (3)`. Dentro, a mesma tabela com o texto em text-2.

**Rodapé** (`.hint`): `Baseado só nas suas hunts salvas. Level, party e instância mudam o resultado.`

**Vazios:**
- Sem hunts: `Salve hunts para receber recomendações.`
- Só com amostra baixa: `Ainda não há criatura com 2 hunts. Veja em "Pouca amostra".`, com o `<details>` já aberto.

**Abaixo de 640px:** a tabela fica dentro de `.scroll`, com a coluna Criatura sticky.

### 5.4 Movimento

Todas as animações acontecem só no primeiro render e quando o filtro muda. Nenhuma se repete em loop.
- **KPIs:** `opacity 0→1` e `translateY(4px)→0`, em 240ms com `var(--ease)` e 40ms de atraso entre um card e o próximo.
- **Linha:** `stroke-dasharray` e `stroke-dashoffset` de 100% a 0 em 600ms. A área entra em fade de 400ms depois da linha.
- **Barras:** `width` de 0 ao valor em 400ms com `var(--ease)`.
- **Tooltip:** `opacity` em 120ms.

Com `prefers-reduced-motion: reduce`, nenhuma animação roda. A regra global que já existe cobre isso. A animação da linha deve usar CSS, para essa regra conseguir desligá-la.

## 6. Loot Split (`#loot`)

**Layout:**
- Usa o `.grid 5fr 7fr`. À esquerda, o card sticky. À direita, na ordem: o aviso, o card Transferências e o card Party.
- Abaixo de 960px fica numa coluna só.

**Card da esquerda:**
- `label.lbl` `Party Hunt Analyzer`.
- `<textarea id="party">` com 280px de altura (200px abaixo de 960px) e placeholder `Cole aqui o texto do Party Hunt Analyzer (Ctrl+V)`.
- `.hint`: `No cliente, abra o Party Hunt Analyzer e use o botão de copiar.`
- Botões `.txt`: `Ver com um exemplo`, que só aparece com a textarea vazia, e `Limpar`, que só aparece quando há texto.
- A conta roda a cada `input`. Nada é salvo.

**Antes de colar:** no lado direito, um `.empty` com `O resultado aparece aqui assim que você colar.`

**Aviso de Loot Type:** um `.banner` com `margin-bottom:12px` e este texto exato:
`Loot Type: Market. A divisão da party é feita em Leader. No Party Hunt Analyzer, troque para Leader e copie de novo.`
- "Market" é trocado pelo valor que veio no texto colado.
- Só aparece quando o Loot Type existe e é diferente de Leader.
- A conta não muda por causa dele.

**Card Transferências:**
- **Cabeçalho:** `h2` `Transferências`, com a meta à direita: `0 de 3 copiadas`.
- **Linha de baixo** (`.hint`): `551.322 gp para cada · 4 pessoas · total 2.205.288 gp · 27/12, 19:04–20:04 (0h59)`.
- **Cada linha `.xfer`:**
  - borda inferior `--line` e padding de 12px em cima e embaixo;
  - grid `grid-template-columns:24px minmax(0,1fr) auto auto; column-gap:12px; row-gap:4px; align-items:center`.

  | Parte | Linha | Coluna | Conteúdo |
  |---|---|---|---|
  | `.n` | 1 | 1 | `1`, `2`, … em 12px text-3 |
  | quem paga e quem recebe | 1 | 2 | `Srjair → Thesas`, em 13px text-1, com reticências |
  | valor | 1 | 3 | `180.458 gp`, em 13px, peso 600 |
  | botão | 1 e 2 | 4 | `.btn` `Copiar`, com `aria-label="Copiar transferência 1: 180.458 para Thesas"` |
  | comando | 2 | 2 e 3 | `<code>transfer 180458 to Thesas</code>` |

  - O `<code>` usa `display:block; font:12.5px ui-monospace,Consolas,monospace; color:var(--text-2); background:var(--bg); border:1px solid var(--line); border-radius:var(--r-sm); padding:4px 8px; white-space:nowrap; overflow-x:auto`.
- **Depois de copiar:**
  - a linha ganha `.done`, e a marca **fica** até o texto colado mudar;
  - na linha `.done`: o nome e o valor vão para text-3, o `.n` vira `✓`, o `<code>` vai para text-3 e o botão passa a dizer `Copiado`, com borda `--line` e texto text-3;
  - clicar de novo copia de novo;
  - o contador do cabeçalho é atualizado, e um `aria-live` anuncia `Transferência 1 copiada.`;
  - o foco vai para o botão da próxima linha que ainda não foi copiada, para o usuário seguir com Enter.
- **Rodapé** (`.hint`): `Um comando por vez: copie, cole no NPC do banco e volte para o próximo.`
- **Avisos dentro do card,** acima das linhas:
  - `.hint.warn`: `A soma dos membros (X) difere do total do analyzer (Y). Usei a soma dos membros.`
  - `.hint`: `Hunt com prejuízo: cada um fica com −X gp.`
  - Em vez das linhas, `Todos já estão com a mesma parte. Nada a transferir.`
  - Em vez das linhas, `Só 1 pessoa na party: nada a dividir.`
- **Não há** "Copiar tudo" nem resumo para o chat (A10).

**Card Party:**
- `h2` `Party` e uma tabela com as colunas:
  - `Membro`, com a `.tag` `Líder` no líder;
  - `Balance`;
  - `Parte`, com `paga 772.937`, `recebe 180.458` ou `—`, em text-2;
  - `Loot`;
  - `Supplies`.
- Números com `.num`. Balance negativo com `.neg`.
- Abaixo de 640px, a tabela fica dentro de `.scroll` com a coluna Membro sticky.

**Erros:**
- **Texto não reconhecido:** a textarea ganha `.bad`, aparece o `.err` `Não reconheci um Party Hunt Analyzer. Copie o texto inteiro, com os membros.` e os cards da direita somem.
- **Membro sem Balance:**
  - na tabela Party, o lugar do Balance mostra `sem Balance` com `.danger`;
  - o card Transferências mostra só `Falta o Balance de Srjair. Copie o texto de novo.` (`.hint.warn`);
  - nenhuma conta é feita.

## 7. Ordem e testes

A ordem de implementação é a do criativo: abas, Histórico, Loot Split, Dashboard e, por último, o gráfico.

Testes com funções puras:
- **Split com a amostra do Rubinot:** 3 transferências.
- **Split com o exemplo Market:** 4 transferências e sobra de 4 gp.
- **Média ponderada:** 2 hunts de durações diferentes.
- **Pontos/h:**
  - entrada: BP 50, 321 abates, 500 pedidos, 30 min;
  - pontos da hunt: 50 × 321 ÷ 500 = 32,1;
  - resultado esperado: 64,2 Pontos/h.

## 8. Decisão do usuário (uma só)

- Os números curtos estão como `2,1 mi` e `310 mil`.
- Se você preferir a gíria do jogo (`2,1kk` e `310k`), a mudança é num lugar só, `fmtShort`.

## Revisão da implementação

**Veredito: APROVADO com 1 ajuste P1.** Testei em localhost:5080 nas larguras 1280 e 375, com as 14 hunts de teste, e não salvei nada. O Loot Split confere com a amostra: são 3 transferências, a parte é 551.322 gp e o aviso de Market aparece com o texto exato. Copiar marca a linha com ✓, mostra "1 de 3 copiadas" e passa o foco para a próxima. O Histórico tem aria-sort, título e resumo ponderado certos, e a barra de salvar fica escondida fora de #hunt. O Dashboard está igual ao mockup e não estoura a largura em 375px. O toast continua com o texto informativo e a ação "Ver no histórico". Concordo com isso, porque o aviso de abates vazios é útil.

**P1**
1. **O comando aparece cortado no celular.** Em 375px, `transfer 531605 to Cindel C…` corta o nome e mostra uma barra de rolagem embaixo de cada comando. O comando é a coisa que o usuário precisa conferir antes de colar. Abaixo de 640px:
   - no `.xfer code`, trocar para `white-space:normal; overflow-wrap:anywhere; overflow:visible`;
   - no `.xfer code`, usar `grid-column:2 / -1`, para o comando passar a usar também a largura embaixo do botão;
   - no botão, usar `grid-row:1`.

**P2**
2. Abaixo de 640px, o `.seg.sm` (XP | Lucro | Pontos) pega a regra de mobile do `.seg` (grid 2×2) e quebra em duas linhas de 60px. A correção é `.seg.sm { display:inline-flex; flex-wrap:nowrap }`, fora dessa regra.
3. O rótulo `média X` do gráfico encosta na linha (o coordenador já tinha notado). Dar um halo ao texto resolve sem mexer na posição: `paint-order:stroke; stroke:var(--surface); stroke-width:4px; stroke-linejoin:round`.
4. O subtítulo do header `Dimensian · Rubinot` está fixo no HTML. Com as hunts de "Teste", ele continua dizendo Dimensian. Usar o personagem da última hunt (`Nome · Rubinot`) ou só `Rubinot`.

**P3**
5. Falta o chevron no summary "Pouca amostra". Reaproveitar o `.chev` das seções.
6. O "Sua média em X" na Nova hunt continua como P2 do plano. Pode entrar depois.

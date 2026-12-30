# Dashboard › Minhas: "Por dia" (quanto ganhei)

Request (voice, 29/12): "no dashboard, no Minhas, eu quero que apareça, tipo assim, balance nos últimos dias, o quanto eu ganhei… caçando. Das bounty tasks que eu colei. Tanto de XP que eu ganhei… Sem poluir muito a tela."

## Diagnosis
The current Dashboard answers "what yields the most per hour" (Raw XP/h, Balance/h, XP/h per hunt, best hunts, recommendations).
It does not answer "how much did I earn in these days". The only absolute number is a subtitle, "total 12,3kk", under Balance/h.

## Proposal: ONE new card, nothing else changes
- **Where:** Minhas only (in Geral, other people's balance is not "my earnings"). Full width, right after the 4 KPIs and before the "Raw XP/h por hunt" row.
- **Filters:** obeys the same Personagem / Vocação / Período filters already on the page.
- **No new KPI, no new filter.** That is the "sem poluir".

### Anatomy
```
┌ Por dia · últimos 30 dias ─────────────────────────────── [Balance | XP] ┐
│ +12,3kk total   +1,4kk por dia caçado   melhor: 14/12 +3,1kk   9 de 30 dias │
│ ▁ ▃   █ ▅     ▂ ▆ ▃       ▇   ▄ ▁ ▂            (bars; negative ones go down) │
│ 30/11                        15/12                                   29/12 │
│ Balance do Hunt Analyzer (loot − supplies), somado por dia.                  │
└──────────────────────────────────────────────────────────────────────────────┘
```
- `dhead`: h2 "Por dia" (or "Por semana" / "Por mês", see grouping), meta "últimos 30 dias" / "todo o período", control `.seg.sm` **Balance | XP** (radiogroup, same pattern as `metricSeg`).
- **Summary line** (13/20, numbers 600 in text-1, label in text-2): `total` · `por dia caçado` (average over the days that have hunts) · `melhor dia` (date + value) · `N de M dias caçando`. For "semana" and "mês" the words follow ("por semana caçada", "N de M semanas").
- **Chart:** SVG bars, 160 px high, one bar per calendar day of the window.
  - Positive bar: `--text-1` at 0.55 opacity, and 1 on hover.
  - Negative bar (loss): goes below the zero line, in `--danger`.
  - A day without a hunt gets no bar, only the zero line. Rest days read as gaps.
  - X axis: 3 dates (start, middle, end), as in the line chart. No Y axis: the summary line and the tooltip carry the numbers. That is less ink.
  - Hover/pointer: `.tip` tooltip (the same as the line chart) shows "14/12 · 2 hunts · 1h40" plus "**+3,1kk** balance". Clicking a day with 1 hunt opens that hunt. With 2 or more hunts, clicking does nothing (the tooltip lists the creatures).
- **Grouping by period:** 7 or 30 days → by day (7 or 30 bars). 90 days → by week (13 bars). "Tudo" → by week if the history is ≤ 26 weeks, otherwise by month.
- **Fine print** under the chart (`.hint`), depending on the metric:
  - Balance: "Balance do Hunt Analyzer (loot − supplies), somado por dia."
  - XP: "XP Gain do Hunt Analyzer, somado por dia. A recompensa da task só entra se caiu durante a hunt."

### Which XP? (Rubinot: invent nothing)
"How much XP I earned" = the analyzer's **XP Gain**, the number the client itself shows for the XP that went into the character on Rubinot, with no calculation of ours. The rest of the Dashboard keeps using Raw XP/h to compare hunts (rule already approved). Hunts without XP Gain are left out of the XP sum, and the fine print adds "N hunts sem XP Gain ficaram de fora" when N > 0.

### Bounty tasks
The summary line also shows the period's **Bounty Points**: "+42 Bounty Points", the same per-hunt sum the "Pontos/h" in Melhores hunts already uses. It appears only when > 0, and in both metrics. That covers "das bounty tasks que eu colei" without a third metric.

### States
- Fewer than 2 days with hunts in the window: the bars disappear and the text reads "Cace em pelo menos 2 dias para ver a evolução." The summary line stays.
- The XP metric with no hunt having XP Gain: "Nenhuma hunt do período tem XP Gain."
- `prefers-reduced-motion`: no bar-growth animation (by default the bars grow in 300 ms, once, like the line chart).

### Accessibility
- svg `role=img` with an `aria-label` summary: "Balance por dia, 30/11 a 29/12: total +12,3kk em 9 dias; melhor 14/12 com +3,1kk; 2 dias com prejuízo."
- The seg keeps arrow keys and focus after switching (as in `metricSeg`).
- Colour is never the only signal: negative values carry "−" in the tooltip and the summary.

## Acceptance tests
1. 1280×800 and 1920×1080: the card spans the full width with no horizontal scroll. Bars ≥ 8 px wide at 30 days on 1280.
2. Totals match the sum of the period's hunts (compare with Histórico).
3. A day with a loss shows its bar below zero in --danger and "−" in the tooltip.
4. Switching to XP changes the bars, the summary, the hint and the aria-label. Focus stays on the seg.
5. 7 / 30 / 90 / Tudo → 7 / 30 / 13 bars / by week or month.
6. Geral doesn't show the card. Changing the Personagem filter updates the card.
7. Clicking a day with 1 hunt opens the hunt.

---

## Decisão do Diretor de UX (29/12): **APROVADO com ajustes**
Um card só, só em Minhas, obedecendo aos filtros, sem KPI nem filtro novo: é o "sem poluir" que o usuário pediu.

### Decisões
- **(a) Posição:** logo depois dos 4 KPIs, antes de "Raw XP/h por hunt", como proposto. É o pedido explícito do usuário, e "quanto ganhei" é a 1ª pergunta da página.
- **(b) Qual XP:** o rótulo deixa claro que não é a Raw XP do resto da página.
  - O seg é **`Balance | XP ganha`**, e o rótulo do total também é "XP ganha".
  - **Soma:** `XP Gain` do analyzer **+** `xpReward` das hunts em que `xpInAnalyzer` é falso (a recompensa registrada que caiu fora da hunt). Não é fórmula: é dado que o próprio usuário registrou. Isso cobre "tanto de XP que eu ganhei… das bounty tasks".
  - O resumo mostra `inclui 1,2kk de recompensas de task` quando essa parte é maior que 0.
  - Hint: `XP Gain do Hunt Analyzer, somado por dia, mais a XP das recompensas de task registradas fora dele.`
- **(c) Bounty Points:** entram na linha de resumo, só quando > 0, nas duas métricas.
  - É a **soma simples** dos `bountyPoints` recebidos no período, não a soma proporcional do Pontos/h.
  - `Elite BP` aparece ao lado só quando > 0: `+42 Bounty Points · +3 Elite BP`.

### Ajustes
- **P2. Prejuízo sem `--danger`.** Saldo negativo é dado, não erro (regra da Nova hunt: "saldo negativo sem cor").
  - A barra negativa desce abaixo do zero em `--text-3`, sólida.
  - O sinal "−" no tooltip e no resumo, mais a direção da barra, bastam.
  - No `aria-label` continua "2 dias com prejuízo".
- **P3. Dia da hunt** = data **local** de `sessionStart`. Hunt que passa da meia-noite conta no dia em que começou. Sem `sessionStart`, usar o `savedAt`.
- **P3. Largura das barras:** máximo de 48 px, centralizadas no espaço do dia. Em 7 dias a 1920, isso evita blocos de 200 px.
- **P3. Clique:** cursor de link **só** nos dias com 1 hunt. Nos dias com 2 ou mais, o tooltip lista as criaturas e não há cursor de link.
- **Teste extra 8:** uma hunt com recompensa de XP fora do analyzer soma na "XP ganha" e aparece em "inclui … de recompensas de task". Uma hunt com `xpInAnalyzer` marcado **não** soma de novo.

### Implementation review (29/12): **APPROVED**
All adjustments applied, per the coordinator's report. Summing only when `xpInAnalyzer === false` (skipping undefined) is the safe direction: old hunts may undercount, but never double count. P3: in the summary, write the best day as `melhor: 27/12 +180k` (date before value, as in §Anatomy).

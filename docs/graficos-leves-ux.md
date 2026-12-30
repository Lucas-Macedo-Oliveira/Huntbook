# Dashboard charts: "Por dia" and "Raw XP/h por hunt"

## Request (voice, 29/12)
> "O gráfico do lucro por dia, do XP ganha, ficaram estranhos, já que só tem 2 dias preenchidos. Reformule isso… Já o do Raw XP hora por hunt, ele tá muito duro, tá indo uma linha retona. Transforma o gráfico em algo mais leve, mais legal pros olhos… O gráfico é bom, porém ele tá muito duro."

## Problem seen (1280, 30 days, 2 days with hunts)
- **Por dia:** the axis is 30 calendar days. 28 slots are empty, and the 2 bars sit squeezed into the right corner of a 1150 px card with a 160 px chart. Most of the card is dead space, and the bars say little.
- **Raw XP/h:** straight segments joined at sharp angles (a polyline), a solid 1.5 px line, 3 px dots on every point, an area at 10% opacity, and solid grid lines. It reads as "technical", not as a flow.

## Proposal

### Por dia: the axis is the days you hunted, not the calendar
- **≤ 7 hunted days in the period → a row list** (the same language as "Melhores hunts"). Each hunted day is one 36 px row, most recent first:
  `ter 29/12 · 2 hunts · 1h25  [▬▬▬▬▬▬▬▬▬▬     ]  +274k`
  - the bar is proportional to |value| against the largest of the period;
  - a negative value gets the text-3 bar and the value in --danger;
  - clicking a row with 1 hunt opens it; with 2 or more, the row lists the creatures in the title;
  - with 2 days the card drops from about 300 px to about 160 px, and it reads like a statement.
- **8 or more hunted days → columns for the hunted days only** (empty days are skipped).
  - Bars at most 40 px wide, with 6 px rounded tops.
  - A thin marker in the gap where 1 or more calendar days were skipped.
  - Labels on 3 dates.
  - For "90 dias"/"Tudo" it stays grouped by week/month, as today. The week/month view also shows only the buckets with hunts.
- The summary line and the hints stay as they are. "N de M dias caçando" stays, because it carries the calendar information the chart no longer shows.
- "Cace em pelo menos 2 dias…" now applies only to 0 days. With 1 day, show 1 row.

### Raw XP/h: a soft curve
- **Monotone curve** (Fritsch–Carlson cubic interpolation): smooth, never overshoots past a real value, and every vertex is still exactly on the hunt's value.
- **Line** 2 px in text-1. **Area** with a gradient from 18% to 0%, and the bottom edge fading out.
- **Grid**: dashed lines (2 6) in --line; the Y labels stay.
- **Dots**: hidden at rest, except the last one (filled, 4 px, with a soft 10 px halo at 12% opacity). On hover: the vertical guide line plus a 5 px dot on the point, as today.
- **Average line**: stays dashed, with the label.
- **Animation**: the line draws in (600 ms, as today) and the area fades in after it. Nothing loops.
- Accessibility unchanged: aria-label with a summary, the tooltip, and a click opens the hunt.

## Acceptance tests
1. 30 days with 2 hunted days → 2 rows, no empty calendar, no scroll. 1280 and 1920.
2. A day with a negative Balance → a dim bar plus the value with "−" in text-2 (no red), and the aria-label says "prejuízo".
3. 10 hunted days in 30 → 10 columns with no gaps between hunt days, plus the skipped-days marker.
4. Balance ↔ XP ganha: the switch keeps focus and re-renders.
5. Raw XP/h: the curve passes exactly through every point (hover shows the hunt's value); no overshoot past the extremes (Y stays ≥ 0).

---

## UX Director's decision (29/12): **APPROVED with 1 P2**
- Por dia with the hunted-days axis (rows for ≤ 7 days, columns for 8+ with the skipped-days marker): approved. "N de M dias caçando" keeps the calendar information.
- Raw XP/h with the monotone curve, gradient, dashed grid and dots only on the last point and on hover: approved. It stays exact at every point, with no overshoot.
- **P2. Negative value without red.** As already decided in dashboard-dia-ux.md (P2): a loss is data, not an error. The value goes in `--text-2` with the "−" sign, and the bar stays dim (`--text-3`). `--danger` stays reserved for errors. Test 2 changes to "dim bar + value with − in text-2".

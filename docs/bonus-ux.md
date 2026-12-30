# Nova hunt: bônus de XP e de loot (calendário diário)

## Request (voice, 29/12)
> "Pensar em alguma forma de adicionar também se tem algum buff que a gente não previu. Por exemplo, do bônus diário do Tibia, né? Que tem o bônus de XP e o bônus de loot… Pode ser até um checkbox, porém teria que colocar porcentagem."
> "Pense em algo assim, um XY." (understood as "X% for Y minutes")
> "também tem de bônus de loot no Rubinot… no dia 16 tem 20% de bônus durante 60 minutos… pra gente saber que se tinha bônus de loot ou não naquela hunt."

## What is known (and what is not)
- **Tibia:** the Hunt Analyzer's **Raw XP** leaves out XP boosts (premium, shop, prey bonus). Only **XP Gain** includes them (community sources: TibiaQA). On Tibia's own daily-reward calendar, the XP boost lasts 30 min (TibiaWiki BR).
- **Rubinot:** the calendar is per player and not published. The user sees, for example, "Loot +20% por 60 min" on day 16.
- **Therefore:** the app **calculates nothing** with the bonus, because the Rubinot rules may differ. It records what the user types and uses it to **mark** the hunt and **warn** wherever averages could be inflated.
- **Who is affected:** an XP bonus does not touch Raw XP/h (the dashboard's comparison metric), only "XP ganha" in Por dia. A loot bonus inflates Balance and Balance/h.

## Where: the hunt's context, not the loadout
Prey, Charms, Talismã and Equipamento are **loadout**: they carry over from the previous hunt ("Igual a 26/12").
A calendar bonus is **of the day**: it must not carry over to the next hunt. That is why it goes in the middle column, right below **Instância**. That column holds what describes *this* session.

## Anatomy (below Instância, same `.grp` pattern)
```
Bônus do dia                                   (cap, as "Instância")
☐ XP     [ 20 ] %   por [ 30 ] min
☐ Loot   [ 20 ] %   por [ 60 ] min
Só os do calendário/evento ativos nesta hunt. Minutos em branco = a hunt inteira.
```
- Each row: checkbox (label "Bônus de XP" / "Bônus de loot", visible text "XP" / "Loot"), then `%` input (`.suf`, 72 px, 1–500, integer), "por", minutes input (`.suf` "min", 72 px, 1–1440, optional).
- **The % and minutes stay disabled until the checkbox is ticked.** Ticking focuses the %. The % starts empty, with no guessed number.
- Hint `.hint` under the two rows (text above).
- Live warnings (`.hint.warn`, `aria-describedby` on the field):
  - ticked with no %: on save, "Digite a % do bônus de loot." with focus on the field (it blocks saving, like the other errors);
  - minutes > session duration: "Maior que a hunt (0h20); conta como a hunt inteira." It does **not** block.
- The block always shows (2 compact rows, about 76 px including the hint). There is no "+ Adicionar".
- Editing a hunt fills it from the saved data. A **new** hunt always starts unticked; the bonus is not inherited.

## Data
`boosts: { xp?: { pct, min? }, loot?: { pct, min? } }` on the hunt, next to `instance`.
Server: `record Boost(int Pct, int? Min)` and `record Boosts(Boost? Xp, Boost? Loot)`, with validation of pct 1–500 and min 1–1440, error "Bônus inválido.".

## Where the mark appears
- **Histórico:** a tag next to the creature, like "Elite": `Loot +20%` / `XP +20%` (`.tag`, no colour). Title: "Bônus de loot de 20% por 60 min".
- **The hunt's dashboard (setup):** the line "Bônus: loot +20% por 60 min · XP +20% (hunt inteira)".
- **Dashboard:**
  - the hint goes next to the existing "N de M hunts com debuff de XP": "2 de 9 hunts com bônus de loot." (and/or "de XP");
  - in **Melhores hunts**, the line gets " · bônus loot", like " · debuff XP".
- **Com e sem (hunt dashboard):** a new split, "Bônus de loot: Com bônus / Sem bônus", in the same `SPLIT` pattern. It lets the user see whether the bonus made a difference, with no calculation of ours.
- **Por dia (XP ganha):** no adjustment. XP Gain already includes the bonus, which is the true "XP que ganhei".

## Out of scope (YAGNI)
- A third type ("Outro"). The user mentioned XP and loot; prey, charms and instance already have their own places.
- Discounting the bonus from averages. That would mean inventing a Rubinot formula.

## Acceptance tests
1. At 1280×800 the middle column grows by ≤ 80 px, and the save bar stays visible.
2. Ticking "Loot" enables and focuses the %. Unticking disables it and clears the error.
3. Saving with "Loot" ticked and no % shows the error on the field, gives it focus, and does not send.
4. 20% for 60 min saves `{loot:{pct:20,min:60}}`. Editing the hunt brings back the ticks and the values.
5. A new hunt after that starts unticked.
6. Histórico shows the "Loot +20%" tag. The hunt dashboard shows the line. Dashboard › Minhas shows "1 de N hunts com bônus de loot."
7. A hunt with no bonus saves `boosts: null`, so old hunts are unaffected.
8. Keyboard: Tab goes checkbox → % → min → next checkbox. Space ticks.

---

## Decisão do Diretor de UX (29/12): **APROVADO com ajustes**

### Decisões
- **(a) Coluna do meio, abaixo de Instância:** aprovado. O bônus é do dia, não é herdado, e nunca vira peça do loadout.
- **(b) Marcado sem %:** **não bloqueia.** O que o usuário mais quer saber é *se* teve bônus ("pra gente saber que se tinha bônus de loot ou não"), e ele pode não lembrar a %.
  - `Pct` passa a ser opcional (`int?`, 1–500 quando preenchido). Se vier vazio, salva `{loot:{pct:null,min:…}}`.
  - Tag no Histórico: `Bônus loot` / `Bônus XP`, sem número. O `title` é "Bônus de loot (% não informada)".
  - Na linha da página da hunt: "loot (% não informada)".
  - O erro "Digite a %…" sai. Ficam só as validações de faixa.
- **(c) Split "Com e sem":** entra **só** se o `SPLIT` já some quando um dos lados tem 0 hunts no grupo. Com 1 hunt de bônus em 20, um split de um lado só é ruído. Se o padrão não fizer isso, adicionar essa condição só para este split.

### Ajustes
- **P2. Repouso compacto, sem inputs desabilitados à vista.** A maioria das hunts não tem bônus. 4 campos cinzas parados em toda hunt são ruído e geram a dúvida "por que está desabilitado?".
  - **Em repouso:** o rótulo `Bônus do dia` e **uma linha** com `☐ XP   ☐ Loot` (≈ 44 px no total).
  - **Ao marcar:** surge logo abaixo a linha daquele bônus, `XP  [ % ] por [ min ]` (`.suf` de 72 px), e o foco vai para o %.
  - O hint `Minutos em branco = a hunt inteira.` aparece só quando há algum marcado.
  - Desmarcar esconde a linha e limpa os valores.
  - Teste 1 passa a ser: a coluna cresce ≤ 48 px em repouso e ≤ 120 px com os dois marcados.
- **P3.** O texto "Raw XP não inclui boosts" é fato do Tibia, não confirmado no Rubinot (FATOS-RUBINOT.md). Não mostrá-lo ao usuário nem usá-lo como regra. O doc pode citá-lo só como motivo de não mexer na Raw XP/h.
- **Teste 3 (novo texto):** marcar Loot sem % e salvar → salva `pct:null`. O Histórico mostra `Bônus loot`.
- **Teste 9:** com 0 hunts com bônus no grupo, o split "Com e sem" não aparece na página da hunt.

### Implementation review (29/12): **APPROVED**
- Consistent with what the user asked for (voice: "não quero o calendário no site… é o usuário que vai informar"): the app shows no calendar and only records what the user types.
- Deviation accepted: placeholders plus sr-only text instead of the visible hint, to stay within 120 px.
- P3: the min field also gets the `title` "Em branco = a hunt inteira", so mouse users can see it too.

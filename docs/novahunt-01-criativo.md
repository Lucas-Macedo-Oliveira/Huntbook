# Nova hunt 01: redesenho (plano criativo)

Agente criativo, 29/12/2026. Ponto de partida: `novahunt-00-diagnostico.md`, as 5 capturas e o código de `#v-hunt`.
Isto é só uma proposta. Não editei código.

Restrições que valem para tudo abaixo:
- Só desktop: o desenho é feito para 1280×800 e 1920×1080.
- Vermelho só na borda selecionada, na aba ativa e no botão primário.
- Números curtos (`2,1kk`).
- Nenhum dado sai do modelo.
- Nenhuma fórmula do Rubinot é inventada.
- A criatura da task **nunca** vem pré-selecionada.

## 0. A ideia em uma frase

**A Nova hunt deixa de ser um formulário com 7 sanfonas e vira um "cockpit" com três zonas:**
1. **Hunt:** o que aconteceu, lido do analyzer. É o ponto focal.
2. **Task:** o que muda a cada hunt. É a única decisão obrigatória.
3. **Loadout:** o que quase nunca muda. Aparece como peças visuais com o selo "igual à última hunt".

Quem preenche só toma decisões onde os dados já estão. O resto é conferir com os olhos.

## 1. Três conceitos

### Conceito A: "Wizard em 4 passos"
Colar → Task → Conferir setup → Salvar, com um stepper no topo e uma tela por passo.
- **A favor:** é impossível se perder, e cada passo tem um foco só.
- **Contra:**
  - Quem salva 3 hunts por noite vai clicar "Próximo" 3 vezes em cada uma, para conferir coisas que não mudaram.
  - A edição de uma hunt antiga vira navegação entre passos.
  - Esconde o setup, que é justamente o que o usuário gosta de ver.
```
 ┌ ① Colar ── ② Task ── ③ Setup ── ④ Salvar ┐
 │                                           │
 │      [   Cole o Hunt Analyzer (Ctrl+V)  ] │
 │                                           │
 │                        [ Próximo → ]      │
 └───────────────────────────────────────────┘
```

### Conceito B: "Dashboard da hunt ao vivo"
A tela já nasce como a página da hunt (KPIs, gráficos e comparação), e cada bloco tem um lápis para editar no lugar.
- **A favor:** é a tela mais bonita, e o "foi boa?" aparece imediatamente.
- **Contra:**
  - Editar no lugar espalha 30 campos por 10 blocos, e cada um tem estado de leitura e de edição.
  - Os erros ficam difíceis de achar.
  - O código dobraria.
  - A Recompensa, que é a parte mais importante para as estatísticas, viraria "um lápis entre vários".
```
 ┌ Vicious Squire ✎ ────────────── 2,0kk/h ┐ ┌ Recompensa ✎ ┐
 │ ▇▇▇▇▇▇▇▇ 258   ▇▇▇▇ 176   ▇▇ 93         │ │ —            │
 └──────────────────────────────────────────┘ └──────────────┘
 ┌ Prey ✎ ┐ ┌ Charms ✎ ┐ ┌ Talismã ✎ ┐ ┌ Equip. ✎ ┐ ┌ Instância ✎ ┐
```

### Conceito C: "Cockpit" (Hunt · Task · Loadout) ← **escolhido**
Uma tela só, com três zonas de pesos diferentes:
- **Barra de contexto** (personagem) no topo.
- **Card da hunt** grande, que é a área de colar e, depois de colar, vira o resumo. A lista de criaturas abatidas **é** o seletor da criatura da task.
- **Painel Task** ao lado, com a criatura, Elite, abates, recompensa e instância.
- **Loadout** com 4 peças visuais: Prey, Charms, Talismã e Equipamento. Cada peça leva um selo "Igual a 28/12" ou "Alterado", e os editores atuais abrem numa gaveta lateral.
- **Barra de salvar** com a checklist de pronto.

**Por que este:**
1. Resolve a hierarquia que falta hoje (diagnóstico #3): a decisão obrigatória fica dentro do card focal, o que muda a cada hunt fica ao lado, e o que é herdado fica embaixo, legível sem abrir nada.
2. Mantém o formulário e o visual de Prey e Charms, que só mudam de lugar (para a gaveta).
3. Em 1920, as três zonas cabem lado a lado e sem rolar. Em 1280, a Hunt e a Task ficam acima da dobra.
4. A edição de hunt e o rascunho reaproveitam a mesma tela, sem passos.
5. O custo de código é moderado: são reorganizações de DOM e 3 componentes novos (drop zone, barras de criatura e peças do loadout). Os editores e a validação continuam os mesmos.

## 2. Layout do Cockpit

### 2.1 Grade e medidas
- **Largura da página:**
  - `main.wrap` passa a ter `max-width: 1200px` abaixo de 1600px e `1600px` a partir de 1600px. Isso corrige os 380px vazios de cada lado em 1920.
  - O resto do app pode seguir o mesmo valor. Quem decide é o diretor.
- **Colunas, 1280 a 1599px:**
  - linha 1: `Hunt 7fr | Task 5fr`;
  - linha 2: o Loadout em 4 colunas iguais.
- **Colunas, ≥1600px:** `Hunt 6fr | Task 4fr | Loadout 3fr`. O Loadout vira um trilho vertical com as 4 peças empilhadas.
- **Espaçamento:** gap de 16px entre cards e padding de 20px e 24px nos cards. A barra de contexto tem 56px e a barra de salvar 64px.
- **Linguagem visual de "painel de jogo sóbrio":**
  - cards `--surface` com borda `--line` e um brilho interno de 1px no topo (`inset 0 1px 0 rgba(255,255,255,.03)`);
  - números grandes com `tabular-nums` e `letter-spacing:-.02em`;
  - sprites da wiki em tamanho real, com `image-rendering:pixelated` e uma sombra suave (`drop-shadow(0 2px 6px rgba(0,0,0,.6))`);
  - barras em cinza (`#2a2a2a`, que vai para `#3a3a3a` no hover);
  - nenhum gradiente colorido. O vermelho continua só nos três lugares permitidos.

### 2.2 Estado 1: vazio, antes de colar (1280×800)
```
┌ header (64) ─ Nova hunt* Histórico Dashboard Loot Split Perfil ─────────────── @lucas ▾ ┐
│ (T) Thesas  Sorcerer · lvl [397] · Dimension   Trocar ▾       Última: Vicious Squire 28/12 · 2,0kk/h │ ← contexto 56
├──────────────────────────────────────────────────────┬──────────────────────────────────┤
│                                                      │ BOUNTY TASK                      │
│            ┌ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┐            │ A criatura sai do analyzer.      │
│                [ícone clipboard 40]                  │ Cole primeiro.                   │
│            │   Cole o Hunt Analyzer      │            │                                  │
│                Ctrl+V em qualquer lugar              │ (Recompensa e Instância ficam    │
│            │   desta página              │            │  em cinza, desabilitadas         │
│                                                      │  visualmente, mas legíveis)      │
│            └ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ─ ┘            │                                  │
│   No cliente: Hunt Analyzer → botão copiar.          │                                  │
│   Colar manualmente                                  │                                  │
├─────────────┬─────────────┬─────────────┬────────────┴─┐                                │
│ PREY  =28/12│ CHARMS =28/12│ TALISMÃ =28/12│ EQUIP.  =28/12│ ← loadout (já visível: confere antes) │
│ [spr][spr][+]│ [ic][ic]    │ 2,5·2,5·2,5·5 │ [mini doll]   │                                │
├──────────────────────────────────────────────────────────────────────────────────────────┤
│ ○ Analyzer  ○ Criatura  · Recompensa opcional      [Pública|Particular]  [ Cole o analyzer ] │ ← 64, botão cinza
└──────────────────────────────────────────────────────────────────────────────────────────┘
```
**Foco do olhar:** a drop zone, que é o único elemento com borda tracejada e o maior ícone da tela.

### 2.3 Estado 2: colado, falta escolher a criatura (1280×800)
```
│ (T) Thesas  Sorcerer · lvl [397] · Dimension   Trocar ▾                                   │
├──────────────────────────────────────────────────────┬──────────────────────────────────┤
│ 28/12 · 21:37 → 21:55 · 18min        Ver texto · Trocar│ BOUNTY TASK                      │
│                                                      │ ┌──────────────────────────────┐ │
│ RAW XP/H              BALANCE        ABATES          │ │ ↙ Escolha na lista ao lado    │ │
│ 2,0kk                 70,6k          569             │ │   qual era a criatura da task │ │
│ ▲ 12% vs sua média    232k/h         1.897/h         │ └──────────────────────────────┘ │
│                                                      │                                  │
│ QUAL ERA A CRIATURA DA TASK?                         │ RECOMPENSA                       │
│ ┌──────────────────────────────────────────────────┐ │ Esta hunt fechou a task?         │
│ │[spr] Vicious Squire  ▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇  258   │ │ [Não, continua | Sim, fechei]    │
│ │[spr] Hero            ▇▇▇▇▇▇▇▇▇▇▇▇▇▇  176  task 27/12│ │                                  │
│ │[spr] Renegade Knight ▇▇▇▇▇▇▇  93                 │ │ INSTÂNCIA                        │
│ │      + 4 outras (42)        Outra criatura…      │ │ [Não | 100% | Parcial | —]       │
│ └──────────────────────────────────────────────────┘ │                                  │
├────────────┬────────────┬────────────┬──────────────┴───────────────────────────────────┤
│ PREY =28/12 │ CHARMS ... │ TALISMÃ ... │ EQUIP. ...                                      │
├──────────────────────────────────────────────────────────────────────────────────────────┤
│ ✓ Analyzer  ○ Criatura  · Recompensa opcional   [Pública|Particular]  [ Escolha a criatura ] │
```
**Foco do olhar:**
- primeiro, o Raw XP/h, em 40px. É a resposta para "foi boa?";
- depois, a lista de criaturas, porque o título dela é uma pergunta e é a próxima ação;
- o painel Task aponta para a lista com uma seta discreta.

### 2.4 Estado 3: pronto para salvar (1280×800)
```
├──────────────────────────────────────────────────────┬──────────────────────────────────┤
│ 28/12 · 21:37 → 21:55 · 18min        Ver texto · Trocar│ BOUNTY TASK                      │
│ RAW XP/H              BALANCE        ABATES          │ [spr48] Vicious Squire   [ ] Elite│
│ 2,0kk                 70,6k          569             │ 258 abates (do analyzer) corrigir│
│ ▲ 12% vs sua média em Vicious Squire (1,8kk · 4)     │                                  │
│ ★ Novo recorde de Raw XP/h (+5%)   ╱╲_╱‾ sparkline   │ RECOMPENSA                       │
│ ┌──────────────────────────────────────────────────┐ │ [Não, continua | Sim, fechei*]   │
│ ║[spr] Vicious Squire  ▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇▇  258  ✓   ║ │ Dificuldade [Beg|Ade|Exp|Mas*]   │
│ │[spr] Hero            ▇▇▇▇▇▇▇▇▇▇▇  176             │ │ Raridade    [Nor|Sil*|Gold|Plat] │
│ │[spr] Renegade Knight ▇▇▇▇▇  93                   │ │ Abates pedidos [500] da hunt 27/12│
│ └──────────────────────────────────────────────────┘ │ XP [______]  BP [__]  (Elite: EBP, Dust) │
│                                                      │ [ ] Já está no Hunt Analyzer colado│
│                                                      │ INSTÂNCIA  [Não|100%*|Parcial|—] │
│                                                      │ Vicious Squire Lair · −20% loot  │
│                                                      │ [ ] Passei da 1ª metade (XP −30%)│
├────────────┬────────────┬────────────┬──────────────┴───────────────────────────────────┤
│ PREY ● alterado │ CHARMS =28/12 │ TALISMÃ =28/12 │ EQUIP. =28/12                          │
├──────────────────────────────────────────────────────────────────────────────────────────┤
│ ✓ Analyzer ✓ Criatura ✓ Recompensa · Prey alterado  [Pública|Particular] Todos veem tudo [ Salvar hunt pública ] Ctrl+Enter │
```
- A linha escolhida ganha a **borda vermelha** (`║`) e um ✓ à direita.
- O botão de salvar passa de cinza para **vermelho**. É o único momento em que aparece um bloco vermelho cheio na tela: é o sinal de "pronto".

**Foco do olhar:** o botão vermelho, junto com a checklist toda em ✓.

### 2.5 Os mesmos estados em 1920×1080 (3 colunas, sem rolar)
```
┌ contexto: (T) Thesas Sorcerer · lvl [397] · Dimension  Trocar ▾        Última: Vicious Squire 28/12 · 2,0kk/h ┐
├──────────────────────────────────────┬────────────────────────────┬──────────────────────────┤
│ HUNT (6fr)                           │ BOUNTY TASK (4fr)          │ LOADOUT (3fr)            │
│ vazio:  drop zone 480 de altura      │ vazio: "Cole primeiro"     │ PREY    =28/12           │
│ colado: KPIs + barras de criaturas   │ colado: seta para a lista  │  [spr][spr][+]  ★7 ★5    │
│ pronto: + comparação, recorde e      │ pronto: criatura, recomp., │ CHARMS  =28/12           │
│         sparkline das últimas hunts  │         instância          │  [ic] Carnage → V.Squire │
│         nesta criatura               │                            │ TALISMÃ =28/12           │
│                                      │                            │  Dano 2,5 · Leech 2,5 …  │
│                                      │                            │ EQUIPAMENTO =28/12       │
│                                      │                            │  [paperdoll 3×3 sprites] │
│                                      │                            │  Preset "Squire set"     │
├──────────────────────────────────────┴────────────────────────────┴──────────────────────────┤
│ checklist ·························· [Pública|Particular] Todos veem tudo  [ Salvar hunt pública ] │
```
Em 1920, o Loadout mostra mais detalhes em cada peça, como o nome do charm → criatura e as estrelas do prey, porque o trilho é alto.

## 3. O card da hunt

### 3.1 Vazio: a drop zone
- **Tamanho:** 360px de altura em 1280 e 480px em 1920. Borda tracejada de 1px em `--line-strong`, com raio de 12px.
- **Conteúdo:**
  - ícone de clipboard de 40px em text-3;
  - título `Cole o Hunt Analyzer`, 18px, 600;
  - subtítulo `Ctrl+V em qualquer lugar desta página`, com os `<kbd>`;
  - abaixo, em 12px text-3: `No cliente: Hunt Analyzer → botão copiar.`;
  - por último, o botão de texto `Colar manualmente`, que mostra o textarea de hoje dentro do card.
- **Arrastar:** a área também aceita arrastar texto. Durante o arrasto, a borda fica branca sólida.
- **O textarea `#analyzer` continua existindo** (validação, rascunho e edição dependem dele). Ele só fica escondido atrás de "Ver texto" ou "Colar manualmente".

### 3.2 Colado: o resumo da hunt
- **Linha da sessão** (13px, text-2): `28/12 · 21:37 → 21:55 · 18min`. À direita ficam dois botões de texto:
  - `Ver texto` abre o texto cru num `<details>` dentro do card, com altura máxima de 240px;
  - `Trocar` limpa tudo e volta para a drop zone, com um toast com `Desfazer`.
- **KPIs:** 4 colunas.

  | KPI | Valor | Sub |
  |---|---|---|
  | **Raw XP/h** (o herói) | 40px/600 | a comparação (3.3) |
  | Balance | 28px | `232k/h`. Se for negativo, em `--danger` com `−` |
  | Abates | 28px | `1.897/h` |
  | Duração | 28px | `21:37 → 21:55` |

  - Todos os números usam `fmtShort` (`2,0kk`). O valor exato fica no `title`.
  - O Raw XP/h segue a mesma regra de hoje: tira a recompensa quando `xpInAnalyzer` está marcado.
- **Criaturas abatidas = seletor da task:**
  - **Título-pergunta:** `Qual era a criatura da task?` (12px, maiúsculas, text-2). Depois de escolher, vira `Criatura da task`.
  - **Cada linha** é um `<label>` de radio (o `taskPick` de hoje), com 52px de altura:
    - o sprite de 32px;
    - o nome em 14px/600;
    - uma barra horizontal proporcional ao maior número de abates, com 8px de altura, raio de 4px e cor `#2a2a2a` (`#3a3a3a` no hover);
    - o número de abates, alinhado à direita.
  - **Selecionada:** borda vermelha de 1px em toda a linha, a barra em `--text-2` e um ✓ no fim. O radio fica escondido visualmente, e o foco é o anel branco da linha.
  - **Quantas linhas:** aparecem as 3 mais abatidas, seguidas de `+ 4 outras (42 abates)`, que expande a lista, e de `Outra criatura…`, que abre o combo de hoje dentro da própria lista.
  - **Marcas de sugestão.** Nada vem pré-selecionado. As marcas são tags de 11px com contorno, em text-2:
    - `task de 27/12`, quando a última hunt **deste personagem** foi dessa criatura e não teve recompensa (a task provavelmente continua);
    - `no prey`, quando a criatura está em um dos slots de prey atuais.
  - **Teclado:** as setas sobem e descem entre as linhas (é um radiogroup nativo), e Enter não envia.

### 3.3 Comparação e recorde (o "foi boa?")
- **Antes de escolher a criatura:** `▲ 12% vs sua média de Thesas (todas as criaturas)`, usando `wavg` das hunts dele com 15 min ou mais.
- **Depois de escolher:**
  - `▲ 12% vs sua média em Vicious Squire (1,8kk · 4 hunts)`. O grupo é o mesmo de `sameGroup`/`renderVs`: personagem, criatura e Elite.
  - Com 2 hunts anteriores ou mais, aparece uma **sparkline** de 120×24 com o Raw XP/h das últimas 8 hunts nesse grupo, em `--line-strong`. A hunt atual é um ponto branco de 6px no fim da linha.
  - **Recorde:** o `recordsOf` aplicado à hunt em memória vira a tag `★ Novo recorde de Raw XP/h (+5%)`, com contorno text-1 e a estrela em text-1. É sóbrio, sem dourado.
- **Cores das setas:** ▲ em `--success` e ▼ em text-2. Uma hunt pior não é um erro, então não usa `--danger`.
- **Sem histórico:** a linha não aparece. Na primeira hunt de uma criatura: `Primeira hunt de Thesas em Vicious Squire.`
- **Hunt com menos de 15 min:** `Hunt curta: fora das médias.` Segue a regra das médias.

## 4. O painel Task

Ordem: **Criatura → Recompensa → Instância.**

### 4.1 Criatura
- **Antes de escolher:** uma caixa de 72px com o texto `Escolha na lista ao lado qual era a criatura da task.` e uma seta `↙` (em 1920, `←`).
- **Depois de escolher:**
  - sprite de 48px, nome em 18px/600 e, à direita, `[ ] Elite` (o `label.check` de hoje);
  - abaixo, a linha de abates de hoje: `258 abates nesta hunt (do analyzer) · corrigir`. O input `#kills` aparece só com "corrigir" ou quando a criatura não está no analyzer.

### 4.2 Recompensa: "Esta hunt fechou a task?"
É a mudança que resolve o cenário 6.
- Um seg **`Não, continua | Sim, fechei`**, sem valor padrão. Enquanto ninguém responde, só aparece a pergunta e o hint `Responda para registrar a recompensa. Tasks longas fecham numa hunt só.`
- **`Não, continua`:**
  - Mostra dificuldade, raridade e abates pedidos. Eles descrevem a task e podem se repetir.
  - XP, BP, Elite BP, Forge Dust e "já está no analyzer" **ficam escondidos e vazios**.
  - O hint diz: `A recompensa entra na hunt em que a task fecha.`
- **`Sim, fechei`:** mostra tudo:
  - Dificuldade e Raridade como `.seg` horizontais, com os hints `Ref. Tibia` em cinza, como hoje;
  - Abates pedidos;
  - **XP recebida** e **Bounty Points**, lado a lado;
  - **Elite BP** e **Forge Dust**, que só aparecem com Elite marcado;
  - `[ ] Já está no Hunt Analyzer colado`, que aparece quando a XP tem valor (ux-review-4).
- **Pré-preenchimento permitido:** dificuldade, raridade e abates pedidos vêm da última hunt **deste personagem com a mesma criatura**, se ela existir. Esses campos levam a tag `da hunt de 27/12` em text-3, que some quando o usuário edita.
- **Nunca é copiado:** XP, BP, EBP e Dust, pela regra de contagem dupla.
- **Não é um campo novo no modelo.** O seg é só estado de tela:
  - ao salvar, "continua" grava as recompensas como `null`, como hoje quando estão vazias;
  - na edição, o seg é deduzido: se algum campo de recompensa tem valor, fica "Sim, fechei"; senão, "Não, continua".
- **O resumo da peça** (quando o painel está recolhido em 1280, ver 4.4): `Master · Silver · 500 · 1,2kk XP · 27 BP` ou `Continua · Master · 500`.

### 4.3 Instância
- Um seg compacto: **`Não | 100% | Parcial | —`**. O "—" é o "Não informar" de hoje e tem o `title` "Não informar".
- **O padrão vem da última hunt deste personagem**, exceto o debuff, como hoje.
- **Com 100% ou Parcial**, a seção expande para mostrar:
  - **Hunt:** um combo. Se a criatura da task está em instâncias da wiki (`instWiki`), as instâncias dela aparecem **primeiro** no combo, com a redução: `Vicious Squire Lair · −20% loot`. É uma sugestão. Ela não vem preenchida, a não ser que a última hunt dele já fosse a mesma.
  - **Redução de loot:** vem da lista e pode ser editada, como hoje.
  - **Parcial:** o campo `% do tempo` e a linha `≈ 9 min em instância`.
  - **Debuff:** `[ ] Passei da 1ª metade do tempo do dia (XP −30%)`. O hint longo de hoje vai para o `aria-describedby` e um ícone `?` com tooltip, para a linha não ficar gigante.

### 4.4 Altura em 1280×800
- A coluna Task tem a mesma altura do card da hunt.
- Se a Recompensa "Sim, fechei" e a Instância "Parcial" estiverem abertas ao mesmo tempo, a coluna rola dentro de si, com sombra no topo e no rodapé quando há mais conteúdo.
- **Não há sanfonas.**

## 5. O Loadout (o setup que quase nunca muda)

### 5.1 As peças
São 4 peças. Cada uma é um `<button>` grande: 1280 tem 4 colunas com 148px de altura, e 1920 tem o trilho vertical.

| Peça | Visual (somente leitura) | Vazio |
|---|---|---|
| **Prey** | 3 mini slots de 40px com o sprite da criatura, o ícone do bônus (Damage, Defense, XP ou Loot) no canto e `★7` embaixo | `Sem prey` |
| **Charms** | até 6 ícones de charm de 28px (`charmImg`), com `+2` se houver mais. Em 1920, `Carnage → Vicious Squire` | `Sem charms` |
| **Talismã** | 4 mini medidores: o rótulo (`Dano`, `Leech`, `Loot`, `Best.`), o valor `2,5%` e uma barra fina relativa ao máximo da própria lista do app | sempre tem valor |
| **Equipamento** | um mini paperdoll 3×3 com sprites de 24px e, embaixo, `Preset "Squire set"` ou `6 de 9 slots` | `Sem equipamento` |

**Selo de estado** no canto direito do título de cada peça (11px):
- `= 28/12` em text-3, com o ícone de corrente. É igual à base, e a base é a última hunt **deste personagem**. O `title` diz `Igual à última hunt de Thesas (Vicious Squire, 28/12)`.
- `● Alterado` em text-1. É diferente da base. Aparece também a ação de texto `Voltar ao de 28/12`.
- `Novo` em text-2. É a primeira hunt do personagem, então não há base.
- **Na edição:** `= salvo` ou `● Alterado`, comparando com a própria hunt que está sendo editada.

### 5.2 O editor: uma gaveta lateral
- Clicar numa peça abre um `<dialog>` à direita com 560px de largura e a altura toda, com fundo escurecido a 60%.
- **Dentro, os editores de hoje sem mudar a lógica:**
  - o Prey visual, com os 3 slots, os banners de bônus, as estrelas e "+ Adicionar prey";
  - o seletor visual de Charms, com Major e Minor;
  - os steppers do Talismã;
  - o paperdoll com o editor de slot, os presets e o "Salvar como…".
- **Cabeçalho da gaveta:** `Prey · Thesas`, o selo de estado, `Voltar ao de 28/12` e o `×`.
- **Rodapé:** um botão `Pronto` (`.primary` dentro da gaveta, porque a barra de salvar fica escondida pelo backdrop).
- **Atalhos:** `Esc` fecha. As setas ← e → no cabeçalho trocam de peça (Prey ↔ Charms ↔ Talismã ↔ Equip.), para conferir tudo em sequência.
- **Foco:** fica preso dentro da gaveta e volta para a peça ao fechar.
- Tudo é aplicado na hora, sem "Cancelar": o que for alterado já fica alterado. O `Voltar ao de 28/12` é o desfazer.

### 5.3 A base passa a ser por personagem (corrige o bug do cenário 3)
- A base deixa de ser `hunts[0]` e passa a ser a **última hunt minha com o `characterId` selecionado**.
- Trocar o personagem recarrega desta base: prey, charms, talismã, equipamento, preset e instância (sem o debuff).
  - Toast: `Setup de Srjair carregado (hunt de 27/12).` com `Desfazer`, que volta ao personagem e ao setup anteriores.
  - Se o personagem não tem hunts, o setup fica **vazio** (o talismã fica no nível 1, como hoje) e as peças mostram `Novo`. Nunca herda o setup de outro personagem.

## 6. Barra de contexto (personagem) e barra de salvar

### 6.1 Contexto (56px, no topo da aba, fora dos cards)
- **Monograma** de 32px, seguido do nome em 16px/600 e de `Sorcerer · lvl [397] · Dimension`.
  - O level é um input inline de 64px.
  - A mensagem "sobe para 398 ao salvar" de hoje aparece como hint à direita do input.
- **`Trocar ▾`** abre o `#charSel` atual com `+ Novo personagem…`, e o mini formulário de hoje abre num popover.
- **À direita**, em text-3: `Última: Vicious Squire 28/12 · 2,0kk/h`. É um link para a página da hunt e responde "eu já salvei a de hoje?" antes de colar.
- **Sem personagem:** a barra diz `Sem personagem · a hunt não entra nas médias por personagem` e mostra `Escolher` e `+ Novo personagem` em destaque (contorno branco, sem vermelho).
- **Editando:** a barra ganha o fundo `--surface-2` e o texto `Editando a hunt de Vicious Squire · 28/12 21:55`, com `Cancelar edição`. Substitui o `#editBar` de hoje.

### 6.2 Barra de salvar (64px, sticky embaixo, na largura do conteúdo)
- **À esquerda, a checklist** (13px), com um item por condição:
  - `✓ Analyzer` / `○ Analyzer`;
  - `✓ Criatura` / `○ Criatura`;
  - `✓ Recompensa` / `· Recompensa opcional` (fica ✓ quando o seg foi respondido);
  - o resumo do loadout: `Setup igual a 28/12` ou `Prey alterado`.
  - Cada item pendente é um botão que rola até o lugar e põe o foco nele.
- **À direita:** `[Pública | Particular]`, depois `Todos veem tudo` ou `Só você vê` (12px, text-3), depois o botão, depois `Ctrl+Enter`.
- **Os estados do botão.** Ele **nunca** fica desabilitado:

  | Situação | Rótulo | Estilo |
  |---|---|---|
  | Sem analyzer | `Cole o analyzer` | contorno cinza |
  | Sem criatura | `Escolha a criatura` | contorno cinza |
  | Pronto | `Salvar hunt pública` / `Salvar hunt particular` | `.primary`, vermelho |
  | Editando | `Salvar alterações` | `.primary`, vermelho |
  | Salvando | `Salvando…` | |

  Clicar no estado cinza leva até a pendência, como o item da checklist.
- **O aviso de primeira vez** ("públicas por padrão") deixa de ser uma linha fixa e vira um balão uma vez só, acima do seg, com `Entendi`. A barra cai de cerca de 110px para 64px.

## 7. Os 10 cenários adversariais

1. **Colar em qualquer lugar.**
   - Um listener `paste` no `document`, ativo enquanto a aba é `#hunt`, pega o colar quando o alvo **não** é um campo editável (input, textarea, select ou contenteditable).
   - O texto vai para o `#analyzer`, e o resto do fluxo é o mesmo de hoje.
   - Se já houver uma hunt colada e não salva, aparece no card uma faixa: `Substituir a hunt colada (Vicious Squire, 18min) pela nova?` com `Substituir` e `Manter`.
   - A drop zone diz isso com todas as letras: "Ctrl+V em qualquer lugar".
   - Ler a área de transferência ao voltar de Alt+Tab ficou fora: pede permissão do navegador e assusta.
2. **Duplicata.**
   - Ao colar, o app procura nas minhas hunts uma com o mesmo `sessionStart` e o mesmo `sessionEnd`. Na edição, a própria hunt é ignorada.
   - Se achar, uma faixa no topo do card diz: `Você já salvou esta sessão: Vicious Squire · 28/12 21:56.` com `Abrir a hunt` e `Salvar mesmo assim`.
   - Enquanto a faixa estiver lá, o botão fica cinza com `Já salva`. Clicar em "Salvar mesmo assim" libera o vermelho.
   - Sem `Session data` não há como detectar, então não aparece nada.
3. **Trocar de personagem.** A base passa a ser por personagem (5.3), e o toast de "Setup de X carregado" tem Desfazer. As peças mostram `= 27/12` com a data **da hunt daquele personagem**. Isso torna a troca visível.
4. **Personagem escondido.** O personagem sai da sanfona e vai para a barra de contexto, sempre visível, com nome, vocação e level grandes. O `title` da drop zone também diz `Hunt de Thesas`.
5. **"Igual à última hunt".** Os selos `= 28/12`, `● Alterado` e `Novo` estão em cada peça e na checklist. Também existe `Voltar ao de 28/12`, por peça.
6. **Task em várias hunts.**
   - O seg `Não, continua | Sim, fechei` deixa explícito por que a recompensa está vazia.
   - Dificuldade, raridade e abates pedidos vêm da hunt anterior com a mesma criatura (com tag). XP e BP nunca são copiados.
   - A marca `task de 27/12` na lista de criaturas lembra que existe uma task em andamento.
7. **Texto errado.** O card troca a drop zone por um aviso, e o texto colado fica guardado para "Ver o que colei":
   - **Party Hunt Analyzer** (tem `Loot Type:` e membros): `Isto é um Party Hunt Analyzer.` com `Abrir no Loot Split`, que leva o texto junto (sessionStorage), e `Limpar`.
   - **Texto qualquer:** `Não reconheci um Hunt Analyzer. Ele começa com "Session data:" e tem "Raw XP Gain".` com `Ver o que colei` e `Limpar`.
   - **Analyzer sem "Killed Monsters":** os KPIs aparecem, e a lista vira `Nenhuma criatura no analyzer.` com o combo `Outra criatura…` aberto.
8. **O momento de recompensa.** O Raw XP/h em 40px, a comparação com a média do personagem e depois com a da criatura, a sparkline e a tag de recorde (3.3). Tudo isso aparece **antes** de salvar.
9. **Erro de validação.**
   - Como não há sanfonas, o campo com erro está sempre visível, ou dentro de uma gaveta identificada.
   - A checklist troca para `2 campos para corrigir: Abates pedidos · Prey slot 2`, e cada item é um link.
   - Se o erro estiver no loadout, a gaveta da peça abre com o campo focado, e a peça ganha a borda `--danger` e o texto `1 erro`.
   - O primeiro erro recebe o foco, como hoje.
10. **Edição e rascunho.**
    - `fillForm(h, true)` preenche a mesma tela.
    - A barra de contexto entra no modo edição, e as peças comparam com a hunt salva. O seg de recompensa é deduzido (4.2).
    - Rascunho depois de um 401: a hunt volta para o card, e aparece uma faixa `Rascunho restaurado (21:58).` com `Descartar`.
    - O bloqueio de hoje ("há uma hunt colada e não salva") continua.

## 8. Micro-interações e movimento

Com `prefers-reduced-motion`, nada se move e só há trocas instantâneas.

- **Colar:**
  - a drop zone faz um fade-out de 120ms;
  - os KPIs entram com fade e `translateY(6px→0)` de 200ms, com 40ms de atraso entre um e outro;
  - as barras de criatura crescem de 0 até a largura em 300ms com `ease-out`.
  - Não há contagem animada dos números, porque ela atrasa a leitura.
- **Escolher a criatura:**
  - a borda vermelha aparece na hora;
  - a caixa "Escolha na lista" do painel Task faz um cross-fade de 150ms para a criatura;
  - a comparação muda de "média de Thesas" para "média em Vicious Squire" também em cross-fade.
- **Pronto para salvar:** o botão muda de contorno para `.primary` com uma transição de cor de 200ms. Não há pulso, para continuar "nada chamativo".
- **Selo de peça:** `= 28/12` → `● Alterado` com cross-fade de 150ms.
- **Gaveta:** desliza da direita em 220ms `cubic-bezier(.2,.7,.2,1)`, e o backdrop faz fade de 150ms.
- **Hover:**
  - linhas de criatura e peças passam para `--surface-2`;
  - o sprite sobe 1px.
- **Salvar:** o botão mostra `Salvando…`. No sucesso, o app vai para o card "Hunt salva" da página da hunt, como hoje.
- **Arrastar sobre a drop zone:** a borda fica branca e sólida.

## 9. Estados especiais

- **Visitante:** continua o card de hoje, "Registre suas Bounty Tasks", sem mudança.
- **Conta sem personagem:** a barra de contexto mostra `Crie seu personagem para começar`, e o mini formulário vem aberto. A drop zone continua aceitando o colar.
- **Primeira hunt do personagem:**
  - as peças mostram `Novo` e o hint `Configure uma vez: as próximas hunts de Thesas herdam.`;
  - a comparação mostra `Primeira hunt de Thesas.`
- **Servidor caiu ao salvar:** o texto de erro vai na barra, em `--danger`, com a mensagem atual de `netMsg`. O formulário não muda.
- **Personagem removido (404):** a barra de contexto ganha a borda `--danger` e o texto `Esse personagem não existe mais. Escolha outro.`

## 10. Onde cada campo de hoje vai parar (nada sai do modelo)

| Campo atual | Novo lugar |
|---|---|
| `#analyzer` | dentro do card da hunt (escondido, em "Ver texto" ou "Colar manualmente") |
| `#charSel`, `#lvl`, `#voc`, novo personagem | barra de contexto |
| `taskPick`, `#creature` (Outra) | linhas de criatura do card da hunt |
| `#elite`, `#kills` (corrigir) | Task › Criatura |
| `diff`, `rar`, `#killsReq`, `#xpRew`, `#xpIn`, `#bp`, `#ebp`, `#dust` | Task › Recompensa |
| `inst` (modo), `#instPct`, `#instHunt`, `#instLoot`, `#instXp` | Task › Instância |
| Prey (3 × criatura, bônus, estrelas) | peça Prey → gaveta |
| Charms (charm → criatura) | peça Charms → gaveta |
| Talismã (4 %) | peça Talismã → gaveta |
| `gear`, preset, perks | peça Equipamento → gaveta |
| visibilidade | barra de salvar |

## 11. Cortado ou adiado

| Item | Destino | Motivo |
|---|---|---|
| Ler o clipboard ao voltar com Alt+Tab | Cortado | Pede permissão do navegador. O colar global já resolve. |
| Detectar o colar do analyzer em Histórico e Dashboard (toast "Registrar em Nova hunt") | P2 | Útil, mas fora da tela. |
| Autosave contínuo do rascunho (localStorage) | P2 | Hoje só existe no 401. Vale fazer, mas é outro risco técnico. |
| Somar os abates das hunts da mesma task ("579 abates nesta task") | Adiado | O app não sabe onde a task começou, e a ux-review-4 já cortou o "321 de 500". A tag `task de 27/12` é a versão honesta. |
| Contagem animada dos números | Cortado | Atrasa a leitura e chama atenção. |
| Arrastar um arquivo .txt | Cortado | O cliente copia texto, não salva arquivo. |
| Deduzir o personagem a partir do analyzer | Impossível | O texto não traz o nome. |
| Layout de celular | Fora do escopo | Abaixo de 1100px, tudo vira uma coluna (contexto, hunt, task, loadout), sem nenhum ajuste fino. |
| Preço de itens ou loot estimado | Proibido | Regra do Rubinot e do projeto. |

## 12. Perguntas para o Diretor de UX

1. A largura de 1600px em telas grandes vale só para a Nova hunt ou para o app todo?
2. A gaveta é modal (`<dialog>`, com o foco preso) ou é um painel não modal ao lado? Proponho modal, porque é mais simples e acessível.
3. O botão de salvar em contorno cinza antes de ficar pronto: está de acordo com a regra do vermelho? Ele nunca fica desabilitado.
4. A tag `no prey` na lista de criaturas: ajuda ou é ruído?

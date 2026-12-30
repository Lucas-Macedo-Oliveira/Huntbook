# Nova hunt 02: spec final (Diretor de UX, modo adversarial)

29/12/2026. Entradas: `novahunt-00-diagnostico.md` (com as capturas de 1280 e de 1920), `novahunt-01-criativo.md` ("Cockpit") e o código de `#v-hunt` (`fillForm`, `save`, `validate`, init, `startEdit`, `sessionExpired`).
Não mexi em código nem em dados. Esta spec **substitui** o 01 onde os dois divergem.

**Veredito.** As três zonas do Cockpit ficam: Hunt, Task e Loadout. Também ficam o colar global, a lista de criaturas como seletor, a base por personagem e os selos.

O que sai:
- tudo o que repete a página da hunt, que é o "momento de recompensa" que o usuário pediu ("tela de enviado e já vá para um dashboard dessa hunt"): comparação, sparkline e recorde;
- a checklist;
- o seg "Não, continua | Sim, fechei";
- as setas ←/→ e o "Pronto" vermelho da gaveta;
- a tag "no prey";
- as animações em cascata.

---

## 1. Ataque, peça por peça

| Peça (01) | Ataque | Decisão |
|---|---|---|
| **Colar global** (listener no `document`) | Resolve o cenário 1. Risco: roubar um Ctrl+V que era para um campo. Isso não acontece, porque o colar só é pego quando o alvo **não** é editável. Falta no 01: depois de salvar, o app vai para a página da hunt, então o próximo Ctrl+V acontece **fora** de `#hunt`. | **Fica, e é ampliado.** O colar também é pego em `#historico/<id>`, `#historico`, `#dashboard` e `#perfil` quando o texto é um Hunt Analyzer solo reconhecido (§5.1). Isso corta 2 ações do caminho de rotina. `#loot` e as telas de conta ficam de fora. |
| Drop zone de 360/480 px, arrastar texto | 480 px em 1920 é espaço morto. Ninguém arrasta texto do cliente do Tibia. | **Muda.** `min-height:320px` nas duas larguras. Arrastar: **cortado**. "Colar manualmente" fica, porque é o caminho para quem quer digitar ou corrigir o texto. |
| **Card da hunt**: 4 KPIs, herói de 40 px | "Duração" repete a linha da sessão, e "Abates/h" ninguém usa para decidir nada. 40 px é chamativo. | **Muda.** 3 KPIs: Raw XP/h (32 px), Balance e Duração (24 px). Os horários ficam no título do card. O total de abates vai para o rodapé da lista. |
| **Lista de criaturas = seletor** | É a melhor ideia do 01: transforma a decisão obrigatória em 1 clique onde o dado já está. Risco: parecer pré-selecionada. O foco branco na 1ª linha não é seleção, porque não tem borda vermelha nem ✓. | **Fica.** As linhas passam de 52 para 44 px. A barra proporcional fica: ela substitui os chips de hoje e mostra a proporção sem número extra. |
| Tag `task de 27/12` | É honesta: diz o que o app sabe, sem afirmar que a task continua. | **Fica**, com o `title` explicativo (§4.3). |
| Tag `no prey` | Os slots de prey podem estar desatualizados antes da conferência. A tag sugere "a task é a do prey", e isso é falso com frequência. São 3 tags possíveis competindo com a `task de`. É ruído. | **Cortada** (questão 4). |
| Comparação "▲ 12% vs sua média", sparkline e "★ Novo recorde" | Duplica `renderVs`/`recordsOf` da página da hunt, que abre **1 tecla depois** (Ctrl+Enter). Antes de escolher a criatura, compara com "todas as criaturas", o que mistura grupos (contra a regra das médias). O ▲ em `--success` quebra a regra ▲▼ em text-2. Exige calcular `hm` sobre uma hunt que não existe e ainda não tem level, Elite e personagem confirmados. | **Cortada.** O "foi boa?" fica na página da hunt, que já existe. No formulário, o card mostra os números da hunt, sem julgamento. |
| **"Esta hunt fechou a task?"** (seg sem padrão) | "Não, continua" não grava nada: é igual a não responder. São 3 estados para 2 resultados. | **Muda para um checkbox**: `[ ] Fechei a task nesta hunt`. Desmarcado = continua, que é o caso comum. Marcar mostra os campos da recompensa e põe o foco na XP. O clique é o mesmo de abrir a sanfona de hoje, e a ambiguidade acaba. |
| Copiar dificuldade, raridade e abates pedidos | Hoje o `fillForm(hunts[0])` copia esses campos da última hunt de **qualquer** personagem e de **qualquer** criatura. É dado errado e silencioso. | **Muda.** Os campos só vêm da última hunt do **mesmo personagem + mesma criatura + mesmo Elite**, com a tag `da hunt de 27/12`. Sem essa hunt, ficam vazios. Nunca são copiados: XP, BP, Elite BP, Forge Dust e "já está no analyzer". |
| **Loadout com selos** | Resolve os cenários 3 e 5 sem abrir nada. Risco: "● Alterado" com o link "Voltar ao de 28/12" **dentro** de um `<button>` é um interativo aninhado (HTML inválido). | **Fica.** O "Voltar ao de…" vai só para o cabeçalho da gaveta. O selo fica legível: `Igual a 28/12` em vez de `= 28/12`. |
| Gaveta de 560 px | 560 px aperta o paperdoll com o editor de slot (a coluna de hoje tem ≈660 px). "Pronto" em `.primary` põe um 2º botão vermelho que **não salva**, e vermelho aqui significa salvar. As setas ←/→ brigam com as setas dos inputs, dos combos e dos steppers. | **Muda.** `<dialog>` modal de **600 px**, com o botão `Fechar` em `.btn` neutro. As setas ←/→ entre as peças foram **cortadas**. |
| **Barra de contexto com level** | Resolve o cenário 4. O "Trocar ▾" com popover é um componente novo para algo que um `<select>` nativo já faz. "Última: … · 2,0kk/h" repete a página da hunt. "Dimension" é decoração. | **Fica, simplificada.** O nome é o próprio `#charSel` nativo. À direita fica a **base** do setup (link para a hunt), sem XP/h. |
| Toast "Setup de X carregado" com Desfazer | Para desfazer, seria preciso tirar um snapshot do loadout. Trocar de volta o personagem já recarrega a base dele. | **Fica sem Desfazer.** O texto do toast diz exatamente o que mudou. |
| **Barra de salvar com checklist** | A checklist repete o rótulo do botão ("Cole o analyzer", "Escolha a criatura") e os erros inline. São 4 itens piscando ✓/○: é o "chamativo" que a marca proíbe. | **Checklist cortada.** À esquerda fica **uma** linha de texto: o status/erro, senão o estado do setup (`Setup igual ao de 28/12`). O aviso de primeira vez ocupa esse mesmo lugar, então a barra fica com 64 px fixos. |
| Botão cinza que nunca é desabilitado | Ele já chama `save()`, e `validate()` já foca o 1º erro. Não é preciso um caminho novo. | **Fica** (questão 3): `.btn` neutro com o rótulo do que falta. Fica vermelho só quando está pronto. |
| Detectar Party Analyzer → Loot Split | Cenário 7 real. O usuário usa o Loot Split. O custo é um `sessionStorage`. | **Fica.** |
| Duplicata pela "Session data" | Cenário 2. Custa 1 comparação de strings. | **Fica.** |
| Banner "Rascunho restaurado" com Descartar | Hoje já existe o toast "Hunt restaurada. Confira e salve.", e o "Trocar" do card já descarta. | **Banner cortado.** Fica o toast de hoje. |
| Coluna Task rolando dentro de si | Rolagem interna com sombras é um componente a mais, e a página já rola. A barra de salvar é sticky. | **Cortada.** A página rola. |
| Animações: KPIs em cascata, barras crescendo, sprite subindo 1 px | Atrasam a leitura e são "chamativas". | **Cortadas.** Ficam só 3 transições (§6.8). |

---

## 2. As peças contra os cenários

Legenda: ✓ trata, — não se aplica, ⚠ regra específica abaixo da tabela.

| Cenário | Colar global | Lista = seletor | Checkbox "Fechei" | Prefill da task | Selos e gaveta | Contexto | Barra de salvar |
|---|---|---|---|---|---|---|---|
| 1 Colar sem foco | ✓ | — | — | — | — | — | — |
| 2 Duplicata | ✓ detecta ao colar | — | — | — | — | — | ✓ "Sessão já salva" |
| 3 Trocar personagem | — | — | — | ⚠ a | ✓ base por personagem | ✓ | ✓ texto do setup |
| 4 Personagem escondido | — | — | — | — | — | ✓ | — |
| 5 Igual à última | — | — | — | ✓ tag | ✓ | ✓ link da base | ✓ |
| 6 Task em várias hunts | — | ✓ tag `task de` | ✓ | ✓ sem XP/BP | — | — | — |
| 7 Texto errado | ✓ banners | ⚠ b | — | — | — | — | ✓ |
| 8 Recompensa ("foi boa?") | — | — | — | — | — | — | ✓ vai para a página da hunt |
| 9 Erro de validação | — | ✓ inline | ✓ | — | ✓ "1 erro" e a gaveta abre | ✓ | ✓ |
| 10 Edição | ⚠ c | ✓ | ✓ deduzido | ⚠ d | ✓ `Como salvo` | ✓ modo edição | ✓ "Salvar alterações" |
| 1ª hunt de conta nova | ✓ | ✓ | ✓ | vazio | `Novo` em tudo | ⚠ e | ✓ |
| Rascunho após 401 | — | ✓ | ✓ deduzido | ⚠ d | ⚠ f | ✓ | ✓ |
| Hunt sem personagem | ✓ | ✓ | ✓ | ⚠ g | ⚠ g | ⚠ g | ✓ |
| Criatura fora do analyzer | — | ✓ "Outra criatura…" | ✓ | ✓ | — | — | ✓ |
| Analyzer com 30 criaturas | — | ⚠ h | — | — | — | — | — |
| Elite | — | — | ✓ mostra EBP e Dust | ✓ chave inclui Elite | — | — | — |

Regras:
- **a.** Trocar de personagem (fora da edição):
  - recarrega o loadout e a instância da base dele (sem o debuff);
  - **não** toca em analyzer, criatura, Elite, abates nem recompensa;
  - reavalia o prefill da task só nos campos que ainda têm a tag.
- **b.** Analyzer sem "Killed Monsters": `O analyzer não tem abates.` e "Outra criatura…" já aberto.
- **c.** Editando, um Ctrl+V global mostra o banner de substituir (§5.2). Nunca troca o texto sozinho.
- **d.** Na edição e no rascunho, os campos da task vêm da própria hunt, sem tag e sem prefill.
- **e.** Conta sem personagem: a barra de contexto mostra `Crie seu personagem para começar.` e abre o mini formulário de hoje (`#npick`) embaixo dela. O colar continua funcionando.
- **f.** Rascunho com `editId` → modo edição, com selos contra a hunt salva. Sem `editId` → selos contra a base do personagem do rascunho.
- **g.** `Sem personagem`:
  - a base é a última hunt minha sem `characterId`, e o prefill segue a mesma chave;
  - a barra mostra `#voc` e `#lvl` inline e o texto `Sem personagem vinculado`.
- **h.** Com 30 criaturas aparecem as 3 primeiras e `+ 27 outras · 312 abates`.
  - Expandido, a lista mostra todas com 44 px cada, sem rolagem interna (a página rola), e o botão vira `Mostrar menos`.
  - "Outra criatura…" é sempre a última linha.
- **Editar com troca de personagem:** só muda `characterId`, vocação e level. O loadout **não** recarrega, para não sobrescrever o que foi salvo.

---

## 3. Caminho de rotina: antes × depois

A situação: hunt de rotina, mesmo personagem, task que continua, setup igual. O usuário está na página da hunt anterior, porque é para lá que o app vai depois de salvar.

| Passo | Hoje | Novo |
|---|---|---|
| Ir para Nova hunt | 1 clique na aba | 0 (o Ctrl+V funciona na página da hunt) |
| Dar foco ao campo | 1 clique no textarea (o foco automático só acontece no carregamento) | 0 |
| Colar | Ctrl+V | Ctrl+V |
| Criatura | 1 clique | 1 clique, ou `Espaço`/`↓` (o foco já está na lista) |
| Conferir o setup | 0 às cegas, ou 5 cliques abrindo Instância, Prey, Charms, Talismã e Equipamento | 0 (os selos ficam à vista) |
| Salvar | Ctrl+Enter | Ctrl+Enter |
| **Total** | **5 ações às cegas / 10 conferindo** | **3 ações conferindo** (1 clique + 2 atalhos; só teclado: Ctrl+V, Espaço, Ctrl+Enter) |

**Na hunt que fecha a task**, somam-se as ações abaixo, sem contar a digitação:

| | Hoje | Novo |
|---|---|---|
| Abrir a recompensa | 1 clique para abrir Recompensa | 1 clique para marcar "Fechei" (o foco vai para a XP) |
| Ir até a XP | 1 clique | 0 |
| Ir até o BP | 1 clique | 1 Tab |
| Dificuldade/raridade | de 0 a 2 cliques para corrigir o que veio de outra criatura | 0 (o prefill usa a mesma criatura; com a 1ª da criatura, 2 cliques) |
| **Total** | **+3 a +5** | **+2** |

---

## 4. Layout

### 4.1 Largura (questão 1: decidida para o app todo)
- `.wrap`: `max-width:1200px` como hoje. A partir de `@media (min-width:1600px)`, `max-width:1600px`. Vale para **o app todo**: se só a Nova hunt crescesse, o cabeçalho e as abas mudariam de alinhamento a cada troca de aba.
- Telas estreitas por natureza mantêm o `max-width` interno que já têm: Entrar/Criar conta e a entrada do Loot Split. Os testes 27 e 28 conferem as outras abas em 1920.

### 4.2 Grade
**1280 a 1599 px** (conteúdo de 1152 px):
```
contexto (56)                                         grid-column 1/-1
┌ Hunt 7fr ≈664 ───────────────┬ Task 5fr ≈472 ──────┐   gap 16
├ Prey ≈276 ┬ Charms ┬ Talismã ┬ Equipamento ────────┤   repeat(4,1fr), peças de 132 de altura
barra de salvar (64, sticky bottom, largura do conteúdo)
```
**≥ 1600 px** (conteúdo de 1552 px):
```
contexto (56)
┌ Hunt 6fr ≈702 ──────┬ Task 4fr ≈468 ─────┬ Loadout 3fr ≈351 ┐   gap 16
│                     │                    │ Prey             │   peças empilhadas, gap 12
│                     │                    │ Charms · Talismã │
│                     │                    │ Equipamento      │
barra de salvar (64)
```
- **Abaixo de 1100 px:** uma coluna só (contexto, Hunt, Task, Loadout), sem ajuste fino. O celular não é requisito.
- **Alturas:** Hunt e Task usam o `stretch` da grade, então têm a mesma altura. Nenhuma coluna rola por dentro.
- **Padding dos cards:** 20 px. O raio é o de hoje.
- Cards com `--surface`, borda `--line` e um brilho de topo de 1 px (`inset 0 1px 0 rgba(255,255,255,.03)`).

### 4.3 Barra de contexto (56 px, `--surface`, raio de 12, padding 0 16, flex com gap 12)
`[monograma 32] [#charSel 16/600] Sorcerer · lvl [#lvl 64px] <hint do level> ········ Setup da hunt de 28/12 · Vicious Squire ↗`

- `#charSel` é o `<select>` nativo de hoje, com as opções: personagens, `Sem personagem` e `+ Novo personagem…`.
  - O rótulo acessível é `Personagem`.
  - O `+ Novo personagem…` abre o `#npick` de hoje logo abaixo da barra.
- A vocação é texto (13 px, text-2). Em `Sem personagem` ela vira o `#voc` inline.
- `#lvl` com o rótulo visual `lvl` e `aria-label="Level"`. O hint de hoje ("sobe para … ao salvar") fica à direita, em 12 px text-3.
- **Direita (13 px, text-3):**
  - com base: `Setup da hunt de 28/12 · Vicious Squire` (link para `#historico/<id>`; a data é a da **sessão**, não a do `savedAt`);
  - sem base: `Primeira hunt de Thesas`;
  - sem personagem: `Sem personagem vinculado`.
- **Editando:** fundo `--surface-2`, e o texto da esquerda depois do level é `Editando a hunt de Vicious Squire · 28/12 21:55`. À direita, `Cancelar edição` (`.txt`, recebe o foco como hoje). Substitui o `#editBar`.
- **Personagem removido (404 ao salvar):** a borda da barra fica `--danger`, com o texto `Esse personagem não existe mais. Escolha outro.`

### 4.4 Card da hunt
**Vazio:**
- drop zone com `min-height:320px`, borda tracejada de 1 px em `--line-strong`, raio de 12, centralizada:
  - ícone de clipboard de 40 px em text-3;
  - `Cole o Hunt Analyzer` (18/600);
  - `<kbd>Ctrl</kbd>+<kbd>V</kbd> em qualquer lugar desta página` (13, text-2);
  - `No cliente: Hunt Analyzer → botão de copiar.` (12, text-3);
  - `Colar manualmente` (`.txt`): mostra o `#analyzer` (textarea de hoje, 10 linhas) **no lugar** da drop zone, com o rótulo `Texto do Hunt Analyzer` e o foco nele.
- A drop zone tem `tabindex="0"`, `role="region"` e `aria-label="Colar o Hunt Analyzer de Thesas"`. Ela recebe o foco ao entrar em `#hunt` com o card vazio.

**Colado:**
- **Título (14/600):** `Hunt de 28/12 · 21:37 → 21:55`. À direita, os botões `.txt`:
  - `Ver texto`: abre e fecha o `#analyzer` editável, com `max-height:240px`;
  - `Trocar`: limpa analyzer, criatura, abates e recompensa, mas não o loadout nem os campos da task. Mostra o toast `Analyzer removido.` com `Desfazer`. Volta para a drop zone.
- **KPIs** (3 colunas, `tabular-nums`, `letter-spacing:-.02em`):

  | Rótulo (12, text-2) | Valor | Sub (12, text-3) |
  |---|---|---|
  | Raw XP/h | 32/600, `fmtShort` | só com `xpIn`: `sem a recompensa da task (2,4kk com)` |
  | Balance | 24/600, com o sinal `−` quando negativo, **sem cor** | `232k/h` |
  | Duração | 24/600 (`18min`) | — |

  O valor exato vai no `title`.
- **Lista de criaturas:** `<fieldset>` com a `<legend>` `Qual era a criatura da task?` (12, maiúsculas, 600, text-2).
  - O hint `Nada vem marcado: escolha a da sua task.` (12, text-3) some quando há escolha.
  - **Linha** (label de radio, 44 px):
    - sprite de 32 px (`pixelated`, `drop-shadow(0 2px 6px rgba(0,0,0,.6))`);
    - nome (14/600);
    - tag opcional;
    - barra de 8 px, raio 4, `#2a2a2a`, com largura proporcional ao maior número de abates;
    - número (14, tabular, text-2, à direita).
    - Hover: `--surface-2`.
    - **Selecionada:** borda de 1 px `--accent`, barra em text-2 e `✓` no fim.
    - O radio é escondido visualmente, e o foco é o anel branco da linha.
  - **Rodapé da lista (13):** `+ 4 outras · 42 abates` (`aria-expanded`) ou `Mostrar menos` · `Outra criatura…` (radio `OTHER`; abre o combo `#creature` com o rótulo `Criatura que não está no analyzer`) · à direita, em text-3, `569 abates no total`.
- **aria-live** (região escondida visualmente): `Hunt colada: 18min, Raw XP/h 2,0kk, balance 70,6k. Escolha a criatura da task.`

### 4.5 Painel Task (título `Bounty Task`)
1. **Antes de escolher:** uma caixa de 72 px em `--surface-2` com `Escolha na lista ao lado qual era a criatura da task.` Em 1280, em vez de "ao lado": `Escolha na lista do card da hunt qual era a criatura da task.` (o texto vale para as duas larguras, sem seta).
2. **Criatura:**
   - sprite de 48 px e nome (18/600); à direita, `[ ] Elite` (hoje: `#elite`, `#elite-hint`);
   - abaixo, o `#kills-hint` de hoje: `258 abates nesta hunt (do analyzer). corrigir`;
   - fora do analyzer: o `#kills` visível, com o hint `Não está no analyzer: informe os abates (opcional).`
3. **A task:** o rótulo do grupo é `A task`, e a tag `da hunt de 27/12` (11, contorno, text-3) aparece quando houve prefill.
   - Dificuldade e Raridade em `.seg.sm`, com os rótulos de hoje (Beginner…Master, Normal…Platinum) e o hint `Ref. Tibia` de hoje.
   - `Abates pedidos` (`#killsReq`).
   - A tag some do campo que o usuário editar.
4. **Recompensa:**
   - `[ ] Fechei a task nesta hunt`, com o hint `Marque só na hunt em que a recompensa chegou. Nas outras, deixe desmarcado.`
   - Marcado, aparecem `XP recebida` + `Bounty Points` lado a lado (2 colunas).
   - Com Elite, aparecem também `Elite Bounty Points` + `Forge Dust`.
   - `[ ] Já está no Hunt Analyzer colado` + o hint de hoje aparecem quando a XP tem valor.
   - Marcar põe o foco em `#xpRew`. Desmarcar **limpa** os 4 campos e o `xpIn` (com o toast `Recompensa removida.` e `Desfazer`).
   - O `#reward-warn` e o `#reward-hint` de hoje continuam aqui.
5. **Instância:** `.seg.sm` com os rótulos de hoje: `Não informar | Não | Sim, 100% | Parcial`.
   - Com 100% ou Parcial, aparecem:
     - o `#instWiki` de hoje;
     - `Hunt` (combo, com as instâncias da criatura da task, por `instOf`, **primeiro**, mas não preenchido);
     - `Redução de loot`;
     - em Parcial, o `% do tempo em instância`;
     - o `#instXp` com o rótulo e o hint de hoje, visíveis. O hint só aparece com 100% ou Parcial, então pode ter 2 linhas.

### 4.6 Loadout
Cada peça é um `<button>`. Em 1280 tem 132 px de altura; no trilho de 1920 a altura é automática, com mínimo de 112.
- **Título** (12, maiúsculas, 600, text-2) e o selo à direita (11).
- **Conteúdo** (somente leitura), como na tabela §5.1 do 01:
  - Prey: 3 mini slots de 40 px com o bônus e `★7`;
  - Charms: até 6 ícones de 28 px + `+2`; no trilho de 1920, `Carnage → Vicious Squire` em 1 linha cada, até 3;
  - Talismã: 4 linhas `Dano 2,5%`;
  - Equipamento: paperdoll 3×3 de 24 px + `Preset "Squire set"` ou `6 de 9 slots`.
- **Vazio:** `Sem prey`, `Sem charms`, `Sem equipamento`. O talismã sempre tem valor.

**Selos:**

| Estado | Texto | Estilo |
|---|---|---|
| Igual à base | `Igual a 28/12` | text-3; o `title` é `Igual à última hunt de Thesas (28/12)` |
| Diferente da base | `● Alterado` | text-1 |
| Sem base | `Novo` | text-2 |
| Edição, igual à hunt salva | `Como salvo` | text-3 |
| Erro na peça | `1 erro` / `2 erros` | `--danger`, com a borda da peça em `--danger` |

- **Nome acessível:** `Prey: igual a 28/12. Editar` (o selo entra no nome).
- **Primeira hunt do personagem:** abaixo das peças, `Configure uma vez: as próximas hunts de Thesas herdam este setup.` (12, text-3).

**Gaveta** (questão 2: **modal**):
- `<dialog>` à direita, com `showModal()`, 600 px de largura e a altura toda. O backdrop é `rgba(0,0,0,.6)`.
- **Cabeçalho:**
  - `<h2>Prey · Thesas</h2>`;
  - o selo;
  - `Voltar ao de 28/12` (`.txt`, só quando a peça está alterada: reaplica a peça da base);
  - `×` (`aria-label="Fechar"`).
- **Corpo:** os editores de hoje, **movidos** (não clonados) para dentro do dialog, para os ids continuarem os mesmos.
- **Rodapé:** `Fechar` (`.btn`). Nada de vermelho dentro da gaveta, a não ser a borda selecionada que os editores já usam.
- **Esc:** o evento `cancel` do dialog chama `preventDefault()` se `closePicker()`, `closeSlotEd()` ou um combo aberto consumirem o Esc. Só o Esc seguinte fecha a gaveta.
- **Foco:** preso pelo próprio `showModal`, e volta para a peça ao fechar. Ctrl+Enter dentro da gaveta fecha a gaveta e chama `save()`.
- As mudanças valem na hora, sem cancelar.

### 4.7 Barra de salvar (64 px, sticky, `--surface`, borda superior `--line`)
- **Esquerda, uma linha (13 px)**, por prioridade:
  1. `#status` com erro (`--danger`, `aria-live`);
  2. o aviso de primeira vez: `Suas hunts são públicas por padrão. Mude aqui ou em Perfil › Conta.` + `Entendi`;
  3. o setup: `Setup igual ao de 28/12` / `Setup: Prey e Charms alterados` / `Setup novo`. É um botão `.txt` que rola até o Loadout, útil em 1280, onde ele fica abaixo da dobra.
- **Direita:** `[Pública | Particular]`, depois `Todos veem tudo` / `Só você vê` (12, text-3, o `visHint` encurtado), depois o botão e depois `<kbd>Ctrl+Enter</kbd>`.
- **Botão** (questão 3): nunca fica desabilitado (exceto em "Salvando…"). Clicar ou usar Ctrl+Enter sempre chama `save()`. O `validate()` já leva ao 1º pendente.

  | Situação | Rótulo | Estilo |
  |---|---|---|
  | Sem analyzer | `Cole o analyzer` | `.btn` neutro |
  | Sem criatura | `Escolha a criatura` | `.btn` neutro |
  | Duplicata não liberada | `Sessão já salva` | `.btn` neutro; clicar foca `Salvar mesmo assim` |
  | Pronto | `Salvar hunt pública` / `Salvar hunt particular` | `.primary` (vermelho) |
  | Editando e pronto | `Salvar alterações` | `.primary` |
  | Salvando | `Salvando…` | `.primary`, desabilitado |

---

## 5. Estados

### 5.1 Colar global (o algoritmo)
1. O `paste` vai no `document`. Ignora o evento se o alvo for `input`, `textarea`, `select` ou `[contenteditable]`, se o usuário não estiver logado, ou se a view for `loot`, `entrar` ou `criar-conta`.
2. **Em `#hunt`:** o card está vazio → cola. Já tem texto colado → banner de substituir (5.2).
3. **Nas outras views:** só age se o texto tiver `Session data:` e for reconhecido pelo `parse`, senão o evento é ignorado. Nova hunt vazia e fora da edição → vai para `#hunt` e cola. Senão → toast `Há uma hunt colada e não salva em Nova hunt.` com `Ir para Nova hunt`.
4. **Depois de colar:** o foco vai para o 1º radio da lista, **sem marcar**. Se não houver criaturas, o foco vai para o combo `#creature`.

### 5.2 Tabela de estados

| Estado | Card da hunt | Task | Botão |
|---|---|---|---|
| **Vazio** | drop zone | caixa "Escolha na lista…" + Instância | `Cole o analyzer` |
| **Colado** | título, KPIs e lista com o hint | caixa "Escolha na lista…" | `Escolha a criatura` |
| **Pronto** | linha com borda vermelha e ✓ | criatura, A task, Recompensa, Instância | vermelho |
| **Substituir** (Ctrl+V com hunt colada) | banner no topo do card (`--surface-2`, `role="status"`): `Substituir a hunt colada (28/12 21:37, 18min) pela nova?` com `Substituir` e `Manter`. O foco vai para `Substituir`. | inalterado | inalterado |
| **Duplicata** | banner: `Você já salvou esta sessão: Vicious Squire · 28/12 21:56.` com `Abrir a hunt` e `Salvar mesmo assim` | normal | `Sessão já salva` → vermelho depois de "Salvar mesmo assim" |
| **Party Analyzer** | no lugar da drop zone: `Isto é um Party Hunt Analyzer. Ele vai no Loot Split.` com `Abrir no Loot Split` (leva o texto por `sessionStorage`) e `Limpar` | caixa | `Cole o analyzer` |
| **Texto não reconhecido** | `Não reconheci um Hunt Analyzer. Falta a linha "Session length". Copie de novo pelo botão de copiar do cliente.` com `Ver o que colei` e `Limpar`, em `--danger` | caixa | `Cole o analyzer` |
| **Erro de validação** | campos com `aria-invalid` e o texto inline de hoje | idem | o rótulo do estado. O `#status` mostra `Falta: criatura da task.` ou `Corrija 2 campos marcados.`, e o 1º erro recebe o foco. Se o erro estiver no loadout, a gaveta abre já focada no campo. |
| **Editando** | preenchido por `fillForm(h,true)` | o checkbox "Fechei" fica marcado se XP, BP, EBP ou Dust tiver valor | `Salvar alterações` |
| **Rascunho (401)** | preenchido pelo rascunho, com o toast de hoje `Hunt restaurada. Confira e salve.` | idem à edição | conforme o estado |
| **Erro de rede** | inalterado | inalterado | `#status` com `netMsg` |

**Regras dos banners:**
- **Duplicata:** a busca é por `sessionStart` **e** `sessionEnd` iguais (strings) entre as minhas hunts, de todos os personagens, ignorando `editHunt.id`. Sem `Session data`, a verificação não roda.
- **Party Analyzer:** reconhecido pelo `parseParty` do Loot Split, que identifica a linha `Loot Type:` e os membros.

---

## 6. Regras transversais

### 6.1 Fontes de dados
| Dado | Fonte |
|---|---|
| Personagem inicial | O da última hunt minha (`hunts[0]`). Sem hunts e com 1 personagem, ele. |
| **Base do setup** | `hunts.find(h => (h.characterId‖'') === charSel)`, a mais recente pela ordem de hoje. Fornece prey, charms, talismã, equipamento, preset e instância (modo, hunt e redução). **Nunca** o debuff. |
| Sem base | Setup vazio, com o talismã em `TAL_START`. Nunca herda de outro personagem. |
| Prefill de dificuldade, raridade e abates pedidos | A hunt mais recente do mesmo personagem com a **mesma criatura e o mesmo Elite**. Só preenche campos vazios ou que ainda têm a tag. Reavalia ao trocar criatura, Elite ou personagem. |
| Nunca copiado | XP recebida, BP, Elite BP, Forge Dust, `xpInAnalyzer` e debuff de XP. |
| Tag `task de 27/12` | Só quando a hunt mais recente **deste personagem** tem essa criatura e XP e BP vazios. O `title` é `A última hunt de Thesas (27/12) foi nesta criatura e não registrou recompensa. A task deve continuar.` |
| Level | O atual do personagem. Na edição, o snapshot da hunt (como hoje). |
| Visibilidade | `me.defaultPublic`. Na edição, `h.public`. |
| Data nos selos e na barra | A data da **sessão** da hunt base (`sessionStart`), com o `savedAt` como reserva. |

**Implementação:** `fillForm(h, false)` passa a **não** preencher dificuldade, raridade e abates pedidos, que ficam com o prefill. Com `edit=true`, nada muda.

### 6.2 Rubinot
- Nenhuma fórmula nova. O Raw XP/h sem a recompensa é o de hoje (fato #48).
- O debuff segue a regra de hoje (fatos #33–35).
- Nenhum preço.
- A criatura nunca vem marcada.
- XP e BP nunca são copiados.

### 6.3 Vermelho (`--accent`)
O vermelho aparece só em:
- a aba ativa;
- a borda da linha de criatura escolhida;
- as bordas selecionadas que já existem dentro dos editores do Prey e dos Charms;
- o botão quando ele está pronto.

Mais nada:
- `● Alterado` não é vermelho;
- o saldo negativo não é vermelho;
- o "1 erro" usa `--danger`.

### 6.4 Tipografia
| Uso | Tamanho/peso | Cor |
|---|---|---|
| Rótulos de seção, `legend`, títulos das peças | 12/600, maiúsculas, `letter-spacing:.06em` | text-2 |
| Nome do personagem | 16/600 | text-1 |
| Título do card da hunt, nome nas linhas | 14/600 | text-1 |
| Criatura no painel Task | 18/600 | text-1 |
| KPI herói / outros KPIs | 32/600 / 24/600, tabular | text-1 |
| Rótulos e subtextos dos KPIs | 12 | text-2 / text-3 |
| Selos e tags | 11 | conforme §4.6 |
| Hints | 12 | text-3 |
| Corpo e inputs | 14 (os inputs como hoje) | — |

### 6.5 Foco e teclado
- **Foco:** anel branco de 2 px, `outline-offset:2px`, o mesmo padrão unificado do login.
- **Ordem de tabulação:** contexto → card da hunt (drop zone ou `Ver texto`/`Trocar` → radiogroup → rodapé da lista) → Task → peças do Loadout → barra de salvar.
- **Atalhos:**
  - Ctrl+Enter salva de qualquer lugar de `#hunt`, inclusive da gaveta;
  - Enter não envia nada;
  - as setas navegam no radiogroup nativo e marcam a criatura (ação do usuário);
  - Esc segue a ordem da §4.6.
- **Entrar em `#hunt`:** com o card vazio, o foco vai para a drop zone; na edição, para `Cancelar edição`.

### 6.6 ARIA
- **Live regions:**
  - o resumo do card (texto da §4.4);
  - o `#status`;
  - os banners de duplicata e de substituir (`role="status"`);
  - o selo da peça fica dentro do nome do botão.
- **Rótulos e associações:**
  - o radiogroup é o `fieldset`/`legend`;
  - o dialog tem `aria-labelledby` no `h2`;
  - o checkbox "Fechei" tem `aria-controls` no bloco da recompensa;
  - `+ N outras` tem `aria-expanded`.

### 6.7 Microcopy
Todos os textos estão entre crases acima e são finais. Ficam iguais a hoje:
- os rótulos de Dificuldade, Raridade e Instância;
- os hints de `xpIn` e `instXp`;
- o `netMsg`;
- os textos do Prey e dos Charms.

### 6.8 Movimento
Ficam só três transições:
- a troca do conteúdo do card (drop zone → resumo): fade de 150 ms;
- a cor do botão (neutro → vermelho): 150 ms;
- a gaveta: desliza da direita em 200 ms `cubic-bezier(.2,.7,.2,1)`, com fade de 150 ms no backdrop.

Com `prefers-reduced-motion: reduce`, nenhuma delas acontece: só troca instantânea.

---

## 7. Cortes (resumo)
- **Saíram:**
  - comparação "vs média", sparkline e tag de recorde (a página da hunt já faz isso depois de salvar);
  - checklist;
  - tag `no prey`;
  - seg de 3 estados da recompensa;
  - setas ←/→ e "Pronto" vermelho da gaveta;
  - arrastar texto;
  - drop zone de 480 px;
  - rolagem interna da coluna Task;
  - "Trocar ▾" com popover;
  - "Dimension" e o XP/h da "Última";
  - Desfazer na troca de personagem;
  - banner de rascunho;
  - animações em cascata, barras crescendo e sprite subindo no hover;
  - ▲ em `--success`.
- **Ficou para P2:** autosave contínuo do rascunho.

## 8. Testes de UX (rodar em 1280×800 **e** 1920×1080, conta de teste; apagar com `DELETE /api/hunts/{id}` tudo que for salvo)
1. Sem nada colado: o foco está na drop zone, que tem 320 px. O botão é neutro, `Cole o analyzer`, e o texto do setup aparece na barra.
2. Clicar no cabeçalho do app e depois Ctrl+V: a hunt é colada, os KPIs mostram `2,0kk` / `70,6k` / `18min`, o foco está no 1º radio e **nenhuma** linha está marcada.
3. Ctrl+V com o foco em `#lvl`: o colar vai para o input (o listener global não age).
4. `Espaço` marca a linha: borda vermelha, ✓, o painel Task mostra a criatura e o botão fica `Salvar hunt pública` vermelho.
5. Analyzer com 30 criaturas: 3 linhas + `+ 27 outras · N abates`. Expandir mostra todas com 44 px, sem rolagem interna. `Mostrar menos` volta.
6. `Outra criatura…` com uma criatura fora do analyzer: o `#kills` aparece com o hint. Salvar funciona com os abates vazios.
7. Analyzer sem "Killed Monsters": `O analyzer não tem abates.` e o combo aberto.
8. Colar um Party Analyzer: aparece o banner. `Abrir no Loot Split` leva o texto e mostra a divisão.
9. Colar texto qualquer: banner em `--danger`, e `Ver o que colei` mostra o texto.
10. Colar uma sessão já salva: banner de duplicata e botão `Sessão já salva`. Clicar no botão foca `Salvar mesmo assim`. Depois de liberar, o botão fica vermelho.
11. Com uma hunt colada, Ctrl+V de outra: banner de substituir. `Manter` não muda nada, `Substituir` troca.
12. Na página da hunt recém-salva, Ctrl+V: vai para `#hunt` já colado. Com uma hunt não salva pendente, aparece o toast `Há uma hunt colada…`.
13. Ctrl+V em `#loot` (fora do textarea): nada acontece.
14. Trocar para um personagem com hunts: o toast `Setup de X carregado (hunt de dd/mm).` aparece. As peças mostram `Igual a dd/mm` com a data **dele**. Analyzer, criatura e recompensa continuam intactos.
15. Trocar para um personagem sem hunts: peças `Novo`, talismã no nível 1, hint "Configure uma vez…" e, na barra, `Primeira hunt de X`.
16. `Sem personagem`: aparecem `#voc` e `#lvl` inline e `Sem personagem vinculado`. A base é a última hunt sem personagem.
17. Abrir a gaveta do Prey: 600 px. Mudar 1 slot → `● Alterado` na peça e na barra (`Setup: Prey alterado`). `Voltar ao de dd/mm` restaura. Esc no combo fecha só o combo, o Esc seguinte fecha a gaveta e o foco volta para a peça.
18. Equipamento na gaveta: o paperdoll e o editor de slot cabem sem rolagem horizontal. O preset e o "Salvar como…" funcionam.
19. Prefill: com uma hunt anterior do mesmo personagem, criatura e Elite, Dificuldade, Raridade e Abates pedidos vêm com a tag `da hunt de dd/mm`. Com outra criatura, ficam vazios. Editar um campo tira a tag dele.
20. Marcar `Fechei a task nesta hunt`: o foco vai para a XP. Com Elite, aparecem EBP e Dust. Com XP digitada, aparece "Já está no Hunt Analyzer colado", que muda o Raw XP/h do card. Desmarcar limpa os campos e mostra o toast com Desfazer.
21. Hunt seguinte da mesma criatura: XP, BP, EBP e Dust estão **vazios**, e a tag `task de dd/mm` aparece na linha da criatura (sem marcá-la).
22. Instância `Parcial` + debuff: os campos aparecem com as instâncias da criatura primeiro. O debuff nunca vem marcado numa hunt nova.
23. Validação: talismã com 150 → a peça mostra `1 erro` em `--danger`, a gaveta abre com o campo focado e o `#status` diz o erro.
24. Editar uma hunt antiga com recompensa: a barra de contexto entra no modo edição, "Fechei" vem marcado, as peças mostram `Como salvo`, e o botão é `Salvar alterações`. Trocar o personagem na edição não muda o loadout. A duplicata não acusa a própria hunt.
25. Rascunho: forçar o 401 ao salvar → entrar → o formulário volta igual, com o toast `Hunt restaurada. Confira e salve.`, e nada é salvo sozinho.
26. Conta nova sem personagem: `Crie seu personagem para começar.` com o `#npick` aberto. O colar funciona.
27. Em 1920: Hunt, Task e Loadout em 3 colunas, sem rolar no estado "pronto" com a recompensa fechada. O conteúdo tem 1552 px.
28. Em 1920, as abas Histórico, Dashboard, Loot Split, Perfil e Entrar: nada esticado de forma estranha, e o cabeçalho continua alinhado ao conteúdo.
29. Contagem do caminho de rotina: Ctrl+V na página da hunt, 1 clique na criatura, Ctrl+Enter = **3 ações** até a página da nova hunt.
30. Vermelho: com uma criatura escolhida e pronto, só a aba ativa, a borda da linha e o botão estão vermelhos (inspecionar o `--accent` nas computed styles).
31. Com `prefers-reduced-motion`: a gaveta e o card trocam sem transição.
32. Leitor de tela (rótulos): a drop zone se anuncia `Colar o Hunt Analyzer de X`, a peça `Prey: igual a dd/mm. Editar`, e o radiogroup `Qual era a criatura da task?`.

---

## Revisão da implementação (29/12): **APROVADO com P2/P3**
Base: 11 capturas (1280 e 1920) e a lista de testes do implementador. Não salvei nada.

Os 3 desvios conscientes estão aceitos:
- `fmtShort` ("2kk"/"71k") é o padrão do app;
- a prioridade das instâncias só aparece ao digitar;
- a tag do prefill fica no grupo "A task". Ela deve sumir quando **qualquer** campo do grupo for editado.

**P2: corrigir antes de entregar ao usuário**
1. **Banner de duplicata com a data errada.** Ele mostra o `savedAt` ("Vicious Squire · 29/12 01:36") logo acima de "Hunt de 28/12 · 21:37 → 21:55", e parece outra sessão. Use a data da sessão, como manda a §5.2: `sessDate(dup.analyzer.sessionEnd)` → `Vicious Squire · 28/12 21:55`. Linha 1214.

**P3**
2. **Sessão que passa da meia-noite.** O título mostra só a hora do fim. Quando `e.d !== a.d`, mostrar `Hunt de 28/12 · 23:10 → 29/12 00:15` (linha 1231).
3. **Legenda colada na lista.** Depois de escolher a criatura (o hint some), a legenda "Qual era a criatura da task?" encosta no anel de foco da 1ª linha. Dar `margin-bottom:8px` à `legend`.
4. **Painel Task antes de colar.** O texto "Escolha na lista do card da hunt…" aponta para uma lista que ainda não existe. Antes de colar: `Cole o Hunt Analyzer: a criatura sai da lista de abates.` Depois de colar: o texto de hoje.
5. **`#instWiki` visível com "Não informar".** A spec pede o hint só com 100% ou Parcial. Pode ficar, porque é útil e discreto, mas então vale para os 4 estados por igual (decisão: fica).
6. **Foco na drop zone ao entrar em `#hunt`.** Na captura não aparece o anel. Confirmar pelo teclado (Tab/Shift+Tab) que o `:focus-visible` aparece.
7. **Toast.** Confirmar que, com `bottom:136px`, o toast não cobre a 4ª peça do Loadout em 1280 quando a página está rolada até o fim.

### Ajuste de layout "espaço cinza depois de escolher a criatura" (29/12): **APROVADO**
- **1100–1599 px:** o loadout fica em 1×4 enquanto não há criatura e passa a 2×2 sob o card da hunt depois da escolha, com `align-items:start`. **Aprovado.**
  - A mudança acontece abaixo do ponto do clique, então nada acima da linha clicada se mexe.
  - O 2×2 fixo deixaria ~450 px de fundo vazio no estado vazio, que é o 1º que o usuário vê.
- **≥1600 px com `align-items:start`:** aprovado. O fundo da página no lugar do card esticado resolve a queixa.
- **P3:** ao escolher, o hint "Nada vem marcado: escolha a da sua task." some e a lista sobe ~16 px sob o cursor. Use `visibility:hidden` no lugar de `hidden` para manter a altura.
- **Spec:** a §4.2 passa a valer com este ajuste. Em 1280, "Hunt e Task usam o stretch" vale só antes da escolha da criatura.

## Tela de envio ao salvar (29/12): **APROVADO com ajustes**
Pedido do usuário: "um load… tela enviada… e já vai pro dashboard da hunt".

**Decisões:**
- **(a) Onde fica a camada:** só a área da Nova hunt, **incluindo a barra de salvar**. O cabeçalho e as abas continuam visíveis.
  - Enquanto a camada estiver aberta, o formulário recebe `inert`, para nada ser digitado nem clicado por baixo. O `saving` de hoje continua bloqueando o 2º Ctrl+Enter.
  - O foco vai para o título da camada (`tabindex="-1"`).
- **(b) Card de confirmação no dashboard da hunt:** os dois ficam, a tela de envio e o card `justSaved`. O card fica **mais enxuto**: sai a frase "N abates de X em Ymin · pública", que a tela de envio e os KPIs já mostram. Ficam:
  - o título `Hunt salva · pública` / `Hunt atualizada · particular`;
  - a linha do inventário;
  - o aviso de abates vazios.
- **(c) Tempo:** 700 ms está bom. É o mínimo do estado "salva", contado a partir da resposta, para o ✓ ser percebido.

**Estados:**
1. **Enviando.** Aparece só se a resposta passar de 150 ms.
   - Spinner de 24 px em text-2, o sprite de 48 px da criatura e `Enviando a hunt…`. Na edição: `Salvando alterações…`.
   - Passados 8 s sem resposta: `Ainda enviando… a conexão está lenta.` Não há botão de cancelar.
2. **Salva.**
   - `✓` de 32 px em `--success`, o único verde da tela. Não usa vermelho.
   - Título `Hunt de Vicious Squire salva` (18/600). Na edição: `Hunt de Vicious Squire atualizada`.
   - Linha `258 abates · 18min · pública` (13, text-2), com `abates vazios` quando `kills == null`.
   - `Abrindo o dashboard…` (12, text-3).
   - Depois de 700 ms, vai para `#historico/{id}`, e o foco fica no título do card `justSaved`.
3. **Erro, 401 e 404:** a camada some na hora, o `inert` sai, e o resto segue como hoje: `#status`, foco no campo e rascunho em caso de 401.

**Demais regras:**
- Esc e clique não fazem nada, porque a requisição já saiu.
- `aria-live="polite"` com `Enviando a hunt.` e depois `Hunt salva. Abrindo o dashboard.`
- `prefers-reduced-motion`: o spinner fica parado (um anel estático) e não há fade. Só o texto muda.
- Fundo da camada: `--bg` a 92%, com o conteúdo centralizado na área visível (`position:sticky`) e não no meio da página rolada.

**Testes:**
- Salvar em localhost, com resposta rápida: não aparece o spinner, vai direto para ✓ e, ~700 ms depois, para o dashboard.
- Rede lenta pelo DevTools (Slow 3G): o spinner aparece e, depois de 8 s, a frase de conexão lenta.
- Ctrl+Enter duas vezes: só 1 POST.
- Erro forçado: a camada some e o foco vai para o campo.
- 401: o rascunho é guardado.
- Na edição: aparecem os textos "alterações" e "atualizada".
- Com reduced-motion: nada se mexe.

### Tela de envio: revisão da implementação (29/12): **APROVADO**
- Conferido nas capturas:
  - "Enviando a hunt…" centrado na área visível com a página rolada;
  - ✓ com o título, a linha e "Abrindo o dashboard…";
  - card enxuto "Hunt salva · pública" com o foco no título.
- O Slow 3G não foi testado ao vivo; os estados foram chamados direto. Aceito.
- **Pendente:** um teste real de erro e de 401 (derrubar o servidor ou expirar a sessão) para confirmar que o `sendEnd` tira o `inert` e devolve o foco ao campo.

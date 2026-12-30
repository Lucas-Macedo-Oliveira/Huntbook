# Spec de UX/UI: Bounty Task Rubinot

Este documento é para quem implementa: siga-o literalmente. Onde não houver escolha explícita, vale o comportamento da página atual (`wwwroot/index.html`). O contexto está em `docs/ux-brief.md`.

**Meta de fluxo:** em uma hunt típica, quando a base da hunt anterior ainda serve, o caminho todo é **Ctrl+V → (conferir) → Ctrl+Enter**. O resto da tela existe para conferir e ajustar, não para preencher do zero.

---

## 1. Princípios e onde cada um se aplica

| Princípio | Onde se aplica |
|---|---|
| **Visibilidade do status (Nielsen 1)** | O resumo do analyzer aparece ao colar, sem botão (§3.1). A dica de abates mostra o número que vai ser usado (§3.2). Cada seção recolhida mostra o valor atual em uma linha (§2.3). O botão Salvar muda para "Salvando…". O preset mostra o selo "modificado" (§4.3). |
| **Correspondência com o mundo real (2)** | Os termos são os do jogo, em inglês: nomes de itens, charms, imbuements, prey bonus e "Raw XP/h". Duração no formato do cliente: `1h30`. |
| **Controle e liberdade (3)** | Excluir hunt, excluir preset, remover item e carregar preset por cima do equipamento: tudo tem **Desfazer** em toast, sem `confirm()`. Esc fecha dropdowns e cancela "Salvar como". |
| **Consistência e padrões (4) + Lei de Jakob** | Um só componente de autocomplete para itens, hunts e criaturas. Seções com `<details>/<summary>`, como um acordeão comum. Ctrl+Enter envia, como no Discord e no GitHub. Logo + nome no canto superior esquerdo. Números da tabela alinhados à direita. |
| **Prevenção de erros (5)** | Itens, charms, imbuements, bônus e estrelas vêm de listas, sem digitação livre. Talismã e porcentagens limitados a 0–100. "Salvar como" avisa quando o nome já existe. Item duplicado não é adicionado. Enter sozinho não salva. Excluir hunt só existe dentro dos detalhes. |
| **Reconhecer em vez de lembrar (6)** | As criaturas do analyzer viram chips clicáveis. A criatura da task é sugerida (a mais abatida). Talismã, instância, prey, charms, equipamento e preset vêm da última hunt. A lista de hunts de instância mostra a redução e as criaturas. |
| **Flexibilidade e eficiência (7)** | Ctrl+Enter salva de qualquer campo. Na busca, ↓/↑/Enter adicionam o item sem mouse, e o foco fica na busca para adicionar vários em sequência. Presets de equipamento. |
| **Estética minimalista (8)** | Fundo preto puro, cinzas e um só acento ("brasa"), usado no logo, no foco e no estado selecionado. As seções que se repetem ficam recolhidas. Na tabela, só 3 métricas em destaque. |
| **Diagnóstico de erros (9)** | As mensagens dizem o que houve e o que fazer, perto do campo (§3.9). O erro 400 do servidor aparece literal na barra de salvar. |
| **Ajuda (10)** | Só dicas curtas e fixas, nos lugares com regra não óbvia: abates automáticos e a regra da instância. Não há tela de ajuda. |
| **Lei de Hick** | Imbuement em dois selects, nível (3) e tipo (24), em vez de 72 opções. Instância em 4 botões visíveis. A busca mostra no máximo 8 resultados. Um só botão primário na tela: "Salvar hunt". |
| **Lei de Fitts** | O botão Salvar fica sticky no rodapé da coluna do formulário, com 40px de altura. Chips de criatura com 32px. O "Desfazer" fica dentro do toast. Alvo mínimo de 32×32px em qualquer controle. |
| **Miller / chunking** | 7 blocos curtos no formulário. O resumo do analyzer tem 4 números. Números com separador de milhar (`2.304.526`). Talismã compacto: `12 / 8 / 10 / 5`. |
| **Gestalt: proximidade** | Label a 4px do campo. Grupos a 16px dentro da seção. Seções a 12px, cada uma no seu cartão. Tier e imbuements na mesma linha do item. |
| **Gestalt: semelhança** | Todos os campos com a mesma aparência. Métricas principais em `--text-1` 600; secundárias em `--text-2` 400. "Excluir" é sempre texto em `--danger`. Chips sempre com o mesmo formato. |
| **Revelação progressiva** | Seções recorrentes recolhidas, com resumo. O editor de imbuements abre por item. O campo de % só aparece em "Parcial". Hunt e redução só aparecem com instância. Detalhes e texto original do histórico ficam na expansão da linha. |
| **WCAG AA** | Contrastes em §6.1. Todo controle tem `<label>` ou `aria-label`. Erros com `aria-invalid` e `aria-describedby`. Status em `aria-live`. Nada depende só de cor: "Elite" é texto e o negativo leva "−". |
| **Fluxo de teclado** | A ordem do Tab é a ordem visual (§3.10). Anel de foco em `:focus-visible`. Combobox no padrão WAI-ARIA. Linhas do histórico expandem com Enter/Espaço. |

---

## 2. Arquitetura de informação e layout

### 2.1 Ordem (é a ordem do fim da hunt)
1. **Header** com a identidade (§2.5)
2. **Hunt Analyzer** (colar) + **Resumo** do que foi entendido
3. **Bounty Task**: sempre aberta
4. **Talismã**: recolhida
5. **Instância**: recolhida
6. **Prey**: recolhida
7. **Charms**: recolhida
8. **Equipamento** com presets: recolhida
9. **Barra de salvar** (sticky)
10. **Histórico**, com largura total

### 2.2 Desktop (≥ 960px; referência 1280px)
- `main`: `max-width: 1200px`, margem automática, padding `0 24px 96px`.
- Grid de 2 colunas: `grid-template-columns: 5fr 7fr; gap: 24px`.
  - **Coluna esquerda** (`position: sticky; top: 24px; align-self: start`): cartão do Analyzer (textarea com 280px) e, abaixo, o cartão de Resumo.
  - **Coluna direita**: seções 3 a 8 empilhadas, com 12px entre elas. Por último, a barra de salvar com `position: sticky; bottom: 0`, fundo `--bg`, borda superior `--line` e padding 12px 0.
- O Histórico fica abaixo do grid, com largura total e 48px de margem acima.

### 2.3 Seções recolhíveis
- Use `<details class="sec">` com `<summary>`. A seção 3 é um `<section>` comum.
- O `<summary>` é uma linha de 48px: chevron (▸/▾, 12px, `--text-3`), título (14px/600, `--text-1`) e, à direita, o **resumo** (13px, `--text-2`, uma linha, `text-overflow: ellipsis`).
- **O resumo só aparece com a seção fechada.** Ele é atualizado a cada `input`/`change` dentro da seção.
- Não há animação de altura; só o chevron gira (120ms). A seção abre sozinha quando há erro de validação dentro dela.

| Seção | Resumo quando fechada (exemplos exatos) | Resumo quando vazia |
|---|---|---|
| Talismã | `Dano 12% · Leech 8% · Loot 10% · Bestiário 5%` | `Não preenchido` |
| Instância | `Não` · `100% · Elves Foreign Quarter · loot −24%` · `45% (40min) · Elves Foreign Quarter · loot −24%` | `Não informada` |
| Prey | `Dragon Lord · Bonus XP ★10 · Frost Dragon · Damage Boost ★7` (só os slots com criatura) | `Nenhum prey` |
| Charms | `3 charms · Low Blow, Overpower, Dodge` | `Nenhum charm` |
| Equipamento | `Preset "Mage Soft" · 6 itens` · `Preset "Mage Soft" (modificado) · 7 itens` · `6 itens` | `Nenhum item` |

### 2.4 Telas estreitas (< 960px)
- Uma coluna, na ordem de §2.1. O Analyzer deixa de ser sticky e a textarea fica com 200px. A barra de salvar continua sticky no rodapé.
- Abaixo de 640px:
  - O talismã fica em 2×2.
  - Prey e charms empilham: a criatura numa linha, os selects na outra.
  - O subtítulo do header passa para baixo do nome.
  - A tabela do histórico rola na horizontal, com a coluna Criatura fixa (`position: sticky; left: 0; background: var(--bg)`).

### 2.5 Header e identidade visual
O ícone é **original**: um contrato (folha com o canto dobrado), uma mira de caçada e uma lâmina cravada no centro (`wwwroot/logo.svg`). O tema "caçada sob contrato" só lembra a ideia de bounty task e de slayer task. **Não use, imite nem cite arte, ícone, logo ou nome de marca de nenhum jogo** no header, no favicon ou no texto.

**Estrutura:**
```html
<header class="top">
  <img class="logo" src="logo.svg" alt="" width="32" height="32">
  <div>
    <h1>Bounty Task Rubinot</h1>
    <p class="sub">Dimensian · Rubinot</p>
  </div>
  <span class="shortcut"><kbd>Ctrl</kbd>+<kbd>Enter</kbd> salva</span>
</header>
```
- O `alt=""` é de propósito: o logo é decorativo e o `h1` ao lado já dá o nome. Não repita o nome para leitor de tela.
- Layout: flex, `align-items: center`, `gap: 12px`, padding `24px 0`, `margin-bottom: 24px` e `border-bottom: 1px solid var(--line)`. O header fica na mesma largura do `main` e não é sticky.
- **Logo:** 32×32px (28×28 abaixo de 640px), na cor `--accent`. Não tem fundo, moldura, sombra, brilho nem animação.
- **Nome (`h1`):** 20px, 600, `--text-1`, `letter-spacing: -.01em`, `margin: 0`.
- **Subtítulo `.sub`:** 12px, `--text-3`, `margin: 2px 0 0`. O texto é exato: `Dimensian · Rubinot`. Ele substitui o parágrafo longo da página atual.
- **Atalho `.shortcut`:** `margin-left: auto`, 12px, `--text-3`. Some abaixo de 640px.
- **Favicon:** `<link rel="icon" type="image/svg+xml" href="logo.svg">` no `<head>`. Também `<meta name="theme-color" content="#000000">`.

**Ajustes pedidos em `logo.svg`** (o desenho original continua o mesmo):
1. No `<svg>` raiz, troque `stroke-width="2.5"` por `stroke-width="3"`. A 16px, no favicon, o traço de 2.5 some.
2. No `<svg>` raiz, adicione `color="#c8785a"`. Dentro de `<img>` e como favicon o arquivo não herda `color` da página, então `currentColor` ficaria preto e sumiria no fundo preto. O atributo de apresentação fixa a cor "brasa". Se algum dia o SVG for colado inline no HTML, o CSS da página continua podendo trocar a cor.
3. A lâmina, que hoje tem `stroke-width="3"`, passa para `3.5`, para manter a hierarquia em relação ao novo traço base.

---

## 3. Componentes

**Regras gerais dos campos:**
- **Label:** em cima, 12px, `--text-2`, 4px acima do campo.
- **Dica:** embaixo, 12px, `--text-3`, 4px abaixo.
- **Erro:** embaixo, 12px, `--danger`. Ocupa o lugar da dica, com o id do `aria-describedby`. A borda vira `--danger` e o campo recebe `aria-invalid="true"`.
- **Desabilitado:** `opacity: .45; cursor: not-allowed`.
- Todo texto vindo do usuário ou do analyzer entra no DOM só via `textContent`.

### 3.1 Hunt Analyzer + Resumo
- Label: **"Hunt Analyzer"**. Textarea mono 12.5px, `autofocus`, `spellcheck="false"`.
  - Placeholder: `Cole aqui o texto do Hunt Analyzer (Ctrl+V)`
  - Dica: `No cliente, abra o Hunt Analyzer e use o botão de copiar.`
- O resumo é recalculado a cada `input`, sem debounce.
- **Cartão Resumo** (`aria-live="polite"`):
  - **Vazio:** em `--text-3`: `O resumo aparece aqui assim que você colar.`
  - **Não reconhecido** (há texto mas não há `Session:`): em `--danger`: `Não reconheci um Hunt Analyzer. Falta a linha "Session: 01:30h". Copie de novo pelo cliente.` A borda da textarea também fica `--danger`.
  - **Ok:** uma grade 2×2. Em cada célula, label 12px `--text-2` e valor 20px/600 `--text-1`, com `tabular-nums`:
    - `Duração` `1h30`
    - `Raw XP/h` `2.304.526`
    - `Balance` `777.778`, com `518.519/h` embaixo (12px `--text-2`). Negativo: `--danger` com "−".
    - `Abates` `632`, a soma de todas as criaturas.
  - Abaixo vem o título `Criaturas abatidas` (12px `--text-2`) e os **chips**, um por criatura, em ordem decrescente: `612× dragon lords`.
    - Cada chip é um `<button type="button">` com `aria-pressed`. Clicar põe a criatura na task.
    - O chip da criatura atual da task fica com a borda `--accent`.
    - Sem "Killed Monsters": `Nenhuma criatura listada no analyzer.`

### 3.2 Bounty Task (sempre aberta)
Título **"Bounty Task"**. Fica em uma linha (grid `1fr auto 140px`, gap 12px):
- **Criatura da task:** combobox de §4.1. A fonte são as criaturas do analyzer primeiro e depois as de `instancias.json`, sem repetir. É obrigatória.
  - **Sugestão:** quando o analyzer é reconhecido e o campo está vazio ou ainda tem a sugestão anterior não editada, preencha com a criatura mais abatida. A dica fica `Sugerida: a mais abatida no analyzer.` e some quando o usuário digita.
  - Vazia ao salvar: `Escolha a criatura da task.`
- **Elite:** checkbox `Elite`, alinhado à base dos campos. Não é limpo depois de salvar.
- **Abates:** `type="number" min="0" step="1"`, placeholder `auto`. A dica fica sempre visível e mostra o número que será usado:
  - Vazio e a criatura casa com o analyzer: `Automático: 612 (dragon lords).`
  - Vazio, com analyzer, mas a criatura não casa: em `--danger`, `"dragon lord" não está no analyzer. Digite os abates ou eles ficam vazios.` É só um aviso; não bloqueia.
  - Vazio e sem analyzer: `Vazio = contagem do analyzer.`
  - Preenchido: `Manual. Apague para usar o analyzer (612).`
  - **Casamento:** sem diferenciar maiúsculas. Vale o nome igual, igual + "s" ou igual + "es".

### 3.3 Talismã
Título **"Talismã"**. São 4 campos numa linha (2×2 abaixo de 640px), `type="number" min=0 max=100`, com o sufixo `%` dentro do campo, à direita, em `--text-3`:
- `Dano` (step 0.5), `Life Leech` (0.5), `More Loot` (0.5) e `Bestiário` (1).
- Dica da seção: `Vem da última hunt. Só mude quando subir de nível no talismã.`
- Erro: `Use um valor de 0 a 100.`

### 3.4 Instância
Título **"Instância"**.
- **Rádio segmentado** (`role="radiogroup"`, `aria-label="Caçou em instância?"`): 4 botões colados, com 32px de altura.
  - Opções: `Não informar` · `Não` · `Sim, 100%` · `Parcial`.
  - Selecionado: fundo `--surface-2`, texto `--text-1` e borda `--accent`.
  - As setas ←/→ trocam a opção (nativo).
- **Parcial** mostra o campo `% do tempo em instância` (0–100, sufixo %) e, abaixo, a linha ao vivo em 13px `--text-2`:
  - `45% de 1h30 = 40min em instância, 50min fora.` Abaixo de 1h, mostre só os minutos.
  - Sem analyzer: `Cole o analyzer para ver em minutos.`
- **Sim, 100%** e **Parcial** mostram também:
  - `Hunt`: combobox de §4.1 sobre `instancias.json`. Cada opção mostra o nome e, em `--text-3`, `−24% · Elf, Elf Scout, Elf Arcanist`. Escolher uma hunt preenche a redução.
  - `Redução de loot` (0–100, %). Dica: `Vem da lista; pode editar.`
  - Dica fixa (12px `--text-3`): `O loot é reduzido o tempo todo na instância. O −30% de XP base só entra na 2ª metade do saldo diário.`
- Os campos escondidos mantêm o valor, caso o usuário volte para a opção.

### 3.5 Prey
Título **"Prey"**. São **3 slots fixos** (`Slot 1`–`Slot 3`, com o rótulo em 12px `--text-3`). Cada slot tem:
- `Criatura`: combobox de §4.1, com a mesma fonte da task. Vazio = slot livre.
- `Bônus`: select com `Damage Boost`, `Damage Reduction`, `Bonus XP` e `Improved Loot`.
- `Estrelas`: select de `★ 1` a `★ 10`. O padrão é `★ 10`.
- Bônus e estrelas ficam desabilitados enquanto não há criatura.
- `×` (`aria-label="Limpar slot 1"`), visível só quando o slot tem criatura.
- Slots vazios não vão no POST.

### 3.6 Charms
Título **"Charms"**. Cada linha tem:
- `Charm`: select com os 25 de `listas.json`; a primeira opção é `Escolha…`.
- `Criatura`: combobox de §4.1.
- `×` (`aria-label="Remover charm Low Blow"`).

Comportamento:
- **`+ Adicionar charm`** (botão de texto) cria uma linha e põe o foco no select dela.
- Vazio: `Nenhum charm. Adicione os que estavam ativos na hunt.`
- Ao remover, o foco vai para a linha seguinte ou para "+ Adicionar charm". Não há toast.
- Linha incompleta ao salvar: `Escolha o charm e a criatura, ou remova a linha.` Isso bloqueia o salvamento.

### 3.7 Equipamento: veja §4.

### 3.8 Barra de salvar
- Botão primário **`Salvar hunt`**: 40px de altura, fundo `--text-1`, texto `#000`, peso 600.
- Ao lado, `<kbd>Ctrl+Enter</kbd>` em 12px `--text-3`. À direita, o status (`role="status"`).
- **Salvando:** o botão fica `disabled`, com o texto `Salvando…`, e Ctrl+Enter é ignorado.
- **Erro local:** abre a seção do primeiro campo inválido e põe o foco nele. O status, em `--danger`, mostra `Falta: criatura da task.` ou `Corrija 2 campos marcados.`
- **Erro 400:** o texto da resposta, em `--danger`. Nada é limpo.
- **Falha de rede:** `Não consegui falar com o servidor. Ele está rodando em localhost:5080?`
- **Sucesso:**
  - Toast `Hunt salva: 612 abates de dragon lords em 1h30.`
  - Se os abates vierem nulos: `Hunt salva. A criatura não estava no analyzer, então os abates ficaram vazios.`
  - A linha nova aparece no topo do histórico e pisca com `--surface-2` por 1,5s.
- **Depois de salvar:** limpe só o analyzer, a criatura e os abates, atualize o resumo e devolva o foco à textarea. O resto continua.
- **Validação local antes do POST:** analyzer reconhecido, criatura preenchida, porcentagens entre 0 e 100 e nenhuma linha de charm incompleta.

### 3.9 Mensagens de erro (lista completa)
| Situação | Texto |
|---|---|
| Analyzer vazio | `Cole o Hunt Analyzer.` |
| Analyzer não reconhecido | `Não reconheci um Hunt Analyzer. Falta a linha "Session: 01:30h". Copie de novo pelo cliente.` |
| Criatura vazia | `Escolha a criatura da task.` |
| Fora de 0–100 | `Use um valor de 0 a 100.` |
| Abates inválidos | `Use um número inteiro (ou deixe vazio).` |
| Charm incompleto | `Escolha o charm e a criatura, ou remova a linha.` |
| Nome de preset vazio | `Dê um nome ao preset.` |
| Falha ao carregar no início | Faixa abaixo do header, em `--danger`: `Não consegui carregar os dados do servidor. Recarregue a página.` |

### 3.10 Ordem de foco e atalhos
**Ordem do Tab:**
1. textarea
2. chips de criatura
3. Criatura da task → Elite → Abates
4. summary do Talismã (→ 4 campos)
5. summary da Instância (→ rádios → % → Hunt → Redução)
6. summary do Prey (→ slots)
7. summary dos Charms (→ linhas → + Adicionar)
8. summary do Equipamento (→ presets → busca → linhas)
9. Salvar hunt
10. histórico
11. toast

O header não tem controles.

| Atalho | Ação |
|---|---|
| **Ctrl+Enter** / ⌘+Enter, em qualquer lugar | Salvar hunt. Se houver um combobox aberto, fecha ele antes. |
| Enter / Espaço no `<summary>` | Abrir ou fechar a seção (nativo) |
| Esc | Fecha o dropdown. Se não houver dropdown, fecha o editor de imbuements ou cancela "Salvar como". |
| Enter num campo comum | **Não envia o formulário** (`preventDefault`) |

### 3.11 Toast
- Fica fixo no canto inferior esquerdo, a 24px das bordas, com `aria-live="polite"`. Há um por vez: o novo substitui o anterior.
- Visual: fundo `--surface-2`, borda `--line-strong`, raio `--r-md`, padding 12px 16px, 13px `--text-1`. A ação fica à direita, em botão de texto 600.
- Some em **8s**. O timer pausa com hover ou foco. Fechar: `×` com `aria-label="Fechar aviso"`.
- **Não rouba o foco.** O toast é o último elemento do DOM, então é alcançável pelo Tab.
- Movimento: entra com opacity e translateY 8px→0 em 160ms; sai com opacity em 120ms.

---

## 4. Equipamento em detalhe

Título **"Equipamento"**. A seção tem 3 partes, de cima para baixo: **barra de presets**, **busca** e **lista**.

### 4.1 Combobox (componente único: itens, hunts e criaturas)
Use o padrão WAI-ARIA de combobox com listbox. **Não use `<datalist>`.**

**Estrutura:** um `input` com `role="combobox" aria-autocomplete="list" aria-expanded aria-controls aria-activedescendant`, e um `ul role="listbox"` em que cada `li role="option"` tem id único.

**Abrir e fechar:** abre a partir de 1 caractere (itens: 2). Fecha com Esc, blur, seleção ou campo vazio.

**Busca:** sem diferenciar maiúsculas, por substring, com o termo aparado. A ordem dos resultados é:
1. o nome começa com o termo;
2. alguma palavra começa com o termo;
3. o termo aparece em outro lugar do nome.

Dentro de cada grupo, ordem alfabética. Mostre **no máximo 8**. Se houver mais, a última linha (não selecionável, `--text-3`) diz `+ 37 resultados. Continue digitando.`

**Realce:** o trecho que casou vai em `<mark>` (fundo transparente, `--text-1`, 600) e o resto em `--text-2`. Monte com nós de texto.

**Teclado:**
- ↓/↑ movem o destaque, com volta ao início/fim. A primeira opção já vem destacada.
- **Enter** escolhe a opção destacada.
- **Tab** escolhe a destacada e segue para o próximo campo.
- Esc fecha e mantém o texto.

**Mouse:** o hover destaca. O clique usa `mousedown` + `preventDefault`, para o input não perder o foco.

**Opção destacada:** fundo `--surface-2` e barra de 2px `--accent` à esquerda.

**Sem resultado:** `Nenhum item com "lion wnad".`

**Texto livre:** criatura e hunt aceitam texto livre. No campo de item, só escolher uma opção adiciona.

**Painel:** absoluto, na largura do input, altura máxima de 8 linhas × 32px, fundo `--surface`, borda `--line-strong`, raio `--r-sm`, sombra `0 8px 24px rgba(0,0,0,.6)`. Fica acima da barra de salvar.

### 4.2 Busca e lista de itens
- Label **`Adicionar item`**. Placeholder `Buscar nos 1.752 itens, ex.: lion wand`. Lupa SVG inline à esquerda, em `--text-3` e com `aria-hidden`.
- Escolher um item:
  - adiciona o item no **fim da lista**, sem tier e sem imbuements;
  - limpa o campo e **mantém o foco na busca**;
  - pisca a linha nova com `--surface-2` por 1,5s.
- Item que já está na lista aparece em `--text-3`, com o sufixo `· já no equipamento`. Enter nele rola até a linha existente e pisca, sem duplicar.
- Variantes como `Lion Wand (Charged)` são salvas com o nome exato.

**Linha do item** (grid `1fr 72px minmax(0,1.2fr) auto 32px`, 40px de altura, borda inferior `--line`):
1. **Nome:** 14px `--text-1`, com reticências e `title` com o nome completo.
2. **Tier:** select de 32px, `aria-label="Tier de Lion Wand"`. Opções: `T—` (null), `T0` … `T10`.
3. **Resumo dos imbuements:** 13px `--text-2`, por exemplo `Powerful Strike · Powerful Vampirism`. Sem imbuements, mostra `sem imbuements` em `--text-3`.
4. **Botão de texto `Imbuements (2/3)`:** 12px, com `aria-expanded` e `aria-controls`. **Só um editor fica aberto por vez.**
5. **`×`** (`aria-label="Remover Lion Wand"`): mostra o toast `Lion Wand removido. [Desfazer]`, que reinsere o item na mesma posição. O foco vai para a próxima linha ou para a busca.

**Editor de imbuements** (abaixo da linha, recuo de 16px, fundo `--surface-2`, raio `--r-sm`, padding 12px):
- 3 slots fixos, cada um com `Nível` (`Basic`/`Intricate`/`Powerful`; padrão `Powerful`) e `Tipo` (`Nenhum` + os 24 tipos).
- Os dados recebem `"${nível} ${tipo}"` só quando há tipo.
- O resumo e o contador atualizam na hora.
- Esc com o foco dentro fecha o editor e devolve o foco ao botão.
- Não há cor por tipo de imbuement.

**Vazio:** `Nenhum item. Busque acima ou carregue um preset.`

**Estado inicial:** a lista vem de `hunts[0].gear`. Se a hunt antiga só tiver `equipment` em texto, cada linha que casar exatamente (sem diferenciar maiúsculas) com `itens.json` vira um item, e as outras são descartadas.

### 4.3 Barra de presets (acima da busca)
Fica em uma linha, com 32px de altura: `[Preset: select] [selo] ··· [Atualizar] [Salvar como…] [Excluir]`.

- **Select `Preset`:** `Sem preset` e depois os nomes, em ordem alfabética.
  - Escolher um preset **substitui** a lista.
    - Se a lista tinha itens e era diferente, mostra o toast `Equipamento trocado pelo preset "Mage Soft". [Desfazer]`. O Desfazer restaura a lista e o select anteriores.
    - Se a lista estava vazia ou igual, não mostra toast.
  - `Sem preset` só desfaz o vínculo; a lista fica como está.
- **Selo `modificado`:** 11px, borda `--line-strong`, `--text-2`. Aparece quando há preset e a lista difere dele. A comparação é o JSON de `[name, tier, imbuements]` na ordem.
- **`Atualizar`** (secundário): habilitado só com preset **e** selo visível. Faz PUT e mostra o toast `Preset "Mage Soft" atualizado.` O selo some.
- **`Salvar como…`** (secundário): troca a barra, no lugar, por `[Nome do preset] [Salvar] [Cancelar]`.
  - O foco vai para o input, pré-preenchido com o nome atual e selecionado.
  - Enter salva; Esc cancela.
  - Com nome já existente (sem diferenciar maiúsculas), o botão vira **`Substituir`**, com a dica `Já existe "Mage Soft". Ele será substituído.`
  - Vazio: `Dê um nome ao preset.`
  - Sucesso: a barra volta, o select mostra o preset, o selo some e aparece o toast `Preset "Mage Soft" salvo.`
- **`Excluir`** (texto em `--danger`): habilitado só com preset.
  - Faz DELETE, volta o select para `Sem preset` e **mantém a lista**.
  - Toast `Preset "Mage Soft" excluído. [Desfazer]`. O Desfazer faz PUT com o nome e o gear guardados.
- **Sem presets:** ao lado do select, a dica `Salve o equipamento atual como preset para reusar.`
- **Estado inicial:** seleciona `hunts[0].presetName`, se ele existir, e mostra o selo se a lista for diferente. O POST envia o preset selecionado ou `null`.

---

## 5. Histórico

### 5.1 Tabela
Título **"Histórico"** e, à direita, `24 hunts` em `--text-3`.

| # | Coluna | Conteúdo | Estilo |
|---|---|---|---|
| 1 | — | chevron ▸/▾, `aria-expanded`, `aria-label="Detalhes da hunt de dragon lords"` | 32px |
| 2 | Data | `27/12 21:30`; o ano só aparece se não for o atual: `27/12/25 21:30` | `--text-2` |
| 3 | Criatura | nome + tag `Elite` (11px, borda `--line-strong`, `--text-2`) | `--text-1` |
| 4 | Duração | `1h30` | `--text-2` |
| 5 | Abates | `612` | `--text-2` |
| 6 | **Abates/h** | `408` | **destaque** |
| 7 | **Raw XP/h** | `2.304.526` | **destaque** |
| 8 | **Balance/h** | `518.519` / `−120.000` | **destaque**; negativo em `--danger` |
| 9 | Balance | `777.778` | `--text-2`; negativo em `--danger` |
| 10 | Talismã | `12 / 8 / 10 / 5`, com `title` completo | `--text-2` |
| 11 | Instância | `—` · `Não` · `100%` · `45% (40min)` | `--text-2` |

- **Destaque:** `--text-1` 600. Os títulos dessas 3 colunas também ficam em `--text-1`. Os outros títulos ficam em `--text-3`, 12px/500.
- **Números:** `tabular-nums`, alinhados à direita. Linha de 40px, borda `--line`, hover `--surface`.
- **Formato:** `toLocaleString('pt-BR', {maximumFractionDigits: 0})`. Ausente = `—`. Negativo com `−` (U+2212).
- **Cálculos:** exatamente a regra 11 do briefing, sem fórmulas do Tibia.
- **Expansão:** a linha inteira é clicável. Para o teclado, o alvo é o chevron. Não há botão de excluir na linha.
- **Vazio:** `Nenhuma hunt salva ainda. A primeira aparece aqui.` **Carregando:** `Carregando…`. Os dois numa célula que ocupa todas as colunas, centralizados, em `--text-3`.

### 5.2 Expansão
Uma linha extra ocupa todas as colunas, com fundo `--surface` e padding 16px 24px. Várias podem ficar abertas ao mesmo tempo. Dentro, um grid de 4 colunas (2 abaixo de 960px). Cada bloco tem título 12px `--text-3` e conteúdo 13px:

1. **Resultado:** `XP Gain`, `Raw XP Gain`, `Loot`, `Supplies`, `Damage` e `Healing` (os que existirem), mais `Sessão: 27/12 20:00 → 21:30`.
2. **Bounty e instância:** criatura, `Elite: Sim/Não`, abates, o talismã completo e a instância completa (`45% (40min) · Elves Foreign Quarter · loot −24%`).
3. **Prey e charms:** `Dragon Lord · Bonus XP ★10` e `Low Blow → dragon lords`, um por linha. Vazio: `—`.
4. **Equipamento:** `Preset "Mage Soft"` (se houver) e um item por linha (`Lion Wand  T3`), com os imbuements embaixo em `--text-2`. Hunt antiga: o texto de `equipment` num `pre`.

Abaixo, a linha de ações:
- `<details>` **`Texto original do analyzer`**, com `pre` mono 12px, `max-height: 240px` e overflow com rolagem.
- **`Copiar texto`**: o rótulo vira `Copiado` por 1,5s.
- À direita, **`Excluir hunt`** em `--danger`.

### 5.3 Excluir com desfazer
- `Excluir hunt` remove a linha na hora e faz DELETE. O foco vai para o chevron vizinho ou para o título da seção.
- Toast: `Hunt de dragon lords (27/12) excluída. [Desfazer]`.
- **Desfazer:** faz PUT `/api/hunts/{id}` com a Hunt guardada, recarrega e pisca a linha. Toast: `Hunt restaurada.`
- Se o DELETE falhar, a linha volta e aparece o toast `Não consegui excluir. Tente de novo.`

---

## 6. Sistema visual

### 6.1 Tokens (copie para `:root`)
```css
:root {
  color-scheme: dark;
  --bg:          #000000;  /* página */
  --surface:     #0a0a0a;  /* cartões, dropdown, detalhe */
  --surface-2:   #141414;  /* opção ativa, hover forte, editor, toast */
  --line:        #1f1f1f;  /* divisórias e borda de cartão (decorativo) */
  --line-strong: #606060;  /* borda de controles (precisa de 3:1) */
  --text-1:      #ededed;
  --text-2:      #a1a1a1;
  --text-3:      #8a8a8a;
  --accent:      #c8785a;  /* "brasa", da identidade: logo, anel de foco, estado selecionado. Só isso. */
  --success:     #6fcf97;
  --danger:      #f28b82;
  --focus:       var(--accent);
  --r-sm: 6px; --r-md: 10px;
  --s1: 4px; --s2: 8px; --s3: 12px; --s4: 16px; --s5: 24px; --s6: 32px; --s7: 48px;
  --ease: cubic-bezier(.2,0,0,1);
}
```

**Regras do acento "brasa":**
- Use só em: logo, anel de foco, borda de opção, chip ou rádio selecionado, e barra da opção ativa do combobox.
- **Nunca** use em texto de mensagem, em fundo de área grande nem no botão primário (que continua `--text-1` sobre preto, com o máximo de contraste).
- Para não confundir com `--danger`, o erro sempre vem com texto. O acento nunca aparece sozinho como sinal de problema.

**Contrastes (WCAG 2.x, calculados):**

| Par | Razão | Requisito |
|---|---|---|
| `--text-1` sobre `--bg` / `--surface` / `--surface-2` | 17,9 / 16,9 / 15,6 : 1 | AA texto ✓ |
| `--text-2` sobre `--bg` / `--surface` / `--surface-2` | 8,1 / 7,7 / 7,1 : 1 | AA texto ✓ |
| `--text-3` sobre `--bg` / `--surface` / `--surface-2` | 6,1 / 5,7 / 5,3 : 1 | AA texto ✓ |
| `--accent` sobre `--bg` / `--surface` / `--surface-2` | 6,3 / 5,9 / 5,5 : 1 | 1.4.11 ≥ 3:1 ✓ (e passaria como texto) |
| `--success` sobre `--bg` | 11,0 : 1 | ✓ |
| `--danger` sobre `--bg` / `--surface` | 8,8 / 8,3 : 1 | ✓ |
| `--line-strong` sobre `--bg` / `--surface` | 3,3 / 3,1 : 1 | 1.4.11 ✓ |
| `#000` sobre `--text-1` (botão primário) | 17,9 : 1 | ✓ |

`--line` (1,2:1) é só decorativo e nunca é a única borda de um controle.

### 6.2 Tipografia
- **Famílias:** `"Segoe UI", system-ui, -apple-system, sans-serif`. Mono: `ui-monospace, Consolas, monospace`.
- **Escala:**
  - **12px:** labels, dicas, subtítulo, cabeçalhos de tabela.
  - **13px:** tabela, resumos, toast.
  - **14px:** base, campos, títulos de seção.
  - **20px:** h1 e valores do resumo.
- **Pesos:** 400, 500 (cabeçalhos de tabela) e 600 (títulos, destaques e primário). Nada em 700.
- `line-height: 1.5`. Sem uppercase nos títulos: eles ficam em caixa normal, 14px/600.
- Todo número usa `tabular-nums`.

### 6.3 Espaço, raios e bordas
- Só a escala `--s1`…`--s7`. Cartão com padding 16px 20px. Campos com gap de 12px. Grupos a 16px. Seções a 12px.
- **Cartão:** `--surface` com `1px solid var(--line)`, sem sombra. Só o dropdown tem sombra.
- **Campo:** fundo `--bg`, `1px solid var(--line-strong)`, 36px de altura (select de tier 32px), padding 0 10px. Hover: borda `--text-3`. Erro: borda `--danger`.
- **Botões:**
  - Secundário: transparente, borda `--line-strong`, `--text-1`, 32px, hover `--surface-2`.
  - De texto: `--text-2`, hover `--text-1`.
  - Perigo: texto `--danger`.
- **Raios:** `--r-sm` em campos, botões e dropdown; `--r-md` em cartões e toast; 999px em chips e tags.
- **Checkbox e radio:** `accent-color: var(--text-1)`.

### 6.4 Foco
```css
:focus { outline: none; }
:focus-visible { outline: 2px solid var(--focus); outline-offset: 2px; }
```
Nos campos de texto com foco, a borda também vira `--accent`.

### 6.5 Movimento (mínimo)
- Cor, borda e fundo: 120ms `--ease`. Chevron: 120ms. Toast: 160ms ao entrar, 120ms ao sair. Pisca de linha: 1,5s.
- Sem animação de altura, sem spinners e sem animação no logo.
- `@media (prefers-reduced-motion: reduce) { * { transition: none !important; animation: none !important; } }`

---

## 7. Checklist de aceite (para o revisor)

**Identidade**
- [ ] O header tem o logo de 32px em `--accent`, "Bounty Task Rubinot" em 20px/600 e o subtítulo `Dimensian · Rubinot` em 12px `--text-3`, separados do conteúdo por uma borda `--line`.
- [ ] O logo tem `alt=""`, não tem efeito nem animação, e o favicon é o mesmo `logo.svg`, visível na aba escura (cor fixa via atributo `color`).
- [ ] `logo.svg` continua sendo o desenho original (contrato + mira + lâmina), com os ajustes de §2.5. Não há nenhum ícone, arte ou nome de marca de jogo na página.

**Fluxo e status**
- [ ] O foco inicial está na textarea. Colar mostra o resumo (duração, Raw XP/h, balance + /h, abates) e os chips, sem clique.
- [ ] A criatura mais abatida é sugerida. Clicar num chip troca a criatura e marca o chip.
- [ ] Ctrl+V seguido de Ctrl+Enter salva sem mouse. Enter sozinho não salva.
- [ ] A dica de abates está certa nos 4 estados. "Dragon Lord" casa com "dragon lords".
- [ ] Depois de salvar, só o analyzer, a criatura e os abates são limpos, e o foco volta à textarea.
- [ ] Ao recarregar, talismã, instância, prey, charms, equipamento e preset vêm da última hunt.

**Seções**
- [ ] As seções 4 a 8 começam recolhidas, com o resumo exato de §2.3, que atualiza ao editar.
- [ ] Um erro dentro de uma seção recolhida abre a seção e põe o foco no campo.
- [ ] Instância "Parcial" mostra a linha em minutos. A hunt preenche a redução, que continua editável. A regra está visível.
- [ ] No Prey, bônus e estrelas ficam desabilitados sem criatura, e slots vazios não vão no POST.
- [ ] Um charm incompleto bloqueia o salvamento com a mensagem certa.

**Equipamento**
- [ ] "lion wand" mostra no máximo 8 resultados, com o trecho realçado e os prefixos primeiro. ↓/↑/Enter adicionam e o foco fica na busca.
- [ ] Item duplicado não entra; a linha existente pisca.
- [ ] Tier vai de T— a T10. Há 3 slots de nível + tipo e só um editor abre por vez. O contador e o resumo atualizam.
- [ ] O POST segue o contrato: `tier` null ou 0–10; `imbuements` com até 3 strings no formato "Powerful Strike".
- [ ] Presets: Salvar como com Enter/Esc. "Substituir" aparece com nome repetido. O selo "modificado" está certo. "Atualizar" só habilita quando o preset está modificado. Carregar e excluir têm Desfazer, que funciona. `presetName` vai certo no POST.

**Histórico**
- [ ] Colunas como em §5.1, com 3 métricas em destaque. pt-BR, `tabular-nums` e negativos com "−" em `--danger`.
- [ ] A linha expande com clique e com Enter/Espaço, e mostra os 4 blocos, o formato antigo de equipamento e o texto original.
- [ ] Excluir é sem `confirm()`. Desfazer restaura via PUT. O toast fica 8s e pausa com hover ou foco.

**Visual e acessibilidade**
- [ ] Fundo `#000`. A brasa aparece só nos lugares de §6.1. Não há cores fora dos tokens nem gradientes.
- [ ] Os contrastes batem com §6.1. Toda borda de controle usa `--line-strong`.
- [ ] Todo controle tem label visível ou `aria-label`. Erros com `aria-invalid` + `aria-describedby`. Resumo, status e toast em `aria-live`.
- [ ] A página é 100% usável por teclado, na ordem de §3.10, com o anel de foco sempre visível.
- [ ] Só `textContent` para o texto do usuário e do analyzer: testar `<b>x</b>` como nome de criatura e de preset.
- [ ] 1280px: 2 colunas, com o analyzer sticky. < 960px: 1 coluna. < 640px: sem rolagem horizontal fora da tabela.
- [ ] Com `prefers-reduced-motion`, não há animação.

# Entrar / Criar conta: painel de "propaganda" animado (30/12/2026)

Pedido do usuário (voz):
- "um GIF, um mini vídeo pra aba de criar conta, do lado, como propaganda: acompanhe suas tasks, descubra novas hunts";
- "coletando a task de Bounty Task, faça um vídeo bom, real";
- "coloca o dashboard".

**Decisão: animação em HTML/CSS, e não GIF nem vídeo.** É nítida em qualquer DPI, leve, usa os sprites reais do site e respeita reduced-motion.

## Como fica "real" sem copiar o cliente do Tibia
- **Personagens do jogo são de verdade:** as folhas de andar das criaturas que o site já tem (`img/cena/monstros/*.webp`, 4 direções × passos). A criatura da task **anda no lugar** (sprite, `steps()`), e não é uma imagem parada. Os ícones de charm e de item vêm da wiki.
- **Números com ordem de grandeza real**, a partir do FATOS-RUBINOT.md:
  - task **Expert de 300 abates** (Expert = 200–400, #19);
  - **+16 Bounty Points** (Expert, #19);
  - XP da task de **+1.493.280**, que é um valor medido (#19f).
  - Os números da hunt também são plausíveis: Raw XP/h 4,2kk e Balance/h +310k.
- **Interface: o visual do NOSSO site,** com os cards, as fontes e as cores do site, e não a janela do cliente. Uma moldura de "janela" escura (barra de 24 px com 3 pontos em line-strong) dá a sensação de tela real sem imitar o Tibia.
- **Ritmo de jogo:** o contador sobe em rajadas (+1, +1, +2, pausa curta, +3…), como abates de verdade, e não numa rampa linear.
- O selo "dados ilustrativos" fica no rodapé do painel.

## Layout
- Aparece em **Entrar e em Criar conta.** É a mesma página, e trocar de aba não pode fazer o layout pular.
- `.auth-wrap` vira uma grade de 2 colunas, **centralizada na vertical** (`min-height: 100vh`, `align-items: center`), no lugar da margem de 72 px no topo:

| | 1280 / 1366 | 1920 |
|---|---|---|
| Painel | 560 × 440 (1280×720: 560 × 400) | 640 × 500 |
| Gap | 48 | 64 |
| Card (atual) | 400 | 400 |

- O logo e o subtítulo continuam em cima do card. Abaixo de 1100 px de largura, o painel some.
- **Painel:** `<aside aria-label="O que o site faz">`, fundo `--surface`, borda `--line`, raio 16, padding 28, overflow hidden. De cima para baixo:
  1. **Headline**, 28/700, text-1. **Linha de apoio**, 15, text-2, no máximo 2 linhas.
  2. **Palco:** a mini-janela, surface-2, borda line, raio 12, ~504 × 250 a 1280.
  3. **Rodapé, numa linha:** 3 indicadores de cena (segmentos de 32 × 3 px, com a cena atual enchendo em text-1) · "Pausar" (`.btn sm`, text-2) · "dados ilustrativos" (11 px, text-3), à direita.

## Cenas (18 s por volta)
Entre as cenas, a transição é um crossfade de 400 ms, com o texto subindo 8 px. A animação usa só `transform` e `opacity`.

### Cena 1, a principal (8 s): **"Acompanhe suas tasks"**
Linha de apoio: "Da task escolhida à recompensa: cada hunt fica registrada com XP/h, lucro/h e o progresso."
| Tempo | O que acontece no palco |
|---|---|
| 0–1,2 s | **"Task Board"**: 3 cards de criatura lado a lado (sprites reais, com nome e "Expert · 300"). O do meio (por exemplo, Cobra Assassin) ganha a borda text-1, cresce 4% e os outros escurecem: **task escolhida**. |
| 1,2–4,6 s | O card escolhido ocupa o palco: a criatura **andando** (sprite 64, 2×), o contador "**0 / 300 abates**" subindo em rajadas e a barra de progresso enchendo em text-1. Cada rajada dá um pulso de 150 ms no número. |
| 4,6–6,2 s | Chega a 300: o rótulo vira "**Task completa**" e as recompensas entram uma por uma (120 ms): chips "**+1.493.280 XP**" e "**+16 Bounty Points**". Um brilho branco suave passa sobre o card uma vez, sem vermelho. |
| 6,2–8 s | O card "voa" para uma linha da tabela, como no Histórico: "Cobra Bastion · 1h00 · Raw XP/h **4,2kk** · Balance/h **+310k** · Task ✓". Embaixo: "Salva no seu histórico". |

### Cena 2 (5 s): **"Veja o que rende mais"**
Linha de apoio: "O dashboard mostra suas melhores hunts por XP, lucro e pontos, semana a semana."
Uma mini-dashboard, no visual do nosso Dashboard e com números fictícios:
| Tempo | O que acontece |
|---|---|
| 0–1,2 s | **3 KPIs** no topo contam até o valor: **Raw XP/h 4,2kk** · **Balance/h +310k** · **Horas 18h30**. |
| 1–3 s | **"Por dia"**, à esquerda (~55% da largura): 7 barras verticais (seg–dom), em line-strong, crescem de baixo para cima, escalonadas em 80 ms. A barra do melhor dia termina em text-1. |
| 2–5 s | **"Melhores hunts"**, à direita: 4 linhas, cada uma com o sprite 32 + uma hunt real (por exemplo, Cobra Bastion, Falcon Bastion, Bulltaur Lair, Secret Library) + uma barra horizontal que cresce, escalonadas em 120 ms. |

### Cena 3 (5 s): **"Descubra novas hunts"**
Linha de apoio: "135 hunts do Rubinot com o set, a roda, os charms e a rotação de quem já caçou."
- Uma mini-página de hunt real: o nome em 22 px + 3 sprites andando, depois 3 chips de charm (`charmImg` + "Curse 3") um a um, e uma fileira de 5 slots de item (`wikiImg`).

### Regras das cenas
- Os nomes de hunt, criatura, charm e item são reais, e não aparece nome de jogador.
- **Ciclo:** roda 3 voltas (54 s) e para no **quadro final da cena 1** (a linha salva com "Task ✓"). Também pausa com a aba oculta (`visibilitychange`).
- **Indicadores:** são `<button>` com aria-label "Cena 2 de 3: Veja o que rende mais". O clique pula para a cena e reinicia o tempo dela.
- **Pausar:** um `<button aria-pressed>` que alterna entre "Pausar" e "Continuar". Depois das 3 voltas, mostra "Ver de novo".

## Reduced motion
- Nada anima: o palco mostra o quadro final da cena 1, com a criatura parada no 1º quadro.
- Os indicadores continuam como abas manuais, sem transição, e o botão Pausar some.

## Acessibilidade
- O palco tem `aria-hidden="true"`.
- A headline e a linha são texto real, sem aria-live.
- O `<aside>` tem uma `<ul class="sr-only">` com as 3 propostas.
- **O form vem antes do painel no DOM** (o painel fica à esquerda pela grade), para o Tab começar em @handle.

## Para parecer propaganda e não poluição
- **Nenhum vermelho no painel.** O único vermelho da tela continua sendo o botão primário do card.
- Uma headline por vez, sem exclamação e sem emoji.
- Movimento calmo (ease-out de 400 ms), e o pulso só nas rajadas do contador.
- O ciclo para sozinho.

## Prioridades
- **P1:**
  1. a grade centralizada;
  2. a **cena 1 completa** (escolher a task → abates → recompensa → linha salva), com a criatura andando;
  3. as cenas 2 e 3;
  4. o ciclo, com a parada depois de 3 voltas;
  5. o reduced-motion;
  6. aria-hidden + sr-only + o form antes no DOM.
- **P2:** os indicadores clicáveis; Pausar / Continuar / Ver de novo; a pausa com a aba oculta.
- **P3:** os tamanhos de 1920.
- **Aceite:**
  - a 1280×720, 1366×768 e 1920×1080, sem scroll e sem sobreposição;
  - o Tab começa em @handle;
  - com reduced-motion, nenhuma animação;
  - console sem erro;
  - nenhum timer ativo depois das 3 voltas.

## Revisão da implementação (30/12): **APROVADO** (1 P2, 1 P3)
- Revisei ad-1-kills, ad-1-done, ad-2-dash e ad-1280-entrar.
- **Cumpre:**
  - a cena 1 conta o ciclo inteiro da task;
  - o Dashboard tem os KPIs, Por dia e Melhores hunts;
  - nenhum vermelho no painel;
  - o selo "dados ilustrativos";
  - o Tab começa em @handle;
  - a página não rola.
- **Os desvios estão aceitos:** a linha de 2 linhas com espaço reservado, e o painel que some abaixo de 1100 px.
- O reduced-motion não foi testado pela ferramenta. Antes de entregar, confira à mão com o DevTools › Rendering › "prefers-reduced-motion: reduce".

### P2
1. **A criatura da cena 1 está em 1× (~64 px) num espaço de ~120.** A spec pedia 2×.
   - Desenhe a folha a 2× com `image-rendering: pixelated` (128 px), alinhada à base do card.
   - É ela que dá o "real" que o usuário pediu, e hoje parece um ícone.

### P3
2. **O painel está centralizado com a coluna inteira** (logo + card), e por isso começa ~80 px acima do card e termina antes dele. Alinhe o topo do painel com o topo do card (`align-self: end` ou uma margem igual à altura do logo), para as duas caixas formarem um bloco só.

## Login em bloco único + abates mais rápidos + cena de Vídeos (30/12): **APROVADO** (2 P3)
- Revisei ad5-kills, ad5-vid e ad5-1280.
- **Atende os 3 pedidos:**
  - o bloco é único, os dois lados têm a mesma altura e o divisor de 1 px fica entre eles; a marca fica no topo do login;
  - os abates sobem em 2,2 s;
  - na cena 3, a aba "Vídeos" é "clicada" e a miniatura real aparece.
- A criatura agora está a 2×, o que fecha o P2 anterior. O vermelho continua só no botão e na aba ativa do login.

### P3
1. **O bloco fica alto na tela** (~57 px em cima e ~190 embaixo a 1366×768). Centralize na vertical o conjunto bloco + links (`min-height: 100vh; align-content: center`).
2. **Legenda do vídeo:** "todas as vocações" contradiz a miniatura "ED 1336". Use a regra da aba Vídeos: "Time 1336 · Tibia Hunt".

## Barra verde ao completar + abates em 1,2 s (30/12): **APROVADO**
- Revisei ad7-ok.
- A barra fica verde (`--success`) em 300 ms e um ✓ de 18 px entra na ponta da barra: o efeito acontece na própria barra, discreto, como o usuário pediu.
- O verde é o único do painel. Ele aceita a exceção porque significa "completo", e não é marca; o vermelho continua só no login.
- O bloco agora está centralizado na vertical, e a legenda diz "Time 1336": os P3 anteriores estão fechados.

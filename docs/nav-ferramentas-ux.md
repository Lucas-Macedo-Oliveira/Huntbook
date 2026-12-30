# Menu: "Hunts" + "Ferramentas ▾" (30/12/2026)

Pedido do usuário: "mude o nome da guia para Hunts. E calculadora, loot split e etc. Cria a aba chamada ferramentas, que ela é um drop-down."

## 1. Menu, na nova ordem
**Nova hunt · Histórico · Dashboard · Hunts · Ferramentas ▾ · Perfil**
- Passa de 8 itens para 6. "Hunts" fica antes de Ferramentas porque é conteúdo de consulta frequente; as ferramentas são de uso pontual.
- **"Hunts" é a antiga Guia.** A rota `#guia` (e `#guia/<hunt>/…`) **continua a mesma**, para não quebrar links salvos. Só o rótulo muda.

## 2. O que entra em Ferramentas (nesta ordem, cada item com 1 linha de descrição)
1. **Calculadora**: "Quanto rende uma Bounty Task" (`#calc`)
2. **Tier list**: "As tasks que mais rendem, por criatura" (`#tier`)
3. **Loot Split**: "Divide o loot da party" (`#loot`)

- A Tier list entra no "e etc": é uma consulta pontual sobre tasks, irmã da Calculadora, e não uma página de uso diário.
- As descrições são essas, sem ponto final e sem ícone.

## 3. Comportamento
- **Abre por clique, não por hover:** hover abre sem querer e some ao atravessar o espaço vazio.
- **Padrão de a11y: disclosure, não `role=menu`.**
  - É um `<button aria-expanded aria-controls>` com uma `<ul>` de **links** reais `<a href="#calc">`.
  - Assim o botão do meio e o Ctrl+clique abrem em nova aba.
- **Teclado:**
  - Enter, Espaço ou ↓ no botão abrem o painel e focam o 1º item;
  - ↑ abre e foca o último;
  - ↑↓ movem entre os itens, sem dar a volta;
  - Home e End vão ao primeiro e ao último;
  - Enter abre o link;
  - **Esc** fecha e devolve o foco ao botão;
  - Tab sai do painel e fecha.
- **Fecha** ao clicar fora, ao escolher um item, ao navegar (hashchange) e no Esc.
- **Ativo:**
  - Quando a rota é `#calc`, `#tier` ou `#loot`, o botão "Ferramentas" ganha o mesmo estilo de aba ativa (texto text-1 + borda inferior vermelha de 2 px).
  - No painel, o item atual ganha `aria-current="page"` e uma borda-esquerda vermelha de 2 px.
  - O **rótulo continua "Ferramentas"**, para o menu não mudar de largura. O nome da ferramenta já aparece no h1 da página.
- O `route()` (linha ~2258) precisa marcar também `.nav .tools` quando a view está em {calc, tier, loot}. O seletor `.nav a[href=#view]` continua marcando o link dentro do painel.

## 4. Visual
- **Botão:** o mesmo tipo de letra e a mesma altura dos outros links (600, text-2, e text-1 no hover ou quando aberto), mais "▾" de 10 px em text-2, a 6 px do texto. Aberto, a seta gira 180°. Sem animação com prefers-reduced-motion; fora disso, 120 ms.
- **Painel:**
  - 288 px de largura, alinhado à esquerda do botão e 8 px abaixo da borda do header;
  - fundo `--surface`, borda `--line-strong`, raio 12, padding 6, sombra `0 8px 24px rgba(0,0,0,.5)`, z-index acima do conteúdo.
- **Item:**
  - bloco de 52 px, padding 8×12, raio 8;
  - nome em 14/600 text-1 e descrição em 12 text-2 embaixo;
  - hover e foco: fundo `--surface-2` e um anel de foco visível (o outline padrão do site);
  - o item atual tem a borda-esquerda vermelha de 2 px.
- **O vermelho só aparece na aba ativa e no item atual.**

## 5. Textos
- O h1 "Guia" da página vira **"Hunts"**, e o `document.title` vira "Hunts · Bounty Task Rubinot".
- Faça grep por "Guia" e "aba Guia" na interface (os textos de ajuda, o "Guia de Build" e os toasts) e troque por "Hunts" quando o texto se refere à página.
- Comentários de código e nomes de função (gXxx) não mudam.

## Prioridades
- **P1:** a ordem e o rótulo "Hunts"; o botão com o painel por clique; Esc devolvendo o foco; links reais; o estado ativo em calc, tier e loot; o h1 e o title.
- **P2:** ↑↓, Home e End; fechar no clique fora e no hashchange; a seta girando.
- **P3:** troca de textos residuais "Guia".
- **Aceite:**
  - a 1366×768 e a 1920, logado e deslogado: o header não quebra linha;
  - o painel não sai da tela;
  - Tab a partir do menu percorre na ordem certa;
  - `#guia/cobra-bastion` ainda abre a hunt com "Hunts" ativo.

## Revisão da implementação (30/12): **P1** (1 ajuste de texto); o resto **APROVADO**
- Revisei nav-loot-open e nav-calc-1280-logado.
- **Está certo:**
  - o painel abre por clique;
  - teclado, Esc e o foco funcionam conforme a spec;
  - em #loot, o item ativo tem a borda-esquerda vermelha e o botão "Ferramentas" fica com o sublinhado de aba ativa;
  - o header não quebra linha;
  - o painel cabe na tela.

### P1
1. **A descrição da Calculadora está errada, e o erro é meu, da spec.** A página calcula a **chance de cair a task que você quer** (preferidas × rerolls), e não quanto a task rende.
   - **Troque** "Quanto rende uma Bounty Task" por **"Chance de cair a task que você quer"**, o mesmo subtítulo do h1 da página.

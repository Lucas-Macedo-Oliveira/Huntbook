# Guia de Build v4: o problema (brief neutro para os agentes)

## O que é
Site pessoal de um jogador de Tibia que joga no servidor OT **Rubinot** (mundo Dimensian, hunts instanciadas). É só desktop (1280–1920 px de largura) e escrito em português do Brasil. Na aba **Guia**, o jogador escolhe uma **hunt** (lugar de caça; o site tem 135, na ordem da lista de instâncias do Rubinot) e vê como montar o personagem para caçar ali.

## O trabalho do jogador (o que a tela precisa responder)
"Vou caçar aqui com este personagem: o que eu monto e se vale a pena."
1. **Charms:** qual charm pôr em cada criatura. A regra do jogo é 1 charm por criatura (1 Major + 1 Minor por criatura); o site calcula a melhor distribuição para os charms que o personagem tem.
2. **Equipamento:** os 9 slots (amuleto, cabeça, arma, armadura, mão secundária, anel, pernas, botas, extra/munição). O set dos vídeos de quem caça ali é comparado com os itens do personagem (equipados ou no banco): o que ele tem, o que falta, tier.
3. **Roda do Destino:** a roda que o autor do vídeo montou. É uma imagem circular de 522×522 px com 36 fatias e 4 "Revelações" nos cantos; para ficar legível precisa de pelo menos 260 px. Tem os pontos e as Revelações com estágio.
4. **RTC:** a ordem das magias (ícones de 24–32 px) e um botão "Copiar código" (cola no jogo). Tem também a tabela de magias e a escolha de level.
5. **Vale a pena?** XP/h e lucro/h de quem publicou hunts ali no site (Rubinot), comparados com os do próprio jogador, se ele já colou um Hunt Analyzer. O XP/h dos vídeos é do Tibia global (outro ritmo) e precisa ser marcado assim.
6. **Criaturas:** HP, XP, fraquezas e resistências por elemento, e abates/h (editável, porque muda o cálculo dos charms).
7. **Como chegar:** recortes de mapa por andar, com os passos numerados.
8. **Vídeos:** de 1 a 5 por hunt, de várias vocações. Escolher um vídeo troca o set e a roda mostrados.

Contexto da conta:
- **Logado com personagem:** compara com os itens e charms dele.
- **Deslogado:** escolhe a vocação (EK, RP, MS, ED, MK) e vê a build do vídeo.

## Dados (cobertura real)
- 135 hunts, mas só 72 têm vídeo. Cerca de 47% não têm nada além de charms calculados, RTC e criaturas.

  | Vocação | Lugares com vídeo | Com roda | Com equipamento |
  |---|---|---|---|
  | Knight | 29 | 76% | 100% |
  | Paladin | 44 | 61% | 100% |
  | Sorcerer | 46 | 37% | 100% |
  | Druid | 29 | 72% | 100% |
  | Monk | 22 | 77% | 100% |

- Charms por vídeo: de 2 a 6, no máximo 9. Criaturas por hunt: de 2 a 5, no máximo 9.
- Hunts com roda para as 5 vocações: Secret Library Fire Section. Exemplos fortes de teste: Cobra Bastion (EK e RP), Falcon Bastion, Bulltaur Lair.

## O que o usuário disse
- Sobre a 1ª versão (página longa com índice): "muito poluído, muita informação, muito scroll".
- Sobre a 2ª versão (tudo numa tela fixa, com lista estreita à esquerda + 3 cartões + gavetas): "eu gostei dessa, mas faça outra e pense bem… eu estava pensando em algo que, **após selecionar a hunt, ocupe a tela toda, com abas e etc**… faça algo grande, magnífico".
- Antes disso, ele já tinha elogiado a lista de hunts à esquerda ("o canto esquerdo tá bom") e reclamado de "muitas abas" numa versão que tinha 6 abas.
- Ele gosta de: resposta pronta primeiro, código só para copiar, a arte do jogo (sprites, roda original do client).
- Ele não gosta de: lixo, texto explicativo demais, coisas pequenas e ilegíveis.

## Marca e regras visuais (obrigatórias)
- **Cores:** UI preta (`--bg:#000`, `--surface:#0a0a0a`, `--surface-2:#141414`, `--line:#1f1f1f`, `--line-strong:#606060`, `--text-1:#ededed`, `--text-2:#a1a1a1`, `--text-3:#8a8a8a`).
  - Vermelho `#cf2329` **só** em: seleção (borda ou item ativo), botão primário. "Nada chamativo".
  - A arte do jogo pode ter cor.
- **Tipografia:** fonte Segoe UI 14 px; números com `tabular-nums`.
- **Header do site:** 64 px de altura, com a navegação (Nova hunt, Histórico, Dashboard, Tier list, Calculadora, Guia, Loot Split). O conteúdo começa a 88 px do topo.
- **Acessibilidade:** teclado e foco visível. Um único botão primário por tela.
- **Imagens reais:** sprite de criatura/item `https://tibia.fandom.com/wiki/Special:FilePath/<Nome_Com_Underscore>.gif` (ex.: `Cobra_Assassin.gif`, `Falcon_Coif.gif`, `Divine_Grenade.gif`). Roda: `http://localhost:5080/img/roda/backdrop_skillwheel.png` (fundo de 522 px) e `backdrop_skillwheel_front_paladin.png` (frente).

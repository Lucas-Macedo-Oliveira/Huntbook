# Perfil › personagem: layout do editor (30/12/2026)

**O problema (usuário):** ao abrir um personagem, os Charms ficam lá embaixo e o lado esquerdo fica vazio durante a maior parte da página, o que parece estranho.

**A causa:** as 2 colunas têm alturas muito diferentes.
- A esquerda (Aparência + Dados + Skills) termina por volta de y≈900.
- A direita empilha o Inventário (que é longo) + os Charms (25 linhas).
- Não há reordenação que equilibre isso, porque o conteúdo é desigual por natureza.

## Decisão: ficha fixa à esquerda + abas à direita
É o **mesmo modelo do passo a passo do primeiro personagem** (onboarding-personagem-ux.md). Quem acabou de criar a conta reconhece a tela.

### Coluna esquerda: a ficha (300 px, `position: sticky` top 24)
- É o mesmo componente da ficha do passo a passo, então nada é reescrito. Ela mostra:
  - o sprite em 2× na caixa de 128;
  - o nome em 20/600;
  - "Knight · lvl 480 · Dimensian";
  - a linha das skills;
  - os ícones dos charms com nível;
  - "N itens" em 12 px text-3.
- **"Editar aparência"** (botão secundário sm) fica embaixo do sprite e abre a gaveta de outfit que já existe. O card "Aparência" separado deixa de existir.
- **A ficha acompanha a rolagem e reflete as edições ao vivo**, com o fade de 120 ms do passo a passo. Assim o lado esquerdo nunca fica vazio: ele é o resumo do personagem.

### Coluna direita: abas (até 840 px)
- **"Dados e skills" · "Charms 3/25" · "Inventário 12"**
  - O contador vai em text-3 e mostra o progresso sem precisar abrir a aba.
  - A aba ativa tem o sublinhado accent, como as outras abas do site.
- **Rotas:** `#perfil/{id}` (Dados e skills, o padrão), `#perfil/{id}/charms` e `#perfil/{id}/itens`.
  - Os links do Guia que levam aos charms ("suba Curse 2→3") devem abrir direto em `/charms`.
- **O conteúdo das abas são os cards de hoje**, sem mudança. Só o título do card sai, porque a aba já diz o que é.
  1. **Dados e skills:** Nome, Mundo, Level, Vocação e, embaixo, as Skills. Cabe sem rolagem.
  2. **Charms:** o Major em 2 colunas (7 linhas) e o Minor embaixo. A página rola, mas a ficha continua visível.
  3. **Inventário:** a busca + a lista.
- **Teclado:** `role="tablist"`, com ← → entre as abas e Enter/Espaço para ativar.

### Salvar
- **A barra fixa "Salvar personagem" é uma só para as 3 abas.**
- Trocar de aba **não perde** o que foi editado: é tudo um formulário só.
- **Erro de validação numa aba escondida:** ao salvar, a tela vai para a aba do primeiro erro e o foco vai para o campo, com a mensagem em aria-live.
- **P2:** um ponto "•" text-2 na aba que tem alteração não salva.

## Prioridades
- **P1:**
  1. a ficha fixa à esquerda, com o "Editar aparência";
  2. as 3 abas à direita, com as rotas;
  3. a barra de salvar única, sem perder edições entre as abas;
  4. ir para a aba do erro ao salvar;
  5. o deep link `/charms` usado pelo Guia.
- **P2:**
  6. os contadores nas abas;
  7. o "•" de alteração não salva;
  8. os ícones dos charms na ficha (se já não vierem do componente do passo a passo).
- **Aceite**, a 1366×768:
  - abrir um personagem não deixa nenhuma área vazia à esquerda abaixo da dobra; a ficha acompanha a rolagem na aba Charms;
  - os Charms ficam a 1 clique, e `#perfil/{id}/charms` abre direto neles;
  - editar o Level → ir para Charms → salvar grava os 2;
  - um Nome vazio + salvar estando em Charms → a tela vai para "Dados e skills" com o foco no Nome.

## Revisão da implementação (30/12): **APROVADO** (2 P3)
- **O que olhei:** e1 (Dados e skills) e e2 (Charms com alterações).
- **Cumpre:**
  - a ficha fixa acompanha a rolagem e reflete a edição ao vivo (lvl 750 e o charm 3);
  - não há vazio à esquerda;
  - as abas com contador e "•";
  - uma barra de salvar só;
  - o aceite descrito.
- A barra solta no meio da página do e1 já foi corrigida, segundo o relato (min-height).

### P3
1. **Na aba Charms, o "1 de 25" no topo do card repete a aba "Charms 1/25".** Tire a linha. O "Major · 1 de 14" e o "Minor · 0 de 11" ficam.
2. **Em "Dados e skills", o segundo card ficou sem rótulo** (o h2 está escondido), e os campos Magic level/Shielding aparecem soltos.
   - Mostre "Skills" em 12/600 text-2 no topo desse card.
   - Na primeira aba de cada painel o título continua escondido, porque a aba já o nomeia.

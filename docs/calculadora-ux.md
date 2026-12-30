# Calculadora de Bounty Task (nova aba)

Pedido: "uma calculadora de probabilidade de Bounty Task, ou seja, da tarefa que vai cair, levando em conta a preferred list, a dificuldade etc. Pesquise, já existe essa ferramenta em outros sites."

## 1. Regras do sorteio (pesquisa, 29/12/2026)

| Regra | Fonte |
|---|---|
| Cada oferta mostra 3 criaturas da dificuldade escolhida e você pega 1. | TibiaWiki (Task Board), tibia.gg, tibiadozero |
| As 3 são diferentes. No Rubinot, "monstros repetidos na oferta" foi corrigido como bug em 22/09/2026. | FATOS-RUBINOT.md #3 |
| Pool por dificuldade, pelo Bestiário: Beginner = Easy, só Common e Uncommon. Adept = Easy + Medium; Expert = Medium + Hard; Master = Hard + Challenging, esses três com Common, Uncommon e Rare. Very Rare nunca sai. | TibiaWiki (Task Board) |
| Tamanho dos pools: Beginner **153**, Adept **450**, Expert **507**, Master **292**. Mesmos números do tibia.gg. O tibiadozero bate em Beginner e Adept; em Expert/Master ele ainda não tem as criaturas de 15.30/15.40. | TibiaWiki (categorias do Bestiário), tibia.gg |
| O Rubinot tem o conteúdo de 15.40: boss The Greedking e I Smell a Rat Quest aparecem no changelog. Por isso uso o pool completo. | rubinot.com.br/changelog |
| Preferida: "Will be rolled 5 times more often" (texto do jogo), ou seja, peso 5. | TibiaQA (tooltip citado), tibiadozero |
| Indesejada: "Never be rolled", ou seja, peso 0, fora do pool. | TibiaQA, tibiadozero |
| Até 5 preferidas e 5 indesejadas. O 1º slot é grátis; os outros custam 300/600/900/1.200 BP. Não está claro se os slots são compartilhados entre as listas; a calculadora aceita 5 de cada. | tibia.gg, tibiadozero |
| Level mínimo: Adept 30, Expert 150, Master 400. | tibia.gg, FATOS #19d |
| Reroll: 1 token por task concluída + 1 grátis por dia, estoque máximo 10 (20 com Elite Bounty Points). | tibia.gg, FATOS #19e |
| Silver/Gold/Platinum: sem chance publicada. Fica de fora da conta. | tibia.gg |

O Rubinot não publicou números próprios do sorteio. A calculadora usa as regras do Tibia e diz isso na tela.

## 2. A conta

Pesos: normal 1, preferida 5, indesejada 0. As 3 criaturas são sorteadas uma de cada vez, sem repetir, cada uma com chance = peso ÷ soma dos pesos que sobraram.

- Chance de uma criatura X vir na oferta: recursão exata nas 3 tiragens (só existem 2 pesos, então o estado é "quantas preferidas e quantas normais sobraram").
- Chance de vir pelo menos 1 preferida: 1 − P(as 3 tiragens saírem normais).
- Com R rerolls: são R + 1 ofertas independentes, então 1 − (1 − p)^(R+1).
- "Em média, 1 a cada 1/p ofertas."
- Uma preferida que não está no pool da dificuldade não muda nada, e a linha dela avisa em quais dificuldades ela sai.
- Auto-checagem: a soma das chances de todas as criaturas na oferta é 3, e sem preferidas cada uma tem 3/n.

## 3. Tela

Nav: **Calculadora**, depois de Tier list. Duas colunas no desktop.

Esquerda, card "Sua lista":
- Dificuldade (seg): Beginner · Adept · Expert · Master. Embaixo: "292 criaturas no pool · level 400+".
- Preferidas (5×): 5 linhas, cada uma com busca de criatura (o combobox do site, com sprite), restritas às 742 criaturas que podem sair. Preenchida: sprite, nome e a chance dela numa oferta; X para remover.
- Indesejadas (nunca saem): 5 linhas iguais.
- Rerolls disponíveis: número de 0 a 20.
- Salvo no navegador (localStorage), porque a lista do jogo não muda toda hora.

Direita, card "Chances" (sticky):
- Destaque: "Pelo menos 1 preferida na oferta", com o % de 1 oferta e o % com os seus rerolls.
- "Em média, 1 a cada N ofertas."
- Tabela por preferida: Criatura | 1 oferta | com R rerolls.
- Linha "0 · 1 · 3 · 5 · 10 rerolls" com o % de cada.
- Sem preferidas: a chance de uma criatura qualquer é 3/n, e o card convida a montar a lista.
- Rodapé: como foi calculado e as fontes. Silver/Gold não entram.

Cores: tudo em texto e cinzas. Vermelho só na borda do seg selecionado.

---

## Decisão do Diretor de UX (29/12): **APROVADO com ajustes**
A pesquisa e a conta estão certas: peso 5/1/0, 3 tiragens sem repetir, R+1 ofertas independentes, com auto-checagem. A tela de 2 colunas com o resultado sticky fica.

### Decisões
- **(a) Nome:** **"Calculadora"** na nav, a palavra do usuário. O h2 da página é `Calculadora de Bounty Task` e a meta é `Chance de cair a task que você quer`. A nav fica `… Tier list · Calculadora · Loot Split · Perfil`.
- **(b) Curva:** **linha de chips** `0 · 1 · 3 · 5 · 10 rerolls → %`. Para 5 pontos monotônicos, um gráfico não diz nada além. O chip do valor atual de rerolls fica marcado com a borda `--line-strong`, sem vermelho.
- **(c) Lista no localStorage:** aprovado.
  - A chave é por conta (`calc:{handle}`), para duas contas no mesmo navegador não se misturarem.
  - Para o visitante, a chave é `calc:anon`.
  - **A calculadora funciona sem login**: não depende de nenhum dado da conta.

### P2
1. **Regra do Tibia visível junto do resultado**, não só no rodapé (regra crítica: nunca apresentar regra do Tibia como regra do Rubinot). Embaixo do destaque, em `.hint`: `Pelas regras do Tibia (preferida ×5, indesejada nunca). O Rubinot não publicou as dele.` O rodapé continua com o método e as fontes.
2. **Sem 10 campos vazios.** Cada lista (Preferidas, Indesejadas) mostra só as linhas preenchidas (sprite, nome, chance, ×) e **um** combobox `Adicionar preferida` / `Adicionar indesejada`, com o contador `3 de 5`. O combobox some com 5 linhas. É o mesmo padrão do `+ Adicionar prey` e dos Charms.
3. **Conflitos:**
   - Uma criatura não pode estar nas duas listas: o combobox não a oferece, e o `title` diz "Já está nas preferidas".
   - Uma preferida fora do pool da dificuldade fica na linha em `text-3` com o aviso `Não sai em Master. Sai em: Expert.`, e não entra na conta.

### P3
- Porcentagens em pt-BR com 1 casa (`38,2%`). Abaixo de 0,1%, mostrar `< 0,1%`. Para 1 a cada N, arredondar N (`1 a cada 8 ofertas`).
- Teste: a 1280, a nav com 7 itens + logo + @handle cabe em 1 linha, sem rolagem horizontal.

### Implementation review (29/12): **APPROVED**
All adjustments applied. I checked the arithmetic: Master with 2 favourites gives 1 − (290/300·289/299·288/298) = 9.7%, and with 3 rerolls 1 − 0.903⁴ = 33.5%. Both are correct. Hiding the 2nd number when there are 0 rerolls: approved.

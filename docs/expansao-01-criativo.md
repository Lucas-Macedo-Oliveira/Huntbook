# Expansão 01: plano criativo (abas, dashboard, loot split)

Escrito pelo agente criativo em 28/12/2026. Este documento define **o que** existe em cada tela. O visual fica com o Diretor de UX.
Vale o que está em FATOS-RUBINOT.md: os números vêm do texto colado do analyzer, e o app só faz divisão por tempo, soma, média e ordenação. Nenhuma fórmula do Tibia entra.
O arquivo `data/hunts.json` está vazio (`[]`). Por isso, a primeira coisa que o usuário vai ver nas abas novas são os **estados vazios**, e eles precisam ser bons.

## 1. Mapa do site

O header tem uma linha só: o logo e "Bounty Task Rubinot" à esquerda, e depois as abas.

| # | Aba | Hash | Por quê |
|---|---|---|---|
| 1 | **Nova hunt** (padrão) | `#hunt` | É o que o usuário faz em toda sessão: colar e salvar. É a tela de hoje, sem o histórico. |
| 2 | **Histórico** | `#historico` | Pedido direto do usuário, com esse nome. |
| 3 | **Dashboard** | `#dashboard` | Inclui "Melhores hunts" e "Tarefas recomendadas". |
| 4 | **Loot Split** | `#loot` | Termo do jogo. É uma ferramenta à parte, que não usa as hunts salvas. |

- A aba se chama "Nova hunt" e não "Hunts" porque "Hunts" se confunde com o Histórico.
- **"Melhores hunts" e "Tarefas recomendadas" ficam dentro do Dashboard, e não em abas próprias.** Os motivos:
  1. Com poucas hunts, as duas abas ficariam quase vazias.
  2. Elas usam os mesmos filtros e as mesmas contas do Dashboard.
  3. Seis abas não combinam com "ferramentas mais básicas".
  4. O ranking completo já existe no Histórico: basta ordenar por Raw XP/h.
- O hash na URL guarda a aba aberta. Ela continua a mesma ao recarregar a página e ao usar o Voltar do navegador.
- O atalho `Ctrl+Enter salva` só aparece e só funciona em Nova hunt.
- O banner de erro de carregamento vale para todas as abas. As hunts são carregadas uma vez e servem para todas.

## 2. As abas

### 2.1 Nova hunt
**Objetivo:** registrar a hunt que acabou de terminar.
- **Blocos:** os de hoje: o analyzer com o resumo, as seções da direita e a barra de salvar. Só sai o Histórico.
- **P2:** no card de resumo, depois de colar o texto, mostrar `Sua média em Lion Hydra: 2,1 mi Raw XP/h (4 hunts)`, com a conta da seção 3. Se a criatura nunca foi caçada, a linha não aparece.
- **Filtros:** nenhum. **Estado vazio:** igual ao de hoje.

### 2.2 Histórico
**Objetivo:** achar, comparar e revisar as hunts salvas.

**Blocos, em ordem:**
1. **Filtros:** Personagem, Vocação, Criatura e Período.
2. **Resumo do que está filtrado:** `12 hunts · 9h40 · Raw XP/h médio 2,1 mi · Balance/h médio 310 mil`. As médias são ponderadas pelo tempo (ver seção 3).
3. **A tabela de hoje**, com os mesmos detalhes que expandem.
   - Clicar no cabeçalho de Data, Duração, Abates, Abates/h, Raw XP/h, Balance/h ou Balance ordena por essa coluna. Clicar de novo inverte a ordem.
   - A ordem padrão é por Data, das mais novas para as mais antigas.
   - Ordenar por Raw XP/h, do maior para o menor, dá o ranking completo de "melhores hunts".

**Dados:** os que `renderHist` e `detailRow` já usam: `savedAt`, `bounty.*`, `analyzer.values` (`Raw XP/h` ou `Raw XP Gain`, e `Balance`), `sessionMinutes`, `instance`, `character`, `gear`, `prey` e `charms`.

**Ações:** as de hoje (expandir, copiar o texto e excluir com "Desfazer"), mais ordenar, filtrar e `Limpar filtros`.

**Filtros** (iguais em todas as abas que filtram):
- **Personagem:** usa `character.name`. Hunts sem nome aparecem como "Sem nome". O padrão é "Todos".
- **Vocação:** usa `character.vocation`.
- **Criatura:** combo com as criaturas que existem no histórico.
- **Período:** 7, 30 ou 90 dias, ou Tudo, contado a partir do `savedAt`. O padrão é Tudo.
- Um filtro só aparece quando há mais de uma opção para escolher nele.

**Estados vazios:**
- Sem hunts: `Nenhuma hunt salva ainda.` e o botão `Registrar a primeira hunt`, que leva para Nova hunt.
- Filtro sem resultado: `Nenhuma hunt com esses filtros.` e o botão `Limpar filtros`.

### 2.3 Dashboard
**Objetivo:** mostrar em 10 segundos como você está indo e o que vale caçar.

1. **Filtros:** Personagem e Período.
   - O personagem padrão é o da última hunt, porque o level muda tudo.
   - O período padrão é **30 dias**.
   - Vocação e Criatura ficam só no Histórico.
2. **4 cards de KPI** (do período e do personagem escolhidos):
   - **Raw XP/h** médio, ponderado pelo tempo. É o card principal e vem primeiro.
   - **Balance/h** médio, também ponderado.
   - **Horas caçadas:** soma de `sessionMinutes`.
   - **Hunts:** quantidade de hunts, com `N abates` em texto menor (soma de `bounty.kills`).
3. **Raw XP/h por hunt:** gráfico de linha com pontos.
   - Eixo X: a data (`savedAt`). Eixo Y: Raw XP/h. Uma linha tracejada marca a média.
   - Passar o mouse sobre um ponto mostra criatura, data, Raw XP/h e duração. Clicar no ponto abre a hunt no Histórico.
   - Com menos de 3 hunts, o gráfico dá lugar a `Salve pelo menos 3 hunts para ver a evolução.`
4. **Melhores hunts:** barras horizontais com as 5 melhores hunts do período.
   - Um seletor escolhe a métrica: **Raw XP/h** (padrão) ou Balance/h.
   - O rótulo de cada barra é `Criatura · dd/mm · duração`, e o valor fica na ponta.
   - Clicar numa barra abre a hunt no Histórico.
   - Hunts com menos de 15 minutos ficam de fora, porque inflam o valor por hora.
5. **Tarefas recomendadas:** tabela com barras dentro das células (ver seção 3).
6. **Fica fora:** pizza, itens, Damage/Healing, correlação com talismã, prey ou equipamento, comparação entre períodos e XP/h com bônus.

**Estado vazio:** um card só, `O dashboard aparece depois da primeira hunt salva.`, com o botão `Nova hunt`. Com 1 ou 2 hunts, os cards aparecem e os gráficos mostram o texto de "poucas hunts".

### 2.4 Loot Split
**Objetivo:** colar o Party Hunt Analyzer e saber quem paga quem, já com o comando do banco pronto para copiar.

**Blocos:**
1. Textarea: `Cole aqui o texto do Party Hunt Analyzer`.
2. **Alerta de Loot Type**, entre a textarea e o resultado (ver a seção 4). Ele é só visual.
3. **Tabela da party:** Membro (o líder com a tag "Líder"), Loot, Supplies, Balance, Damage e Healing.
4. **Resultado:**
   - Os totais: `Balance total`, `Pessoas` e `Parte de cada um`.
   - **Uma linha por transferência**, com três partes:
     - quem paga e quem recebe: `Srjair → Thesas: 180.458 gp`;
     - o comando do banco em fonte mono, pronto para usar: `transfer 180458 to Thesas` (o número vai sem separador);
     - um botão **Copiar**, que copia só o comando. Depois do clique, o botão mostra "Copiado" por 1,5 s, como o "Copiar texto" do Histórico.
   - **`Copiar tudo` (sim, vale ter).** Gera uma linha para colar no chat da party, com o nome de quem paga em cada comando:
     `Loot split: 551.322 gp cada. Srjair: transfer 180458 to Thesas; Srjair: transfer 531605 to Cindel Cachorrona; Srjair: transfer 60874 to Theonewhowins`
     O texto é uma linha só porque o chat do jogo não aceita quebra de linha. Se a party for grande e o texto ficar longo, o chat pode cortar. Não confirmei o limite de caracteres. Fica como observação para testar no jogo.
5. **Avisos:**
   - Se a soma dos balances dos membros for diferente do total: `A soma dos membros (X) difere do total do analyzer (Y). Usei a soma dos membros.`
   - Se o total for negativo: `Hunt com prejuízo: cada um fica com −X gp.` O algoritmo é o mesmo.
   - Se ninguém precisar transferir: `Todos já estão com a mesma parte. Nada a transferir.`

**Ações:** colar, copiar uma linha, copiar tudo e limpar. **Filtros:** não tem.

**Estado vazio:** uma frase dizendo onde fica o Party Hunt Analyzer no cliente, e o botão `Ver com um exemplo`, que carrega a amostra do Rubinot.

**Decisão:** o Loot Split é **só uma calculadora**. Ele não salva nada no histórico, porque o histórico é de hunts de Bounty Task. Guardar o último texto colado no localStorage fica para depois.

## 3. Tarefas recomendadas (só com o histórico do próprio usuário)

O que é "recomendar": **mostrar quais criaturas, entre as que você já caçou, renderam mais por hora com este personagem.** Não entra fórmula do Tibia nem dado externo.

- **Agrupamento:** por criatura (nome normalizado, sem diferenciar maiúsculas) e por Elite. "Lion Hydra" e "Lion Hydra (Elite)" ficam em linhas separadas, porque o app não aplica o multiplicador do Elite.
- **Escopo:**
  - O personagem é o do filtro do Dashboard.
  - O período é sempre **Tudo**, porque o tamanho da amostra pesa mais que a recência.
  - Cada linha mostra a faixa de level das hunts (`lvl 480–512`) e a data da última hunt.
- **Métricas:** ponderadas pelo tempo. Hunts com `sessionMinutes` igual a 0 ficam de fora.
  - Raw XP/h = Σ Raw XP Gain ÷ Σ horas. Se a hunt só tiver `Raw XP/h`, a conta usa Raw XP/h × horas.
  - Balance/h = Σ Balance ÷ Σ horas.
  - Abates/h = Σ abates ÷ Σ horas das hunts que têm abates.
- **Ordem:** pelo seletor `Priorizar: XP | Lucro`, que ordena por Raw XP/h (padrão) ou por Balance/h. **Não há nota combinada**, porque dar pesos para XP e gold seria inventar uma fórmula.
- **Confiança:** aparece como etiqueta de texto, não só como cor.

  | Confiança | Critério |
  |---|---|
  | **Baixa** | 1 hunt, ou menos de 1 h no total |
  | **Média** | 2 a 4 hunts e pelo menos 1 h |
  | **Alta** | 5 hunts ou mais e pelo menos 3 h |

  Cada linha também mostra a faixa entre a pior e a melhor hunt, por exemplo `1,8–2,4 mi/h`.
- **Exibição:** a lista "Recomendadas" mostra no máximo 5 criaturas, só as de confiança Média ou Alta. As de confiança Baixa ficam recolhidas em "Pouca amostra (N)", em cinza.
- **Rodapé:** `Baseado só nas suas hunts salvas. Level, party e instância mudam o resultado.`
- **Estados vazios:**
  - Sem hunts: `Salve hunts para receber recomendações.`
  - Só com confiança Baixa: `Ainda não há criatura com 2 hunts. Veja em "Pouca amostra".`
- **P2:** um campo `Comparar opções do Task Board` para escolher até 3 criaturas e ver qual delas compensa pegar.

## 4. Loot Split: pesquisa e regras

### Formato de referência: amostra REAL do Rubinot
A amostra está em `docs/amostra-party-hunt-rubinot.txt` e vale mais que os exemplos da web. Abaixo, ela aparece sem as linhas em branco:
```
Session data: From 2026-12-27, 19:04:56 to 2026-12-27, 20:04:08
Session: 00:59h
Loot Type: Leader
Loot: 2,672,904
Supplies: 467,616
Balance: 2,205,288
Thesas (Leader)
Loot: 423,368
Supplies: 52,504
Balance: 370,864
Damage: 2,826,880
Healing: 203,472
Srjair
(Loot, Supplies, Balance 1,324,259, Damage, Healing)
Cindel Cachorrona   (Balance 19,717)
Theonewhowins       (Balance 490,448)
```
- **Há uma linha em branco entre cada linha**, e os valores dos membros não têm indentação.
- A ordem é sempre a mesma:
  1. `Session data`
  2. `Session`
  3. `Loot Type`
  4. os totais: Loot, Supplies e Balance
  5. um bloco por membro: o nome (o líder vem com ` (Leader)`), seguido de Loot, Supplies, Balance, Damage e Healing
- Nesta amostra o milhar vem separado por **vírgula**, mas o Hunt Analyzer solo do Rubinot usa **ponto**.
- A duração aparece como `Session: 00:59h`, mas o analyzer solo do Rubinot usa `Session length: 00:30h`.
- **Soma conferida:** 370.864 + 1.324.259 + 19.717 + 490.448 = **2.205.288**, o mesmo valor do Balance total.
- O cliente oficial (exemplo do tibiamaps.io) segue a mesma ordem, mas usa tab para indentar e não tem linhas em branco.

### Parser tolerante
- Ignorar linhas em branco e qualquer indentação (tab, espaços ou nenhuma).
- Aceitar `,` e `.` como separador de milhar, e `-` ou `−` como sinal negativo.
- Ler os rótulos sem diferenciar maiúsculas. Aceitar tanto `Session:` quanto `Session length:`.
- Aceitar `(Leader)` e `(Líder)` depois do nome.
- Tratar como nome de membro toda linha sem ":" que vier depois dos totais.
- Se um membro estiver sem Balance, mostrar erro nesse membro. O app não recalcula Loot − Supplies.

### Regra do usuário: o Loot Type deve ser Leader (o aviso é só visual)
- **Quando aparece:** se `Loot Type` for diferente de `Leader` (Market ou qualquer outro valor).
- **Onde aparece:** num bloco de aviso entre a textarea e o resultado, com texto e não só cor (regra da ux-review-4). Ele não usa `role="alert"`, para não interromper o leitor de tela.
- **Texto:**

  > `Loot Type: Market. A divisão da party é feita em Leader. No Party Hunt Analyzer, troque para Leader e copie de novo.`

  No lugar de "Market" entra o valor que veio no texto.
- **O cálculo não muda:** os números do texto são usados como vieram, sem bloquear nada e sem pedir confirmação. Copiar e Copiar tudo continuam funcionando.
- **Se a linha `Loot Type` não existir:** não aparece aviso nenhum. É só uma regra visual e não vale gerar ruído.

### Fórmula e algoritmo
- `parte = Σ Balance dos membros ÷ número de membros`, arredondado para baixo.
- `diferença = Balance do membro − parte`. Quem tem diferença positiva paga, e quem tem negativa recebe.
- O resultado é igual ao do método "devolver o waste e dividir o lucro" (calculacentro, Manjatibia): no fim, todos ficam com o mesmo balance.
- **Algoritmo guloso (no máximo n−1 transferências):**
  1. Monte a lista de quem paga e a de quem recebe, na ordem do texto.
  2. Enquanto houver gente nas duas listas:
     - calcule `x = min(o que falta pagar, o que falta receber)`;
     - gere a linha "pagador → recebedor: x";
     - desconte x dos dois e tire da lista quem chegar a 0.
  3. Ignore sobras menores que 1 gp. Elas vêm do arredondamento e ficam com quem paga.
- Achar o número mínimo exato de transferências é NP-difícil. Para parties de até ~10 pessoas, o guloso basta e é o que as ferramentas usam.

### Comando do banco
- No NPC do banco, a frase é `transfer <valor> to <Nome>`. O NPC pede confirmação e você responde `yes`.
- O valor vai **sem separador de milhar**, e o nome vai como aparece no jogo, sem " (Leader)".
- **De onde vem o formato:**
  - `transfer 18316 to Snol` é o formato que o tibiamaps.io gera para colar no NPC.
  - O `yes` de confirmação aparece nos scripts de banker de OTServer (otland.net).
  - Não achei fonte oficial do Tibia (a TibiaWiki respondeu 402) nem do Rubinot. **É preciso confirmar no NPC do Rubinot, uma vez, antes de lançar.**

### Exemplo calculado com a amostra do Rubinot (teste principal)
O Balance total é 2.205.288 e a party tem 4 pessoas. A **parte de cada um é 551.322**, e a divisão é exata.

| Membro | Balance | Diferença |
|---|---|---|
| Thesas (Leader) | 370.864 | −180.458 (recebe) |
| Srjair | 1.324.259 | **+772.937 (paga)** |
| Cindel Cachorrona | 19.717 | −531.605 (recebe) |
| Theonewhowins | 490.448 | −60.874 (recebe) |

Como isso aparece na tela:

| Quem paga → recebe | Comando (botão Copiar) |
|---|---|
| Srjair → Thesas: 180.458 gp | `transfer 180458 to Thesas` |
| Srjair → Cindel Cachorrona: 531.605 gp | `transfer 531605 to Cindel Cachorrona` |
| Srjair → Theonewhowins: 60.874 gp | `transfer 60874 to Theonewhowins` |

Conferência: 180.458 + 531.605 + 60.874 = 772.937, exatamente o que o Srjair tinha acima da parte. A amostra é `Loot Type: Leader`, então o aviso não aparece.

**Teste secundário** (formato oficial do tibiamaps.io, com `Loot Type: Market`, então o aviso aparece):
- São 5 membros, o total é 48.964 e a parte de cada um é 9.792.
- Transferências esperadas:
  - Ell Em → Snol: 18.316
  - Ell Em → Sofsterella: 137.312
  - Ell Em → Xarsman: 85.625
  - Mathias Bynens → Xarsman: 71.946
- Por causa do arredondamento para baixo, sobram 4 gp com o Mathias.

### Fontes
- https://tibiamaps.io/tools/loot: exemplo de entrada e saída, e o formato `transfer X to Nome`.
- https://tibiaqa.com/18168/where-can-i-find-a-calculator-to-divide-the-loot-among-the-party-members: calculadoras da Manjatibia ("waste + lucro") e o comando para o banco.
- https://calculacentro.com/calculadora/tibia-loot: o método "devolver o waste e dividir o lucro".
- https://world.hey.com/huntanalyser/dec-21-2023-add-payment-distribution-for-hunt-session-fa8a9f4e: a distribuição de pagamentos.
- https://otland.net/threads/stable-bank-without-bug-8-54.150152/: banker de OTServer, com transfer e a confirmação "yes".
- A página tibia.fandom.com/wiki/Party_Hunt_Analyser respondeu HTTP 402 e não foi lida.

## 5. Dashboard: resumo
- **KPIs:** Raw XP/h, Balance/h, horas e hunts (com os abates). O padrão é o personagem da última hunt e os últimos 30 dias.
- **Gráficos:**
  - linha de Raw XP/h por hunt;
  - barras com as 5 melhores hunts;
  - tabela com barras das Tarefas recomendadas.
- **Fica fora:** pizza, itens, dano e cura, equipamento, prey, charms, talismã, comparação entre períodos e XP/h com bônus.

## 6. Migração da tela atual
- A `<section class="hist">` vira a aba Histórico, com a mesma tabela, os mesmos detalhes e o mesmo excluir com Desfazer. Nova hunt fica só com o formulário.
- **Depois de salvar:**
  - O usuário continua em Nova hunt, porque pode querer salvar várias seguidas. O formulário limpa e o foco volta para o analyzer, como hoje.
  - O toast de hoje ganha a ação **`Ver no histórico`**. Ela abre `#historico`, limpa os filtros, rola até a hunt e a destaca com `flashHuntId`. A função `toast(text, actLabel, act)` já aceita essa ação.
  - A hunt já entra em `hunts`, então o Dashboard fica atualizado sem recarregar.
- Excluir uma hunt passa a acontecer só no Histórico.

## 7. Ordem de implementação
1. **Abas e hash.** O Histórico vai para a aba dele e o toast ganha "Ver no histórico". É pequeno e já entrega o pedido principal.
2. **Histórico:** filtros, ordenação e resumo. Aqui nasce a média ponderada que o Dashboard vai reaproveitar.
3. **Loot Split:** é independente. Funções puras de parse e split, com os dois testes da seção 4 e o teste do aviso de Market.
4. **Dashboard:** KPIs, Melhores hunts e Tarefas recomendadas.
5. **Gráfico de linha.** Depois dele, os P2: a comparação no resumo e o "Comparar opções do Task Board".

Os gráficos não usam biblioteca: as barras são `div`s com largura em %, e a linha é um SVG simples.

**Fica para depois:**
- login e sincronização entre amigos;
- salvar os splits;
- exportar CSV;
- filtro por instância;
- usar uma hunt como base para a próxima;
- comparação entre períodos;
- análise de itens;
- metas.

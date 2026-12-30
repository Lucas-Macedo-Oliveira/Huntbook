# Calculadora 2: Task Board do personagem

Pedido (29/12): "mude completamente o UX; vincule o talismã, a preferred list e a block list a um personagem. Ele pode ter mais de um personagem: deixe isso claro na hora, e como opção — ele não é obrigado a vincular. Bonita, alinhada, moderna, no padrão do site, de altíssima qualidade. Passe pelo UX várias vezes."

As regras e a conta da v1 continuam (docs/calculadora-ux.md): pesos 5/1/0, 3 criaturas diferentes, R+1 ofertas e pools 153/450/507/292.

## 1. Modelo: o que fica no personagem

`character.bounty` = `{ difficulty, preferred[≤5], unwanted[≤5], talisman{damagePct, lifeLeechPct, moreLootPct, bestiaryPct}, talismanAt }`

- No jogo, a Preferred List, a lista de indesejadas e o talismã são **por personagem**. O modelo copia isso.
- **Talismã com uma fonte só.** `talismanAt` diz de quando é o valor. Vale o mais novo entre o `bounty.talisman` e o talismã da última hunt do personagem:
  - Salvar uma hunt **nova** atualiza `bounty.talisman` no servidor. Editar uma hunt antiga não atualiza.
  - Ajustar o talismã na Calculadora faz a próxima Nova hunt já começar com ele.
- Salvar o personagem pelo editor do Perfil **não mexe** no `bounty`: o servidor mantém o que já está gravado, para uma cópia velha não apagar a lista. Só o Desfazer de uma exclusão regrava o `bounty` inteiro.
- A Calculadora grava por um endpoint próprio, `PUT /api/characters/{id}/bounty`, que troca só esse campo. Assim ela nunca reenvia o personagem inteiro, nem um inventário velho.
- **Sem personagem:** a mesma estrutura fica no localStorage (`calc:{handle}` / `calc:anon`). Os rerolls ficam sempre no navegador, porque mudam todo dia.

## 2. Tela (desktop, 1280–1920)

```
Calculadora de Bounty Task
Chance de cair a task que você quer

┌ De quem é esta lista? ───────────────────────────────────────────────────────┐
│ (◌ Só neste navegador) (▣ Thesas · Knight 397) (▣ Outro · Paladin 210)       │  radiogroup de chips com avatar
│ Lista, indesejadas e talismã de Thesas · salvo na conta ✓                    │  status (role=status)
└──────────────────────────────────────────────────────────────────────────────┘
┌ 7fr ─────────────────────────────────────────┐ ┌ 5fr (sticky) ────────────────┐
│ Dificuldade                                  │ │ Pelo menos 1 preferida       │
│ ┌Beginner┐┌Adept┐┌Expert┐┌Master──────────┐   │ │  9,7%        33,5%           │
│ │153     ││450  ││507   ││292 criaturas   │   │ │  numa oferta com [−]3[+]     │
│ │50–100  ││…    ││…     ││300–600 · 27 BP │   │ │              rerolls         │
│ │lvl 1+  ││30+  ││150+  ││lvl 400+        │   │ │ Pelas regras do Tibia…       │
│ └────────┘└─────┘└──────┘└────────────────┘   │ │ 1 a cada 10 ofertas          │
│                                              │ │ [9,7][18,5][33,5][45,8][67,5]│
│ Preferidas · 5× mais chance · 2 de 5         │ │ 0    1     3     5     10    │
│ ┌──┐┌──┐┌┄┄┐┌┄┄┐┌┄┄┐   5 slots, como no jogo  │ │ Grim Reaper   4,9%   18,3%   │
│ │🦇││👹││ +││  ││  │                          │ │ Vexclaw       4,9%   18,3%   │
│ └──┘└──┘└┄┄┘└┄┄┘└┄┄┘                          │ │ Como calculamos · fontes     │
│ [Adicionar preferida…        ]               │ └──────────────────────────────┘
│                                              │
│ Indesejadas · nunca saem · 1 de 5            │
│ (mesma grade de 5 slots, com o sprite em cinza)│
│                                              │
│ Talismã · de Thesas                          │
│ [− 12,5% +] [− 10% +] [− 15% +] [− 30% +]    │  o mesmo stepper da Nova hunt
│ Dano        Leech     Loot      Bestiário    │
│ Veio da hunt de 28/12. Mudou no jogo? Ajuste: a próxima hunt começa com ele. │
└──────────────────────────────────────────────┘
```

### Vínculo ("De quem é esta lista?")
- É um radiogroup de chips:
  - o 1º chip é **"Só neste navegador"** (ícone de monitor, sem avatar);
  - depois vem 1 chip por personagem: avatar de 32, nome, vocação e level, na ordem de charsOrdered.
- A frase de status diz **o que** fica **onde**:
  - personagem: "A lista, as indesejadas e o talismã de **Thesas** ficam salvos na conta. Cada personagem tem a sua." No fim, um status "Salvo" / "Salvando…" / erro com "Tentar de novo";
  - navegador: "Sem personagem: a lista fica só neste navegador. Vincular é opcional."
- Deslogado: só o chip do navegador e "Entre para guardar a lista em um personagem".
- Logado sem personagens: o chip do navegador e um link "Criar personagem".
- **Escolha inicial:** o último chip usado (localStorage `calc:{handle}:sel`). Na primeira vez, "Só neste navegador". O site **nunca vincula sozinho**.
- Trocar de chip carrega a lista daquele personagem. A lista do navegador não se perde.
- **Copiar:** se o personagem está vazio e o navegador tem lista, aparece o botão "Copiar a lista do navegador para Thesas". Não há cópia automática.
- Personagem excluído: a escolha volta para o navegador.

### Dificuldade
- 4 cards de opção (radiogroup), lado a lado. Cada card mostra:
  - o nome;
  - "N criaturas";
  - os kills e os Bounty Points ("300–600 kills · 27 BP", a tabela do TibiaWiki);
  - "level 400+".
- O selecionado tem a borda vermelha, como o .seg.
- Com personagem vinculado e level abaixo do mínimo, o card avisa em text-3 "Thesas: lvl 397". **Não desabilita**, porque o level salvo pode estar velho.

### Preferidas e indesejadas
- Grade de 5 slots, como no Task Board do jogo:
  - **slot preenchido:** sprite de 48, nome (até 2 linhas) e "4,9%/oferta"; na indesejada, "não sai". Botão × no canto, sempre visível.
  - **slot vazio:** borda tracejada, só o número do slot.
- Embaixo vem **um** combobox "Adicionar preferida…", que some com 5 (é o pedido P2 da v1). Clicar num slot vazio foca o combobox.
- O que já valia na v1 continua:
  - uma criatura fora do pool fica em text-3 com "Não sai em Master. Sai em: Expert.";
  - uma criatura que já está na outra lista aparece dim no combobox.

### Talismã
- Os 4 steppers da Nova hunt (o mesmo `talNext`: passos 0,5 / 0,25 / 0,1…), em linha.
- A origem fica escrita embaixo:
  - "Veio da hunt de 28/12" ou "Ajustado aqui em 29/12";
  - sem personagem: "Fica só neste navegador".
- O talismã **não muda a chance** do sorteio. Por isso ele fica no card da lista, não no resultado. Uma frase curta diz isso: "O talismã não muda a chance de cair: vale na hunt, contra a criatura da task."

### Resultado (sticky)
- O de hoje, com o stepper de rerolls **dentro do resultado**, ao lado do número que ele muda: "com [−] 3 [+] rerolls".

## 3. Pontos para o diretor
1. Escolha inicial: o último usado ou sempre o navegador?
2. Card de dificuldade com level abaixo do mínimo: só avisar, ou desabilitar?
3. Slots de 5 com os vazios tracejados (espelho do jogo) contra o P2 da v1 ("nada de 10 campos vazios"). Os slots vazios aqui não são campos, só a contagem visual. Ok?
4. Salvamento: automático, com 600 ms de debounce e status, ou botão "Salvar"?
5. Rerolls no resultado, em vez do card da esquerda.

---

## Diretor de UX: rodada 1 (29/12)
O modelo, uma lista por personagem com um endpoint próprio e um editor de Perfil que não sobrescreve, está certo. A tela com o resultado sticky e os rerolls ao lado do número também. Antes de construir, falta fechar o seguinte.

### P1
1. **Talismã: a Nova hunt precisa saber de onde ele veio.** Hoje a peça Talismã compara com a última hunt ("Igual a 28/12"). Se a Calculadora ajusta o `bounty.talisman` em 29/12, a próxima Nova hunt começa com ele, mas o selo diria "● Alterado" (contra a hunt) ou mentiria "Igual a 28/12".
   - **Regra:** a base do talismã na Nova hunt é o mais novo entre o da última hunt e o `bounty.talisman` (por `talismanAt`).
   - **Selo:** `Igual a 28/12` quando veio da hunt; `Da Calculadora (29/12)` quando veio do `bounty`.
   - O `title` diz a origem, e "Voltar ao de…" volta para essa mesma base.
   - Teste: ajustar na Calculadora → Nova hunt mostra os valores novos com o selo `Da Calculadora (29/12)`. Salvar a hunt → a próxima mostra `Igual a 29/12`.
2. **Não perder edição quando o salvamento falha.** O autosave sem cópia local perde a lista se a rede cair e o usuário fechar a aba.
   - Cada mudança grava antes uma sombra em `localStorage` (`calc:{handle}:pending:{charId}`), que só sai depois do 200.
   - Ao abrir com uma sombra pendente: reenviar e mostrar `Salvando a alteração que ficou pendente…`.
   - Erro: `Não salvou. Tentar de novo`. A lista na tela continua com o que o usuário fez, nunca volta ao valor do servidor.

### Respostas aos 5 pontos
1. **Escolha inicial:** o último chip usado por conta (`calc:{handle}:sel`). Na primeira vez, `Só neste navegador`. O site **nunca** vincula sozinho.
   - Com 1 personagem e lista vazia, o status sugere uma vez: `Quer guardar esta lista em Thesas? Escolha o chip dele acima.`
2. **Level abaixo do mínimo:** só avisa. O texto é `Thesas: lvl 397 · pede 400`, em text-3. O card continua clicável.
3. **5 slots tracejados:** ok, porque espelham o jogo. Condições:
   - o slot vazio usa um tracejado `--line` (não `--line-strong`) e o número em text-3;
   - ele **não** entra no Tab (`tabindex=-1`), porque o clique só leva ao combobox;
   - o único ponto de Tab da lista é o combobox, mais os × dos preenchidos.
   Assim, 10 caixas vazias não viram 10 paradas de teclado nem 10 "campos".
4. **Salvamento automático**, com o status no fim da frase do vínculo:
   - mudanças discretas (adicionar, remover, dificuldade) gravam na hora;
   - os steppers do talismã usam debounce de 600 ms;
   - textos: `Salvando…` → `Salvo` (some em 3 s e vira o texto normal) / `Não salvou. Tentar de novo` (botão `.txt`).
   - Não há botão Salvar.
5. **Rerolls no resultado:** aprovado. O stepper fica no próprio número que ele altera. O valor fica só no navegador (muda todo dia).

### P2
1. **Kills e BP da dificuldade são do Tibia.** Nos cards, mostrar só o nome, as criaturas, os kills e o level. O BP vai com uma nota única sob os 4 cards: `Kills e Bounty Points: referência do Tibia.` Isso segue a regra crítica de não apresentar dado do Tibia como do Rubinot.
2. **Personagem excluído enquanto vinculado:** a escolha volta para o navegador, com o status `Thesas foi excluído. Mostrando a lista do navegador.`. O `:sel` é limpo.
3. **Copiar:** o botão `Copiar a lista do navegador para Thesas` aparece só quando o personagem está vazio e o navegador tem lista.
   - Depois de copiar, o status diz `Lista copiada para Thesas.` e o foco vai para o status.
   - A cópia não apaga o navegador.
4. **Chips do vínculo:** a fileira quebra em 2 linhas a partir de ~5 personagens. É aceitável (um radiogroup tem 1 parada de Tab e as setas movem a escolha). O chip escolhido usa a borda `--accent`, a mesma regra da borda selecionada. Nada de avatar animado nos chips: 32 px parado (regra do avatar em listas).
5. **Hierarquia do card esquerdo:**
   - ordem: Dificuldade → Preferidas → Indesejadas → Talismã;
   - divisórias `--line` entre as seções e títulos de seção 12/600 maiúsculos (o padrão da Nova hunt);
   - o Talismã é visualmente secundário: título `Talismã de Thesas` e a frase "não muda a chance" logo abaixo, em text-3.
6. **Deslogado:** só o chip do navegador e o texto `Entre para guardar a lista em um personagem.` (`Entre` é um link para `#entrar?volta=calculadora`). O talismã também funciona, guardado no navegador.

### P3
- **Teclado e foco:**
  - Tab: chips → cards de dificuldade (radiogroup) → combobox das preferidas → × → combobox das indesejadas → × → steppers → resultado (rerolls) → "Como calculamos".
  - Trocar de chip mantém o foco no chip.
  - Remover leva o foco ao × vizinho ou ao combobox.
- **Estados para testar:** deslogado; 0 personagens; 1 personagem com a lista vazia e o navegador com lista (aparece Copiar); 2 personagens com listas diferentes (trocar de chip troca a lista e o talismã); rede caída ao salvar (sombra + Tentar de novo); personagem excluído em outra aba (fica no navegador na próxima carga).
- **A 1280:** o card esquerdo com 5 + 5 slots cheios e o talismã cabe sem rolar a coluna sticky da direita. Os slots têm ≥ 112 px de largura.

---

## Revisão 2 (minha resposta à rodada 1)
Tudo o que foi pedido entra. Detalhes de como:
- **P1.1 Selo do talismã:**
  - `talOf(charId)` devolve `{ v, at, src: 'hunt' | 'calc' }`, o mais novo.
  - Na Nova hunt, `applyBase` aplica o talismã pela origem e grava em `TALSRC`.
  - O selo da peça diz `Da Calculadora (29/12)` ou `Igual a 28/12`, e "Voltar" volta ao `TALSRC`.
  - A hunt nova grava `bounty.talisman` no servidor (já feito), então a próxima mostra `Igual a 29/12`.
- **P1.2 Sombra:**
  - `calc:{handle}:pending:{charId}` é gravada **antes** do PUT e apagada só no 200.
  - Na carga: se há sombra, mostra a sombra (não o servidor), reenvia e mostra `Salvando a alteração que ficou pendente…`.
  - Erro: `Não salvou.` mais o botão `.txt` `Tentar de novo`.
- **Volta do login:** a rota da aba é `#calc`, então o link fica `#entrar?volta=calc`.
- **Personagem excluído:**
  - na carga, um `:sel` que não existe mais volta para o navegador, com o status `X foi excluído…`. O nome fica guardado no `:sel` justamente para isso;
  - excluir no Perfil com a Calculadora aberta tem o mesmo efeito na próxima renderização.
- **Cards de dificuldade:** mostram o nome, `N criaturas`, `300–600 kills`, `level 400+` e o aviso de level em text-3. A nota única fica embaixo: `Kills e Bounty Points: referência do Tibia.`. O BP fica fora do card.
- **Slots:** `repeat(5, minmax(112px, 1fr))`. O slot vazio não tem tabindex; um clique nele foca o combobox.

## Diretor de UX: rodada 2 (29/12): **OK para construir**
Revisão 2 aceita, incluindo a rota `#calc`. Três detalhes:
- **P3. Nota dos cards:** o BP saiu do card, então a nota vira `Kills: referência do Tibia.`
- **P3. Sombra de personagem excluído:** se o `charId` da sombra não existe mais, ela é **descartada**, sem reenviar (o 404 não pode virar "Não salvou" eterno). O status de excluído já cobre o caso.
- **Aceito:** a sombra vence o servidor na carga (última escrita), porque o `bounty` não tem `updatedAt`. O risco é baixo: precisaria de outra edição em outro aparelho no meio da queda.

## Diretor de UX: rodada 3, tela pronta (29/12): **APROVADO com P2/P3**
Conferido em http://localhost:5080/#calc a 1280×800 e 1920×1080, só olhando (nada clicado que salve). A hierarquia (vínculo → dificuldade → listas → talismã secundário, com o resultado sticky), o alinhamento dos 5 slots, os cards de dificuldade e o uso do vermelho (chip escolhido, card de dificuldade escolhido e aba) estão certos.

### P2
1. **"1 de 507 no pool"** sob o "2,9%" não se lê: parece "1 criatura de 507". Trocar por `1 preferida · 507 no pool`. Com 2 ou mais, `2 preferidas · 507 no pool`. Com uma indesejada no pool, `… · 506 no pool`.
2. **Ordem do card de resultado.** Hoje os dois hints (rerolls e regras do Tibia) ficam entre os números e "Em média…", e quebram a leitura. A ordem nova:
   1. título;
   2. os 2 números;
   3. `Em média, 1 a cada 34 ofertas tem uma preferida.`;
   4. a hint `Pelas regras do Tibia…` (continua junto do resultado);
   5. os chips;
   6. a tabela;
   7. o rodapé "Como calculamos".
   - A hint dos rerolls (`1 grátis por dia e 1 por task concluída…`) sai do fluxo e vai para o `title` e o `aria-describedby` do stepper de rerolls.

### P3
1. **Rodapé:** tirar a frase repetida "São as regras do Tibia: o Rubinot não publicou números próprios." (a hint já diz isso). Ficam o método e as fontes.
2. **Rótulos do talismã:** usar os da peça da Nova hunt (`Dano · Leech · Loot · Bestiário`), não `Life Leech` / `More Loot`. O mesmo dado deve ter o mesmo nome nas duas telas.
3. **1920:** o card "De quem é esta lista?" sobra muito à direita. Não é um problema, mas o status pode ficar **na mesma linha** dos chips (alinhado à direita) quando couber, para reduzir a altura do card em ~28 px. É opcional.

---

## Calculadora 3: tier das 3 opções (pedido de 29/12)
Pedido do usuário: "uma calculadora que prevê o ranking da tier da tarefa que pode cair, já que são 3 opções… a probabilidade de cair mais S, mais B, levando em conta a preferred e a block list". Fica na mesma Calculadora.

- **Conta.**
  - As 3 da oferta saem sem repetir, pelos pesos da v1: preferida 5, normal 1, indesejada 0.
  - As criaturas se agrupam por (tier, peso), e o cálculo percorre todas as tiragens: são ≤ 14 grupos e 3 tiragens, uma conta exata.
  - Tier: o da tier list da comunidade (tierlist.json, Tibia). Uma criatura sem tier entra como "Sem tier".
  - Auto-checagem: a distribuição soma 1 e, sem preferidas, P(pelo menos 1 S) = 1 − C(n−s,3)/C(n,3).
- **Saída.** Um card de largura total sob as 2 colunas, com o título "Tier das 3 opções".
  - Uma linha por tier (S, A, B, C, D, E, Sem tier), com as colunas:
    - Tier (a letra no cinza da tier list);
    - No pool ("5 criaturas" + "2 preferidas", quando houver);
    - **A melhor da oferta é** (chance de este ser o melhor tier das 3, com barra fina; a coluna soma 100%);
    - **Este tier ou melhor, numa oferta**;
    - **Com N rerolls** (as N+1 ofertas, o mesmo N do resultado).
  - Frase-resumo no topo: "Numa oferta, a melhor opção é A ou S em 31% das vezes; com 3 rerolls, 78%."
  - Nota: "Tier da tier list da comunidade (Tibia). Pelas regras do Tibia: o Rubinot não publicou as dele."
- **Nos slots:** a meta ganha o tier ("Tier A · 4,9% por oferta"), para o efeito das preferidas no tier ficar visível.

## Diretor de UX: Calculadora 3, spec (29/12): **APROVADO com P2/P3**
A conta exata por grupos (tier, peso), a auto-checagem, o card de largura total sob as 2 colunas e o tier nos slots ficam. As três medidas estão certas, porque respondem a perguntas diferentes: a "melhor das 3" é o que o jogador escolhe; "este tier ou melhor" com rerolls é o "quanto preciso rerrolar". Falta deixar isso legível.

### P2
1. **Cabeçalho agrupado** para as duas colunas cumulativas não parecerem uma 3ª medida solta:
   ```
   Tier | No pool | A melhor das 3 é | Este tier ou melhor ───────────────
                                      | numa oferta | com 3 rerolls
   ```
   - É uma `<table>` com `<caption>` "Tier das 3 opções" e `scope` em `th`, mais `colgroup` e `th colspan=2` para o grupo.
   - A barra fica **só** na coluna "A melhor das 3 é" (a que soma 100%), `aria-hidden`, com o número ao lado.
2. **"Sem tier" tem regra explícita.** No "melhor das 3", conta como **abaixo de E** (desconhecido não é melhor que nada). A linha fica por último, em text-3. A nota diz: `Criaturas sem tier na lista contam como abaixo de E.`
   - Se "Sem tier" passar de 25 % do pool da dificuldade, um aviso acima da tabela: `N das 292 criaturas de Master não estão na tier list: a previsão é parcial.`

### P3
1. **Frase-resumo**, menos ambígua: `Vem pelo menos uma S ou A em 31% das ofertas; com 3 rerolls, em 78%.` (é o "S ou melhor/A ou melhor" cumulativo).
2. **Linhas com 0 criaturas no pool** (ex.: um tier ausente em Beginner) não aparecem.
3. **Nota:** só `Tier da tier list da comunidade (Tibia).` mais a regra do "Sem tier". A regra do sorteio já está avisada no resultado.
4. **O tier nos slots** usa a mesma letra cinza da Tier list (`Tier A`), sem cor.

## Diretor de UX: Calculadora 3, tela (29/12): **APROVADO com 2 P3**
Conferido a 1280 (deslogado, Master, 2 preferidas + 1 indesejada), só olhando.
- O cabeçalho agrupado, a barra só na coluna exclusiva, "Sem tier" por último com "—" e a frase-resumo estão certos.
- A coluna exclusiva soma 100 % (8,8 + 14,3 + 35 + 32,4 + 8,2 + 1,1 + 0,2).
- Os P2 da rodada 3 entraram: rótulos do talismã iguais aos da Nova hunt e o rodapé sem a frase repetida.

### P3
1. **Casas decimais fixas nas tabelas** (resultado e tier): `5,0%`, `35,0%`, para a coluna alinhar pela vírgula. Hoje `5%` e `35%` quebram o alinhamento com `8,8%`.
2. **Não mostrar "100%" arredondado.** Use `> 99,9%` quando o valor for < 1 e arredondar para 100. Só um 100 exato (pool sem nada abaixo) mostra `100%`. Isso vale para "com 3 rerolls" em C/D/E.

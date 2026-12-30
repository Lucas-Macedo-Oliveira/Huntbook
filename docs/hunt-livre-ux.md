# Hunt sem Bounty Task: spec de UX (30/12/2026)

Pedido do usuário: "a opção de colar uma hunt sem ser bounty task, e que isso mude as informações necessárias de preencher… pense nos dashboards e em outras áreas".

As decisões abaixo seguem o FATOS-RUBINOT.md:
- O talismã (#13) e as recompensas (#19b, #48) só existem com task.
- Se o talismã funciona sem task é ⚠️ não confirmado (#18). Por isso o app **não** registra o talismã numa hunt sem task.

## 0. Modelo
- `bounty: null` = hunt sem task. As hunts antigas continuam com bounty.
- Salvar uma hunt sem task **não** grava o CharBounty, ou seja, não mexe no talismã do personagem.
- **Nome único em toda a interface:** `huntTitle(h)`:
  1. com task, a criatura da task (como hoje);
  2. sem task, `instance.hunt`, quando informado;
  3. senão, a criatura com mais abates no analyzer (Killed Monsters), se o analyzer trouxer essa lista;
  4. senão, "Hunt sem task".
- **Chave de grupo**, para recordes, "mesmo grupo", filtros e comparação:
  - com task: personagem + criatura + Elite (como hoje);
  - sem task: personagem + `"livre:" + instance.hunt`. Sem instância, a chave é a criatura principal do analyzer. Sem nenhum dos dois, a hunt fica **sem grupo**.
  - **Uma hunt com task e uma sem task nunca ficam no mesmo grupo,** porque o talismã e a recompensa distorcem a comparação.
- **Tag:** a pílula "sem task" (11 px, text-3, borda line, sem cor) aparece só nas listas que misturam os dois tipos: o Histórico e o Top hunts do Dashboard. As hunts com task não ganham tag nova; a tag Elite continua.

## 1. Nova hunt
- **Seletor do tipo:** um seg `role=radiogroup`, **"Bounty Task | Sem task"**, no lugar do cabeçalho "BOUNTY TASK" da coluna da direita, no topo dela, antes de Instância.
  - Ele aparece depois de colar o analyzer, junto com o resto do form.
  - **Padrão:** o tipo da última hunt do personagem (baseOf). Personagem sem hunt começa em Bounty Task, como hoje.
  - Trocar de tipo **não apaga** o que foi digitado na task: o form só some e volta igual.
- **No modo Sem task, some:**
  - o bloco inteiro da task: criatura, Elite, abates, dificuldade, raridade, kills pedidos, recompensas (XP, Bounty Points, Elite Bounty Points, Forge Dust) e "XP já no analyzer";
  - o card **TALISMÃ**.
  - O que some sai também do Tab (display:none) e da validação.
  - Embaixo do seg aparece 1 linha em text-2: "Sem task: o talismã e as recompensas não entram nesta hunt."
  - Uma `aria-live=polite` anuncia "Campos da Bounty Task escondidos" ou "mostrados".
- **Fica igual:** o analyzer, o personagem e o level, a Instância (hunt, % instanciado, redução de loot, debuff), o Bônus do dia, Prey, Charms, Equipamento, o preset e a visibilidade.
- **Instância no modo Sem task:** continua opcional.
  - Se estiver vazia na hora de salvar, aparece 1 linha de aviso, sem bloquear: "Sem a hunt da instância, esta hunt vai se chamar '{criatura principal}' e só se compara com hunts da mesma criatura."
- **Títulos:**
  - "Setup da hunt de {criatura}" vira "Setup da hunt em {instância}", ou "Setup da hunt" quando não há instância.
  - O aviso de sessão duplicada usa `huntTitle`: "Você já salvou esta sessão: {título}".
- **Base do form (baseOf e talOf):**
  - os campos da task partem da **última hunt com task** do personagem, pulando as sem task, para que voltar ao modo task venha preenchido;
  - Prey, Charms, Equipamento e Instância partem da última hunt de qualquer tipo;
  - o talismã (talOf) **ignora** as hunts sem task.
- **Botão primário:** "Salvar hunt" nos dois modos.

## 2. Histórico
- **Lista:** os dois tipos juntos, com o título de `huntTitle` e a pílula "sem task".
- **Filtros:**
  - entra o seg **"Tipo: Todas | Task | Sem task"**, só quando existem hunts dos dois tipos;
  - o filtro "Criatura" passa a se chamar **"Hunt"** e lista as chaves de grupo pelo título (as criaturas de task e as instâncias ou criaturas principais das hunts sem task).
- **Detalhe de uma hunt sem task:**
  - o bloco da task (criatura, Elite, abates, talismã, recompensas, progresso) **não aparece**, nem com "—";
  - Raw XP/h é o do analyzer (`rawXphNet` com b null, sem recompensa para descontar);
  - Prey e Charm aparecem como lista ("Prey: X em {criatura}") sem o rótulo "na criatura da task", e `talSum` não soma nada;
  - instância, bônus, set e charms ficam como hoje.
- **Recordes e "mesmo grupo":** usam a chave de grupo da seção 0.
  - Uma hunt sem grupo mostra 1 linha no lugar da comparação: "Informe a hunt da instância para comparar com hunts parecidas" (link para editar, se a edição existir; senão, só o texto).

## 3. hm(h), as métricas
- Para `bounty == null`, o progresso da task, Bounty Points/h e as métricas de recompensa ficam **null**.
- A interface **esconde** a coluna ou a linha que fica só com null no conjunto mostrado. Mostra "—" só quando a coluna existe por causa de outras hunts.
- XP/h, Raw XP/h, balance/h e loot/h são iguais nos dois tipos.

## 4. Dashboard
- **Um filtro global:** o seg **"Todas | Task | Sem task"**, ao lado do período. Vale para todos os cards e só aparece quando existem os dois tipos.
- **Por dia:** conta os dois tipos, com os nomes de `huntTitle`.
- **Top hunts:** os dois tipos, com a pílula "sem task" e a tag Elite como hoje.
- **Tabela por criatura da task:** só as hunts com task.
  - O título passa a "Tasks por criatura".
  - Quando o período tem hunts sem task, entra embaixo 1 linha em text-3: "+N hunts sem task no período não entram aqui."
- **Gráfico de XP/h:** os dois tipos. O tooltip fica "{título} · {data}", com "· sem task" no fim quando for o caso. A cor e o marcador são os mesmos para os dois.
- **Comparação de personagens:** o seletor "Criatura" (CMP.cr) vira **"Hunt"**, com as chaves de grupo pelo título. As mensagens "Só X caçou {título}…" usam o título.
- **Bounty Points/h e os KPIs de task:** some o card ou a linha quando o filtro é "Sem task" ou quando não há nenhuma hunt com task no período.

## 5. Tier list
- **Só as hunts com task:** ela é das criaturas de task, e as hunts sem task ficam fora de `tl.by`.
- Nenhum aviso: a página já diz que é das tasks.

## 6. Calculadora
- Sem mudança na tela.
- O talismã que pré-preenche vem da última hunt **com task** ou do Task Board do personagem. Corrija `talOf` e baseOf, como na seção 1.

## 7. Guia
- O `gNumData` usa `instance.hunt`, então as hunts sem task com instância entram em "Quem caça aqui" e "Você".
- Isso é desejado: XP/h e lucro/h da instância não dependem da task.

## 8. Servidor (Program.cs)
- `SaveRequest.Bounty` vira opcional. Com Bounty presente, a validação é a de hoje; com null, o servidor pula a validação da task e o update do CharBounty.
- As hunts públicas e o Dashboard recebem `bounty: null`, e todo acesso no front passa a ser `h.bounty?.…`.
  - Use grep em `\.bounty\.` e troque por `huntTitle` ou pela chave de grupo onde for nome ou agrupamento.

## 9. Teclado e a11y
- O seg segue o padrão de radiogroup (setas). O foco fica no seg ao trocar de tipo.
- As pílulas "sem task" são texto, não ícone: o leitor de tela lê "Hunt em Cobra Bastion, sem task".

## Prioridades
- **P1:**
  1. modelo (bounty null) + servidor;
  2. seg na Nova hunt, os campos que somem e a validação;
  3. `huntTitle` + chave de grupo;
  4. trocar todo acesso `h.bounty.` por `?.`, para nenhuma tela quebrar com hunt sem task;
  5. talismã e baseOf pulando as hunts sem task;
  6. tier list só com task.
- **P2:**
  7. filtro "Tipo" no Histórico e no Dashboard;
  8. "Tasks por criatura" + a linha "+N";
  9. o filtro e a comparação "Hunt";
  10. o aviso de instância vazia.
- **P3:**
  11. a pílula "sem task" no gráfico (tooltip).
- **Aceite:**
  - logado, a 1366×768, redimensionando: salvar uma hunt de cada tipo do mesmo personagem;
  - Histórico, Dashboard, Tier list, Calculadora e Guia abrem sem exceção no console;
  - a hunt sem task não altera o talismã mostrado na Calculadora nem o pré-preenchido na próxima Nova hunt com task.

## Revisão da implementação (30/12): **APROVADO** (1 P2, 2 P3)
- Revisei lv-nova-free, lv-hist e lv2-dash-1280.
- **Cumpre:**
  - o seg no lugar do título, com o padrão vindo da última hunt;
  - no modo Sem task, a task e o talismã somem e fica a linha explicativa;
  - o talismã pula a hunt sem task (selo "Da hunt de 20/12") e o CharBounty não foi tocado;
  - `huntName` com killedMonsters;
  - os grupos nunca misturam os dois tipos;
  - a pílula "sem task";
  - os filtros Tipo e Hunt;
  - "Tarefas recomendadas" só com task e a linha "+N".
- **Desvio aceito: Abates de hunt sem task = o total do analyzer**, com title. Isso é dado real e é o que o jogador quer ver; "—" esconderia uma informação útil.

### P2
1. **Dashboard › Melhores hunts › aba "Pontos":** com Tipo = Sem task, ou sem nenhuma hunt com task no período, a aba "Pontos" tem que sumir, porque só ordenaria nulls. Se ela estiver ativa nesse momento, volte para "XP".

### P3
2. **Tipo no Histórico e no Dashboard:** troque o `<select>` por um seg "Todas | Task | Sem task". Com 3 opções curtas, o seg filtra com 1 clique, que foi o que a spec pediu.
3. **Cabeçalho "Abates" do Histórico:** use o title "Com task: abates da criatura da task. Sem task: todos os abates do analyzer", porque a coluna mistura as duas coisas na lista "Todas".

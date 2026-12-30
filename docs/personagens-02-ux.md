# Personagens 02: especificação de UX/UI

Diretor de UX, 28/12/2026. Este documento parte de `personagens-01-criativo.md`, que continua valendo onde não for contrariado aqui.
- Tokens, componentes e regras de cor seguem `expansao-02-ux.md`. Números curtos: `2,1kk` e `310k`.
- Não fiz mockup. Os componentes já existem no app (cards, `.seg`, combo de item, toast e tabela ordenável), e as medidas abaixo bastam.
- Fiz tudo sozinho, sem agentes auxiliares.

## 0. Mudanças no plano criativo

| # | Decisão | Por quê |
|---|---|---|
| B1 | A lista usa **cards** em todas as larguras, e não tabela. | São de 1 a 10 personagens, e esta tela é cadastro. A comparação fica no Dashboard. A mesma marcação serve em 1200 e em 375 px, sem rolagem lateral. |
| B2 | O **Excluir** fica **só no editor**. | A lista fica limpa, e o botão perigoso fica longe do clique comum. |
| B3 | Excluir **não pede confirmação**: apaga e mostra um toast com `Desfazer`, que é o padrão do app (hunts e presets). | Um padrão só. As hunts não são tocadas, então o Desfazer é completo. |
| B4 | No Knight, **Sword, Axe e Club aparecem como 3 campos**, e não como um seletor que alterna entre eles. | O seletor esconderia dois valores e criaria um modo na tela. Com 3 campos opcionais, nada fica escondido e o código fica menor. |
| B5 | Em "Comparar personagens", a ordem vem de **cabeçalhos ordenáveis**, e não do `Priorizar`. | O `Priorizar` de Recomendadas fica abaixo do bloco, e um controle que vem depois mudaria o que vem antes. O cabeçalho ordenável já existe no Histórico. |
| B6 | Sair do editor com alterações **descarta e mostra um toast com `Desfazer`**, que restaura o rascunho. | Nada se perde sem aviso, e não é preciso criar um diálogo novo. |
| B7 | A nav usa **rótulos curtos abaixo de 640 px** e desce para a 2ª linha abaixo de 960 px (seção 1). | Assim as 5 abas cabem nas duas larguras. |
| B8 | A confiança da média de classe vai na meta dos KPIs, com a mesma `.tag` das Recomendadas. | O pedido foi ver hunts, personagens e confiança juntos. |
| B9 | **Decisão do usuário:** não existe importação colada, porque o Rubinot não copia depot, stash nem inventário. O inventário se enche **sozinho a cada hunt salva** (seção 4). O card se chama **Inventário**. | O usuário quer "os itens do meu inventário" e já digita os itens no paperdoll a cada hunt. |

## 1. Nav com 5 abas

- **Abas:** `Nova hunt · Histórico · Dashboard · Loot Split · Personagens`.
- **Hashes:** `#personagens`, `#personagens/<id>` e `#personagens/novo`. Nos dois últimos, a aba Personagens continua ativa.

**Larguras:**
- **A partir de 960 px:** a nav fica numa linha só, como hoje. Ela ocupa uns 510 px e a marca uns 270 px.
- **De 640 a 959 px:** a nav desce para a 2ª linha. **O breakpoint do header passa de 639 para 959 px.** Os links continuam com `flex:1; height:44px`.
- **Abaixo de 640 px:** os rótulos ficam curtos. As 5 abas somam uns 320 px e cabem em 375 px sem rolagem.

| Inteiro | Curto (< 640 px) |
|---|---|
| Nova hunt | Hunt |
| Histórico | Histórico |
| Dashboard | Dashboard |
| Loot Split | Split |
| Personagens | Chars |

- **HTML:** `<a href="#personagens"><span class="l">Personagens</span><span class="s">Chars</span></a>`. O `.s` tem `display:none` fora do mobile, e o `.l` tem `display:none` no mobile.
- Não usar `aria-label`. O nome acessível tem que ser o texto visível.
- Os rótulos curtos foram escolhidos em vez de rolagem lateral porque, com rolagem, a última aba ficaria fora da tela sem nenhum sinal. "Chars" é gíria do jogo, como "kk".
- O alvo de toque fica com 44 px de altura e uns 64 px de largura.

## 2. Lista (`#personagens`)

**Cabeçalho** (`.page-h`, com `display:flex; align-items:center; gap:12px; margin-bottom:16px`):
- `h2` visível `Personagens` (20 px, peso 600);
- meta `3 personagens` (12 px, text-3);
- à direita, o `.primary` `Novo personagem`, que leva a `#personagens/novo`.

**Grid:** `.chars { display:grid; grid-template-columns:repeat(auto-fill,minmax(320px,1fr)); gap:16px }`. Abaixo de 640 px, 1 coluna.

**Card** (`.char`, no estilo do `.dcard`: raio de 12 px e padding de 20/24 px, ou 16 px no mobile):
1. O nome como link `a.char-n` para `#personagens/<id>` (16 px, peso 600, text-1, com sublinhado só no hover).
2. `Sorcerer · lvl 512 · Dimensian` (13 px, text-2). Campos vazios são omitidos. Sem vocação, aparece `Sem vocação`.
3. As skills da vocação, em 13 px text-2, por exemplo `ML 98 · Shield 40`.
   - Knight mostra só a arma de maior valor: `Sword 110 · Shield 105 · ML 12`.
   - Sem skills, aparece `Skills não preenchidas` em text-3.
4. Uma divisória (`border-top:1px solid var(--line); margin:16px 0 12px`).
5. Uma `dl` em grid de 3 colunas:
   - `Hunts`: `12 · 9h40`;
   - `Raw XP/h`: `3,2kk`, ponderado com a mesma conta do Dashboard;
   - `Última`: `27/12`.
   - O `dt` tem 12 px em text-3. O `dd` tem 14 px, peso 600, text-1 e `margin:0`.
   - Sem hunts, o grid inteiro dá lugar a `Nenhuma hunt ainda.` (text-3).
6. Ações em `.txt`:
   - `Ver hunts` leva a `#historico` filtrado pelo personagem e só aparece se houver hunts;
   - `Editar` abre o editor.

- **Ordem:** pela última hunt, da mais recente para a mais antiga. Quem não tem hunt fica no fim, por nome.
- **Carregando:** `Carregando personagens…`.
- **Erro:** `.banner` com `Não consegui carregar os personagens. Recarregue a página.`
- **Vazio:** `.empty` com `Nenhum personagem salvo. Crie um para escolher em Nova hunt.` e o `.primary` `Novo personagem`.

## 3. Editor (`#personagens/<id>` e `#personagens/novo`)

**Cabeçalho** (`.page-h`):
- à esquerda, o `.txt` `← Personagens`;
- o `h2` com o nome do personagem, ou `Novo personagem`;
- à direita, `.txt.danger` `Excluir personagem`, que não aparece em `novo`.

**Grid:** o `.grid 5fr 7fr`.
- **Esquerda:** card **Dados** e card **Skills**.
- **Direita:** card **Inventário**.
- Abaixo de 960 px, fica 1 coluna.

**Barra fixa (`.savebar`):**
- o `.primary` `Salvar personagem` (em `novo`, `Criar personagem`);
- o `<kbd>Ctrl</kbd>+<kbd>Enter</kbd>`, que só vale dentro do editor;
- o `#status`, que mostra `Alterações não salvas` (text-3) quando há mudança.

**Depois de salvar:**
- O usuário continua no editor.
- Em `novo`, a URL troca com `replaceState` para `#personagens/<id>`.
- Toast: `Thesas salvo.` ou `Thesas criado.`

**Sair com alterações (B6):**
- Toast: `Alterações em Thesas descartadas.`, com `Desfazer`. O `Desfazer` volta ao editor com o rascunho.
- Em `novo`: `Novo personagem descartado.`

**Id que não existe:** `.empty` com `Personagem não encontrado.` e o botão `Voltar para Personagens`.

### 3.1 Dados

Grid de 2 colunas, com 1 coluna abaixo de 640 px e gap de 12 px.

| Campo | Controle | Regras |
|---|---|---|
| `Nome` | input com maxlength 30 e `spellcheck=false`. Ocupa as 2 colunas. | Obrigatório. |
| `Mundo` | input com `list` (datalist dos mundos já usados). | O padrão é o mundo do último personagem criado. Hint: `O servidor é sempre Rubinot.` |
| `Level` | input number de 1 a 5000. | Opcional. |
| `Vocação` | `.seg` com Knight, Paladin, Sorcerer, Druid e Monk. Ocupa as 2 colunas. | No mobile, vira o grid de 2 colunas que já existe. |

**Erros:**
- Cada erro aparece num `.err` abaixo do campo, com `aria-invalid=true` e `aria-describedby`.
- Ao salvar com erro, o foco vai para o primeiro campo inválido.
- Textos:
  - `Digite o nome.`
  - `Já existe um Thesas em Dimensian.` (resposta 409)
  - `Level de 1 a 5.000.`

### 3.2 Skills

O card tem o `h2` `Skills` e um grid de 3 colunas (2 abaixo de 640 px). Cada skill é um input number de 0 a 999, opcional, com `placeholder="—"`.

| Vocação | Campos, nesta ordem |
|---|---|
| Knight | `Sword`, `Axe`, `Club`, `Shielding`, `Magic level` |
| Paladin | `Distance`, `Shielding`, `Magic level` |
| Sorcerer / Druid | `Magic level`, `Shielding` |
| Monk | `Fist`, `Magic level`, `Shielding` |

- **Abreviações**, usadas na lista e na comparação: `ML`, `Shield`, `Dist`, `Fist`, `Sword`, `Axe` e `Club`.
- **Hint fixo:** `Como aparece em Skills no cliente. O app não calcula nada com as skills.`
- **Hint do Knight:** `Preencha só a arma que você usa, ou mais de uma.`
- **Sem vocação escolhida:** no lugar dos campos aparece `Escolha a vocação para ver as skills.` (`.muted`).
- **Troca de vocação:**
  - Os campos que a nova vocação não usa somem da tela, mas os valores continuam no rascunho.
  - Se algum deles tiver valor, aparece o hint `Ao salvar, Distance some, porque Knight não usa.` (com mais de um: `Distance e Fist somem…`).
  - Voltar para a vocação anterior antes de salvar traz os valores de volta.
- **Erro:** `De 0 a 999.`

### 3.3 Inventário

**Cabeçalho:**
- `h2` `Inventário`;
- meta `38 itens · 12 de hunt`;
- logo abaixo, um `.hint` fixo: `Os itens que você usa nas hunts entram aqui sozinhos ao salvar a hunt.`

**Barra de ferramentas** (`.items-bar`, flex com quebra de linha e gap de 8 px):
1. O combo `Adicionar item`, o mesmo do paperdoll (com imagem, abre a partir de 2 letras). É a única forma manual de adicionar.
   - O item entra no topo com quantidade 1, local `Banco`, T0 (só se o item tiver tier) e sem a marca De hunt.
   - Se o item já estiver na lista no mesmo local, a quantidade sobe 1 e a linha pisca com `.flash`.
2. O `.btn` `Adicionar 14 itens das hunts antigas e dos presets`.
   - O número é a quantidade de itens das hunts e dos presets desse personagem que ainda não estão no inventário.
   - **O botão só aparece se esse número for maior que 0.** Na prática, ele aparece uma vez, para as hunts salvas antes desta etapa.
   - No mobile, o texto vira `Itens das hunts antigas (14)`.
   - Toast: `14 itens adicionados das suas hunts.`

**Filtro:**
- Um `.seg.sm` com `Todos | De hunt | Equipado | Banco`.
- Ao lado, uma busca: input com o rótulo oculto `Buscar item` e o placeholder `Buscar`.
- Os dois só aparecem quando há 8 itens ou mais.

**Linha** (`.own-row`):
- CSS: `display:grid; grid-template-columns:24px minmax(0,1fr) 72px 72px 112px auto 32px; gap:8px; align-items:center; min-height:44px; border-bottom:1px solid var(--line)`.
- Colunas, da esquerda para a direita:
  1. imagem do item, 24 px;
  2. nome, cortado com reticências se não couber. Abaixo do nome, em 12 px text-3:
     - `Não é de Sorcerer`, quando o `voc` do item não bate com a vocação do personagem (não é erro);
     - `Última hunt: 27/12`, quando o item entrou ou foi atualizado por uma hunt;
  3. quantidade: input number de 1 a 100000, com `aria-label="Quantidade de Hailstorm Rod"`;
  4. tier: `select` de `T0` a `T10`, só quando o item tem `upgradeClass` maior que 0;
  5. local: `select` com `Equipado` e `Banco`;
  6. `label.check` `De hunt`;
  7. `×`, com `aria-label="Remover Hailstorm Rod"`. Ao clicar, aparece o toast `Hailstorm Rod removido.` com `Desfazer`. A remoção só vale depois de salvar.
- **Abaixo de 640 px**, a linha vira duas:
  - 1ª linha: `24px 1fr 32px` (imagem, nome e ×);
  - 2ª linha: `72px 72px 1fr` (quantidade, tier e local), com o De hunt depois;
  - todos os controles com 44 px de altura.

**Ordem:** primeiro os Equipados, depois os De hunt, depois o resto. Dentro de cada grupo, por nome.

**Mensagens:**
- **Vazio:** `Nenhum item ainda. Eles entram sozinhos quando você salva uma hunt com este personagem, ou adicione um por um acima.`
- **Filtro vazio:** `Nenhum item com esse filtro.`
- **Erro de quantidade:** `De 1 a 100.000.`, com `aria-invalid` na linha. Ao salvar, o foco vai para ela.
- **Rodapé** (`.hint`): `Estes itens vão servir para a recomendação de set no futuro. Por enquanto, só ficam guardados.`

## 4. Nova hunt: seção "Personagem" e o inventário automático

A seção continua no topo da coluna direita, como `details.sec` com o summary `Personagem`.

**Linha 1** (grid `minmax(0,1fr) 120px`, gap de 12 px):
- **`Personagem`:** um `select`.
  - Opções: `Thesas · Sorcerer · 512`, na ordem da lista.
  - Depois, `Sem personagem`.
  - Depois, um separador desabilitado (`──────`) e `+ Novo personagem…`.
- **`Level`:** um input number.

**Linha 2** (`.hint`, só com personagem escolhido): `Sorcerer · Dimensian · ` seguido do `.txt` `Editar em Personagens`. Nome, vocação e mundo deixam de ser campos na Nova hunt.

**Escolha inicial:**
- o personagem da última hunt;
- se não houver hunts e houver só um personagem, ele;
- senão, `Sem personagem`.

**Abertura da seção:** ela abre já aberta só quando não há personagem escolhido. Com personagem, fica fechada e o `.sum` mostra `Thesas · Sorcerer · lvl 512`.

**Level:**
- Ele vem preenchido com o level salvo do personagem.
- Level maior: `Ao salvar, Thesas passa para o level 513.`
- Level menor: `Menor que o level salvo (512). Thesas não muda.`
- Fora da faixa: `.err` com `Level de 1 a 5.000.`

**Sem personagem:**
- A linha 1 ganha o `select` `Vocação` de hoje, que filtra itens e perks.
- Hint: `A hunt fica sem personagem. Crie um para não escolher a vocação toda vez.`
- Se não existir nenhum personagem salvo, o hint é: `Crie um personagem para não preencher vocação e mundo toda vez.`

**`+ Novo personagem…`:**
- Abre um painel `.cpick` logo abaixo, com `role="group"` e `aria-label="Novo personagem"`.
- **Campos:** `Nome` (obrigatório), `Vocação` (`select`), `Level` e `Mundo`. Grid de 2 colunas, 1 no mobile.
- **Botões:**
  - `.btn` `Criar personagem`, que não é `.primary` porque o primário desta tela é `Salvar hunt`;
  - `.txt` `Cancelar`.
- **Foco e teclas:**
  - ao abrir, o foco vai para Nome;
  - `Enter` cria o personagem e **não** salva a hunt;
  - `Ctrl+Enter` continua salvando a hunt.
- **Sucesso:** o painel fecha, o novo personagem fica selecionado e aparece o toast `Thesas criado. Skills ficam em Personagens.`
- **Cancelar ou Esc:** o select volta para a opção anterior.
- **Erros:** os mesmos da seção 3.1.

**Mudança de personagem:**
- A vocação dele passa a filtrar o paperdoll, no lugar do `#voc`.
- Se o editor de um slot estiver aberto, ele é redesenhado.
- Se o personagem escolhido for excluído, o select volta para `Sem personagem`.

### Inventário automático (decisão do usuário)

**O que acontece no servidor:** ao salvar uma hunt com um personagem escolhido, os itens do `gear` da hunt entram no inventário desse personagem. Isso acontece no mesmo lock que atualiza o level. As regras, comparando pelo nome sem diferenciar maiúsculas:
- **Item novo:**
  - entra com quantidade 1;
  - local `Equipado`;
  - `De hunt` marcado;
  - o tier usado na hunt.
- **Item que já existe:**
  - o tier passa a ser o da hunt, se a hunt tiver tier;
  - `De hunt` fica marcado;
  - a quantidade e o local não mudam.
- **Nada é duplicado** e nada é removido. Um item que deixou de ser usado continua no inventário.

**O que o usuário vê (só o necessário):**
- **No card Equipamento da Nova hunt:** com personagem escolhido, um `.hint` em text-3 abaixo do paperdoll diz `Os itens usados entram no inventário de Thesas.` Sem personagem, o hint não aparece.
- **No toast depois de salvar:** uma frase a mais, **só quando algo mudou**, por exemplo:
  - `Inventário de Thesas: 2 itens novos.`
  - `Inventário de Thesas: 1 tier atualizado.`
  - `Inventário de Thesas: 2 itens novos, 1 tier atualizado.`

  Se nada mudou, o toast fica como hoje. O servidor devolve `{ inventoryAdded, inventoryUpdated }` na resposta do POST.
- **Sem banner nem confirmação.** O comportamento é previsível e reversível: basta remover o item no inventário.

## 5. Excluir com Desfazer

- O clique em `Excluir personagem` faz o DELETE, leva a `#personagens` e mostra um toast com `Desfazer`:
  - com hunts: `Thesas excluído. As 12 hunts dele continuam no Histórico.`;
  - sem hunts: `Thesas excluído.`
- O `Desfazer` faz um PUT com o mesmo id, que traz de volta o personagem, as skills e o inventário. Aparece o toast `Thesas restaurado.`, e o card pisca com `.flash`.
- Se der erro, aparece o `netMsg` de sempre.
- As hunts de um personagem excluído:
  - mostram o nome do snapshot;
  - nos filtros do Histórico e do Dashboard, aparecem como `Thesas (excluído)`.

## 6. Dashboard

### Filtros

Na ordem `Personagem`, `Vocação` e `Período`, cada um em um `.field` de 180 px.
- **`Vocação`:** um `select` com `Todas` e as vocações que aparecem no snapshot das hunts. Só aparece se houver 2 vocações ou mais.
- **Com uma vocação escolhida:**
  - o filtro Personagem lista só os personagens dessa vocação;
  - se o personagem já escolhido for de outra vocação, ele volta para `Todos`. A meta anuncia a mudança pelo `aria-live`.

### Meta acima dos KPIs

O elemento é um `p.dash-meta`: 13 px, text-2, `margin:0 0 12px; display:flex; flex-wrap:wrap; gap:4px 8px; align-items:center`, com `aria-live="polite"`.

**Textos:**
- **Classe ou todos os personagens:** `Sorcerer · 18 hunts · 3 personagens · lvl 480–760 · últimos 30 dias`.
- **Um personagem:** `Thesas · Sorcerer · 12 hunts · lvl 500–512 · últimos 30 dias`.
- **Confiança:** no fim da meta vem a `.tag` de confiança (`Alta`, `Média` ou `Baixa`), calculada pelas regras das Recomendadas aplicadas a todo o conjunto.
- **Sem vocação no filtro:** a meta começa direto por `18 hunts`.
- **Singular:** `1 hunt` e `1 personagem`.
- **Level único:** se todas as hunts tiverem o mesmo level, aparece `lvl 512` em vez da faixa.
- **Hint:** com uma vocação escolhida, Personagem em `Todos` e só 1 personagem no conjunto, aparece abaixo da meta o `.hint` `Só 1 personagem: esta é a média dele, não da classe.`

Os KPIs não mudam.

### Comparar personagens

**Posição:**
- Um `.dcard` de largura total, entre a `.dash-row` e as Recomendadas.
- **Só é desenhado com 2 personagens ou mais no conjunto.** Com menos, não aparece, nem como estado vazio.

**Cabeçalho (`.dhead`):**
- o `h2` `Comparar personagens`;
- a meta `Sorcerer · últimos 30 dias`, ou `Todas as vocações · …`;
- à direita, o campo `Criatura`:
  - um `select` de 32 px, com o rótulo visível em 12 px na mesma linha;
  - as opções são `Todas` e as criaturas do conjunto, das mais caçadas para as menos.

**Tabela:** usa os cabeçalhos ordenáveis do Histórico. O padrão é Raw XP/h, do maior para o menor.

| Coluna | Conteúdo |
|---|---|
| Personagem | Um `button.txt` com o nome, em text-1 e peso 600. O clique filtra o Dashboard por ele. Na 2ª linha, em 12 px text-3: `Sorcerer · lvl 512`, o level da última hunt dele no conjunto. |
| Hunts | `6 · 4h20` |
| Raw XP/h | Média ponderada. |
| Balance/h | Valor negativo com `.neg`. |
| Pontos/h | `—` quando falta dado. |
| Confiança | `.tag` |

- A coluna que está ordenando ganha a `.mbar`.
- As linhas têm 60 px.
- Abaixo de 640 px, a tabela fica dentro de `.scroll`, com a coluna Personagem sticky.
- Se só um personagem caçou a criatura escolhida: `Só Thesas caçou Lion Hydra no período.` (`.muted`).
- Rodapé: `Level, party e instância mudam o resultado.`

**Recomendadas:** a 2ª linha da criatura passa a ser `3 hunts · 2 personagens · 2h10 · lvl 480–620 · última 27/12`.

**Histórico:**
- O filtro Personagem passa a usar o `characterId`.
- As hunts sem id aparecem pelo nome do snapshot.
- Os personagens excluídos aparecem como `(excluído)`.

## 7. Microcopy

**Navegação:** `Ver hunts` aplica o filtro, e o `Limpar filtros` que já existe aparece.

**Toasts:**
- `Thesas salvo.`
- `Thesas criado.`
- `Thesas excluído…` e `Thesas restaurado.`
- `14 itens adicionados das suas hunts.`
- `Hailstorm Rod removido.`
- `Alterações em Thesas descartadas.`
- a frase do inventário da seção 4.

**Salvar hunt com um personagem que não existe mais:**
- o `#status` mostra `Personagem não encontrado. Recarregue a página.`
- o `select` de personagem fica com `aria-invalid`.

**Títulos da aba do navegador:**
- lista: `Personagens · Bounty Task Rubinot`;
- editor: `Thesas · Bounty Task Rubinot`.

## 8. Testes de UX (com `hunts.json` vazio)

1. Criar um personagem pelo `+ Novo…` da Nova hunt. Ele deve ficar selecionado.
2. Salvar uma hunt com 3 itens no paperdoll:
   - o toast deve mostrar `Inventário de Thesas: 3 itens novos.`;
   - os 3 itens devem estar no inventário como Equipado e De hunt.
3. Salvar de novo com um desses itens num tier maior:
   - o toast deve mostrar `1 tier atualizado`;
   - nada deve ficar duplicado.
4. Criar um Knight com Sword e Club preenchidos e trocar para Paladin. Deve aparecer o hint das skills que somem. Ao voltar para Knight, os valores devem voltar.
5. Excluir o personagem e usar o Desfazer. O card e o inventário devem voltar.
6. Em 375 px, passar pelas 5 abas. Não pode haver rolagem lateral, e os rótulos devem estar curtos.
7. Editar um personagem, ir para outra aba e usar o Desfazer do toast. O rascunho deve voltar.

## Revisão da implementação

**APROVADO.** Não há P1. Revisei em 375 px e em 1024 px, com os dados de teste, sem salvar nada.

O que conferi:
- **Lista de cards:** ok.
- **Editor:**
  - vocação no `.seg`;
  - skills por vocação;
  - inventário com tier só quando o item tem, "Não é de Sorcerer" e "Última hunt".
- **Nova hunt:**
  - opções do select, inclusive o separador desabilitado;
  - hint do inventário.
- **Dashboard:**
  - meta com a `.tag` de confiança;
  - Comparar personagens, que só aparece com 2 ou mais personagens;
  - "N personagens" em Recomendadas.
- **Largura:** nenhuma rolagem lateral em 375 nem em 1024 px.

Concordo com os dois desvios:
- **(a)** O nome quebra em até 2 linhas. A linha mais alta ficou com 58 px, e ninguém perde o nome.
- **(b)** O aviso "Não é de Sorcerer" na Hailstorm Rod está certo.

**Talismã por personagem:** o comportamento está certo, inclusive porque não reage ao sync do editor. Falta só um sinal visual, que vai no P3-3.

**P2**
1. **Botão × da linha do inventário.** Abaixo de 640 px ele está com 32×32. A spec pede 44 px de toque no mobile. Correção: `.own-row .x { width:44px; height:44px }` só abaixo de 640 px.
2. **Subtítulo do header.** Continua fixo em `Dimensian · Rubinot`. Já era o P2-4 da revisão da expansão 02, e agora fica pior, porque há personagens de verdade. Correção: usar `Nome · Rubinot` do personagem selecionado em Nova hunt, ou só `Rubinot`.

**P3**
3. **Sinal da troca do talismã.** Quando a troca de personagem muda algum valor do talismã, a seção costuma estar fechada e a troca passa sem ser vista.
   - Pôr `.flash` no `summary` da seção Talismã.
   - Pôr um `title` no `.sum`: `Da última hunt de Srjair`.
   - Sem toast, porque seria barulho.
4. **Select do personagem em telas estreitas.** Abaixo de 640 px, a coluna do Level tem 120 px e corta o texto do select. Correção: `grid-template-columns:minmax(0,1fr) 96px`.

## Revisão: editar hunt e Raw XP/h sem a recompensa (28/12)

**Interface aprovada, mas há 2 P1 no backend.**

O que testei:
- Abri a edição da hunt real e cancelei.
- A barra de edição aparece, com o foco em "Cancelar edição".
- O formulário vem preenchido: Bluebeak, XP 675.000 marcada como "já no analyzer", Thesas 397.
- O botão muda para "Salvar alterações".
- Cancelar volta ao Histórico com o toast certo.
- A célula do Histórico mostra 2.871.286 e o title certo.

**P1. Editar uma hunt antiga reescreve dados mais novos.** Os dois problemas estão em `SaveHunt` e `MergeGear`, no Program.cs.
1. **O retrato do personagem.** Hoje, na edição, o retrato salvo na hunt é refeito com o personagem de agora (`new Character(level, pc.Vocation, pc.Name, pc.World, pc.Skills)`). As skills, o mundo e a vocação do dia em que a hunt foi feita se perdem.
   - **Correção:** se a hunt editada já era do mesmo `CharacterId`, manter o retrato antigo e trocar só o level: `snap = all[at].Character with { Level = level }`.
2. **O inventário.** `MergeGear` sempre grava o tier e o `LastHunt` da hunt que está sendo salva. Editar uma hunt antiga volta o tier do item para o antigo (por exemplo, de T3 para T1) e põe uma data de "Última hunt" mais velha.
   - **Correção:** atualizar o tier e o `LastHunt` só quando `when >= it.LastHunt` (ou quando `LastHunt` for nulo). Itens novos continuam entrando.
   - Pôr um caso no selftest: mesclar uma hunt mais antiga não pode baixar o tier.

**P2**

3. **Explicação visível no detalhe da hunt (dúvida a).** O `title` não funciona no toque nem no teclado.
   - A célula pode ficar como está, porque o número ajustado é o número certo para comparar hunts.
   - No bloco "Resultado" do detalhe, acrescentar a linha `Raw XP/h: 2.871.286 (sem os 675.000 da recompensa; com ela 4.185.919)`.
4. **A caixa da recompensa precisa dizer que tem efeito.** Hoje marcar a caixa já desconta a XP. O hint passa a ser: `Marque se você coletou a recompensa antes de copiar o analyzer. O Raw XP/h desconta essa XP.`
5. **Recompensa maior que o Raw XP Gain.** Hoje o `Math.max(0)` transforma isso em Raw XP/h 0 sem avisar ninguém.
   - **Correção:** nesse caso, não descontar.
   - No resumo, mostrar o `.hint.warn` `A XP da recompensa é maior que o Raw XP Gain. Confira o valor ou desmarque a caixa.`

**Dúvida (b):** manter "Ver no histórico". A edição é uma ação deliberada, com botão próprio e cancelar. Se a hunt saiu errada, basta editar de novo. O toast só tem uma ação, e "Ver no histórico" é a que confirma o resultado.

**P3**

6. Durante a edição, o título da página fica `Editar hunt · Bounty Task Rubinot`.

### Lápis + menu ⋯ no card do personagem (29/12): **APROVADO**
- Lápis e ⋯ de 32×32 no canto, menu WAI-ARIA com itens Editar aparência / Nova hunt com X / Excluir personagem: aprovado.
- `--danger` no "Excluir personagem": aprovado. É uma ação destrutiva, não um dado, e é o mesmo tratamento do editor.
- "Nova hunt com X" com uma hunt colada e não salva (fora da edição): troca o personagem e mantém o analyzer, a criatura e a recompensa (regra (a) do novahunt-02-ux.md). Só o modo edição bloqueia.

### Charms do personagem (editor `#perfil/<id>`) (29/12): **APROVADO COM AJUSTES**
- **(a) Lugar:** coluna **direita, abaixo do Inventário**, sem `<details>`. A direita hoje é curta (o Inventário costuma ter poucas linhas), então as colunas ficam equilibradas. Esconder em `<details>` tiraria de vista justamente o que a recomendação vai usar.
  - Dentro do card: 2 colunas de linhas.
  - Major e Minor como subtítulos `Major · 5 de 15` / `Minor · 3 de 10` (12/600 maiúsculos, o padrão das seções).
  - Ordem do `charms.json` (a do jogo).
- **(b) Seg** `— · 1 · 2 · 3` (`.seg sm`): 1 clique, com o valor à vista. Um select esconderia o estado e custaria 2 cliques.
  - Cada linha é um radiogroup com 1 parada de Tab e as setas trocam o nível.
  - O "—" tem `aria-label="Não tem"`.
  - A linha mede 36 px: ícone 24 (1×, `pixelated`) + nome (com o efeito no `title`) + seg alinhado à direita.
  - O nome fica em `--text-3` quando a opção é "—".
- **(c) Ícones no card da lista:** sim, até 6, ordenados por nível (3 → 1) e depois na ordem do jogo, mais `+N`.
  - O nível vai num **selo** de 10 px no canto inferior direito do ícone (fundo `--bg`, texto `--text-1`), não em sobrescrito, que ficaria ilegível a 20 px.
  - O `title` traz `Zap 3, Low Blow 2…`.
  - Sem nenhum charm: `Charms não preenchidos`.
- **Meta do card:** `8 de 25 · atualizado em 29/12`, com a data gravada pelo servidor só quando os charms mudam. Quando nunca foram preenchidos: `nenhum preenchido`.
- **Hint:** está aprovado como escrito. Ele fica abaixo do título, antes das linhas, para ser lido antes de preencher.
- **Sem cores bronze, prata ou ouro:** de acordo. O vermelho fica só no item escolhido do seg.
- **Salvar:** junto com "Salvar personagem", entrando no rascunho e no aviso "Alterações não salvas", como proposto.
- **Teste:** a 1280, o card cabe na coluna direita sem rolagem horizontal, e o seg não quebra linha em nenhum nome (o mais longo é `Overpower`/`Overflux`). Com o teclado, Tab percorre as 25 linhas, uma parada por linha.

### Charms do personagem, implementação (29/12): **APROVADO** (1 P2 de dado)
- A tela, o teclado, o selo de nível, a meta e as regras do servidor (CharmsAt só muda quando os charms mudam) estão como pedido.
- **P2 (dado):** o `charms.json` tem 14 Major e 11 Minor, mas a contagem confirmada na wiki do Rubinot é 15/10. Um charm está com o tipo errado no arquivo. Conferir na wiki.rubinot.com (fonte primária) qual é (candidatos a checar: Fatal Hold, Cripple) e corrigir o `type`. A UI não muda: os subtítulos já seguem o arquivo.

**Resolução do P2 (29/12/2026):** não há erro no `charms.json`. A TibiaWiki BR (página Charms, revisão de 23/01/2026) lista **14 Major** (Carnage, Curse, Divine Wrath, Dodge, Enflame, Freeze, Low Blow, Overflux, Overpower, Parry, Poison, Savage Blow, Wound, Zap) e **11 Minor** (Adrenaline Burst, Bless, Cleanse, Cripple, Fatal Hold, Gut, Numb, Scavenge, Vampiric Embrace, Void Inversion, Void's Call). O "15/10" veio de um erro na spec, não de uma fonte; a wiki do Rubinot não tem página com a lista de charms. Os subtítulos "· N de 14" e "· N de 11" estão corretos.

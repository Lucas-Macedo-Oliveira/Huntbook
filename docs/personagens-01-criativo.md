# Personagens 01: plano criativo (aba Personagens, banco, comparação, donos)

Escrito pelo agente criativo em 28/12/2026. Este plano parte de `proxima-etapa-personagens.md` e `expansao-02-ux.md`, e diz **o que** cada tela tem. O visual fica com o Diretor de UX.

Regras que continuam valendo:
- Skills, level e itens ficam **como o usuário digitou**.
- Nenhuma fórmula do Tibia: não há conta de skill nem de dano.
- O vermelho segue a regra da expansão 02.

## 1. Mapa

As abas ficam nesta ordem: **Nova hunt · Histórico · Dashboard · Loot Split · Personagens**.
- Personagens fica por último porque é uma tela de cadastro. Ela é usada no começo e quando o personagem upa ou muda o set. O resto do tempo, o personagem é escolhido em Nova hunt.
- O hash é `#personagens`. O editor de um personagem abre em `#personagens/<id>`, então Voltar funciona e o editor pode receber um link direto. Um personagem novo abre em `#personagens/novo`.
- **Atenção UX:** com 5 abas, a largura de 375px fica apertada ("Personagens" tem 11 letras). A `.nav` já tem `overflow-x:auto`. O diretor decide se encurta algum nome ou se aceita a rolagem.

## 2. Tela Personagens (`#personagens`)

**Objetivo:** cadastrar os personagens e ver o resumo de cada um.

**Lista:** uma tabela com uma linha por personagem.

| Coluna | Conteúdo |
|---|---|
| Personagem | Nome em text-1. Na 2ª linha: `Sorcerer · lvl 512 · Dimensian` |
| Skills | `ML 98 · Shield 40`. Só as skills da vocação, na ordem da seção 3 |
| Hunts | `12 hunts · 9h40` |
| Raw XP/h | média ponderada de todas as hunts dele, com a mesma conta do Dashboard |
| Última hunt | `27/12` |
| Ações | `Ver hunts` (vai para `#historico` filtrado por ele), `Editar` e `Excluir` |

- No topo fica o botão `.primary` **`Novo personagem`**.
- **Ordem da lista:** pela última hunt, da mais recente para a mais antiga. Personagens sem hunt vão para o fim, em ordem de nome.
- **Lista vazia:** `Nenhum personagem salvo. Crie um para escolher em Nova hunt.` e o botão `Novo personagem`.

O pedido "essas são as tasks que o Thesas fez" é resolvido assim: o `Ver hunts` leva ao Histórico já filtrado, e o Dashboard ganha o bloco "Comparar personagens" (seção 6).

## 3. Editor de personagem (`#personagens/<id>`)

O editor é uma tela com 3 blocos. Ele salva com o botão `Salvar personagem` (`.primary`) e com `Ctrl+Enter`.

**3.1 Dados**
- **Nome:** obrigatório, até 30 caracteres. Não pode repetir no mesmo mundo, sem diferenciar maiúsculas.
- **Mundo:** um `<input>` com datalist dos mundos já usados. O padrão é o do último personagem criado. O servidor é sempre Rubinot, então não vira campo.
- **Level:** de 1 a 5.000.
- **Vocação:** um `.seg` com Knight, Paladin, Sorcerer, Druid e Monk.
- **Promoção (Master Sorcerer etc.): não vale guardar.** Quem fala "Master Sorcerer" quer dizer a vocação Sorcerer. Nenhum cálculo do app depende da promoção, e um campo a mais só serviria para dividir a média por classe em grupos menores. A tela mostra só a vocação.

**3.2 Skills** (só as que a vocação usa)

| Vocação | Campos, nesta ordem |
|---|---|
| Knight | `Skill de arma` (seg Sword \| Axe \| Club) com o valor, Shielding e Magic level |
| Paladin | Distance, Shielding e Magic level |
| Sorcerer / Druid | Magic level e Shielding |
| Monk | Fist, Magic level e Shielding |

- **Knight:** o seg escolhe qual valor está sendo editado. Se ele usa mais de uma arma, pode preencher as três, uma de cada vez. A lista mostra só a de maior valor.
- **Os campos são opcionais**, com inteiros de 0 a 999. É só uma checagem de sanidade, porque o Rubinot pode ter valores diferentes.
- **Trocar a vocação** esconde as skills que a nova vocação não usa. Ao salvar, essas skills são removidas, e o hint avisa antes: `Ao salvar, Distance some, porque Knight não usa.`
- O hint fixo diz: `Como aparece no Skills do cliente. O app não calcula nada com as skills.`

**3.3 Itens** (ver a seção 5)

**Excluir:**
- O texto de confirmação, no padrão do app: `Excluir Thesas? As 12 hunts dele continuam no Histórico com o nome, level e vocação salvos nelas.`
- Depois de excluir, aparece um toast com `Desfazer`, que usa o `PUT` restaurando o personagem com o mesmo `id`.
- **As hunts não são apagadas nem alteradas.** Elas mantêm o `characterId`, que fica apontando para um personagem que não existe mais. As telas, nesse caso, usam o snapshot da hunt (seção 7). Por isso o Desfazer é só recriar o personagem, sem mexer em nenhuma hunt.

**Renomear:** o nome novo aparece em todo lugar, inclusive nas hunts antigas, porque elas são agrupadas pelo `characterId`. O snapshot da hunt guarda o nome antigo, e ele só aparece no detalhe da hunt.

## 4. Preset em Nova hunt

A seção "Personagem" do formulário muda:
- **Personagem:** um `<select>` com os personagens salvos, em que cada opção diz `Thesas · Sorcerer · 512`. Abaixo vêm a opção `Sem personagem` e a opção `+ Novo personagem…`.
  - `+ Novo personagem…` abre, dentro da própria seção, um mini formulário com nome, vocação, level e mundo. As skills e os itens ficam para depois.
  - O personagem é salvo na hora e fica selecionado.
- **Personagem já selecionado ao abrir a tela:** o da última hunt. Se não houver hunt, e houver um personagem só, é ele.
- Ao escolher um personagem:
  - Nome, vocação e mundo aparecem só para leitura na linha do resumo da seção, com o link `Editar em Personagens`. Eles deixam de ser campos.
  - O **Level** continua sendo campo e vem preenchido com o level do personagem.
  - A vocação do personagem passa a filtrar os itens e os perks do paperdoll, no lugar do `#voc` atual.
- **Upou:** se o level digitado for maior que o do personagem, aparece o hint `Ao salvar, Thesas passa para o level 513.` Ao salvar a hunt, o servidor atualiza o level do personagem no mesmo lock. Se o level digitado for menor (morte, hunt antiga), o personagem não muda.
- **Sem personagem:** a hunt é salva com `character` só com o level, como hoje quando nada é preenchido. Isso não bloqueia o salvamento.
- **O resumo da seção** (`.sum`) mostra `Thesas · Sorcerer · lvl 512`.

## 5. Itens e banco do personagem

### Básico, nesta etapa
- **Uma lista por personagem.** Cada linha tem:
  - o item, num combo do `itens.json` com a imagem, que é o mesmo do paperdoll;
  - a quantidade;
  - o tier, de 0 a 10, só para itens com `upgradeClass` maior que 0 no `itens-info.json`;
  - o **local**: `Equipado` ou `Banco`. "Banco" aqui quer dizer depot, stash e mochila. Não vale separar mais que isso agora;
  - a marca **`De hunt`**, uma caixa. Ela indica os itens que o usuário considera usar em hunt. O resto (itens de troca, de quest) fica sem marca.
- **`Adicionar os itens das hunts e dos presets`**, um botão:
  - Junta todos os `gear[].name` das hunts desse personagem e dos presets que ele usou (pelo `presetName` das hunts).
  - Os itens entram com quantidade 1, o maior tier visto e a marca De hunt.
  - Os que já estão na lista não se repetem.
  - O resultado aparece no toast: `14 itens adicionados das suas hunts.`
  - É a forma mais barata de encher o banco, com dados que o usuário já digitou.
- **Colar uma lista:** uma textarea que aceita uma linha por item, no formato `3x Item` ou só `Item`. É o mesmo formato do "Looted Items" do analyzer.
  - Nomes que não estão no `itens.json` entram mesmo assim, com o aviso `Não reconheci 2 itens: X, Y. Ficaram como você escreveu.` Isso cobre os itens próprios do Rubinot.
  - **Pergunta para o usuário:** o cliente do Rubinot copia o depot, o stash ou o inventário do Cyclopedia como texto? O cliente oficial não tem esse botão, até onde eu sei, e não confirmei. Se o Rubinot tiver, o parser segue o formato real dele, como foi feito no Party Hunt Analyzer.
- **Filtro da lista:** `Todos | De hunt | Equipado`, mais uma busca por nome.
- **Itens de outra vocação** (pelo `voc` do `itens-info.json`) aparecem com o hint `Não é de Sorcerer`. Não é erro: o usuário pode guardar para vender.
- **Vazio:** `Nenhum item. Adicione um por um, cole uma lista ou puxe dos itens das suas hunts.`

### P2, ainda nesta etapa se sobrar tempo
- **`Nunca usados em hunt (N)`:** um filtro que mostra os itens marcados como De hunt que não aparecem em nenhum `gear` das hunts do personagem. É só comparar dois conjuntos de nomes.
- **Presets por personagem:** o `Preset` ganha um `characterId` opcional. Em Nova hunt, os presets do personagem escolhido aparecem primeiro, e os outros ficam num `<optgroup>` "Outros".

### Depois (é o terreno que está sendo preparado agora)
- **Desempenho por set:** agrupar as hunts pelo `presetName` ou pelo conjunto de itens do `gear`, e mostrar Raw XP/h e Balance/h com a confiança, usando as mesmas regras de Recomendadas. Os dados já existem em cada hunt.
- **Recomendação por IA:** o usuário escolhe a hunt ou a criatura, e a IA monta o melhor set **entre os itens do banco** marcados como De hunt. Para isso ainda faltam dados que o app não tem:
  1. atributos dos itens (armor, proteções por elemento, elemento da arma). Hoje o `itens-info.json` só tem `voc`, `imbueSlots` e `upgradeClass`;
  2. fraquezas e elementos das criaturas. O `criaturas.json` hoje só tem nomes, e tem lixo de parse, como a chave `"| hp = ?"`;
  3. esses valores viriam da TibiaWiki, que é do Tibia. Pelo FATOS-RUBINOT, o histórico do próprio usuário por set deve pesar mais que esses números.
- **Proficiency por arma do personagem:** hoje ela é guardada por hunt, no `gear`. Pode passar para o item do banco depois.

## 6. Dashboard por personagem e por classe

**Filtros:** Personagem, **Vocação** (novo) e Período.
- O personagem continua vindo o da última hunt, e o Período continua em 30 dias.
- **Vocação:** um `<select>` com `Todas` e as vocações que existem nas hunts. Ao escolher uma vocação com Personagem em `Todos`, você tem a **visão da classe**.
  - Se o personagem escolhido não for dessa vocação, o filtro Personagem volta para `Todos`, para nunca ficar uma combinação vazia sem explicação.
  - O filtro só aparece se houver mais de uma vocação nas hunts, a mesma regra que os outros filtros já seguem.
- **A vocação da hunt é a do snapshot** do dia (`character.vocation`), não a vocação atual do personagem.

**Média por classe:** não há bloco novo. Os 4 KPIs já são médias do conjunto filtrado. Muda só a linha `.s` e uma meta acima dos cards:
- A meta acima dos KPIs: `Sorcerer · 18 hunts · 3 personagens · lvl 480–760 · últimos 30 dias`.
- **Sempre aparecem o número de hunts e o número de personagens.**
- Se entrar só 1 personagem na visão de classe, aparece o hint `Só 1 personagem: esta é a média dele, não da classe.`
- A faixa de level aparece sempre. Uma média de lvl 300 com lvl 800 engana, e mostrar a faixa já resolve o básico. Um filtro de faixa de level fica para depois.

**Recomendadas** (mantém o período Tudo, como na expansão 02):
- Respeita o filtro Vocação, e também o Personagem quando há um escolhido.
- A 2ª linha da célula Criatura ganha a contagem de personagens: `3 hunts · 2 personagens · 2h10 · lvl 480–620 · última 27/12`. Com 1 personagem, aparece `1 personagem`.
- A **confiança** continua com as mesmas regras (Baixa, Média e Alta, por hunts e horas). A contagem de personagens não muda a etiqueta, mas fica sempre visível ao lado dela.

**Bloco novo "Comparar personagens"**, entre Melhores hunts e Recomendadas:
- Aparece só quando o filtro atual tem **2 ou mais personagens** (Personagem em `Todos`). Caso contrário, nem é desenhado.
- **Cabeçalho:** `Comparar personagens`, com a meta `Sorcerer · últimos 30 dias`. À direita fica um `<select>` **Criatura** com `Todas` e as criaturas do conjunto. É ele que responde "Thesas e Srjair na mesma task: quem rende mais?".
- **Tabela**, com uma linha por personagem, lado a lado:

| Coluna | Conteúdo |
|---|---|
| Personagem | O nome. Na 2ª linha: `Sorcerer · lvl 512` (o level da última hunt dele no conjunto) |
| Hunts | `6 · 4h20` |
| Raw XP/h | ponderado |
| Balance/h | ponderado |
| Pontos/h | a mesma regra da seção 5.0 da expansão 02, com `—` quando falta dado |
| Confiança | a mesma etiqueta de Recomendadas, calculada pelas hunts e horas desse personagem |

- A ordem segue o `Priorizar` de Recomendadas (XP \| Lucro \| Pontos), para não criar um segundo seletor.
- **Clicar no nome** troca o filtro Personagem para ele.
- O rodapé diz: `Level, party e instância mudam o resultado.`

**Histórico:** o filtro Personagem passa a usar o `characterId`. Hunts sem id continuam aparecendo pelo nome do snapshot. A coluna Data mostra o nome atual do personagem no `title`.

## 7. Modelo de dados

```
Character  { Id: Guid, OwnerId: string, Name, World?, Level?, Vocation?,
             Skills?: Dictionary<string,int>,    // magic, shielding, distance, sword, axe, club, fist
             Items?: List<OwnedItem>, CreatedAt, UpdatedAt }
OwnedItem  { Name, Count = 1, Tier?, Place: "equipado"|"banco", Hunt: bool }
Hunt       + CharacterId?: Guid, OwnerId?: string
Hunt.Character (o snapshot que já existe) + Skills?: Dictionary<string,int>
Preset     + CharacterId?: Guid     (P2)
```

- **As skills ficam num dicionário**, e não em colunas. Cada vocação usa um subconjunto, e assim uma vocação nova não muda o schema. O servidor só aceita as chaves da vocação e com valores de 0 a 999.
- **OwnedItem não guarda o slot nem a vocação.** Os dois são derivados do nome pelos arquivos `itens-slots.json` e `itens-info.json`, que já existem. Imbuements e perks também não entram, porque mudam a cada hunt e já ficam no `gear` dela.
- **O snapshot da hunt continua.** Hoje `character {name, level, vocation, world}` é copiado na hora de salvar. Ele passa a incluir as `skills` do dia. Com isso, o histórico de level e de skills sai de graça das hunts, e um gráfico de evolução pode vir depois.
- **Dono:**
  - `OwnerId = "local"` em tudo o que for criado agora. O servidor preenche esse valor, e o front nunca envia.
  - Quando o login chegar, o primeiro usuário assume os registros `"local"`, numa troca de `OwnerId` só.
  - Os filtros já trabalham com o `characterId`, então "meus personagens" vai ser só o filtro `ownerId == eu`.
- **Visibilidade (só a ideia, não implementar e não criar o campo agora):**
  - Com o login, o `Character` ganha `Visibility: "privado" | "público"`, com padrão privado.
  - As hunts herdam a visibilidade do personagem.
  - "Público" alimenta as médias de classe de outros usuários. A primeira opção é mostrar só agregados, sem o texto do analyzer, o gear nem o nome.
  - Criar o campo agora seria ter um dado sem tela e sem efeito.
- **O JSON continua bastando.** É 1 usuário, as hunts são dezenas ou centenas, e já existem `lock` e gravação atômica.
  - Os personagens ficam num **arquivo próprio**, `data/characters.json`. Uma coleção por arquivo vira uma tabela por coleção quando migrar.
  - **SQL (SQLite) entra junto com o login**, quando houver vários donos escrevendo ao mesmo tempo e consultas "públicas" atravessando os donos. As chaves `Id`, `OwnerId` e `CharacterId` já mapeiam um para um para tabelas e FKs.

## 8. API

| Método | Rota | O que faz |
|---|---|---|
| GET | `/api/characters` | Lista os personagens do dono `"local"`, ordenados por nome |
| POST | `/api/characters` | Cria. O servidor gera `Id`, `OwnerId`, `CreatedAt` e `UpdatedAt`, e devolve o personagem |
| PUT | `/api/characters/{id}` | Edita, com itens e skills inteiros, e também serve para restaurar no Desfazer. Mantém o `CreatedAt` e atualiza o `UpdatedAt` |
| DELETE | `/api/characters/{id}` | Apaga só o personagem. As hunts ficam como estão |

- **Validação no servidor**, nos moldes do `CleanGear`:
  - nome: de 1 a 30 caracteres e único por dono e mundo;
  - level: de 1 a 5.000;
  - vocação: uma da lista;
  - skills: só as chaves da vocação, com valores de 0 a 999;
  - itens: nome não vazio, quantidade de 1 a 100.000, tier de 0 a 10 e local `equipado` ou `banco`;
  - no máximo 2.000 itens.
- **`POST /api/hunts`:** o `SaveRequest` ganha `CharacterId?`.
  - Se ele vier, o servidor monta o snapshot com os dados do personagem: nome, mundo, vocação, skills e o level do formulário.
  - Se esse level for maior que o do personagem, atualiza o personagem no mesmo `lock`.
  - Grava o `OwnerId = "local"`.
  - Um `CharacterId` inexistente devolve 400 `Personagem não encontrado. Recarregue a página.`
- A importação de itens colados é feita no front, como o Loot Split, e salva pelo `PUT`. Não precisa de endpoint novo.

## 9. Migração das hunts antigas

Ela roda **uma vez, no start do servidor, quando `data/characters.json` não existe.**
1. Faz um backup: `hunts.json` é copiado para `hunts.antes-personagens.json`.
2. Agrupa as hunts que têm `character.name` por nome + mundo, sem diferenciar maiúsculas e ignorando espaços nas pontas.
3. Cria um `Character` por grupo:
   - com o level e a vocação da hunt mais recente do grupo;
   - com as `Items` vazias (o botão da seção 5 enche depois);
   - com `OwnerId = "local"`.
4. Grava `CharacterId` e `OwnerId` nessas hunts. As hunts sem nome ficam com `CharacterId = null`, aparecem como "Sem personagem" e não são alteradas.
5. Grava `characters.json` (mesmo que vazio, `[]`) e, depois, `hunts.json`, as duas com gravação atômica.

Detalhes:
- O `--selftest` ganha um teste com 3 hunts: duas do mesmo nome com maiúsculas diferentes e uma sem nome. O resultado esperado é 1 personagem criado e 1 hunt que continua com `CharacterId` nulo.
- Hunts com `CharacterId` apontando para um personagem que não existe (porque ele foi excluído) usam o snapshot em todas as telas.
- Hoje o `hunts.json` está vazio (`[]`). Na prática, a migração só vai agir nas hunts que forem criadas até essa etapa entrar.

## 10. Ordem de implementação

1. **Backend:** os records, o `characters.json`, os 4 endpoints, o `CharacterId` e `OwnerId` em `Hunt`/`SaveRequest`, a migração com backup e o selftest.
2. **Aba Personagens:** a lista e o editor, com Dados e Skills por vocação, o excluir e o Desfazer.
3. **Nova hunt:** o select de personagem, o `+ Novo personagem…` inline, o level que sobe sozinho e o snapshot com skills.
4. **Filtros por `characterId`** no Histórico e no Dashboard. No Dashboard, o filtro Vocação, a meta com hunts, personagens e faixa de level, a 2ª linha de Recomendadas e o bloco Comparar personagens.
5. **Itens:** a lista manual, o botão "das hunts e presets" e a importação colada.
6. **P2:** o filtro "Nunca usados em hunt" e os presets por personagem.

## 11. Fora do escopo agora

- a recomendação de set por IA, os atributos dos itens e as fraquezas das criaturas (seção 5, "Depois");
- o desempenho por set;
- login, visibilidade e a migração para SQL;
- um campo "Jogador/dono" em texto, para separar "meus" e "dos amigos" antes do login. Se o usuário quiser isso antes, é um campo opcional no `Character` e um filtro;
- a promoção;
- o histórico e o gráfico de skills, que já vão estar salvos nos snapshots;
- o filtro de faixa de level;
- a importação automática do personagem por site ou API do Rubinot.

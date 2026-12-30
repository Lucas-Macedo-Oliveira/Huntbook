# Briefing de UX: Bounty Task Rubinot

## Quem usa e para quê
- Um jogador de Tibia no servidor **Rubinot** (OT custom), mundo **Dimensian**, que é instanciado. Uso pessoal e com amigos, **local, sem login**.
- **Quando usa:** no fim de cada hunt, cansado e com pressa. Copia o **Hunt Analyzer** do cliente, cola no app, preenche alguns campos e salva. O fluxo precisa levar segundos.
- **O que quer saber:** como foi o desempenho dele nas **Bounty Tasks**. Abates, abates por hora, Raw XP/h (a XP que mais importa para ele), balance/h e loot. Também quer saber como talismã, instância, prey, charms e equipamento influenciaram o resultado.
- **Gosto visual, pedido literalmente:** "bonito, moderno, minimalista, com cores pretas, nada chamativo, simples". Também pediu que seja "fácil de usar" e que se apliquem **regras de UX famosas**.

## Stack e restrições
- Uma página só: `wwwroot/index.html`, com HTML, CSS e JS **puros, sem framework, sem CDN e sem build**. Tudo inline, para funcionar offline.
- O servidor é ASP.NET Core em `http://localhost:5080` (já está rodando). Ele serve `wwwroot/` como arquivos estáticos. **Não altere os arquivos C#.**
- Idioma da interface: **português do Brasil**. Os nomes de itens, charms e criaturas ficam em inglês, como no jogo.
- Segurança: todo texto digitado pelo usuário entra no DOM via `textContent`, nunca `innerHTML`, para não virar HTML.
- Acessibilidade: todo campo tem `label`, a navegação por teclado funciona e o contraste é no mínimo WCAG AA.

## Dados estáticos (já existem em wwwroot/)
- `itens.json`: array com 1.752 nomes de equipamentos e armas da TibiaWiki, por exemplo "Lion Wand" e "Falcon Coif". Alguns têm variante entre parênteses, como "(Charged)".
- `instancias.json`: array de `[nomeDaHunt, "criaturas separadas por vírgula", reducaoLootPct]`, com 135 hunts.
- `listas.json`: `{ charms: [...], imbuementNiveis: ["Basic","Intricate","Powerful"], imbuementTipos: [...], preyBonus: ["Damage Boost","Damage Reduction","Bonus XP","Improved Loot"] }`. O nome completo de um imbuement é "Nível Tipo", por exemplo "Powerful Strike".

- `itens-slots.json`: `{ head:[...], neck:[...], armor:[...], weapon:[...], offhand:[...], legs:[...], feet:[...], ring:[...], extra:[...] }` diz em qual slot cada item vai. `offhand` reúne escudo, spellbook e quiver. `extra` reúne extra slot e munição, e é onde vai o Bounty Talisman.

## Equipamento como boneco (pedido do usuário)
O equipamento é um **boneco de inventário com slots**, no estilo de um paperdoll de RPG, com **arte própria e minimalista**: contornos e ícones de traço simples. **Não usar nem imitar a arte, os sprites ou o layout gráfico do Tibia.** Os slots são cabeça, amuleto, armadura, arma, mão secundária (escudo, spellbook ou quiver), pernas, botas, anel e extra slot. Ao **clicar num slot**, abre a busca **filtrada pelos itens daquele slot**. Exemplo: clica no slot da arma e digita "lion wand". Cada slot preenchido mostra o nome do item, o tier e os imbuements, e dá para trocar ou limpar o item. Cada slot aceita um item. No `GearItem` vai o campo `slot` (chave acima). Os presets salvam o boneco inteiro.

## Dados de cada item e imagens (pedido do usuário: "um negócio completo")
- `itens-info.json`: `{ "Lion Wand": { imbueSlots: 2, upgradeClass: 4 }, ... }`, tirado do infobox da TibiaWiki.
  - **O editor mostra só `imbueSlots` vagas de imbuement** para o item. Exemplo: Lion Wand → 2. Com 0, aparece a frase "Este item não aceita imbuements".
  - **O tier só pode ser editado quando `upgradeClass === 4`.** No Tibia, só itens de classe 4 recebem tier na Exaltation Forge. Nos outros, o tier fica desabilitado com uma dica curta. Se o item não estiver no arquivo, nada é bloqueado.
- `criaturas.json`: `{ "dragon lords": "Dragon Lord", "dragon lord": "Dragon Lord", ... }`. Converte o nome que o Hunt Analyzer escreve (minúsculo, às vezes no plural) no nome oficial da página da wiki.
- **Imagens da TibiaWiki, carregadas direto da wiki e não copiadas para o projeto:**
  - URL: `https://tibia.fandom.com/wiki/Special:FilePath/` + nome oficial com espaços trocados por `_` + `.gif`. Exemplos: `Lion_Wand.gif`, `Dragon_Lord.gif`. As imagens de criatura já são **animadas** (GIF).
  - Use as imagens: no slot preenchido do boneco, nos resultados da busca de itens, nos chips das 3 criaturas mais abatidas, na criatura da task no histórico, e no prey e nos charms, quando houver uma criatura.
  - Tamanho: até 32×32 nos slots e na busca, 48×48 nas criaturas. Use `image-rendering: pixelated`, `loading="lazy"` e `alt` com o nome.
  - **Se a imagem falhar** (sem internet ou com outro nome de arquivo), use o `onerror` para esconder a imagem e mostrar o ícone de traço do slot. O layout não pode quebrar.

## Charms e Prey com a "essência do Tibia" (pedido do usuário)
- `charms.json`: `{ "Wound": { type: "Major"|"Minor", image: "Wound.png", effect: "texto em inglês" }, ... }` para os 25 charms. Cada charm aparece com a **imagem da wiki** (`Special:FilePath/` + nome do arquivo com `_`; atenção à extensão **.png**). Na lista de escolha, os charms vêm agrupados em Major e Minor, e o efeito aparece como dica (`title`). A imagem também aparece no histórico.
- **Prey como cards:** cada um dos 3 slots é um **card cinza**, inspirado na sensação da janela de prey do jogo, mas desenhado em CSS, sem copiar nenhuma arte. O card tem, de cima para baixo:
  - a imagem **animada** da criatura (48×48), com o nome embaixo;
  - o **símbolo do bônus** em SVG inline próprio de traço: Damage Boost = espada, Damage Reduction = escudo, Bonus XP = estrela de XP/seta para cima, Improved Loot = bolsa;
  - **10 estrelas clicáveis**, em estilo de rating, com as preenchidas em dourado e as vazias em contorno cinza. Clicar na 7ª define 7 estrelas, e as setas do teclado também funcionam;
  - **slot vazio:** um card tracejado com "+ Adicionar prey".
  - Esse card é o **único lugar com dourado** (só nas estrelas). O resto continua seguindo a paleta preta.
- A wiki **não** tem as imagens dos bônus de prey nem da estrela. Por isso esses ícones são desenhados por nós, e é proibido recortar prints do jogo.

## API (JSON, camelCase)
- `GET /api/hunts` → lista de Hunt, da mais nova para a mais antiga.
- `POST /api/hunts` com o corpo SaveRequest → retorna a Hunt salva. Se a validação falhar, responde 400 com a mensagem de erro em português, como texto JSON.
- `DELETE /api/hunts/{id}` → 204.
- `PUT /api/hunts/{id}` com o corpo Hunt inteiro → restaura a hunt. É usado no "Desfazer" depois de excluir.
- `GET /api/presets` → lista de `{ name, gear: GearItem[] }`.
- `PUT /api/presets` com `{ name, gear }` → cria ou atualiza o preset. Mesmo nome, ignorando maiúsculas, atualiza o existente.
- `DELETE /api/presets/{name}` → 204.

```
SaveRequest {
  analyzerText: string,                      // obrigatório: o texto colado
  bounty: { creature: string,                // obrigatório
            elite: bool,
            kills: int|null,                 // null = o servidor conta pelo analyzer (aceita plural: "dragon lords")
            damagePct, lifeLeechPct, moreLootPct, bestiaryPct: number 0..100 },  // talismã
  instance: null | { hunt: string|null, percentInstanced: 0..100, lootReductionPct: number|null },
  gear: [ { name: string, tier: 0..10|null, imbuements: string[] (máx. 3), slot: "head"|"neck"|"armor"|"weapon"|"offhand"|"legs"|"feet"|"ring"|"extra"|null } ],  // 1 item por slot
  charms: [ { charm: string, creature: string } ],
  prey: [ { creature: string, bonus: um dos 4 preyBonus, stars: 1..10 } ],    // máx. 3 slots
  presetName: string|null                    // nome do preset usado, só para referência
}
Hunt = SaveRequest + { id, savedAt, analyzer: { sessionStart, sessionEnd, sessionMinutes,
        values: { "Raw XP Gain": n, "XP Gain": n, "Raw XP/h": n, "XP/h": n, "Loot": n, "Supplies": n, "Balance": n, "Damage": n, "Healing": n, ... },
        killedMonsters: { "dragon lords": 612, ... }, lootedItems: {...} },
        equipment: string|null }  // formato antigo (texto livre), só em hunts velhas
```

Formato do Hunt Analyzer, copiado do cliente:
```
Session data: From 2026-12-27, 20:00:00 to 2026-12-27, 21:30:00
Session: 01:30h
Raw XP Gain: 3,456,789
XP Gain: 5,185,183
Raw XP/h: 2,304,526
XP/h: 3,456,788
Loot: 1,234,567
Supplies: 456,789
Balance: 777,778
Damage: 12,345,678
Healing: 2,345,678
Killed Monsters:
  612x dragon lords
  20x dragons
Looted Items:
  3x a dragon shield
```

## Funcionalidades obrigatórias (todas devem existir na tela)
1. **Colar o Hunt Analyzer.** Mostrar na hora o que foi entendido: duração, Raw XP/h, balance e criaturas abatidas com as quantidades. Isso dá feedback imediato.
2. **Bounty Task:** criatura. Ao colar o analyzer, aparecem as **3 criaturas mais abatidas** para o usuário escolher qual era a da task, **sem nada pré-selecionado**, além da opção "Outra…" para digitar outra criatura. Pedido do usuário: não preencher a mais abatida sozinho. Elite sim/não e abates (vazio = automático; mostrar a contagem que será usada).
3. **Talismã:** os 4 bônus em %. Já vêm com os valores da última hunt.
4. **Instância (opcional):** não informar / não / sim 100% / parcial. Na parcial, o usuário digita a % e a tela **mostra o equivalente em minutos** com base na duração do analyzer. A hunt vem da lista e preenche a redução de loot, que continua editável. A regra fixa vai como dica: o loot é reduzido o tempo todo; o −30% de XP base entra só na 2ª metade do saldo diário.
5. **Prey:** até 3 slots, cada um com criatura, bônus e estrelas de 1 a 10. Já vem com o prey da última hunt.
6. **Charms:** lista de pares charm + criatura. Adicionar e remover. Já vem com os da última hunt.
7. **Equipamentos:** busca por nome com autocomplete em `itens.json`, digitando parte do nome ("lion wand"). Cada item tem **tier 0–10** e **até 3 imbuements** (nível + tipo). Já vem com o equipamento da última hunt, que serve de base e pode ser editado.
8. **Presets de equipamento com nome:** salvar o equipamento atual como preset, carregar um preset, atualizar e excluir.
9. **Salvar**, com validação clara e mensagem de sucesso. Depois de salvar, limpar só o que muda a cada hunt (analyzer, criatura, abates). O resto continua como base para a próxima.
10. **Histórico:** data, criatura, tag Elite, duração, abates, abates/h, Raw XP/h, balance, balance/h, talismã e instância. É preciso conseguir ver os detalhes de uma hunt: prey, charms, equipamento e o texto original. Excluir com **Desfazer** (via PUT), sem `confirm()`.
11. Cálculos da tela, sempre pelos dados do analyzer: abates/h = abates ÷ horas; balance/h = Balance ÷ horas; Raw XP/h = `values["Raw XP/h"]` ou, se não houver, "Raw XP Gain" ÷ horas. **Nunca recalcule XP ou loot com fórmulas do Tibia**: o servidor é custom.

## Página atual
`wwwroot/index.html` já funciona com os itens 1, 2, 3, 4, 9 e 10 e com equipamento só por nome. Use como referência de comportamento: helpers de parse em JS, preenchimento automático da redução de loot, cálculo dos minutos. Ela deve ser substituída por uma versão melhor.

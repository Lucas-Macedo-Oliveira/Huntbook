# Local da hunt, sugerido pelos monstros (30/12/2026)

Pedido do usuário (voz):
- "coloque o local da hunt para preencher, mas um sistema inteligente: vê os monstros que caçou, bate 100%, então é aqui, já sugere, com uma fotinha";
- "se a foto não for certeira, nem faz; com 100% de certeza deixa automático, com um X para 'não foi esse'".

## Dados conferidos
- O `i` do guia.json **não é foto**: é um número (a ordem ou o índice da instância, por exemplo `"i":12`). Não serve como imagem.
- **A única foto exata do local** é a arte do chão da hunt em `img/cena/hunts/<k>.webp` (cena.json, **56 de 135 hunts**), que vem do mapa do miguelnut daquela área.
  - **Foto = um recorte dessa arte**, centrado em `cx, cy`, só para as 56 hunts.
  - As outras 79 ficam **sem foto**: nada de foto genérica, criatura ou minimapa.

## Modelo
- Um campo único **`local`** (nome de uma hunt do guia.json, ou texto livre "outro"), em toda hunt.
  - **Ele substitui `instance.hunt`:** na migração, `local = instance.hunt` nas hunts antigas.
- **`local` vira a chave de "mesmo local"** para:
  - a herança do RTC;
  - os recordes e o grupo de comparação, no lugar de instance.hunt;
  - o `gNumData` do Guia ("Quem caça aqui");
  - o `huntTitle` das hunts sem task.
- **Instância:** a seção continua com "Não informar | Não | Sim, 100% | Parcial", com a redução de loot e o debuff.
  - **O campo "Hunt" sai dela**, porque agora é o Local.
  - A redução de loot de "Sim" e "Parcial" vem do loot % do Local escolhido, que é a lista de hoje.

## Casamento (sugestão)
- Para cada hunt `H` do guia.json, a **cobertura** é a fração dos abates do analyzer cujas criaturas estão em `H.cr`.
- **100% de certeza:** **exatamente uma** hunt tem cobertura de 100%, ou seja, todas as criaturas abatidas estão no `cr` dela.
- **Ambíguo:** 2 ou mais hunts têm cobertura de 100% (por exemplo, o mesmo spawn em andares ou variantes). Elas viram **sugestões**, ordenadas pela fração de `H.cr` que apareceu nos abates, e depois pelo nome.
- **Parcial:** nenhuma hunt chega a 100%. As sugestões são as até 3 hunts com cobertura ≥ 60%, com o % visível ("82% dos abates").
- **Nenhum:** nenhuma hunt passa de 60%, e não há sugestão.
- Adicione um console.assert com 3 casos (único, ambíguo, nenhum).

## Onde fica na Nova hunt: na barra do personagem (sem aumentar o scroll)
- A barra do topo (64 px: avatar · personagem · vocação · lvl … "Setup da hunt de…") tem muito espaço horizontal livre. **O Local entra ali**, entre o lvl e o "Setup…", com o rótulo "Local" em 12 px text-2. **A altura é zero.**
- **Estados:**
  1. **Nada colado e nada escolhido:** um combobox de 260 px com o placeholder "Escolher local (ou cole o analyzer)".
  2. **100%:** o local é **preenchido sozinho**, num "chip" de 36 px:
     - a foto de 48 × 32 (raio 4, `object-fit: cover`), só se existir;
     - o nome 13/600;
     - "pelos monstros" em 11 px text-3;
     - um **×** de 20 px com aria-label "Não foi este local".
     - O × limpa e abre o combobox com o foco nele, e as outras sugestões (se houver) aparecem no topo da lista.
  3. **Ambíguo ou parcial:** o combobox vazio, com o placeholder "Escolher local · 3 sugestões". Ao abrir, a lista começa pelo grupo **"Pelos monstros"**: foto de 32 × 24 (se houver) + nome + "todos os abates" ou "82% dos abates". Depois vem "Todas as hunts" (as 135, com busca sem acento).
     - **Não preenche sozinho**, e não abre o dropdown sozinho.
  4. **Nenhum:** o combobox vazio, "Escolher local".
- **No fim da lista, sempre:** "Outro local: '{texto}'", para lugares que não estão no guia. Esse local fica sem foto.
- **Regra de ouro:** depois que a pessoa escolheu ou tirou o local (×), **um novo colar nunca troca o local sozinho**. Só um local preenchido pela sugestão pode ser recalculado quando o analyzer muda.
- **Teclado:** combobox ARIA (↑↓, Enter, Esc). No chip, Enter abre a troca e Delete faz o mesmo que o ×. A mudança é anunciada em aria-live: "Local: Cobra Bastion, sugerido pelos monstros".

## Histórico
- Sem coluna nova. Na célula Hunt:
  - **com task:** a criatura (o título de hoje) + embaixo "em Cobra Bastion", em 12 px text-2;
  - **sem task:** o título já é o local.
- O filtro "Hunt" continua listando as chaves de grupo, que agora usam o `local`.

## Página da hunt
- **Cabeçalho:** a meta ganha "· em **Cobra Bastion** ›", um link para `#guia/<hunt>` (a página da hunt na aba Hunts). "Outro local" vira texto sem link.
- **Foto:** só nas 56 hunts com arte, como um recorte de **160 × 96** (raio 8, borda line) à direita do cabeçalho, com o alt "Mapa de Cobra Bastion". Sem arte, não há foto e nada reserva o espaço.

## Prioridades
- **P1:**
  1. o campo `local` + a migração de `instance.hunt`;
  2. o casamento (único, ambíguo, parcial, nenhum) com o assert;
  3. o Local na barra do personagem, com os 4 estados e o ×;
  4. a regra de não sobrescrever;
  5. a instância sem o campo Hunt, com a redução vinda do Local;
  6. o `local` como chave do RTC, dos recordes, do gNumData e do huntTitle.
- **P2:**
  7. a foto: o recorte da arte no chip (48 × 32), na lista (32 × 24) e na página (160 × 96);
  8. "em {local}" no Histórico;
  9. o link "em {local} ›" na página da hunt.
- **Aceite:**
  - colar um analyzer de Lion Hydra preenche sozinho só se houver uma única hunt com todas as criaturas;
  - um analyzer misto mostra "N sugestões" sem preencher;
  - × → escolher outro → colar de novo não troca o local;
  - a 1366×768, o scroll da Nova hunt fica igual (88/236 px);
  - nenhuma hunt sem arte mostra foto.

## Revisão da implementação (30/12): **APROVADO** (1 P2, 2 P3)
- Revisei l1-cobra e l5-page.
- **Cumpre:**
  - o Local na barra, sem altura a mais;
  - o 100% automático com a foto e o ×;
  - o ambíguo e o misto sem preencher;
  - o × não sobrescrito (locMan);
  - a validação no servidor;
  - a foto de 160×96 na página.
- **Decisões aceitas:**
  1. `localOf(h)` em vez de migrar, porque não reescreve os dados do usuário (melhor que a spec);
  2. a redução de loot vinda do Local;
  3. o texto "Informe o local…";
  4. o instText sem repetir o local;
  5. o recorte de 1/3 centrado.

### P2
1. **Confira as 56 fotos antes de entregar** ("se a foto não for certeira, nem faz").
   - Gere uma folha de contato com os 56 recortes (48×32 e 160×96) e olhe todas.
   - Recorte escuro, vazio ou sem nada reconhecível → **sem foto** para aquela hunt: uma lista `semFoto` no código, com comentário.
   - A foto de 32×24 na lista do combobox fica para depois (P3), porque a lista funciona sem ela.

### P3
2. **Na hunt sem task, o título já é o local**, então "· em Cobra Bastion ›" repete o nome. Nesse caso, troque o texto por "· ver na aba Hunts ›", com o mesmo link.
3. **O cabeçalho tem espaço duplo antes de "· em"** ("1h00  · em"). Tire o espaço.

### Extra do usuário (validar.html, botões "Party" e "Ver no site")
Ok. O "Party" guarda o vídeo marcado como de grupo, o que alimenta o filtro "Grupo" da hunt em grupo mais adiante.

## Revisão: sem foto do local (30/12)
O usuário não quer mais a foto do local. **Tire a foto em todos os lugares e não ponha outra imagem no lugar.**

**Por quê nada, e não outra figura:**
- o nome do local já responde a pergunta;
- "pelos monstros" já explica de onde veio a sugestão;
- uma criatura ou um ícone na barra do personagem seria enfeite. A regra é "nada chamativo" e "não encha de lixo".

**Spec exata:**
- **Chip do Local (estado 100%):** continua com 36 px de altura, mas só com texto: o nome 13/600 + "pelos monstros" 11 px text-3 + o **×** de 20 px (aria-label "Não foi este local").
  - O padding esquerdo passa a 10 px.
  - A largura segue o texto, com no máximo 260 px, a mesma do combobox, para a barra não pular ao trocar de estado.
  - Nome longo: ellipsis + `title` com o nome inteiro.
- **Lista do combobox, grupo "Pelos monstros":** só o nome + "todos os abates" ou "82% dos abates" em 12 px text-2, na mesma linha, à direita.
  - Uma linha de 32 px, igual às linhas de "Todas as hunts".
- **Página da hunt:**
  - sai o recorte de 160×96 à direita do cabeçalho, e nada reserva o espaço;
  - o link "· em **Cobra Bastion** ›" fica como está e já leva à página da hunt.
- **Fallback:** não há mais o caso "com foto / sem foto". As 135 hunts e o "Outro local" usam a mesma forma, só com texto.
- **Código:**
  - apague o recorte (o `object-fit`, o crop de 1/3, a lista `semFoto` e o alt "Mapa de…");
  - a arte `img/cena/hunts/*.webp` continua nos usos que já existiam antes do Local.
- **Prioridades:**
  - o P2 7 da spec (as fotos) e o P2 1 da revisão (a folha de contato) **caem**;
  - o aceite "nenhuma hunt sem arte mostra foto" vira "**nenhuma foto do local aparece no chip, na lista ou na página**".

# Avatar animado do personagem: decisão do Diretor de UX (29/12/2026)

**Veredito: APROVADO com ajustes.** Os P1 abaixo mudam a proposta antes de implementar.

## P1 (antes de implementar)
1. **Só escalas inteiras.** O sprite é pixel art de 64 px: 1× = 64 px, 2× = 128 px. Os 48 px da proposta (0,75×) deixam os pixels desiguais e borrados.
   - A barra de contexto da Nova hunt passa de **56 para 64 px** e mostra o avatar a 1× (64 px), sem cortar e sem vazar.
   - Card do Perfil: 64 px. Editor: 128 px. Miniaturas da gaveta: 64 px.
2. **Licença.** Os sprites hospedados do gunzot-outfits (MIT) levam o aviso de licença junto, em `wwwroot/outfits/LICENSE`, e a página do Perfil tem um crédito discreto: `Outfits: gunzot-outfits (MIT)`. Do Canary (GPL), **não** copiar o `outfits.xml`: gerar o nosso `outfits.json` só com `{type, name, sex}`, que são fatos.
3. **Um só relógio de animação.** Um único `requestAnimationFrame` avança o quadro de todos os avatares animados. Ele para com a aba escondida (`visibilitychange`) e para os avatares fora da tela (IntersectionObserver). Com `prefers-reduced-motion`, fica no 1º quadro.
4. **Colorir sob demanda.** As miniaturas da gaveta são coloridas de forma preguiçosa, ao entrar na tela, e usam só o 1º quadro (com as cores atuais do personagem). Os 8 quadros só são pintados no hover/foco. Assim a abertura da gaveta não pinta 126 × 8 canvases.

## Decisões das 3 dúvidas
- **(a) Animar:** anima sempre o preview do editor, o da barra de contexto da Nova hunt e os cards do Perfil (pedido do usuário em 29/12/2026).
  - Nas miniaturas da gaveta, o avatar fica parado no 1º quadro e anima no hover ou no foco da miniatura.
- **(b) Cor:** **nem popover, nem 4 botões no card.** Uma grade **inline dentro da gaveta**, com um seg de partes.
  - Os 4 popovers seriam 4 componentes com posicionamento, Esc e foco. Na gaveta, o preview fica à vista enquanto a cor muda.
- **(c) Sexo:** **dentro da gaveta**, ao lado do preview.
  - Ao trocar o sexo, mantém o outfit de mesmo nome (Mage ↔ Mage).
  - Sem par: mantém o sexo atual e mostra o hint `Este outfit não tem versão feminina.` ou `Este outfit não tem versão masculina.`

## Spec curta

### Card "Aparência" (editor `#perfil/{id}`, topo da coluna esquerda, acima de "Dados")
- **Preview** de 128 px, num quadrado `--surface-2` de 144 px com raio de 12, animado. Tem `role="img"` e `aria-label="Mage feminino, addons 1 e 2"`.
- **À direita:**
  - o nome do outfit (14/600) e a linha `Addons 1 e 2` / `Sem addons` (12, text-2);
  - o botão `.btn` `Editar aparência`. Sem outfit, o botão é `Escolher outfit`.
- **Sem outfit:** o preview mostra o `.mono` ampliado com a letra. O avatar é opcional.
- **Salvar:** junto com "Salvar personagem" (rascunho ED e o aviso "Alterações não salvas", como os outros campos).

### Gaveta "Aparência · {nome}" (o `<dialog>` de 600 px da Nova hunt, com o mesmo Esc, foco e `Fechar` neutro)
- **Topo fixo (sticky):**
  - preview de 128 px animado;
  - à direita, o seg `Masculino | Feminino`, os checkboxes `Addon 1` e `Addon 2` (os que o outfit não tem ficam ocultos) e o `.txt` `Remover avatar`.
- **Seg `Outfit | Cores`**, que troca a área de baixo.
  - **Outfit:**
    - busca `Buscar outfit` (filtra pelo nome);
    - grade de miniaturas de 64 px com o nome embaixo (12, text-2), `role="radiogroup"` com as setas.
    - A escolhida tem **borda `--accent`**, a regra da "borda selecionada". O foco usa o anel branco.
    - Clique, Enter ou Espaço escolhe e **não fecha** a gaveta, para o usuário ver o resultado e passar para Cores.
  - **Cores:**
    - seg `Cabeça | Corpo | Pernas | Pés`, cada opção com um quadradinho de 12 px da cor atual;
    - abaixo, a paleta 19×7, com células de 20 px e gap de 2 px (≈416 px), em roving tabindex com navegação 2D pelas setas.
    - Cada célula tem `aria-label="Cor 78"`. A cor selecionada tem borda **branca** de 2 px, porque o vermelho some nas cores vermelhas.
- **Cores iniciais de um outfit novo:** as padrão do Tibia ao criar personagem (78, 69, 58, 76). Isso é aparência, não é regra de cálculo do Rubinot.
- As mudanças valem na hora no preview do card. "Salvar personagem" grava.

### Outros lugares
- **Card do Perfil (`#perfil`):** avatar de 64 px à esquerda do nome (decorativo: `aria-hidden`, porque o nome já está escrito). Anima sempre. Sem outfit, mostra a letra.
- **Barra de contexto da Nova hunt:** 64 px de altura, com o avatar a 1× no lugar do `.mono`, animado. Sem outfit, mostra a letra como hoje.
- **Fora desta etapa** (como proposto): Histórico, Dashboard, avatar para outros usuários, montaria e direções.

## Testes
1. Perfil com 3 personagens: todos andam, sem precisar do mouse.
2. Editor: Escolher outfit → Mage → Addon 1 → Cores/Corpo → uma cor pelas setas e Enter. O preview muda ao vivo e "Alterações não salvas" aparece. Salvar, recarregar e o avatar continua igual.
3. Trocar o sexo com Mage: vira a Mage feminina. Com um outfit sem par, aparece o hint e o sexo não muda.
4. Nova hunt em 1280 e em 1920: barra de 64 px, avatar nítido (sem borrão) e animado.
5. `prefers-reduced-motion`: tudo parado no 1º quadro.
6. Aba escondida por 1 min: a CPU não sobe (o relógio para).
7. Abrir a gaveta: o carregamento inicial não trava (miniaturas preguiçosas). O foco volta para `Editar aparência` ao fechar.
8. `Remover avatar` → a letra volta em todos os lugares depois de salvar.

## Revisão da implementação (29/12): **NÃO APROVADO: 1 P1**
Base: as 6 capturas, `js/avatar.js`, `tools/outfits-build.py` e os PNGs do tar do 128 (Citizen).

**P1: os bonecos estão inclinados ~45° (cisalhados).** Em todas as capturas (gaveta, card, barra), o boneco aparece "deitado" na diagonal: cabeça em cima à esquerda, pés embaixo à direita. Um Citizen de frente no Tibia fica em pé.
- **A causa está nos PNGs do tar, não no `avatar.js`.** O `0_1_1_1_3.png` (idle, 64×64) já vem inclinado nas 4 direções.
- **Teste que fiz:** deslocar cada linha y em `(63−y)` px (desfazer 1 px de cisalhamento por linha) deixa o Citizen em pé. A direção 3 é a de frente (sul), então a escolha de direção está certa.
- **Mas** o boneco desinclinado cruza a borda dos 64 px, então o deslocamento com "mod 64" não é a reconstrução exata.
- **Correção:** ver no código do `tibia-outfit-worker` como ele lê esses PNGs (stride, offset ou transformação), aplicar o mesmo no `outfits-build.py` e regerar as folhas.
- **Critério de aceite:** Citizen e Mage, masculino e feminino, de frente e em pé, comparados com a imagem do outfit na TibiaWiki. O `avatar.js` (centralizar, caixa única) não muda.

**P3**
1. **`Buscar outfit`** tem fundo cinza-claro, diferente dos outros inputs (parece desabilitado). Use o estilo padrão de input.
2. **Cards do Perfil:** a letra tem caixa com borda, e o avatar flutua sem caixa. Use o mesmo quadrado de 64 px (`--surface-2`, raio, sem borda) para os dois.

**Confirmações pedidas:**
- Boneco centralizado e caixa única em todos os quadros: **ok**.
- Anel branco de 2 px com respiro na paleta: **ok**.
- Gaveta fora das views, em dialog modal: **ok**.

O resto confere com a spec:
- miniaturas preguiçosas e foco no outfit atual;
- borda `--accent` só no outfit escolhido e no seg ativo;
- barra de 64 px com o avatar nítido;
- letra no estado sem outfit;
- crédito `gunzot-outfits (MIT)`.

### Revisão final (29/12): **APROVADO**
- **P1 da inclinação: retirado.** A `Outfit_Citizen_Male.gif` da TibiaWiki tem a mesma inclinação. É a perspectiva oblíqua do Tibia, a mesma dos monstros que o usuário citou como referência. O comentário no `outfits-build.py` evita que alguém tente "corrigir" de novo.
- **P3 1 e 2:** feitos, conferidos nas capturas.

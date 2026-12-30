# Hunt em grupo: companheiros, busca no site e marcações (30/12/2026)

Pedidos do usuário (voz, 30/12):
1. Solo, duo, trio ou party na Nova hunt.
2. Dizer quem participou, com a vocação e a skill (por exemplo, o shielding do Knight).
3. Buscar personagens cadastrados no site ("o meu amigo registra o Knight dele, eu coloco que ele caçou comigo").
4. No perfil do amigo aparece "você foi mencionado nessa hunt", e ele confirma se participou e se quer a hunt no perfil dele.

**Regra do Rubinot:** nada aqui entra em cálculo. O tamanho máximo de party e o compartilhamento de XP não são usados, porque o app não conhece essas regras no Rubinot.

## 0. O que já foi feito: o seg "Solo | Duo | Trio | Party" — **aprovado**
- O lugar (no card "Tipo da hunt", embaixo de "Bounty Task | Sem task") e a herança da última hunt estão certos.
- Solo sem tag: certo, porque é o caso comum.
- **Ajuste:** o seg passa a ser ligado aos companheiros (veja o item a).
- **Grupo de comparação:** uma hunt em grupo e uma solo **nunca** ficam no mesmo grupo de recordes ou de "mesmo grupo". A chave de grupo ganha o campo `grupo === 'solo' ? 'solo' : 'grupo'`, porque o XP/h muda muito.

## a) Companheiros na Nova hunt
**Onde:** no mesmo card "Tipo da hunt". Quando o seg não está em Solo, aparece embaixo dele uma linha:

`Com quem caçou` [chip] [chip] [+ Adicionar]   ← texto 12 px text-2; os chips têm 28 px de altura

- **Chip:**
  - mostra a vocação (2 letras, por exemplo "EK") · o nome 13/600 · "600";
  - um × de 20 px para remover;
  - o clique no chip reabre a edição.
  - Personagem do site: o chip tem borda line-strong e um title "Cadastrado por @dono".
  - Pessoa de fora: borda tracejada e o title "De fora do site".
- **Espaço:** os chips quebram em no máximo 2 linhas. Do 7º em diante, vira um chip "+N", que abre a lista inteira no mesmo popover. Assim o card cresce no máximo 36 px e a Nova hunt continua sem scroll a 1366×768. Se ela já estiver no limite, o card "Tipo da hunt" ganha esses 36 px de altura em vez da coluna.
- **Quantos:**
  - Duo = 1, Trio = 2, Party = até 9. O 9 é limite do app, e não regra do jogo.
  - **Os companheiros são opcionais.** Sem nenhum, aparece o placeholder "Marque quem caçou com você (opcional)".
  - Adicionar além da capacidade **sobe o seg sozinho** (Duo → Trio → Party), com aria-live "Agora é Trio".
  - Remover não desce o seg, porque o grupo pode ter tido alguém que a pessoa não quis marcar.
  - Voltar o seg para Solo com chips na tela pergunta antes, numa linha inline: "Tirar os 2 companheiros? [Tirar] [Cancelar]".

**"+ Adicionar" abre um popover de 360 px** ancorado no botão (não é modal):
1. **Campo de combobox:** "Buscar personagem do site ou digitar o nome".
   - A busca começa no 2º caractere, com debounce de 250 ms.
   - Ela aceita "@fulano", que lista os personagens buscáveis dessa conta.
2. **Resultados:** no máximo 8 linhas de 44 px: vocação · **Nome** · level · mundo, e embaixo "@dono" em text-2.
   - Os meus personagens aparecem com "seu", para quem caça com um alt.
   - Os personagens já adicionados não aparecem.
3. **Última opção, sempre presente quando há texto:** "Adicionar '{texto}' como personagem de fora do site".
   - Ela abre, dentro do mesmo popover, o **mini-form**:
     - Vocação: seg EK RP MS ED MK (obrigatório);
     - Level (opcional);
     - **Skill principal** (opcional), com o rótulo conforme a vocação: Knight → "Shielding", Paladin → "Distance", Sorcerer/Druid → "Magic level", Monk → "Fist".
   - Botões: [Adicionar] (`.btn`, não primário, porque o primário da página continua sendo Salvar) e [Voltar].
   - Personagem do site entra com 1 clique. A skill dele **não** é digitada pelo dono: ela vem do amigo, quando ele confirmar (veja c).

**Estados da busca:**
- Carregando: "Buscando…" em text-2, sem spinner.
- Nenhum resultado: "Ninguém do site com esse nome." + a opção "de fora".
- Erro: "Não deu para buscar agora. Você pode adicionar como personagem de fora." + a opção "de fora".

**Teclado:** combobox ARIA (↑↓, Enter escolhe, Esc fecha e devolve o foco ao "+ Adicionar"). No chip: Enter edita, e Delete ou Backspace remove, com o foco indo para o chip vizinho. O mini-form segue a ordem vocação → level → skill → Adicionar.

**Salvar:** a hunt guarda `companheiros: [{ charId | null, nome, vocacao, level, skill: { nome, valor } | null, status }]`.
- O `status` é `pendente` para personagem do site (exceto os meus, que já entram `confirmado`) e `fora` para os de fora.
- **Hunt particular com marcados:** aparece 1 linha de aviso acima do Salvar: "Hunt particular: quem você marcar também vai ver esta hunt."

## b) Privacidade da busca
- **Opt-in por personagem:** no Perfil, cada personagem ganha o switch **"Aparecer na busca de companheiros"**.
  - O padrão é **ligado** se a visibilidade da conta é Pública, e desligado se é Particular.
  - Embaixo, a linha: "Seus amigos acham este personagem para marcar em hunts. Mostra nome, vocação, level e mundo."
- **A busca mostra:** nome, vocação, level, mundo e @dono.
- **Não mostra:** skills, itens, charms nem as hunts.
- A busca é por **prefixo** do nome (sem acento), com no mínimo 2 caracteres e 8 resultados. No servidor, só usuários logados podem buscar, com limite de taxa simples.

## c) A marcação (para o amigo)
- **Onde aparece:**
  1. **Na nav:** um contador em "Perfil 2" (pílula de 16 px, surface-2, text-1; **não vermelho**), com aria-label "Perfil, 2 marcações para responder".
  2. **No topo do Perfil:** a seção **"Marcações"** (some quando não há nenhuma pendente).
- **Card da marcação** (surface, borda line, raio 12):
  - "**@fulano** marcou **{Seu personagem}** na hunt **{título}**";
  - "30/12 · 1h00 · Trio · Raw XP/h 4,2kk · Balance/h +310k" + "Ver hunt ›";
  - ações: [Participei] (`.btn`) e [Não participei] (`.btn txt`).
- **Depois de "Participei"**, o card abre um 2º passo inline:
  - ☑ "Adicionar esta hunt ao perfil de {personagem}" (marcado);
  - ☑ "Mostrar meu {Shielding} ({82}) nesta hunt". Vem das Skills do personagem; sem a skill, o texto vira "Informar meu {Shielding}: [__]";
  - [**Confirmar**] (primário) e [Voltar].
- **Resultado de cada resposta:**
  - **Participei + adicionar:**
    - o status vira `confirmado` e a hunt aparece no Histórico do amigo com a tag "de @fulano", **só leitura**;
    - ela **não entra nos KPIs do Dashboard do amigo**, porque os números são do analyzer do dono, e não dele;
    - no Histórico do amigo, um filtro "Vinculadas" separa essas hunts.
  - **Participei, sem adicionar:** fica `confirmado`, e a hunt não vai para o perfil dele.
  - **Não participei:** fica `recusado`. Na hunt do dono, o chip perde o vínculo e mostra só o nome digitado, com "não confirmou" visível só para o dono. O dono pode remover.
  - **Mudar de ideia:** na página da hunt vinculada, o link "Remover do meu perfil" volta o status para `confirmado` sem vínculo.
  - **O dono apaga a hunt:** as marcações somem.
- **O que o amigo vê:** a página da hunt como qualquer hunt pública: os números, a instância, o set e as skills **do dono**, como o dono já publica.
  - Na hunt **particular**, só o dono e os marcados veem, mesmo antes de responder.
  - O amigo **nunca** edita a hunt.
- **Leitor de tela:** o card é um `<article aria-labelledby>`. Depois de responder, o foco vai para o próximo card, ou para o título "Marcações" quando a lista acaba, com aria-live "Marcação respondida".

## d) Onde a hunt em grupo aparece
- **Histórico:**
  - na coluna Hunt: a tag "Duo/Trio/Party" + até 3 bolinhas de 20 px com a vocação dos companheiros (+N), com o title "Com: Ana (EK 600), Bia (ED 580)";
  - filtro **"Grupo: Todos | Solo | Em grupo"** (seg) ao lado de Tipo.
- **Página da hunt:** um bloco **"Grupo"** com uma linha por membro: vocação · nome · level · skill (quando houver) · estado.
  - Os estados são: "✓ confirmou", "aguardando" (text-3), "de fora" (text-3) e "seu personagem".
  - O dono aparece primeiro, como "você".
- **Dashboard:** os KPIs contam as minhas hunts (solo e grupo). Entra o mesmo filtro "Grupo". As hunts vinculadas de outros donos **não** entram.
- **Party Hunt Analyzer** (amostra real: `docs/amostra-party-hunt-rubinot.txt`):
  - O que ele traz: Session data/Session, Loot Type e o Loot, Supplies e Balance da party. Por membro, traz o nome (o líder com "(Leader)"), Loot, Supplies, Balance, Damage e Healing.
  - **Não traz vocação, level nem XP.**
  - **Decisão: a área de colar aceita os dois, em qualquer ordem.**
    - **Colar o Party preenche o grupo sozinho:**
      - cada membro vira um chip;
      - o membro com o mesmo nome do personagem selecionado é **você** e não vira chip;
      - se o nome bate **exatamente** com um personagem buscável, o chip já vem como "do site", e se não, "de fora". Nos de fora, a vocação fica pendente e o chip mostra "vocação?" em text-3, com o clique abrindo o mini-form;
      - o seg vai para Duo, Trio ou Party pela contagem: 2 = Duo, 3 = Trio, 4 ou mais = Party.
    - **Os números de XP/h continuam vindo do Hunt Analyzer**, porque o Party não tem XP.
      - Depois de colar só o Party, a área de colar mostra: "Party lido: 4 membros. Agora cole o seu Hunt Analyzer para XP/h e loot." e o botão Salvar fica "Cole o seu Hunt Analyzer".
      - Colar só o Hunt Analyzer continua funcionando como hoje: o Party é opcional.
    - **As 2 sessões precisam bater:** se o início das duas difere em mais de 10 min, aparece o aviso, sem bloquear: "O Party e o Hunt Analyzer parecem ser de sessões diferentes (19:04 × 21:30)."
    - **A hunt guarda** `party: { loot, supplies, balance, lootType, membros: [{ nome, leader, loot, supplies, balance, damage, healing }] }`.
      - Na página da hunt, o bloco "Grupo" ganha as colunas **Dano · Cura · Balance** por membro, como o analyzer mostra.
      - Isso **não** entra em KPI nenhum na v1.

## Fora da v1
- e-mail e push;
- lista de amigos e "seguir";
- integração com o Loot Split, cujo split pode vir da hunt de grupo depois;
- contar a hunt vinculada no Dashboard do amigo;
- números por membro vindos do Party Hunt Analyzer.

## Prioridades
- **P1:**
  1. companheiros na Nova hunt (chips, popover, "de fora" com vocação/level/skill e o seg ligado);
  2. a busca com opt-in e os campos públicos;
  3. o modelo `companheiros` + `status`;
  4. as marcações no Perfil (contador, card, os 2 passos e os resultados);
  5. o bloco "Grupo" na página da hunt;
  6. as hunts particulares visíveis aos marcados;
  7. o grupo nunca misturado com o solo nos recordes.
- **P2:**
  8. o filtro "Grupo" no Histórico e no Dashboard;
  9. "Vinculadas" no Histórico do amigo;
  10. o reconhecimento do Party Hunt Analyzer com "Usar os nomes";
  11. a busca por "@dono".
- **P3:**
  12. as bolinhas de vocação no Histórico;
  13. a sugestão "É o {Nome} de @dono?".
- **Aceite:**
  - com 2 contas descartáveis, A marca o personagem de B, B confirma com "adicionar", e a hunt aparece no Histórico de B como "de @A" e fora do Dashboard de B;
  - quando B recusa, o chip na hunt de A perde o vínculo;
  - logado, a 1366×768, a Nova hunt fica sem scroll com 9 chips;
  - leitor de tela: o combobox anuncia os resultados e o contador da nav tem aria-label.

## Item 0 testado (30/12, grp-nova.png, 1366×768): **APROVADO** (1 P2)
- O seg salva "duo", o servidor recusa valor inválido e o Histórico mostra a tag. Ok.
- **O scroll de 236 px já existia antes:** não é desta mudança, e não vira requisito aqui. Mas **os chips de companheiros não podem aumentar a página.**
  - Na captura, o card da direita tem ~100 px livres abaixo de "Bônus do dia". A linha "Com quem caçou" entra ali, depois de Bônus do dia, com no máximo 2 linhas de chips.

### P2
1. **Dois segs empilhados sem rótulo** ("Bounty Task | Sem task" e "Solo | Duo | Trio | Party") se leem como um controle só.
   - Ponha um rótulo à esquerda de cada um, em 12 px text-2, numa coluna de 56 px: "Tipo" e "Grupo".
   - Cada seg ganha aria-labelledby apontando para o seu rótulo.

## Implementação do P1 (30/12): **APROVADO** (2 P2, 1 P3)
- Revisei g1-chips, g2-perfil e g2-page.
- **Cumpre:**
  - os rótulos Tipo, Grupo e Com quem;
  - os chips com borda cheia ou tracejada;
  - o grupo subindo sozinho;
  - a busca com opt-in e só os campos públicos;
  - o contador "Perfil 2" sem vermelho;
  - as marcações com os 2 passos;
  - a hunt vinculada fora do Dashboard;
  - a hunt particular visível ao marcado;
  - "não confirmou" só para o dono;
  - a chave "|G" nos recordes.
- **Desvio aceito:** o aviso de hunt particular foi para o hint do seg ("Só você e os marcados veem"). É o lugar onde a pessoa decide, e melhor que uma linha a mais.

### P2
1. **A data no card da marcação é a data de salvar** (30/12), mas a hunt é de **22/12 10:00–11:00**. Use a data e a hora da sessão do analyzer, como no resto do site: "22/12 10:00 · 1h00 · Trio · …".
   - Com duas marcações da mesma hunt e da mesma data, só a hora diferencia uma da outra.
2. **"Remover do meu perfil" aparece entre dois membros** na captura g2-page (entre Bravo e Zezinho), e o relato diz que foi para o fim.
   - Confirme que ele é o **último** elemento do bloco "Grupo", separado por uma linha line, em text-2, sublinhado.
   - Recapture a tela para conferir.

### P3
3. **"Com quem" quebra em 2 linhas** na coluna de 68 px. Use `white-space: nowrap` no rótulo e alinhe-o ao topo da 1ª linha de chips (a coluna aguenta "Com quem" em 12 px com 64 px).

## Revisão dos 3 bugs do usuário (30/12): **APROVADO** (1 P2, 1 P3)
- **O que vi:** os prints p5 (Aparência) e p6 (marcação, passo 2, de antes de corrigirem a largura do Skill). O popover não tem print: aceito o teste descrito.
- **Cumpre:**
  1. o popover fecha ao clicar fora e não volta ao trocar o grupo;
  2. a Aparência mostra só o boneco + "Editar aparência";
  3. o guard de regressão (o assert de ≤200 px + tools/css-colisao.py) é exatamente o que o usuário pediu;
  4. o estado vazio de MARCAÇÕES aparece;
  5. o rótulo "Contar esta hunt no meu histórico e dashboard (como X)";
  6. a hunt confirmada entra no Dashboard "Minhas".

### P2
1. **p6, passo 2:** há vãos de cerca de 40 px entre a meta e o checkbox e entre o checkbox e "Informar meu Shielding". O card parece quebrado.
   - Use um gap de 12 px entre as linhas e 16 px antes dos botões.

### P3
2. **"Ver hunt ›" está no azul padrão.** Mude para text-2 sublinhado, como os outros links do site.

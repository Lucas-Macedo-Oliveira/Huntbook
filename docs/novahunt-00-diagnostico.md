# Nova hunt — diagnóstico da tela atual (29/12/2026)

Pedido do usuário (verbatim): "Na aba de Nova Hunt ... faça o máximo possível de esforço para reformular essa página de Nova Hunt. Pense no desafio que é preencher, colar o analyzer. Qual é a melhor forma de fazer com que o usuário preencha isso de maneira fácil? Ainda mais agora que tem um perfil que já tem salvos os personagens e etc. Eu quero que mantenha os visuais da Prey, etc. Caso necessário, não se prenda a isso. Mas quero que mantenha o formulário. O formulário tá legal, tá bacana, mas ... eu quero melhorar [o visual da página], quero deixar isso bonito, tá muito feio. Eu quero que fique bonito. Eu quero muito esforço nisso. Cozinha isso." Depois: "pense na minha tarefa no modo adversarial ... planejar e depois aplicar."

Capturas (conta de teste, analyzer de Vicious Squire colado):
- Desktop 1280×800: `C:\Users\User\.claude\projects\D--Bounty-Task-Rubinot\8f835e4c-585f-4775-8e98-ea411158899d\tool-results\mcp-Claude_Browser-blob-1798517469703-g0afqp.jpg`
- Celular 375×812 (só referência, o celular não é requisito): `C:\Users\User\.claude\projects\D--Bounty-Task-Rubinot\8f835e4c-585f-4775-8e98-ea411158899d\tool-results\mcp-Claude_Browser-blob-1798517479765-j9jqxa.jpg`

## Estrutura atual (wwwroot/index.html, seção `#v-hunt`)
Grade 5fr/7fr.
- Esquerda (sticky): textarea do Hunt Analyzer + card `#summary` (Duração, Raw XP/h, Balance, Abates, chips de criaturas).
- Direita, em ordem:
  1. `details` Personagem (select + level + vocação + "Novo personagem…" inline);
  2. card Bounty Task (criatura em "picks" com sprite das 3 mais abatidas + "Outra…", Elite, Abates);
  3. `details` Recompensa (dificuldade, raridade, abates pedidos, XP, BP, Elite BP, Forge Dust);
  4. `details` Instância (Não informar / Não / 100% / Parcial, hunt da wiki, redução, debuff de XP);
  5. `details` Prey (3 slots com visual próprio);
  6. `details` Charms (lista + seletor visual);
  7. `details` Talismã (4 % com stepper);
  8. `details` Equipamento (preset + paperdoll + editor de slot);
  9. barra sticky de salvar (Pública | Particular, botão, Ctrl+Enter, hint).
- O que já vem sozinho: a base da próxima hunt é a última (personagem, talismã, instância, prey, charms, equipamento, preset). O personagem salvo dá vocação/level. Do analyzer saem duração, XP, loot, criaturas e abates (a criatura da task é sugerida pelas 3 mais abatidas).

## Medidas
- Desktop vazio: 27 campos visíveis, página 888 px. Colado: 30 campos, 988 px. Todas as 7 seções começam fechadas.
- Celular colado: página 2.013 px. O textarea com o texto cru ocupa a 1ª tela inteira. A escolha da criatura (a única decisão obrigatória) só começa em 826 px, abaixo da dobra, e a barra sticky de salvar cobre parte do conteúdo.

## Problemas observados
1. Depois de colar, o texto cru continua ocupando o lugar mais nobre da tela (≈300 px no desktop, a 1ª tela no celular). O que importa já foi lido e resumido.
2. O resumo é uma lista de números crus ("2.011.077", "70.632") com pouco peso visual. Não parece o "momento de conferência" da hunt e usa formato diferente do resto do app, que usa "2,1kk".
3. A coluna direita tem 7 sanfonas iguais, com o mesmo peso. Não há hierarquia entre:
   - o que é obrigatório: a criatura;
   - o que muda toda hunt: recompensa, abates pedidos, instância;
   - o que quase nunca muda: talismã, prey, charms, equipamento, personagem.
4. "Recompensa da task" fica fechada e "Não preenchida". Ela alimenta Pontos/h, tempo da task e XP com a task, as estatísticas mais valiosas, e está escondida no mesmo nível do talismã.
5. Os resumos das sanfonas são texto cinza à direita ("Nenhum prey", "Não informada"). Fica difícil saber se está "igual à última hunt" ou "vazio de propósito".
6. A barra de salvar sticky + o aviso de 1ª vez + o hint de visibilidade ocupam ~110 px fixos e sobrepõem a última sanfona.
7. O visual geral é plano: cards iguais, sem ponto focal, sem estado "pronto para salvar". O usuário disse "tá muito feio".
8. O personagem fica numa sanfona fechada no topo da direita. Com o Perfil, ele raramente muda, mas é o contexto de tudo e deveria ficar claro sem ocupar espaço.

## Restrições (não negociáveis)
- **É um website para computador.** O usuário disse: "esse aplicativo não é para celular, é um website, então esquece o celular. Se isso for atrapalhar, esquece o celular. É para computador". Desenhe para telas de 1280 a 1920 px de largura, testando em 1280×800 e 1920×1080. O celular não é requisito: só não pode quebrar a ponto de ficar inutilizável.
- **Marca:** preto + vermelho #cf2329. O vermelho só aparece na borda selecionada, na aba ativa e no botão primário. Erro em --danger com texto. "nada chamativo", números curtos "2,1kk".
- **Formulário:** mantém todos os dados que salva hoje (nenhum campo some do modelo). O visual do Prey e dos Charms pode ser mantido ou melhorado.
- **Rubinot:** nunca aplicar fórmula ou regra do Tibia que o Rubinot não publicou. Não usar preços de itens.
- **Acessibilidade:** labels, foco branco, teclado (Ctrl+Enter salva), aria-live nos resumos, `prefers-reduced-motion`.
- **Técnico:** HTML/CSS/JS vanilla num arquivo só. Os ids e funções atuais (`fillForm`, `save`, `refreshAll`, `renderSummary`, `renderPicks`, `buildPrey`, `buildCharmPicker`, `renderDoll` etc.) podem ser reorganizados, mas a lógica de validação e de salvar continua.
- **Login:** hunt pública por padrão, rascunho no 401 e edição de hunt usam o mesmo formulário.

## Capturas extras (1280×800, sanfonas abertas)
- Prey com o slot 1 aberto e "Hero": `...\tool-results\mcp-Claude_Browser-blob-1798517536413-w631vx.jpg`
- Charms com o seletor aberto: `...\tool-results\mcp-Claude_Browser-blob-1798517542255-1h0waf.jpg`
- Equipamento (paperdoll vazio + preset): `...\tool-results\mcp-Claude_Browser-blob-1798517542255-ruiuxo.jpg`
- 1920×1080: `...\tool-results\mcp-Claude_Browser-blob-1798517518105-4e9dyc.jpg`. Ali o conteúdo ocupa 1.152 px no centro, com ~380 px vazios de cada lado, e tudo fica pequeno.

(`...` = `C:\Users\User\.claude\projects\D--Bounty-Task-Rubinot\8f835e4c-585f-4775-8e98-ea411158899d`)

## Ataque adversarial: cenários reais que a tela atual trata mal
1. **Colar.** O jogador acaba a hunt, dá Alt+Tab do cliente e aperta Ctrl+V. Se o foco não estiver no textarea (clicou em outra coisa, voltou de outra aba), nada acontece. Hoje o colar depende de mirar no campo.
2. **Colar a mesma hunt duas vezes.** O jogador não lembra se já salvou. Não existe aviso de duplicata, embora "Session data: From … to …" identifique a sessão de forma única.
3. **Trocar de personagem.** A base da próxima hunt é `hunts[0]`, a última hunt de QUALQUER personagem. Ao trocar o personagem, só o talismã vem da última hunt dele. Prey, charms, equipamento, preset e instância continuam os do outro personagem. Isso é um bug silencioso: salva setup errado.
4. **O personagem está escondido.** Ele define vocação, level, talismã e inventário, mas fica numa sanfona fechada, igual às outras. Errar o personagem estraga a hunt inteira.
5. **"Igual à última hunt" não aparece.** As sanfonas mostram "Nenhum prey" ou "Dano 2,5% · …". O jogador não sabe se aquilo é herdado (e confiável) ou um padrão vazio. Ele abre tudo para conferir, ou não confere nada.
6. **Task em várias hunts.** A recompensa só chega na hunt em que a task termina. Nas outras, a seção fica "Não preenchida". Ninguém sabe se deveria preencher. Copiar a XP/BP de uma hunt anterior contaria a recompensa em dobro (proibido). Dificuldade, raridade e abates pedidos podem se repetir na mesma criatura.
7. **Colar texto errado.** Party Hunt Analyzer, Loot Split ou texto qualquer. Hoje aparece só "Não reconheci um Hunt Analyzer". O Loot Split já detecta o caso inverso (solo colado lá).
8. **Momento de recompensa.** Colar uma hunt é o momento em que o jogador quer saber "foi boa?". O resumo atual mostra números soltos, sem comparação com as hunts anteriores dele na mesma criatura. O app já calcula médias e recordes (`recordsOf`, `renderVs`, `wavg`) na página da hunt.
9. **Erro de validação** abre a sanfona e foca o campo. Com 7 sanfonas, o jogador perde o contexto.
10. **Edição e rascunho.** O mesmo formulário edita hunts antigas (`fillForm(h, true)`) e restaura o rascunho após 401. Qualquer redesenho precisa manter esses fluxos.

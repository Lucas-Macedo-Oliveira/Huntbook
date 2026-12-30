# Guia de Build v1: charms por hunt (revisão de UX)

## Revisão da spec (29/12): **APROVADO COM AJUSTES**

A base é boa: a conta é honesta e mostra a fórmula, a fonte vem marcada 📘 TIBIA, a recomendação usa os charms que o personagem tem e a página funciona sem login. Abaixo, o que muda antes do código.

Conferi no `guia.json`: 783 criaturas e 446 hunts (7 sem level). **Em 286 das 783 criaturas (37%), dois ou mais elementos empatam na maior % de dano**, por exemplo Abyssal Calamary e Acid Blob. Duas criaturas têm elemento sem dado (null).

### Respostas às dúvidas
- **a) Uma página só, sem wizard.** No desktop, o jogador quer comparar hunts: clica numa, olha os charms, clica em outra. Um wizard esconde a lista toda vez. O layout fica:
  - no topo, a barra **"Quem caça"** numa linha só: chips dos personagens (avatar 32, nome, vocação e level) + "Sem personagem"; com "Sem personagem", aparecem no mesmo lugar o seg das vocações e o campo Level. Não tem botão "Ver hunts": a lista atualiza ao mudar;
  - embaixo, duas colunas: à esquerda a **lista de hunts** (cerca de 440 px, com rolagem própria); à direita o **painel de charms** da hunt selecionada. Sem hunt selecionada, o painel diz "Escolha uma hunt à esquerda" em text-3;
  - a barra de passos sai.
- **b) Filtro de level: mantenha "≤ meu level", ordenado do mais próximo para baixo.** A ordenação já faz o papel da faixa. A faixa do HuntFinder (do seu level até o dobro) tem outro sentido e confundiria. As 7 hunts sem level vão para o fim, com "lvl —". O checkbox "Mostrar hunts acima do meu level" fica.
- **c) Nem % solta, nem comparação relativa.** "+40% em relação ao Zap" depende de uma base que muda de linha para linha. Mostre o **dano em HP**, que é concreto e sai da mesma conta (chance × 5% × HP × resistência): **"≈ 51 de dano por ataque, em média"**, com "0,62% da vida" em text-3 ao lado. Para mostrar a diferença, ponha o **2º colocado** em cinza: "2º: Zap 3 · ≈ 45". A ordem usa a mesma conta, então nada muda no cálculo.

### P1 (antes de entregar)
1. **Empates.** Em 37% das criaturas não existe um único "melhor charm". Regra:
   - entre os charms empatados, recomende o que o personagem tem no maior nível;
   - se continuar empatado, a coluna diz "Empate: Wound, Zap, Freeze" (ícones 32 + nomes), sem escolher um ao acaso;
   - o resumo da hunt conta a criatura para cada charm empatado e avisa isso em uma linha;
   - criatura com elemento null mostra "sem dado de resistência" em text-3 e fica fora do resumo.
2. **Layout de uma página** como em (a). Teste em 1280×800: a barra, a lista e o painel cabem sem rolar a página inteira; só a lista e o painel rolam.

### P2
3. **Ícone de charm em 32 px**, que é escala inteira e o tamanho já usado em Personagens, não 24. As sprites de criatura também ficam em 32.
4. **A busca acha também o nome da criatura**, não só a hunt e a cidade. É o uso mais comum: "onde eu caço X?".
5. **URL sem expor personagem de outra conta:**
   - `?p=<id>` só vale se o personagem é da conta logada; nos outros casos é ignorado;
   - o link para compartilhar usa `#guia/<hunt>?v=<vocação>&l=<level>`;
   - o `<hunt>` é um id estável (slug), não o nome com espaços.
6. **Estrelas e dificuldade sem cor:**
   - estrelas em text-3 com aria-label "XP 3 de 5" e "Loot 2 de 5";
   - dificuldade como texto "dif. 3/5", nunca vermelha.
7. **"Seria bom ter" só quando o ganho vale:** apareça só se o charm que falta der ≥ 10% a mais de dano que o melhor que ele tem. Freeze 2 → Freeze 3 é só +10%, então decida pelo limiar e não mostre ganho de ruído.
8. **📘 TIBIA uma vez**, com o `confTag` no cabeçalho do painel, não em cada linha. O resumo diz "por criatura, sem peso de quantidade", porque a TibiaWiki não informa quantas criaturas de cada tipo há no local.
9. **Notas:** deixe visíveis só os avisos que pedem ação (charms com mais de 30 dias e personagem sem charms, com o link para Personagens). Fórmula, fonte, o que não entra na comparação e o Bestiário vão num `<details>` "Como calculamos".
10. **Lista:**
    - cada linha é um botão: ↑/↓ movem, Enter seleciona, e a linha escolhida tem a borda `--accent`;
    - 30 linhas + "Mostrar mais" ok;
    - até 5 sprites e "+N" quando houver mais;
    - o `guia.json` (179 KB) só carrega ao entrar em #guia.
11. **Nav com 8 abas:** confira em 1280 que "Guia" cabe sem quebrar a linha.

### P3
12. Se o usuário tem hunts naquele local no histórico, o resumo pode pesar pelas mortes reais. Use a mesma regra da Tier list: só criaturas com ≥ 10% das mortes e nunca somar entre locais diferentes. Pode ficar para a v2.

## Implementação (29/12): **APROVADO COM AJUSTES** (1 P1)

Item 7 decidido: o "Seria bom ter" entra com ganho ≥ 10% e dano ≥ 1 HP. Aceito.

Conferi em 1280×800, em `#guia/cobra-bastion?v=Knight&l=600`, só olhando (sem salvar nada):
- a página não rola;
- as sprites de 64 px aparecem em 32 (½, escala inteira) e o Spider em 32 nativo;
- o 📘 aparece uma vez;
- o resumo traz o aviso de empate.

### P1
1. **Rolagem horizontal na tabela em 1280.** A tabela tem 734 px num `.scroll` de 654 px. Você testou a tabela só em 1920. Quem estica a coluna "Melhor charm" (425 px) é o empate longo: "Empate: Curse 3, Divine Wrath 3, Enflame 3, Freeze 3, Wound 3 e Zap 3".
   - Use a mesma regra do "Seria bom ter": até 3 nomes + "(+N)", com a lista inteira no `title`/`.tip`.
   - Deixe o texto da célula quebrar linha.
   - A tabela tem que caber sem rolar para o lado em 1280 e em 1920.

### P2
2. **Criatura em que o melhor charm dá < 1 HP** (Spider, 20 HP):
   - mostre "charm irrelevante (pouca vida)" em text-3, sem ícone e sem "2º";
   - deixe essa criatura **fora do resumo**. Hoje o Spider faz o Enflame aparecer como "melhor em 3 de 4" no Cobra Bastion. É o mesmo critério de ≥ 1 HP do item 7.
3. **Ordem no "Seria bom ter" com empate:** ponha primeiro o charm que o personagem já tem em nível menor. Subir Zap 2 → 3 é mais barato que comprar um charm novo. Hoje vem "Curse 3 ou Divine Wrath 3 ou Enflame 3 (+2)" e o Zap 3 fica escondido no "+2".

### P3
4. Aberta pela URL, a hunt escolhida não aparece na lista quando está além das 30 primeiras linhas (Cobra Bastion para lvl 600), e então nenhuma linha fica com aria-current. Mostre-a na lista e role até ela.

## Ajustes da implementação (29/12): **APROVADO**
- P1, empate: até 3 nomes + "(+N)", com a lista inteira no title e a célula quebrando linha. Segundo o seu teste, scrollWidth − clientWidth = 0 em 1280 e em 1920.
- P2: "charm irrelevante (pouca vida)" fica fora do resumo. No "Seria bom ter", o charm que o personagem já tem vem primeiro (Zap 3).
- P3: a hunt aberta pela URL entra na lista, é rolada até ficar visível e recebe aria-current.
- Conferi no código (`index.html`: empate, "irrelevante" e o scrollIntoView da lista). Não consegui conferir na tela: o servidor estático :5081 não tem a API e, sem o stub no console, a página mostra "Não consegui carregar os dados do servidor".
- Quando o MySQL voltar, rode de novo o teste com a conta descartável, como você já planejou: em 1280 e em 1920, deslogado e com personagem.

### Teste com login real (29/12/2026): passou, passo 3 fechado
Conta descartável com 2 personagens: Ux Kina (Knight 600, Zap 2 / Wound 3 / Bless 2) e Ux Druida (Druid 250, sem charms). A conta foi apagada depois e o banco foi conferido: 0 usuários ux, 0 personagens e hunts órfãos.
- Sem nada na URL, o Guia abre no personagem mais recente.
- Ux Druida: aviso "Preencha os charms…", conta com todos no nível 3, meta "355 hunts de Druid até o level 250".
- Chip Ux Kina:
  - foco fica no chip, URL `?p=<id>`, meta "419 hunts de Knight até o level 600";
  - Cobra Assassin Zap 2 ≈ 41 / Cobra Scout Wound 3 ≈ 47 / Cobra Vizier Zap 2 ≈ 43 / Spider "charm irrelevante";
  - "Seria bom ter: Zap 3 ou Curse 3 ou Divine Wrath 3 (+2) · ≈ 45".
- "Sem personagem": aparecem o seg de vocação e o Level, e a URL vira `?v=Knight&l=600`.
- `?p=` de personagem que não é da conta é ignorado; vale o `v`/`l` da URL.
- 1280×800 e 1920×1080: tabela com scrollWidth − clientWidth = 0, página sem rolagem, sem rolagem horizontal.

## Alinhamento + busca inteligente (29/12): **APROVADO COM AJUSTES** (sem P1)
Conferi em localhost:5080 (servidor real), deslogado, em Asura Citadel/Sorcerer 400, a 1920 e a 1280, só olhando:
- **Tabela:** medi 5 linhas e o centro da 1ª linha e o bottom das 4 colunas batem em todas (diferença de 0 px); a tabela não rola para o lado e a página não rola.
- **Barra:** o seg de vocação e o Level têm 36 px e o mesmo centro (152).
- **Busca:** "dragon lord darashia" leva a Darama Dragon Lair, com o Dragon Lord primeiro nos ícones e a linha "Tem: Dragon Lord". O checkbox fica esmaecido e a meta diz "todos os levels". Aprovado.

### P2
1. **"Melhor charm" mistura linhas só com texto e linhas com ícone.** No empate só aparece texto, que começa no x 806; no vencedor único vem o ícone 32 + "Freeze 3", que começa no x 846. Na coluna isso parece desalinhado, e foi justamente a queixa do usuário. Use o mesmo padrão nas duas:
   - no empate, mostre os ícones 32 dos até 3 empatados (gap 4) e, depois deles, o texto "Empate (+N)";
   - os nomes completos ficam no title;
   - com isso, toda linha fica "ícone(s) + texto".

### P3
2. Ponha `spellcheck="false"` no campo de busca: o sublinhado vermelho do corretor aparece nos nomes de criatura e o vermelho é só da marca.

### Ajustes do diretor aplicados (29/12/2026)
- P2, "Melhor charm" alinhado:
  - empate e vencedor único seguem o mesmo padrão: ícones 32 (até 3, gap 4) + texto;
  - "Empate (+N)", com a lista inteira no title da linha e o nome em cada ícone;
  - os ícones ficam numa faixa fixa de 104 px, então o texto começa no mesmo x em todas as linhas: 928 px a 1280, 1220 px a 1920.
- P3: a busca tem spellcheck desativado.
- Casos que faltavam conferir:
  - "asura 300" dá 1 hunt (Asura Palace), "até o level 300";
  - "xyzzz" dá "Nenhuma hunt para “xyzzz”. Confira a grafia ou use menos palavras.";
  - 1280 e 1920 sem rolagem na tabela nem na página.

## Fonte oficial = lista de instâncias do Rubinot (29/12): **APROVADO** (1 P2)
- Decisão do usuário, aplicada: 135 hunts, as mesmas do HuntFinder. Os mobs vêm da lista e só o HP e as resistências vêm da TibiaWiki. A tag "📘 HP e resistências do Tibia (TibiaWiki)" diz exatamente isso. Conferi no `guia.json`: os 347 mobs têm dado.
- As 7 hunts sem equivalente ficam com "lvl —", no fim da lista e com o cabeçalho "Level e cidade ainda não conhecidos". É honesto e não inventa level. Aprovado.
- **Decisão sobre os nomes:** mostrar a grafia certa, com "of", "the", "and", "in" e "a" em minúsculo no meio do nome: "Priestess of the Wild Sun". É assim no jogo e no Rubinot. A chave da imagem continua a da TibiaWiki; só o texto exibido muda.
  - Hoje são 4 nomes: Priestess of the Wild Sun, Energuardian of Tales, Guardian of Tales e Cloak of Terror.
  - A busca continua sem diferenciar maiúsculas.
  - **P2:** aplicar isso antes de entregar.

## Só dados do Rubinot + distribuição de charms (29/12): **APROVADO** (2 P2)
Conferi em localhost:5080, a 1280, deslogado, em Cobra Bastion, só olhando:
- a tabela não rola para o lado e a página não rola;
- "loot −34% na instância" aparece em text-2 (cinza), não em vermelho;
- os inputs de abates/h são do tipo number e têm aria-label "Abates por hora de X";
- a hint diz de onde vêm os abates;
- cada charm aparece numa linha só;
- a distribuição aparece também em texto, abaixo da tabela.

A regra nova (1 Major por criatura e cada charm em uma criatura só) corrige o erro de recomendar o mesmo charm para todos. Distribuir pelo peso abates/h × vida × dano do charm por ataque é a decisão certa.

### P2
1. **Abates editados não são salvos, e a tela precisa deixar isso claro.** Quando algum valor for diferente do da fonte:
   - a hint ganha "(editado, não salva)";
   - aparece um link "Restaurar", que volta aos valores da média e recalcula.
2. **Hipótese do peso em "Como calculamos".** O peso supõe que os ataques numa criatura crescem com a vida dela, o que vale para alvo único. Em hunt de área (mago com muitos mobs juntos) o número exagera a diferença. Escreva isso em uma linha, para o jogador entender por que pode ajustar os abates.

## "Ideal" apagado + P2 aplicados (29/12): **APROVADO** (1 P3)
- O pedido do usuário está atendido do jeito certo:
  - a distribuição recomendada usa só os charms do personagem, então no exemplo dele o Freeze vai para a criatura 1 se render mais lá;
  - o "Ideal" é só informativo e não entra na conta.
- O visual cumpre "não atrapalhar":
  - fica uma linha abaixo, com ícone de 16 px (escala inteira) em grayscale e opacidade .45;
  - o texto fica em text-3 a 12 px, sem opacidade no texto, para manter o contraste;
  - só aparece quando é diferente do recomendado, e "(você tem 2)" mostra o caminho de subir o nível.
- Os P2 de "Restaurar", "(editado, não salva)" e a hipótese do peso foram aplicados.

### P3
1. Quando o ideal da criatura é um charm que o personagem tem, mas a distribuição dele o colocou em outra criatura, escreva "Ideal: Zap 3 (está em Cobra Scout)". Sem isso, o jogador pensa que não tem o charm.

Não testei logado com charms: aprovei pelo relato e pelo console.assert do cenário do usuário.

## Proposta: abas Roda / Vídeos / Como chegar com dados do intibia (29/12): **APROVADO COM AJUSTES**
- **a) Abas**, com `.seg sm` no topo do painel e o painel rolando sozinho, como hoje. Aba sem dado **some** em vez de ficar desabilitada, porque um title não é acessível e uma aba morta é lixo na tela. Charms aparece sempre. A aba fica na URL, ok.
- **b) XP/h sim, com "no Tibia global" e sem converter. Lucro/h fica de fora:** depende de preço de item e do loot sem o desconto da instância, e não mostramos preço. O usuário pediu "não encha de lixo", e esse número engana no Rubinot.
- **c) Vocação no topo, na barra "Quem caça"**, quando não há personagem. Ela vale para Roda e Vídeos, e é onde ficava antes.
- **d) O que cortar ou mudar:**
  1. a "linha de área" não pode depender de um limiar inventado de abates/h. Mostre sempre a lista de perks de área da vocação, com o título "Valem mais com muitas criaturas juntas", e ao lado a mediana de abates/h da hunt, para o jogador julgar;
  2. os textos das perks (por exemplo 25/40/70%) precisam vir do planner atual, depois do rebalanceamento de 16/06/2026. Coloque a data da fonte em "Como calculamos";
  3. abates/h dos vídeos como fallback nos Charms, ok. Como é Tibia global, a hint diz isso, como foi proposto;
  4. links externos (YouTube, intibia, tibiamaps) abrem em nova aba, com `rel="noopener"` e o ícone ↗;
  5. os cards de vídeo mostram 5 por vez e "Mostrar mais".
- Mande os prints de 1280 e 1920 depois de implementar.

## Abas Roda / Vídeos / Como chegar, implementação (29/12): **APROVADO**
- Os ajustes foram aplicados: abas na URL, aba sem dado some, vocação no topo, sem lucro/h, perks de área sem limiar inventado e links ↗ com noopener.
- Tirar a Divine Grenade foi certo: não afirmamos o que a fonte não diz.
- **Desvio aprovado:** a aba Roda aparece sempre. O "geral da vocação" é um dado real e já está rotulado como geral. Condições:
  - a frase "Nenhum vídeo de MS com a roda nesta hunt" é a primeira linha da aba, antes de qualquer número;
  - se a vocação não tiver nenhum vídeo com roda em nenhuma hunt, a aba some.
- Sem prints: aprovei pelo relato. Na próxima rodada, se precisar, abro eu mesmo a 1280 e a 1920.

## Proposta dos passos 4–6: RTC × RTC, animação e mapa (29/12): **APROVADO COM AJUSTES**
- **a) Aba "RTC × RTC" própria, com a animação dentro: ok.** A animação fica *abaixo* do resultado, para o número vir primeiro, e começa em tamanho compacto (cena de até 7×5 sqm). As sprites usam escala inteira.
- **b) Use a frase, não o índice A = 100:** "B: +12% de força e +30% de mana por turno, em relação a A".
  - "Força" ganha um title na 1ª ocorrência: "base power × alvos. Não é dano: a fórmula de dano não é pública".
  - Na tabela, a coluna "% da força" vale só dentro da mesma rotação, ok.
- **c) Um recorte só por andar, com todos os pontos numerados.** Se a rota muda de andar, faça um recorte por andar, em ordem. Um recorte por passo vira lixo visual.

### P1
1. **Animação sem barra de vida e sem morte.** Barra caindo e criatura morrendo mostram uma velocidade de matar que não sabemos calcular (não temos a fórmula de dano). Isso seria inventar dado. Mostre só:
   - o nome da magia;
   - os sqm atingidos;
   - um contador "alvos: 5".
   O resto da cena fica.

### P2
2. **Marcador do mapa sem vermelho.** A cor da marca é só para borda selecionada e botão primário. Use um anel branco (text-1) com o número dentro.
3. **Flash do elemento discreto:** opacidade ≤ .5 e cerca de 300 ms ("nada chamativo"). Com prefers-reduced-motion, a animação fica desligada, como foi proposto.
4. **Sem exportar o código RTC:** concordo. Não exportar é melhor do que exportar errado.

## Passos 4–6, implementação (29/12): **APROVADO**
- Os ajustes foram aplicados: sem barra de vida e sem morte, contador de alvos, flash .45 / 300 ms, anel branco no mapa, recorte por andar e a frase com o title em "força".
- O aviso "1?" sobre magia sem número de alvos é a honestidade que queremos. Aprovado.
- **a) Andar quase preto:** mantenha o recorte, porque tem pino da rota e esconder deixaria o passo sem mapa. Ponha embaixo uma linha em text-3: "O tibiamaps não tem o desenho deste andar; use os pinos e o texto." Andar **sem** pino não aparece.
- **b) A mesma magia em A e em B na tabela:** ok, cada tabela é a da sua rotação.

## Proposta RTC v2 (instantâneo + código que copia), animação no mapa e roda desenhada (29/12): **APROVADO COM AJUSTES**
Atende o que o usuário pediu: a resposta já vem pronta, sem entrada, e o botão primário é Copiar código.

- **a) Barra de vida só quando o personagem tem ML/skill preenchido**, com a legenda "Estimativa pelas regras do Tibia (o Rubinot pode divergir)".
  - **Sem ML: não use ML de referência.** Isso seria inventar o ritmo, e o P1 antigo continua valendo nesse caso. A animação roda sem barras e sem mortes, e embaixo aparece "Preencha o Magic level para ver o ritmo estimado" (link).
- **b) Fatias da roda em escala de cinza pelo preenchimento médio:** surface-2 vazia → text-3 → text-1 completa. Sem vermelho. As Revelações usadas ganham um contorno text-1. A legenda da escala fica embaixo da roda.
- **c) O que trava:**
  1. **O código copiado tem que importar.** Depois de trocar o nome e refazer o checksum, decodifique de volta num teste automático e compare com o preset. Se falhar, o botão fica desabilitado com o motivo, e nunca entrega um código quebrado.
  2. **Fonte visível:** "Preset do Tibia Watch (RubinOT), faixa lvl X–Y" embaixo do Helper.
  3. **Copiar:** usa `navigator.clipboard`, com `select()` como plano B. O "Copiado ✓" sai em `aria-live`. Se o clipboard falhar, o texto do código aparece selecionado.
  4. **"−4% de dano" em Outras opções só com ML.** Sem ML, mostre só o elemento e a origem, sem número.
  5. **Animação:** o mapa a 32 px/sqm é escala inteira. Pausar fica sempre visível. Com reduced-motion, começa desligada.

## RTC v2, animação no mapa e roda, implementação (29/12): **APROVADO**
- Os 5 ajustes foram aplicados:
  - o código passa no autoteste (572 de 572);
  - a cópia tem plano B e é anunciada em aria-live;
  - a fonte do preset aparece;
  - o % de dano só aparece com ML;
  - as barras e as mortes só aparecem com ML.
- A roda fica em escala de cinza, sem vermelho, e cada fatia tem title. Ok.
- P3: "faixa lvl 300–…" deve mostrar a faixa real, ou "300+" quando não houver limite de cima.

## Roda com os sprites do client + chão real da hunt (29/12): **APROVADO** (2 P2)
- Atende o pedido do usuário: a roda é igual à do jogo e do intibia, e a animação usa o chão real da hunt, com os bonecos andando.
- **Exceção da marca:** o vermelho e as outras cores dos domínios são conteúdo do jogo, como as sprites, e não o nosso accent. Aceito, mas só dentro do canvas da roda.
- Os sprites devem ficar em escala inteira: canvas 522 a 1×, nunca esticado.

### P2
1. **Teste a 1920 também.** O relato fala só de 1280. Confira o grid de 400 px + 1fr da Roda e a largura da cena do RTC.
2. **A roda precisa funcionar pelo teclado.** Hover não existe no teclado.
   - O canvas ganha tabindex: as setas percorrem as fatias, com um contorno text-1 na fatia ativa, e o painel ao lado mostra a mesma informação do hover.
   - O canvas ganha um aria-label com o resumo: "Roda do vídeo 1 de N, 1.542 pontos".

## Animação RTC refeita: efeito maior, boneco andando, kite (29/12): **APROVADO** (1 P2)
- Atende a crítica do usuário:
  - o quadrado de área saiu;
  - o efeito aparece em 2× ou 3×, com brilho redondo na cor do elemento;
  - o outfit anda nas 4 direções;
  - a distância corre, para, vira para o alvo e solta a magia, e EK/MK entram no bolo;
  - as criaturas vêm pelo caminho mais curto, olhando para onde andam.
- Continua certo: não solta magia no vazio ("esperando as criaturas chegarem"), barras só com ML, Pausar visível e reduced-motion desligado.

### P2
1. **As criaturas andam aos trancos.** `stepMobs` pula 1 passo a cada 3 (`(tick + o.ph) % 3 === 0`): a criatura anda 2 sqm, para 400 ms e anda de novo. Isso é o "esquisito" de que o usuário reclamou, porque no Tibia a criatura anda em ritmo constante.
   - **Ajuste:** dê às criaturas um passo uniforme mais lento, de 600 ms (a cada 6 quadros de 100 ms, defasado por `o.ph`), com `transition: left .6s linear, top .6s linear` no `.rtc-cr`.
   - O personagem continua com 400 ms, e o kite segue funcionando.

## Abas Charms | Informações, Roda só publicada, animação escondida (29/12): **APROVADO** (1 P2, 1 P3)
- Atende os pedidos:
  - a animação está escondida (o código fica);
  - a Roda mostra só os vídeos desta hunt com esta vocação e, sem nenhum, diz "Nenhuma roda de RP publicada para…";
  - Charms e Informações viraram abas separadas;
  - os ícones dos cantos da roda estão centrados no encaixe.
- **Comparação dos dois cards:** está certa.
  - "Quem caça aqui" exclui as suas hunts.
  - Cada card mostra N hunts, as horas e a faixa de level, o que deixa ver quando a amostra é pequena.
  - Os estados vazios explicam o que fazer e têm link.

### P2
1. **A linha "fora do Rubinot" (XP/h dos vídeos do Tibia global) sai de baixo dos cards.** Do jeito que está, ela vira um 3º número para comparar com os do Rubinot, que é instanciado e tem outro ritmo, e isso induz ao erro.
   - **Ajuste:** mova a linha para dentro do details "De onde vêm os números".

### P3
2. **Ícone de canto a 44 px:** se o sprite original não for 22 ou 44 px, a escala não é inteira. Desenhe com `imageSmoothingQuality = 'high'` para não serrilhar. O tamanho fica, porque foi pedido do usuário.

## Redesign v2: "Guia corrido" (conceito B) + Equipamento (29/12): **APROVADO COM AJUSTES**
- **O conceito B resolve o "muitas abas"** sem esconder a lista da esquerda. O build card no topo segue a regra *answer-first*. O conceito A fica descartado, pelos motivos do designer.
- **Seção sem dado continua na página:** aceito a inversão da decisão v1. Com índice, a fila fixa orienta melhor. Mas uma seção vazia fica só com o h3 e uma linha, sem min-height reservado.

### Ajustes
1. **Pular para uma seção não pode tremer.**
   - Ao abrir `#guia/<hunt>/<secao>` ou clicar no índice, desenhe a seção-alvo e todas as de cima **antes** de rolar.
   - Se um min-height estimado errar, a página "pula" depois que a seção desenha. O IntersectionObserver serve só para as seções abaixo do alvo.
2. **No máximo duas coisas sticky ao mesmo tempo, em qualquer largura:**
   - o hero de 48 px e o índice;
   - em ≥1600 px, também o card de 300 px, já que ali sobra espaço de lado e não de altura.
   - Confira em 1280×720: o conteúdo precisa ficar com pelo menos 560 px de altura útil.
3. **Teclas 1–8: corte.** Elas brigam com a digitação e ninguém pediu. Os links do índice e o foco no h3 bastam.
4. **Charms em 1280:** a mudança de "Dano por ataque" para a 2ª linha da célula está aprovada. Teste com o nome de criatura mais longo do site.
5. **No build card, "Copiar código" é o único primário da página.** Os "ver ↓" são links text-2.

### Equipamento: **dois bonecos + a lista das diferenças**, e não a tabela de 9 linhas
- Os bonecos lado a lado no layout de inventário do Tibia são o "bonito" que o usuário pediu e se leem de relance.
  - A ordem dos slots é a mesma nos dois.
  - O slot que muda ganha borda line-strong.
  - O ‹ › troca o vídeo.
- Rótulo embaixo de cada slot de 44 px não cabe. Por isso, **embaixo dos bonecos** vem a lista só do que muda, uma linha por slot: "Elmo: **X** (tem no banco · T2); o vídeo usa Y" / "Anel: o vídeo usa Y; você não tem".
  - O title e o aria-label de cada slot repetem essa frase.
- Se não muda nada: "Seu set é o dos vídeos."
- O "Set defensivo" entra como um seg pequeno, "Ofensivo | Defensivo", só quando o vídeo tem os dois.

## Guia corrido v2 implementado, revisão no navegador (29/12): **P1** (1 ajuste), o resto **APROVADO**
- Abri a página sem login, em 1280×800 e 1920×1080, e troquei a vocação de EK para RP no hero.
- **Está certo:**
  - o índice tem links de verdade com aria-current;
  - o clique rola, foca o h3 e faz replaceState para `/equip`;
  - o hero compacto (45 px) não cobre o h3, graças ao scroll-margin de 64 px;
  - "Copiar código" é o único primário;
  - os estados vazios de Números e Equipamento estão claros;
  - não há overflow horizontal.
- No console aparecem só três 404 de imagens externas; nenhum recurso local falhou.

### P1
1. **Em 1280×800 o painel fica com 420 px de altura e sobram ~250 px pretos embaixo.**
   - O inline style fica `height: max(420px, calc(100vh + -1268px))`: no rAF do `renderGuia`, `scrollHeight − innerHeight` mediu ~1110 px de "sobra" que não é rodapé.
   - Assim, abaixo do hero sobram ~330 px de conteúdo, e o build card (401 px) nem cabe inteiro.
   - Com `calc(100vh − 158px)` a sobra real é só o padding do `main.wrap` (72 px).
   - Em 1920 não acontece porque o segundo `set` não roda.
   - **Ajuste:** troque `const o = document.documentElement.scrollHeight - innerHeight; if (o > 0) set(t + o);` por `set(t + parseFloat(getComputedStyle(grid.closest('main')).paddingBottom))`. O painel fica com ~570 px em 800 de altura. Recalcule também no `resize`.

### P3
2. **"Ritmo" no build card, sem login:** "Você: —" diz pouco. Use "Você: entre para comparar", igual ao card de Números.

## v3 (29/12): "Loadout": uma tela, sem rolar, e o resto em gaveta ou modal
O usuário reprovou o v2: achou poluído, com muita informação e muito scroll. A versão v2 está em `versoes/2026-12-29-guia-v2-corrido`.

### Alternativas comparadas
- **A. Lista lateral larga (440 px) + loadout ao lado:** reprovado. Sobram 744 px a 1280. A roda de 260 px e três colunas não cabem, e voltaríamos às abas ou ao scroll.
- **B. Lista vira um seletor (combobox) no topo + loadout com a largura toda:** reprovado. É o que mais ganha espaço, mas mata a lista, que foi a única parte que o usuário elogiou ("o canto esquerdo tá bom"). Navegar entre hunts vizinhas também passaria a custar 2 cliques.
- **C. ESCOLHIDO: lista estreita (232 px) + loadout bento de 3 colunas sem scroll + 3 gavetas.**
  - Mantém a lista, que é o elogio do usuário.
  - Corta 5.750 px de conteúdo para uma tela.
  - Só tem 2 níveis: a tela e a gaveta ou o modal.
  - A roda cabe legível (260 px a 1280).
  - Bate com a pesquisa de mercado (op.gg, Mobalytics, Maxroll).

### Princípios (trava, cada um vale como P1)
1. **Cada informação aparece em um lugar só.** O "por quê" vai em ⓘ (title + popover no foco), nunca em parágrafo.
2. **A tela não rola.** Só rolam a lista de hunts, as gavetas e o modal.
3. **"Entre na conta" aparece uma vez só, na faixa de veredito.**
4. **"Como calculamos" e "Tibia global" aparecem só dentro de ⓘ ou da gaveta Informações.**
5. **Vermelho #cf2329 só em três lugares:** a hunt selecionada (borda), o seg ativo e "Copiar código", o único primário.

### Layout
- **Cortes:** o título "Guia de Build" sai, porque a aba "Guia" do menu já diz onde a pessoa está. Saem também o índice e o hero sticky.
- A página do Guia usa `main` com padding-bottom de 24 px, e não de 96. A altura da grade é `100vh − 88 − 24`: header de 64 + margem de 24 em cima, 24 embaixo.

| | 1280×800 | 1920×1080 |
|---|---|---|
| Largura útil | 1232 | 1552 (a largura de hoje) |
| Lista | 232 | 280 |
| Painel (gap 16) | 984 (padding 20 → 944 internos) | 1256 (→ 1216 internos) |
| Altura da grade | 688 | 968 |
| Barra de contexto | 52 | 56 |
| Faixa de veredito | 36 | 40 |
| Bento (3 colunas, gap 16) | 3 × 304, altura ~528 | 3 × ~395, altura ~800 |
| Rodapé (gavetas) | 40 | 40 |
| Roda | 260 | min(coluna − 32, 360) |

- **Lista de 232 px:** cada hunt ocupa uma linha de 36 px, com o nome (ellipsis + title) e o loot % à direita em text-2. **Os sprites das criaturas saem da lista**, porque já aparecem no painel.
  - A busca continua no topo, e as setas ↑↓ continuam funcionando.
  - Uma hunt sem nenhum vídeo para a vocação escolhida fica em text-3 e não some.
  - A seleção é a borda accent de hoje.

### Barra de contexto (52 px, 1 linha)
- **À esquerda:**
  - o nome da hunt em 18 px/600;
  - os chips em text-2: "loot −34%", "lvl 250+" (do vídeo; some se não houver) e os sprites das criaturas, 24 px, no máximo 5, + "+N".
- **À direita:**
  - **deslogado:** o seg da vocação (EK RP MS ED MK);
  - **logado:** o botão "avatar 24 + Nome · RP 600 ▾", com o popover dos personagens e a vocação. É o que já existe hoje (Esc fecha e o foco volta).

### Faixa de veredito (36 px, 1 linha, surface-2, borda line)
Mostra um resumo: o que o personagem já tem e quanto rende.
- **Logado com personagem:** "**Pronto: 6 de 9** itens · roda ✓ · charms 2 de 3", depois um separador, "XP/h 6,1kk · você 5,0kk (−17%)" e um ⓘ.
  - **"Pronto" conta só os itens:** um slot está ok se o personagem tem o item sugerido, equipado ou no banco.
  - Roda e charms aparecem com ✓ ou "x de y", mas o site não sabe a roda nem os charms do personagem. Por isso ficam como **checklist manual**: o clique marca e o estado fica salvo por personagem e por hunt (localStorage). shortcut: localStorage, migrar para o banco se o usuário pedir.
  - O XP/h só aparece se houver hunts públicas; o "você" só aparece se ele já colou um Hunt Analyzer.
  - O clique nos números abre a gaveta Informações.
- **Deslogado:** "Build de **KsGamer · lvl 690** (1 de 3 vídeos) · XP/h 6,1kk" + o link "Entre para ver o que falta no seu set". É o único "entre" da página.
- **Hunt sem nenhum dado para esta vocação:** "Ainda não há build de RP publicada para Cobra Bastion." As vocações com build aparecem como links: "Tem para: EK, MS". O bento não aparece, e o rodapé de gavetas fica.

### Bento: 3 colunas, cada uma com h3 de 13 px em text-2 e no máximo 528 px
**Coluna 1: Equipamento**
- **Paperdoll único** no layout do inventário do Tibia: 3 colunas × 4 linhas com slots de 52 px e sprite de 32 (cabe em 208 px de altura).
  - Linha 1: amuleto, cabeça, —.
  - Linha 2: arma, armadura, escudo.
  - Linha 3: anel, pernas, munição/extra.
  - Linha 4: —, botas, —.
  - A mochila fica de fora.
- **Seg acima do boneco, que troca o set mostrado:**
  - logado: "Para você | Vídeo";
  - deslogado: só o vídeo.
  - No modo Vídeo aparece "‹ Vídeo 1 de 3 ›" (canal · lvl).
  - Se o vídeo tiver 2 sets, aparece também "Ofensivo | Defensivo" (12 vídeos).
- **Selos no canto inferior direito do slot (12 px, sem cor, só text-1/text-3):**
  - ✓ = você tem;
  - B = está no banco;
  - borda tracejada line-strong = você não tem;
  - tier "T2" no canto superior.
- **O clique ou Enter no slot abre um popover de 280 px:**
  - "Os vídeos usam: X (2×), Y (1×)";
  - "Você tem: Y · banco · T2";
  - "Sugestão: Y (o mais usado que você tem)".
  - Esc fecha e devolve o foco.
- **Abaixo do boneco:** no máximo 3 linhas "Falta: **Amuleto** (Enchanted Sleep Shawl)…" + "+N", que abre o popover do 1º slot que falta. Se não falta nada: "Seu set é o dos vídeos."
- **Vazio:** "Nenhum vídeo mostra o set de RP aqui." (a cobertura de equipamento é de 100%; o vazio só aparece numa hunt sem vídeo, e aí a faixa já cobre).

**Coluna 2: Roda**
- Miniatura de 260 px: o canvas atual numa escala menor, com `imageSmoothingQuality = 'high'` (exceção à escala inteira, aceita para a miniatura). Sem hover de fatia.
- Embaixo, até 3 linhas de texto: "661 pontos" e as revelações com o estágio ("Divine Grenade 1 · Divine Empowerment 1").
- O botão "Abrir roda" (comum, não primário) e o clique na miniatura abrem o **modal** de 560 px com:
  - a roda a 522 px em 1× (com o teclado e o painel de fatia que já existem);
  - "‹ Roda k de n ›" (autor · lvl);
  - os detalhes.
- **Vazio:** "Nenhuma roda de RP publicada para esta hunt."

**Coluna 3: Charms (em cima) + RTC (embaixo)**
- **Charms:** uma linha de 36 px por criatura: sprite 32 · nome (ellipsis) → ícone + "Curse 3" (Major) e, se houver, "· Minor".
  - No máximo 6 linhas; acima disso, "+N" abre a gaveta Informações.
  - Sem dano por ataque e sem frase de distribuição.
  - O ⓘ do h3 explica "1 charm por criatura".
  - **Vazio:** "Nenhum vídeo mostra charms de RP aqui."
- **RTC:**
  - Linha 1: os ícones das magias em ordem (24 px), com o nome no title.
  - Linha 2: os nomes em text-2, numa linha com ellipsis.
  - Linha 3: o botão **"Copiar código"**, o único primário, com o "Copiado ✓" em aria-live, igual a hoje.
  - Sem tabela, sem mana/turno e sem curas.
  - **Vazio:** "Nenhuma rotação de RP publicada aqui." Nesse caso não há primário na página, e isso está ok.

### Rodapé: 3 botões de gaveta (40 px, .btn sm, à esquerda)
"Informações" · "Como chegar" · "Vídeos (3)". O contador de Vídeos some quando não há vídeo, e o botão fica desabilitado.

**Gaveta:** sai da direita, com 480 px a 1280 e 560 a 1920, por cima do painel (a lista fica visível).
- `role="dialog"` + aria-modal, com foco preso dentro.
- Esc ou o × fecham e devolvem o foco ao botão.
- Rola por dentro.
- **Uma gaveta por vez.**

O que vai em cada gaveta:
- **Informações:**
  - os 2 cards "Quem caça aqui · RP" × "Você", com os mesmos números e vazios de hoje;
  - a tabela Criaturas: HP · XP · Toma mais de · Resiste a · Abates/h (RP | você), e o Abates/h editável de Charms fica aqui;
  - no fim, "De onde vêm os números" (que inclui a referência do Tibia global).
- **Como chegar:** o recorte por andar e os passos de hoje.
- **Vídeos:** a lista dos vídeos (autor · lvl · XP/h · link ↗). O clique em "Usar este" troca o vídeo mostrado no paperdoll, na roda e nos charms, e fecha a gaveta.

### URL e deep link
- O formato é `#guia/<hunt>[/<painel>]`, com painel = `info | rota | videos | roda`: os 3 primeiros abrem a gaveta, e `roda` abre o modal.
- Fechar volta para `#guia/<hunt>` com replaceState.
- Âncoras antigas do v2: `charms | equip | rtc` caem no painel sem nada aberto, e `numeros | criaturas` abrem `info`.
- O vídeo escolhido **não** vai na URL. shortcut: se pedirem link para um vídeo, adicionar `?v=k`.

### Teclado e a11y
- **Ordem do Tab:** busca → lista (↑↓) → barra de contexto → faixa → slots (grade com tabindex itinerante e setas) → miniatura da roda → charms → Copiar → rodapé.
- Todo ⓘ é um `<button>` com aria-describedby, e o popover abre no foco ou no clique.
- Cada slot tem aria-label: "Cabeça: Falcon Coif, você tem no banco, T3".
- Sem atalhos de número.

### Ordem de implementação
- **P1:**
  1. layout da grade e altura sem scroll em 1280×800;
  2. lista estreita;
  3. barra de contexto + faixa;
  4. as 3 colunas com os vazios;
  5. gavetas + URL;
  6. remover índice, hero, título e as repetições dos princípios.
- **P2:**
  7. popover do slot + "‹ Vídeo k de n ›";
  8. modal da roda;
  9. checklist manual de roda e charms na faixa.
- **P3:**
  10. Ofensivo | Defensivo;
  11. hunt sem dado em text-3 na lista.
- **Aceite:**
  - em 1280×800 e 1920×1080, o `.gpanel` tem `scrollHeight === clientHeight`, para EK, RP e MS, deslogado e logado;
  - nada de overflow horizontal;
  - sem erro no console;
  - eu reviso no navegador antes de entregar.

## v3 "Loadout" implementado, revisão pelas capturas (29/12): **P1** (1 ajuste) + 1 P2 + 1 P3; o resto **APROVADO**
- Revisei as 10 capturas em resolução real.
- **O que cumpre:**
  - a tela não rola em 1280×800, 1920×1080 e 1280×720;
  - a lista estreita;
  - a faixa de veredito;
  - o paperdoll com selos (✓, B, tracejado e tier);
  - o popover do slot, que é claro;
  - o modal da roda a 522 px;
  - os vazios em 1 linha;
  - um vermelho só ("Copiar código").
- Isto responde ao "poluído / muito scroll".
- **Os 7 desvios estão aceitos:**
  1. gaveta de 560/640;
  2. `<dialog>` modal com a lista inerte;
  3. bento com Charms e RTC calculados mesmo sem vídeo, que é útil;
  4. gaveta RTC por "Ajustar";
  5. só o Major;
  6. a faixa deslogada;
  7. as pílulas do checklist.

### P1
1. **A tabela Criaturas da gaveta Informações corta a última coluna** (info1280: "físico 80%, i…", "imune a terr…"). Isso esconde a fraqueza, que é justamente o dado que o usuário pediu.
   - **Ajuste:** em `Toma mais de` e `Resiste a`, use `white-space: normal; overflow-wrap: anywhere`, com um elemento por linha (`<br>` entre eles).
   - HP e XP ficam com `width: 1%; white-space: nowrap`.
   - O wrapper da tabela não pode ter overflow horizontal: confira `scrollWidth === clientWidth` na gaveta.

### P2
2. **"Vídeos (5)" conta as outras vocações.** Com EK escolhido, há 1 vídeo de EK, e o card não mostra "‹ k de n ›" (correto para n = 1), mas o botão promete 5.
   - **Ajuste:** o botão mostra só a vocação escolhida: "Vídeos (1)". Sem vídeo dela: "Vídeos (0)" habilitado, porque a gaveta já lista "Outras vocações". O contador das outras fica só dentro da gaveta.

### P3
3. **A 1920 sobra muito vazio nos cards Charms e Equipamento.** Com os slots de 76 px já aplicados, isso melhora. Também alinhe o boneco ao topo (logo abaixo do seg), e não ao centro vertical.

## v4 (29/12): fusão "Hub + Preparação": a lista do A, o hero do A (mais baixo) e a Preparação do B
O v3 está salvo em `versoes/2026-12-29-guia-v3-loadout`. O usuário pediu: "após selecionar a hunt, ocupe a tela toda, com abas; grande, magnífico".

### Julgamento dos 3 mockups
- **A "Hunt Hub":**
  - É o único que tem o **estado lista** de verdade: uma tabela larga com filtros, que é a lista que o usuário gostou, crescida.
  - O cartão **"Vale a pena?"** atende o 1º item da ordem de decisão dos jogadores.
  - Os chips de vídeo funcionam como filtro.
  - **Contra:** o hero tem 250 px e espreme a Build a 1280×800. A roda fica numa coluna de 340 px.
  - **Inventou:** cidade, "Instância 37" e as miniaturas das hunts.
- **B "Preparação como no client":** é o mais "magnífico" para este público.
  - A **roda gigante no centro**, o paperdoll à esquerda, os charms à direita e o **RTC como action bar** embaixo leem como o client.
  - Tem só 3 abas.
  - **Contra:** não tem o estado lista, os números ficam pequenos no canto, e há espaço morto embaixo do paperdoll.
  - **Inventou:** o preço "~38kk no market" e o Minor para todas as criaturas.
- **C "sem abas, com inspetor":** é limpo, mas contraria o pedido explícito de abas. O inspetor lateral repete a gaveta do v3, que o usuário já viu.
  - **Descartado.** Aproveito dele só o rótulo "Para completar".
- **Decisão: a fusão A+B.**
  - Do A: o estado lista, o hero com "Vale a pena?" e os chips de vídeo.
  - Do B: a Build com paperdoll | roda central | charms e a action bar do RTC.
  - Do B também: as 3 abas.

### Estados e URL
- `#guia` = **estado lista** (tela cheia).
- `#guia/<hunt>` = **estado hunt**, com a aba Build.
- `#guia/<hunt>/criaturas` e `#guia/<hunt>/rota` = as outras abas.
- `#guia/<hunt>/roda` = o modal da roda; só existe a 1280.
- As âncoras do v2 e do v3 continuam valendo:
  - `info`, `numeros` e `criaturas` → criaturas;
  - `equip`, `charms` e `rtc` → Build;
  - `videos` → Build.
- O vídeo escolhido **não** vai na URL (decisão do v3).

### Estado lista (`#guia`)
- **Topo:**
  - "Guia" (h1, 28 px) e "135 hunts do Rubinot · ordem das instâncias" em text-2;
  - à direita, a busca de 360 px (atalho `/`).
- **Chips de filtro** (o selecionado com borda accent): "Todas 135" · "Com vídeo de {voc} N" · "Com roda N" · "Já cacei N" (só logado).
- A {voc} vem do personagem ou do seg de vocação, que fica à direita dos chips quando a pessoa está deslogada.
- **Tabela** com linhas de 56 px e colunas:

  | Hunt | Level | Criaturas | Vídeos | Roda | XP/h Rubinot | Seu XP/h | › |
  |---|---|---|---|---|---|---|---|

  - **Hunt:** o nome em 15 px/600 + o loot −X% em text-2 embaixo. Sem cidade e sem miniatura.
  - **Level:** o menor level dos vídeos + "+", ou "—".
  - **Criaturas:** sprites de 32 px, no máximo 4, + "+N".
  - **Vídeos:** 5 mini-badges de vocação. Se a vocação tem vídeo, o badge fica em text-1 com borda line-strong; se não, em text-3.
  - **Roda:** • se há roda da {voc}, senão "—".
  - **XP/h Rubinot:** a mediana das hunts públicas do site, ou "—".
  - **Seu XP/h:** só logado.
- A linha inteira é um link para `#guia/<hunt>`. ↑↓ movem o foco e Enter abre.
- A tabela é a única coisa que rola, e o cabeçalho é sticky.
- **Vazio da busca:** "Nenhuma hunt com '{q}'. Busque pelo nome ou por uma criatura."

### Estado hunt: o que fica sempre visível nas 3 abas
**Hero** (surface, borda line, raio 12):
- Altura: 1280 = **148 px**, 1920 = **184 px**.
- **Fundo:** o recorte do tibiamaps no pino da hunt (`GI.rotas[h].pin`), a 2×, com `opacity .22` e um gradiente preto da esquerda para a direita. Sem pino, fica o fundo liso.
- **Linha 1:** "← Hunts" (volta para `#guia` e restaura a rolagem e o foco da lista), "‹ ›" (a hunt anterior e a próxima na ordem da lista filtrada) e "Trocar hunt ▾" (combobox com busca, Ctrl K).
- **Linha 2:** o nome em **40 px** (1920: **52 px**), seguido das criaturas em 48 px (1920: 64), no máximo 5, + "+N".
- **Linha 3:** "loot −34% · level 690+ · 3 criaturas" em text-2.
- **Linha 4: chips de vídeo da {voc}**, que são o filtro que comanda o set, a roda e o Minor:
  - "▶ RP 690 · 7,9kk/h global"; o selecionado tem borda accent.
  - O clique escolhe o vídeo, e o ▶ abre o YouTube ↗.
  - No máximo 4 chips + "+N" (popover).
  - **Vazio:** "Nenhum vídeo de MS aqui · tem para: RP, EK", em que as vocações são botões que trocam a {voc}.
- **À direita: cartão "Vale a pena?"**
  - 1280: 380×112; 1920: 440×136.
  - Dois números grandes (28 px; 1920: 34 px): **XP/h Rubinot** e **Lucro/h Rubinot** (as medianas das hunts públicas do site), com "N hunts" em text-2.
  - Embaixo vem a linha "Você: 6,1kk XP/h (−10%)" (só logado e com Hunt Analyzer colado), seguida de "Vídeo: 7,9kk · Tibia global" em text-3, com ⓘ.
  - **Vazio:** "Ninguém publicou esta hunt no Rubinot ainda". Se houver vídeo, a linha do vídeo continua. Deslogado, a última linha é "Entre para comparar com o seu", o único "entre" da página.
- **No canto superior direito do hero:** o seletor de personagem (logado) ou o seg de vocação (deslogado), igual ao v3.

**Barra de abas** (48 px, logo abaixo do hero, sticky):
- `role=tablist`: **Build** (padrão) | **Criaturas e lucro** | **Como chegar**.
- A aba ativa tem um sublinhado accent de 2 px.

### Aba Build (sem scroll a 1280×800 e 1920×1080)
| | 1280×800 | 1920×1080 |
|---|---|---|
| Topo do conteúdo (header 88 + hero + 12 + abas) | 88+148+12+48 = 296 | 88+184+12+48 = 332 |
| Action bar RTC (embaixo) | 84 | 96 |
| Área das 3 colunas | 800−296−84−24−12 = **384** | 1080−332−96−24−12 = **616** |
| Colunas (largura útil 1232 / 1552, gap 16) | 280 · 1fr · 320 | 360 · 1fr · 400 |
| Roda | 384 (escala .73, smoothing high) | **522, em 1×** (cabe em 616) |

- **Esquerda: Equipamento.**
  - O paperdoll do v3 (3×4), com slots de 52 px a 1280 e de 76 px com sprite de 64 a 1920.
  - O seg "Para você | Vídeo" (logado) e os selos ✓/B/tracejado/tier ficam como no v3.
  - O popover do slot é o do v3.
  - **Embaixo:** "Para completar" (o termo do C), com no máximo 3 linhas "**Amuleto**: Enchanted Sleep Shawl · você não tem" + "+N".
  - **Deslogado:** só o set do vídeo e "Entre para ver o que falta" (o mesmo link do hero, não duplicar: aqui vai sem link, em text-3).
- **Centro: Roda.**
  - A roda real (`gWheelDraw`, com as fatias acesas) centralizada, e embaixo dela as revelações em chips: ícone + nome + "estágio N".
  - O total de pontos fica no centro da roda, em 22 px (como no B).
  - A 1920, hover e setas mostram a fatia num tooltip.
  - A 1280, o clique abre o modal de 522 px (`#…/roda`).
  - **Vazio** (o vídeo escolhido não tem roda): um card tracejado "Nenhuma roda de {voc} publicada para esta hunt." + "Vídeos com roda: Falcon Bastion, …" (até 3 hunts com roda da {voc} e level parecido, que são dados reais).
- **Direita: Charms.**
  - Um card de 56 px por criatura: sprite 48 · nome · "fraca a Fogo 115%" (do criaturas.json) · ícone do **Major calculado** + "nível 3".
  - Se o vídeo escolhido tem `g.ch`, entra um 2º ícone com o **Minor do vídeo**, com um selo "vídeo" e o title "Minor usado por {canal} no vídeo". Sem `g.ch`, o Minor não aparece.
  - No máximo 6 cards (1280: 5) + "+N" → aba Criaturas.
  - Rodapé em text-3: "Calculado pelos abates/h da aba Criaturas".
  - **Checklist do v3:** "✓ tenho estes charms" no fim (só logado, em localStorage).
- **Embaixo: action bar do RTC** (surface, borda line, 84/96 px):
  - "RTC · ordem de uso", depois os ícones das magias em **48 px** (1920: 56), numerados no canto, com o nome no title, e as curas separadas por um divisor.
  - À direita: "Level [600 ▾]", "Tabela de magias" (botão comum que abre a gaveta RTC do v3) e **"Copiar código"**, o único primário.
  - **Vazio:** "Nenhuma rotação de {voc} para este level." Nesse caso o primário some.
- **Hunt sem nenhum vídeo da {voc}:**
  - as colunas Equipamento e Roda viram **um** card tracejado com a largura das duas: "Ninguém gravou esta hunt de {voc} ainda. Charms e magias foram calculados para você." + as hunts de level parecido com vídeo;
  - Charms e RTC continuam, porque são calculados.

### Aba "Criaturas e lucro" (rola dentro do painel)
- Os 2 cards "Quem caça aqui · {voc}" × "Você" (do v3).
- A tabela Criaturas: HP · XP · Fraca a · Resiste a · Abates/h (editável) · Abates/h seu. As fraquezas quebram linha e não cortam (P1 do v3).
- No fim, "De onde vêm os números".

### Aba "Como chegar"
O recorte por andar + os passos de hoje, em 2 colunas a 1920: os mapas à esquerda e os passos à direita, com largura máxima de 560.

### Marca
O vermelho fica em 4 lugares:
- a borda do chip de filtro ou de vídeo selecionado;
- o sublinhado da aba;
- a borda do slot ou da hunt em foco de seleção;
- "Copiar código".

O ouro e as cores da roda são conteúdo do jogo, dentro do canvas.

### Teclado e a11y
- **Lista:** `/` busca; ↑↓/Enter nas linhas.
- **Hunt:**
  - Esc (sem diálogo aberto) = "← Hunts", e o foco volta à linha da hunt;
  - Alt+← / Alt+→ = hunt anterior/próxima;
  - Ctrl K = Trocar hunt.
- As abas seguem o padrão ARIA (setas ←→, Home e End, tabpanel com aria-labelledby).
- A grade de slots usa tabindex itinerante (v3).
- A roda é focável, com aria-label "Roda de {canal}: 661 pontos, revelações …".
- Cada chip de vídeo é um botão com aria-pressed; o ▶ é um link separado com aria-label "Abrir vídeo no YouTube".
- O cartão "Vale a pena?" tem aria-live=off, porque não muda sozinho.

### Prioridades
- **P1:**
  1. estado lista (tabela, filtros, busca) e a ida e volta com a rolagem restaurada;
  2. hero com "Vale a pena?" e os chips de vídeo comandando o set, a roda e o Minor;
  3. abas + URL;
  4. Build sem scroll nas duas resoluções (aceite: o painel da Build tem `scrollHeight === clientHeight`);
  5. todos os vazios acima;
  6. remover a lista lateral (ela vira o estado lista).
- **P2:**
  7. action bar RTC com Level e gaveta;
  8. fundo do tibiamaps no hero;
  9. ‹ › e Ctrl K;
  10. modal da roda a 1280.
- **P3:**
  11. "Já cacei" e "Seu XP/h" na lista;
  12. "Como chegar" em 2 colunas a 1920;
  13. "Vídeos com roda" no vazio da roda.
- **Só dados reais:**
  - **sem** cidade, instância, preço de market e miniatura inventada;
  - o Minor só vem do vídeo, marcado como "vídeo";
  - todo XP/h de vídeo leva "Tibia global".

## v4 "Hub + Preparação" implementado (29/12): **P1** (1 ajuste) + 2 P2; o resto **APROVADO**
- Revisei as capturas de 1280, 1280×720 e 1920.
- **Cumpre o pedido** ("após selecionar, ocupa a tela toda, com abas, magnífico"):
  - lista em tela cheia;
  - hero com o fundo do tibiamaps;
  - nome grande;
  - chips de vídeo;
  - "Vale a pena?" com o vazio honesto e o "Tibia global";
  - 3 abas;
  - Build sem scroll;
  - action bar do RTC;
  - Minor só com o selo "vídeo";
  - vermelho só onde a regra permite.
- **O que ficou de fora fica como P3, e não P1:** Ctrl K, tooltip de hover, checklist, curas separadas e "Como chegar" em 2 colunas. A lista com ‹ › e Esc já cobre a troca de hunt.
- O personagem e a vocação na barra de abas, em vez do hero: aceito.

### P1
1. **A roda fica pequena demais a 1280×800 (~240 px) e a 1280×720 (~190 px).** A pesquisa fixou ≥ 260 para a roda ser legível. Ela é o centro "magnífico" do conceito.
   - **Ajuste:**
     - "661 pontos" sai do chip e vai para a direita do título do card ("RODA DO DESTINO ………… 661 pontos", 13 px em text-2);
     - as revelações viram **uma** linha de texto de 18 px (ícone 16 + "Divine Grenade 1 · Divine Empowerment 1", com ellipsis e title), no lugar dos 2 chips.
   - **Meta:** a roda ≥ 280 px a 1280×800 e ≥ 240 a 1280×720 (no modo compacto). Meça `canvas.getBoundingClientRect().width`.

### P2
2. **A captura `v4-list-1280.png` (deslogado) saiu em "Carregando…".**
   - Recapture com a espera de 8 s.
   - Se o "Carregando…" passar de 1 s num carregamento real, troque-o por um esqueleto da tabela: 8 linhas de 56 px em surface-2, para a tela não piscar vazia.
3. **Charms a 1280: o texto "Freeze 3 · Adrenaline…" corta.** Quando houver Minor do vídeo, quebre em 2 linhas: "Freeze 3" e embaixo "Minor: Adrenaline Burst", em text-2. O card cresce de 56 para 64 px. Confira que a coluna continua sem scroll com 5 criaturas.

## v4: aba Vídeos + chips sem ▶ (29/12): **APROVADO** (1 P3)
- Atende o pedido: o ▶ saiu do chip e a aba "Vídeos" tem o player embutido.
  - O chip agora é só um botão com aria-pressed que escolhe o vídeo.
  - A ordem das abas é Build | Vídeos | Criaturas e lucro | Como chegar, e a URL é `/videos`.
  - O player usa youtube-nocookie, sem autoplay, e preenche a altura que sobra (~330 px a 1280, ~590 a 1920). A página não rola.
  - A lista à direita fica sincronizada com o chip do hero, e o rodapé explica que o vídeo monta a Build.
- **"Time 953" está certo:** não chamar de MS o vídeo filmado por um ED é dado honesto.
- O P1 anterior está resolvido: a roda tem ~280 px a 1280×800, com os pontos no título e as revelações numa linha.
- O vazio com links para a aba Vídeos de outras hunts: ok.
- **Antes de entregar:** o iframe só pode ser criado quando a aba Vídeos abre (nunca na Build), para não carregar o YouTube sem a pessoa pedir. Confirme isso.

### P3
1. **Chip e card "Time N":** ponha o title "Vídeo de time: a roda e o set são de quem filmou". Se o intibia trouxer a vocação de quem filmou, mostre "Time · ED 953".

## v4.1 abas (29/12): Equipamento, Roda e Charms com aba própria; a Build vira "Resumo"
O usuário pediu: "separe as rodas também de charms, equipamento e roda; pense o UX/UI de cada uma".

### Abas, ordem e nomes
**Resumo** ┊ **Equipamento · Roda · Charms** ┊ **Vídeos · Criaturas e lucro · Como chegar**
- São 7 abas em 3 grupos, separados por um divisor vertical de 1 px (line, 20 px de altura): "o que levar" e "a hunt".
- Furar o "máx 3–4" foi pedido explícito do usuário. Os grupos devolvem a leitura em 3 blocos.
- Cabe a 1280: ~700 px de abas + o seg de vocação (182) em 1110.
- **Resumo é a aba padrão.** É a Build atual, sem mudança de layout, com dois acréscimos:
  - o título de cada card vira um link "Equipamento ›" / "Roda ›" / "Charms ›" (text-2, hover text-1), que abre a aba;
  - o clique na roda abre a aba **Roda**, e o modal da roda deixa de existir.
- A action bar do RTC fica **só no Resumo**: é a resposta pronta, com "Copiar código" e a gaveta "Tabela de magias". Não vira aba.
- **URL:** `#guia/<hunt>` = Resumo, e `/equipamento`, `/roda`, `/charms`, `/videos`, `/criaturas`, `/rota`.
  - Âncoras antigas: `equip` → equipamento; `roda` (o modal) → a aba roda; `charms` → charms; `info` e `numeros` → criaturas.
- **O vídeo escolhido no hero continua mandando em tudo.** O seletor de vídeo dentro de uma aba é o mesmo estado, e trocar ali troca o chip do hero.
- **Área útil:** 1110×470 a 1280×800 e 1530×734 a 1920×1080. Nenhuma aba rola a página; só as listas internas marcadas abaixo.

### Equipamento
**Resposta primeiro:** o que levar em cada slot e o que falta, sem clicar.
- **Coluna esquerda (1280: 300 / 1920: 400): o boneco**, no mesmo layout 3×4 do Tibia (sem mochila).
  - Os slots têm 64 px com sprite de 64 a 1280: 4 × 64 + 3 × 8 = 280 de altura. A 1920, 88 px com sprite de 64 centralizado.
  - Os selos são os do v3: ✓, B, tracejado e tier.
  - Embaixo, o resumo em 1 linha, 13 px: "**6 de 9** · 1 no banco · 2 faltam".
  - Deslogado, o boneco mostra o set do vídeo e a linha "Set do vídeo de {canal}".
- **Coluna direita (o resto): uma tabela de 9 linhas**, uma por slot, na ordem EQ_ORD.
  - Linhas de 44 px a 1280: 9 × 44 + 32 de cabeçalho = 428 ≤ 470. A 1920, 64 px.
  - Colunas:

    | Slot | Para você | No vídeo | Outros vídeos |
    |---|---|---|---|

  - **Slot:** o nome em text-2, 13 px.
  - **Para você:** sprite 32 + nome + "T2" + o estado em text-2: "equipado", "no banco" ou "você não tem". Vem de `plan[slot]`: `use` ou `alt[0]`, e `src` dá o estado.
    - Quando falta, a célula mostra o item sugerido com o sprite a 50% de opacidade e "falta" em text-1.
    - **Deslogado:** a coluna some, e a tabela fica Slot | No vídeo | Outros vídeos.
  - **No vídeo:** o item do vídeo escolhido, `V[k].it[slot]`, no set ativo.
    - Quando é diferente de "Para você", a linha ganha uma borda-esquerda line-strong de 2 px.
  - **Outros vídeos:** até 3 sprites de 32 de `alt`, com o title "Nome · usado em N de M vídeos" + "+N".
- **Acima da tabela, à direita:**
  - o seg "Ofensivo | Defensivo", só se o vídeo escolhido tiver 2 sets;
  - "‹ Vídeo k de n ›" (canal · lvl), o mesmo estado do hero.
- **Interação:**
  - a linha e o slot do boneco ficam ligados: hover ou foco num deles marca o outro com o contorno text-1;
  - o clique ou Enter abre o popover do v3, que ganha uma linha a mais: "No banco: 2× (T0, T2)", a partir de `count` e `tier`.
- **Teclado:** a tabela tem tabindex itinerante (↑↓ e Enter), e o boneco usa as setas como no v3. Um Tab leva de um ao outro.
- **Vazios:**
  - sem vídeo da vocação: um card tracejado "Nenhum vídeo de {voc} mostra o set aqui." + "Hunts com vídeo de {voc}: …" (3 links para `/equipamento` delas);
  - logado com personagem sem nenhum item: uma linha acima da tabela, "{nome} não tem itens cadastrados; a coluna 'Para você' mostra o set dos vídeos. Adicionar itens ›" (Perfil).

### Roda
**Resposta primeiro:** a roda acesa e as 4 Revelações com o estágio. A fatia por fatia é para quem quer explorar.
- **Esquerda: a roda interativa (`gRoda`, que sai do modal):** 440 px a 1280 (escala .84, smoothing high) e **522 a 1920, em 1×**. A roda fica centralizada na vertical.
- **Direita (1280: ~640 / 1920: ~960), de cima para baixo:**
  1. **Cabeçalho de 32 px:** "Roda de {canal} · lvl {n}", e à direita "**1.542 pontos**".
     - Se a vocação tem mais de um vídeo com roda, entra "‹ Roda k de n ›", o mesmo estado do vídeo do hero. Os vídeos sem roda são pulados aqui.
  2. **Revelações:** grade 2×2 de cards de 76 px (1920: 96), na ordem TL TR BL BR, igual à posição na roda.
     - Cada card: ícone 32 + nome 14/600 + "estágio 2" e 3 pontinhos (preenchidos = estágio).
     - Embaixo, a descrição de `GI.roda[v].rev[pos][1]` em text-2: 2 linhas, ellipsis e title.
     - A Revelação que não foi atingida fica em text-3: "não atingida".
  3. **Conversões (`w.conv`):** chips de 24 px, um por conversão (Augmented …), com o nome completo no title. No máximo 2 linhas + "+N". Sem `conv`, o bloco some.
  4. **Fatia em foco (altura fixa de 96 px, surface-2):** a informação que `gRoda` já mostra (perk, pontos x/y, efeito).
     - Sem foco: "Passe o mouse numa fatia ou use as setas para ver os pontos e o efeito."
- **Teclado:** a roda é focável e as setas percorrem as fatias, como hoje. O card de Revelação focado acende as fatias do domínio dele (contorno text-1).
- **Logado = deslogado.** O site não sabe a roda do personagem: nada de "a sua roda".
- **Vazios:**
  - nenhuma roda da vocação aqui: um card tracejado da largura toda, "Nenhuma roda de {voc} publicada para esta hunt." + "Com roda de {voc}: …" (3 links para `/roda`);
  - o vídeo escolhido não tem roda, mas outro tem: "Este vídeo não mostrou a roda." + o botão "Ver a roda de {canal 2}", que troca o vídeo.

### Charms
**Resposta primeiro:** qual Major em cada criatura e por quê. O Minor só aparece quando o vídeo mostra. A edição (abates/h) é secundária.
- **Esquerda (1280: 740 / 1920: 1060): uma lista com uma linha por criatura**, na ordem de `gCharmCalc(h).list` (peso).
  - As linhas têm 72 px (1920: 88). Com mais de 6 criaturas, só esta lista rola por dentro, com um fade de 16 px embaixo.
  - Colunas:

    | Criatura | Fraca a | Major | Minor |
    |---|---|---|---|

  - **Criatura:** sprite 64 + nome 14/600 + "HP 8.200 · 618 abates/h" em text-2.
    - O "618" é um botão de texto sublinhado pontilhado. O clique vira um input de 64 px (Enter salva e Esc cancela) e grava em `GU.qty`, como na aba Criaturas.
  - **Fraca a:** até 2 elementos acima de 100%, com ícone do elemento 16 + "fogo 115%". Sem nenhum: "sem fraqueza", em text-3.
  - **Major:** `charmImg(k, 32)` + o nome 14/600 + "nível 3".
    - Embaixo, em text-2, o motivo em 1 linha a partir de `plan.a[i].el` e `.pct`: "fogo · 115% nesta criatura".
    - Quando o vídeo usou outro Major nesta criatura (`g.ch`), entra uma 3ª linha em text-3: "vídeo: Low Blow".
    - Sem charm que valha (`a[i]` null): "—", com o title "Nenhum charm de dano rende aqui".
  - **Minor:** o Minor de `g.ch` do vídeo escolhido, com o ícone 32 + o nome + o selo "vídeo" (borda tracejada, como hoje). Sem ele: "—", com o title "O site não calcula Minor; aparece quando o vídeo mostra".
- **Direita (1280: 340 / 1920: 440): "Como foi calculado"**, um card surface-2 com 3 linhas curtas, sem parágrafo:
  1. **Níveis:**
     - logado com charms preenchidos: "Com os seus níveis de charm."
     - logado sem: "Com todos no nível 3. Preencher os seus ›" (Perfil).
     - deslogado: "Com todos no nível 3."
  2. **Abates/h:**
     - "mediana de N hunts do site", quando `D.src` vem do site;
     - "dos vídeos do Tibia global", quando é `intibia`;
     - "editado por você · desfazer", quando há `ed`.
  3. **Regra:** "1 charm por criatura · cada charm numa criatura só", com ⓘ para a explicação que já existe.
  - **Se existe `ideal` e ele difere de `plan`:** uma linha a mais, "Com todos no nível 3 mudaria: Cobra Scout → Enflame". É um dado real, útil para decidir o upgrade.
- **Teclado:** a lista é navegável por Tab (o botão dos abates/h e os ⓘ). Os ícones têm title e aria-label "Major: Curse nível 3, porque fogo 115%".
- **Vazio:** se nenhuma criatura tem dados de fraqueza, aparece "Sem dados de fraqueza das criaturas desta hunt; não dá para calcular." Não há vazio por falta de vídeo, porque o cálculo não depende dele; só a coluna Minor fica "—".

### Marca e lixo
- Vermelho só na aba ativa, nos chips selecionados, nos segs selecionados e em "Copiar código" (no Resumo).
- Cada aba tem só o que a v3 e a v4 já provaram e mais **um** dado novo: o banco no Equipamento, a descrição das Revelações na Roda e o motivo + "vídeo:" + "ideal" nos Charms.
- Nada de parágrafo explicativo fora do ⓘ.

### Prioridades
- **P1:**
  1. as abas, os grupos e a URL;
  2. o Resumo com os links nos títulos e o clique na roda indo para a aba;
  3. a tabela de 9 linhas do Equipamento com as colunas e o vínculo com o boneco;
  4. a Roda com as Revelações 2×2 e o "‹ k de n ›";
  5. a lista de Charms com o Major, o motivo e o Minor do vídeo;
  6. todos os vazios;
  7. sem scroll de página a 1280×800, 1280×720 e 1920×1080.
- **P2:**
  8. a edição inline dos abates/h;
  9. a linha "ideal";
  10. "vídeo: X" nos Charms;
  11. a linha "No banco" no popover;
  12. as Revelações acendendo as fatias.
- **P3:** as Conversões em chips e o fade da lista longa.

## v4.1 abas implementadas (29/12): **APROVADO** (3 P2, 1 P3)
- Revisei t-eq-in-1280, t-roda-1280 e t-ch-ms-1280.
- **Cumpre a spec:**
  - 7 abas em 3 grupos, sem scroll de página;
  - Equipamento com o boneco e a tabela ligados;
  - Roda com as Revelações 2×2 acendendo o domínio, os pontinhos de estágio e a fatia em foco;
  - Charms com o motivo, o "vídeo: X", o Minor só do vídeo e "Como foi calculado".
- Esconder "Outros vídeos" quando há só 1 vídeo com set: aceito.

### P2
1. **Charms, criatura sem sprite** (Guardian of Tales): o nome encostou na margem. O espaço de 64 px tem que ficar reservado também quando a imagem não existe: renderize o `<span>` de 64×64 vazio, não só no `onerror`.
2. **Charms, Major "—" com 0 abates/h** (Rage Squid): o motivo real é a quantidade, e não a falta de charm que renda.
   - Com `q === 0`, mostre "— · 0 abates/h", e o title "Sem abates nesta hunt; edite os abates/h para calcular".
   - O "—" puro e o title atual ficam para o caso de `a[i]` null com q > 0.
3. **Equipamento logado: o "falta" em text-1 e negrito em todas as linhas pesa** (8 de 9 na captura).
   - Use "falta" em text-2, peso normal, e o sprite da coluna "Para você" a 50% de opacidade (como a spec pedia; na captura ele está a 100%).
   - O destaque fica para o que você **tem**: "equipado" e "no banco" em text-1.

### P3
4. **As descrições das Revelações vêm em inglês** (dado do GI.roda). Se houver texto em PT no intibia ou na wiki do Rubinot, use; senão fica, porque é conteúdo do jogo.

## Resumo "bugado": correção (30/12): **APROVADO** (2 P3)
- As 3 causas estão certas e as correções atacam a raiz:
  1. **Sobreposição:** o seg "Para você | Vídeo" saiu do Resumo. Logado, o card mostra o seu set; o set do vídeo fica na aba Equipamento.
  2. **Cortes:** saíram as quantidades fixas por breakpoint. O corte agora é medido (`gTrim`), com "+N na aba…", o que vale para qualquer resolução.
  3. **Resize:** debounce de 150 ms, sem redesenhar com diálogo ou popover aberto.
- Conferi f-1366 e f-1280: não há mais sobreposição nem corte, e os títulos "Equipamento ›" estão limpos.
- **Lição para os próximos testes:** sempre testar logado, a 1366×768 e com resize ao vivo. Os testes só deslogados esconderam os 3 bugs.

### P3
1. **"+3 na aba Equipamento" e "4 itens faltam: ver na aba Equipamento" são links, mas parecem texto.** Use o mesmo sublinhado de "Preencher charms".
2. **O redesenho do resize perde o foco do teclado.** Antes de redesenhar, guarde `document.activeElement` (pelo data-* ou pelo id) e devolva o foco depois.

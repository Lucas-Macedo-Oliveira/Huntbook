# Huntbook: ícone e slogan (30/12/2026)

## 1. Ícone
**Conceito:** um livro fechado com a **fita marcadora vermelha** saindo pelo topo e, na capa, uma **linha de tendência subindo**, que herda o gráfico do logo atual. É o diário das suas hunts, marcado onde rendeu.

### SVG (viewBox 0 0 64 64), na ordem de desenho
| # | Peça | Geometria | Pintura |
|---|---|---|---|
| 1 | Fundo | `rect x=0 y=0 w=64 h=64 rx=14` | fill `#111111`, stroke `#2a2a2a`, 1 px (inset: x=.5 y=.5 w=63 h=63) |
| 2 | Capa | `rect x=16 y=12 w=34 h=42 rx=4` | fill `#ececec` |
| 3 | Lombada | `line x1=22 y1=12 x2=22 y2=54` | stroke `#111111`, 2 px |
| 4 | Fita marcadora | `path M38 8 H46 V30 L42 26 L38 30 Z` | fill `#cf2329` |
| 5 | Tendência (só ≥ 32 px) | `polyline 26,45 32,39 37,42 45,33` | stroke `#111111`, 3 px, linecap e linejoin round, fill none |

```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <rect x="16" y="12" width="34" height="42" rx="4" fill="#ececec"/>
  <line x1="22" y1="12" x2="22" y2="54" stroke="#111" stroke-width="2"/>
  <path d="M38 8H46V30L42 26L38 30Z" fill="#cf2329"/>
  <polyline points="26,45 32,39 37,42 45,33" fill="none" stroke="#111" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
</svg>
```

### Como cada tamanho foi pensado
- **Os 3 tamanhos:**
  - **16 px (favicon):** arquivo próprio, **sem a peça 5**. A linha de tendência viraria uma mancha. O que fica é a capa clara (cerca de 8×10 px) com a fita vermelha (2×5,5 px) saindo pelo topo, e isso ainda se lê.
  - **32 px (header):** o SVG completo.
  - **56 px (login):** o SVG completo.
- **Fundo escuro com borda #2a2a2a:** separa o ícone tanto de abas claras quanto do header preto.
- **Vermelho:** só na fita, seguindo a regra da marca (accent pontual).
- **É original:** formas geométricas simples, sem arte da CipSoft nem de rivais.
- **Arquivos:**
  - `wwwroot/logo.svg`: o completo;
  - `wwwroot/favicon.svg`: sem a peça 5;
  - os PNG de 16, 32 e 180 gerados a partir deles.
- **O que acontece com os logos atuais:**
  - o `logo.png` (o gráfico de barras) vai para `versoes/`, sem ser apagado;
  - o `logo.svg` antigo (contrato, mira e lâmina) é substituído.

### Autocrítica do ícone
- **Livro + marcador é um ícone genérico.** Apps de leitura e de "favoritos" usam a mesma ideia, e a 16 px nada diz "jogo" nem "hunt".
- A tendência ajuda a partir de 32 px, mas também é um clichê de "analytics".
- **Se quiserem mais identidade de jogo depois**, a alternativa testável é trocar a tendência por uma mira pequena (um círculo de r=6 + uma cruz) na capa, mantendo a fita.
  - O risco é ficar parecido com o logo.svg antigo.
  - Por isso fico com a tendência, que liga a marca nova ao logo de que o dono já gostava.

## 2. Slogans (PT)
| # | Slogan | Por que funciona |
|---|---|---|
| 1 | **O livro de hunts do Rubinot.** | Explica o nome em PT (book = livro) e já diz o servidor. Funciona sozinho, sem contexto. |
| 2 | **Cada hunt conta.** | Tem duplo sentido: cada sessão é registrada e cada uma importa. Curto, bom de falar. |
| 3 | **Cole o analyzer. Veja se valeu a pena.** | É a ação principal + a resposta, e mostra como se usa o site. |
| 4 | **Vale a pena? O Huntbook responde.** | Usa a pergunta que está no topo de cada hunt. |
| 5 | **Onde caçar, como caçar, quanto rende.** | Resume o guia (o local, a build e os números). |
| 6 | **Registre, compare, escolha a próxima hunt.** | Cobre o ciclo inteiro: histórico, dashboard e guia. |
| 7 | **Do analyzer à próxima hunt.** | Fala do fluxo, de forma curta. |
| 8 | **Seu diário de hunts no Rubinot.** | Fica perto da frase atual do login, então a troca é a mais segura. |
| 9 | **Hunt boa não fica só no print.** | É coloquial e fala da comunidade (registrar e mostrar). |
| 10 | **Saiba antes de caçar.** | Põe o guia na frente: a resposta antes de ir. |

EN (opcional): "Every hunt counts." · "The Rubinot hunt book."

### Top 3
1. **O livro de hunts do Rubinot.** (**recomendado** para o login e para o início da meta description)
2. **Cada hunt conta.** (bom como frase de efeito, por exemplo no painel de propaganda do login)
3. **Cole o analyzer. Veja se valeu a pena.** (bom para o estado vazio da Nova hunt ou para o onboarding)

**Meta description sugerida:** "Huntbook: o livro de hunts do Rubinot. Registre suas sessões pelo Hunt Analyzer, compare XP/h e lucro e descubra se cada uma das 137 hunts vale a pena, com build, vídeos e rota."

### Autocrítica do recomendado
- **É descritivo e sem graça.** Informa, mas não emociona. O "Cada hunt conta." é mais memorável.
- **"Livro" repete "book".** Para quem fala inglês, é redundante. Para o público em PT, explica o nome, e foi por isso que ficou.
- **"do Rubinot" pode soar oficial.** No slogan é descritivo (as hunts do servidor), e não a marca, mas esse é o risco residual.
- **Se o site cobrir outro servidor**, o slogan precisa mudar. O nome não.

## Slogans: rodada 2 (30/12)
O dono quer outras opções. Esta rodada não reusa nenhum padrão da primeira ("O livro de…", "Cada hunt…", "Vale a pena?" ou passos no imperativo).

| # | Slogan | Ângulo | Por que funciona | Fraqueza |
|---|---|---|---|---|
| 1 | **Pra nunca mais caçar no escuro.** | sentimento + decidir | É a dor real: ir para uma hunt sem saber se rende. Cobre o guia e os números. | "No escuro" é uma metáfora comum. Fala pouco do registro. |
| 2 | **Chega de hunt no prejuízo.** | sentimento (waste) | Todo jogador já fez uma hunt no vermelho, então a identificação é imediata. | É negativo e quase promete lucro, o que o site não garante. |
| 3 | **Aquela hunt insana fica guardada.** | a hunt boa que ninguém viu | É o orgulho do recorde, e a "insana" é a gíria real. | "Insana" envelhece. Fica longo para ir embaixo do logo. |
| 4 | **Caça junto, compara junto.** | comunidade | Fala da party, das marcações e do "Quem caça aqui". O ritmo é bom. | O lado de grupo do site ainda é pequeno, então o slogan promete mais do que entrega hoje. |
| 5 | **Pra onde a gente vai hoje?** | amigos + próxima hunt | É a frase que a party diz no Discord antes de logar. Soa como conversa, não como propaganda. | Como pergunta, não explica o que o site faz para quem chega frio. |
| 6 | **Upou? Anota.** | gíria, 2 palavras | É curtíssimo, bom de falar, e "upar" é a palavra do público. | Reduz o site ao registro e deixa o guia de fora. "Anota" é coloquial demais para a meta description. |
| 7 | **Profit ou waste? Aqui você vê.** | gíria do Tibia | "Profit" e "waste" são exatamente como o jogador fala do Balance. | Mistura PT e EN. É mais uma pergunta, o que fica perto do "Vale a pena?" no espírito. |
| 8 | **XP/h não mente.** | ousado, 3 palavras | É confiante e nerd, e pega o número que todo mundo olha. | Soa arrogante. O XP/h muda com o level e com a party, então "não mente" é exagero. Ignora o loot. |
| 9 | **Hunt sem analyzer não aconteceu.** | ousado, humor (meme "pics or it didn't happen") | É memorável e define a ação principal (colar o analyzer) sem mandar ninguém fazer nada. | Pode soar como deboche para quem não cola. Quem não conhece o meme pode estranhar. |
| 10 | **Upar com mapa.** | curto, decidir | Diz "subir de level sabendo o caminho" e cobre o guia, a build e o "Como chegar". | "Mapa" pode ser lido literalmente, e o site não tem um mapa completo. |

### Top 3
1. **Pra nunca mais caçar no escuro.** (**recomendado** para o login e para a meta description)
   - Fala a dor certa e cabe embaixo do logo.
   - A fraqueza é que deixa o registro implícito. A meta description completa compensa isso.
2. **Hunt sem analyzer não aconteceu.**
   - O mais memorável. Serve para o painel de propaganda do login ou para posts, não para a frase oficial, pelo risco de deboche.
3. **Upou? Anota.**
   - O melhor de 2 palavras, mas só cobre metade do site.

### Algum da rodada 1 ainda ganha?
- **"Cada hunt conta."** segue competitivo.
  - É mais curto e mais neutro que todos daqui, e cobre o registro e a comparação.
  - Perde para o nº 1 porque não diz nada sobre escolher onde caçar.
- Se o dono quiser o slogan mais curto, a escolha é "Cada hunt conta.". Se quiser o que mais explica o valor do site, é "Pra nunca mais caçar no escuro.".
- Os outros 9 da rodada 1 perdem para o top 3 daqui.

## Escolhido (30/12): **"Pra nunca mais caçar no escuro."**
- Já está no login e na meta description. **Aprovado.**
- **O painel de propaganda do login precisa mudar (P2).** "Acompanhe suas tasks / Cada Bounty Task vira número…" contradiz o motivo da troca de nome.
  - As cenas ficam. A task continua sendo um caso de uso real, e a cena 1 pode continuar mostrando uma.
  - **Só o texto muda:**
    - **título:** "Acompanhe suas hunts";
    - **linha:** "Cada hunt vira número: XP/h, lucro e o seu histórico. Com ou sem Bounty Task.";
    - **o resto:** onde houver "task" como sujeito do produto, troque por "hunt". Quando for a task da cena, mantenha.

## Ícones: propostas (30/12)
- **Regras comuns:**
  - todos têm o mesmo fundo (`rect .5/.5 63×63 rx14 #111`, borda #2a2a2a), para comparar lado a lado;
  - o claro é #ececec, o vermelho #cf2329 é pontual e os detalhes escuros são #111;
  - nenhum tem arte do Tibia, da CipSoft ou de rivais.
- **Opção 1:** é o `logo.svg` atual (livro + fita + tendência), descrito acima.
- **Ressalva:** não renderizei nenhum. A leitura a 16 px foi pensada pela geometria (formas ≥ 8 unidades), e não vista.

### 2. Monograma "H-livro"
**Conceito:** um H em que as hastes são as duas capas de um livro e a barra do meio é a fita vermelha.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <rect x="16" y="14" width="9" height="36" rx="2" fill="#ececec"/>
  <rect x="39" y="14" width="9" height="36" rx="2" fill="#ececec"/>
  <rect x="25" y="28" width="14" height="7" fill="#cf2329"/>
</svg>
```
- **16 px:** igual, porque já é simples.
- **Fraqueza:** um H com barra colorida é um padrão genérico (hotel, hospital, apps). Sem o nome do lado, o "livro" não aparece.

### 3. Página aberta + mira
**Conceito:** um livro aberto, com uma mira vermelha sobre a dobra: o guia que diz onde caçar.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M10 18Q22 14 31 18V48Q22 44 10 48Z" fill="#ececec"/>
  <path d="M33 18Q42 14 54 18V48Q42 44 33 48Z" fill="#ececec"/>
  <circle cx="32" cy="33" r="9" fill="none" stroke="#cf2329" stroke-width="3"/>
  <path d="M32 20V27M32 39V46M19 33H26M38 33H45" stroke="#cf2329" stroke-width="3" stroke-linecap="round"/>
</svg>
```
- **16 px:** tire o `path` das 4 linhas e deixe o círculo + um ponto (`circle cx=32 cy=33 r=3 fill #cf2329`).
- **Fraqueza:** mira lembra FPS ou tiro, e lembra o `logo.svg` antigo (que tinha mira). Duas formas brigam pelo olhar.

### 4. Bolsa de loot
**Conceito:** uma bolsa de loot amarrada com a fita vermelha e uma seta subindo: o profit da hunt.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M26 14H38L35 23H29Z" fill="#ececec"/>
  <path d="M22 25H42L49 46Q49 53 42 53H22Q15 53 15 46Z" fill="#ececec"/>
  <rect x="25" y="21" width="14" height="5" rx="2.5" fill="#cf2329"/>
  <path d="M26 44L32 37L38 44M32 37V48" fill="none" stroke="#111" stroke-width="3" stroke-linecap="round" stroke-linejoin="round"/>
</svg>
```
- **16 px:** sem a seta (o último `path`).
- **Fraqueza:** lê-se como finanças ou cripto. Fala só do loot e esquece o guia e a XP. Bolsas de loot também são um clichê de RPG.

### 5. Página de registro
**Conceito:** uma folha com a ponta dobrada e linhas de registro, a primeira em vermelho: o diário, com a melhor hunt em destaque.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M18 10H40L48 18V54H18Z" fill="#ececec"/>
  <path d="M40 10V18H48Z" fill="#bdbdbd"/>
  <rect x="23" y="26" width="20" height="4" rx="2" fill="#cf2329"/>
  <rect x="23" y="35" width="20" height="4" rx="2" fill="#111"/>
  <rect x="23" y="44" width="13" height="4" rx="2" fill="#111"/>
</svg>
```
- **16 px:** tire a 3ª linha. Ficam a vermelha e uma escura.
- **Fraqueza:** parece um app de notas ou de documentos, como o Google Docs. Não tem nada de jogo.

### 6. Escudo + fita
**Conceito:** um escudo de aventureiro com a fita marcadora vermelha descendo pelo centro: a marca do caçador.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M32 9L51 15V31Q51 46 32 55Q13 46 13 31V15Z" fill="#ececec"/>
  <path d="M28 13H36V40L32 36L28 40Z" fill="#cf2329"/>
</svg>
```
- **16 px:** igual.
- **Fraqueza:** escudo sugere antivírus, segurança ou brasão de guild. É um clichê medieval. A fita tira o ar de "segurança", mas não o de "guild".

### 7. Mapa + X
**Conceito:** um mapa dobrado com a rota tracejada até um X vermelho: saber para onde ir antes de caçar. Combina com "Pra nunca mais caçar no escuro.".
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M12 17L26 12L38 17L52 12V47L38 52L26 47L12 52Z" fill="#ececec"/>
  <path d="M26 12V47M38 17V52" stroke="#bdbdbd" stroke-width="1.5"/>
  <path d="M18 42Q26 30 33 34T41 25" fill="none" stroke="#111" stroke-width="2.5" stroke-dasharray="3 3" stroke-linecap="round"/>
  <path d="M41 19L47 25M47 19L41 25" stroke="#cf2329" stroke-width="3.5" stroke-linecap="round"/>
</svg>
```
- **16 px:** tire a rota tracejada e as dobras. Ficam o mapa claro e o X vermelho.
- **Fraqueza:** é a iconografia de apps de mapa e de viagem, e de "caça ao tesouro". Também promete um mapa literal, que o site não tem por completo (o mesmo problema do "Upar com mapa").

### Leitura rápida, sem recomendar
| Opção | O que comunica primeiro | Melhor a 16 px | Identidade de jogo |
|---|---|---|---|
| 1 · Livro + fita | diário | boa | baixa |
| 2 · H-livro | o nome | ótima | baixa |
| 3 · Página + mira | guia / alvo | média | alta |
| 4 · Bolsa de loot | profit | boa | média |
| 5 · Página de registro | anotações | boa | nenhuma |
| 6 · Escudo + fita | aventura | ótima | alta |
| 7 · Mapa + X | onde ir | boa | média |

## Ícone bolsa: rodada 2 (30/12)
- **O pedido:** o dono escolheu a bolsa (a opção 4), mas achou o resultado "colado, simples demais, sem alma, sem identidade".
- **O que mudou nesta rodada:**
  - silhueta de saco de pano caído;
  - 3 tons de sombra;
  - material (costura, nó, cordão);
  - algo saindo da bolsa;
  - uma versão em pixel art.
- **Cor nova: um dourado apagado, para as moedas.** É a única cor quente:
  - `#b8913a` é a base;
  - `#7f6427` é a borda;
  - `#e2c98a` é o brilho.
  - O vermelho continua sendo a cor da marca (a fita, o selo, a gema).
- **Renderizei** as 4 opções a 128, 56, 32 e 16 px, no fundo escuro e no claro: `D:\claude-scratch\shots\bolsa-r2.png`. As 4 ainda se leem como bolsa a 16 px.

### A · Saco de pano
**Identidade:** o saco de pano de verdade, caído, com franzido no topo, cordão vermelho com nó e ponta solta, costura tracejada e 3 tons. Uma moeda dourada encosta nele.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M25 17.5Q28 16 30 18Q32 15.5 34 18Q36 16 39 17.5L37.5 26H26.5Z" fill="#d6d6d6"/>
  <path d="M26 25C17 31 12 41 14.5 48.5C16.5 54 23 56.5 32 56.5C41 56.5 47.5 54 49.5 48.5C52 41 47 31 38 25Z" fill="#cfcfcf"/>
  <path d="M38 25C47 31 52 41 49.5 48.5C47.5 54 41 56.5 32 56.5C40 54 44.5 48 45.5 41C46.5 34 43 28.5 35 25Z" fill="#8e8e8e"/>
  <path d="M23 31C18 37 16.5 43.5 18.5 48.5C19.5 43 21.5 37 26.5 31.5Z" fill="#f4f4f4"/>
  <path d="M18 45.5Q32 52 47 45.5" fill="none" stroke="#6e6e6e" stroke-width="1.3" stroke-dasharray="2.2 2"/>
  <path d="M24.5 23.5Q32 27.5 39.5 23.5V28Q32 32 24.5 28Z" fill="#cf2329"/>
  <circle cx="40" cy="26" r="3.2" fill="#9e1a1e"/>
  <path d="M41.5 28.5Q45.5 33 43 38.5" fill="none" stroke="#cf2329" stroke-width="2.4" stroke-linecap="round"/>
  <circle cx="51" cy="51" r="5.2" fill="#b8913a" stroke="#7f6427" stroke-width="1.4"/>
  <path d="M49 49.2Q50.5 48 52.4 48.6" fill="none" stroke="#e2c98a" stroke-width="1.2" stroke-linecap="round"/>
</svg>
```
16 px (sem costura, brilho e ponta do cordão; a fita vira uma faixa):
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M25 17.5Q28 16 30 18Q32 15.5 34 18Q36 16 39 17.5L37.5 26H26.5Z" fill="#d6d6d6"/>
  <path d="M26 25C17 31 12 41 14.5 48.5C16.5 54 23 56.5 32 56.5C41 56.5 47.5 54 49.5 48.5C52 41 47 31 38 25Z" fill="#cfcfcf"/>
  <path d="M38 25C47 31 52 41 49.5 48.5C47.5 54 41 56.5 32 56.5C40 54 44.5 48 45.5 41C46.5 34 43 28.5 35 25Z" fill="#8e8e8e"/>
  <path d="M24.5 23V29H39.5V23Z" fill="#cf2329"/>
  <circle cx="51" cy="51" r="6" fill="#b8913a"/>
</svg>
```
**Fraqueza:** é a mais "ilustração de app", bem-feita mas previsível. A moeda no canto pode parecer um selo de "moeda/finanças".

### B · Pixel art (grade 32×32)
**Identidade:** é desenhada como um sprite de MMO 2D: contorno cinza, luz à esquerda, pixels de brilho, fita vermelha com o nó em dois tons e uma moeda de 5 px. É a que tem mais "alma de jogo". O desenho é original, não copiado de nenhum sprite.
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path fill="#5a5a5a" d="M22 8h2v2h-2zM24 8h2v2h-2zM30 8h2v2h-2zM32 8h2v2h-2zM38 8h2v2h-2zM40 8h2v2h-2zM20 10h2v2h-2zM26 10h2v2h-2zM28 10h2v2h-2zM34 10h2v2h-2zM36 10h2v2h-2zM42 10h2v2h-2zM20 12h2v2h-2zM42 12h2v2h-2zM22 14h2v2h-2zM40 14h2v2h-2zM24 16h2v2h-2zM38 16h2v2h-2zM24 22h2v2h-2zM38 22h2v2h-2zM20 24h2v2h-2zM22 24h2v2h-2zM40 24h2v2h-2zM42 24h2v2h-2zM16 26h2v2h-2zM18 26h2v2h-2zM44 26h2v2h-2zM46 26h2v2h-2zM14 28h2v2h-2zM48 28h2v2h-2zM12 30h2v2h-2zM50 30h2v2h-2zM10 32h2v2h-2zM52 32h2v2h-2zM10 34h2v2h-2zM52 34h2v2h-2zM8 36h2v2h-2zM54 36h2v2h-2zM8 38h2v2h-2zM54 38h2v2h-2zM8 40h2v2h-2zM54 40h2v2h-2zM8 42h2v2h-2zM54 42h2v2h-2zM8 44h2v2h-2zM54 44h2v2h-2zM8 46h2v2h-2zM54 46h2v2h-2zM10 48h2v2h-2zM52 48h2v2h-2zM10 50h2v2h-2zM50 50h2v2h-2zM12 52h2v2h-2zM48 52h2v2h-2zM14 54h2v2h-2zM16 54h2v2h-2zM44 54h2v2h-2zM46 54h2v2h-2zM18 56h2v2h-2zM20 56h2v2h-2zM22 56h2v2h-2zM24 56h2v2h-2zM26 56h2v2h-2zM28 56h2v2h-2zM30 56h2v2h-2zM32 56h2v2h-2zM34 56h2v2h-2zM36 56h2v2h-2zM38 56h2v2h-2zM40 56h2v2h-2z"/>
  <path fill="#ececec" d="M22 10h2v2h-2zM24 10h2v2h-2zM30 10h2v2h-2zM22 12h2v2h-2zM24 12h2v2h-2zM26 12h2v2h-2zM28 12h2v2h-2zM24 14h2v2h-2zM26 14h2v2h-2zM28 14h2v2h-2zM26 16h2v2h-2zM28 16h2v2h-2zM26 22h2v2h-2zM28 22h2v2h-2zM24 24h2v2h-2zM26 24h2v2h-2zM28 24h2v2h-2zM20 26h2v2h-2zM22 26h2v2h-2zM24 26h2v2h-2zM26 26h2v2h-2zM28 26h2v2h-2zM16 28h2v2h-2zM18 28h2v2h-2zM22 28h2v2h-2zM24 28h2v2h-2zM26 28h2v2h-2zM28 28h2v2h-2zM14 30h2v2h-2zM16 30h2v2h-2zM20 30h2v2h-2zM22 30h2v2h-2zM24 30h2v2h-2zM26 30h2v2h-2zM28 30h2v2h-2zM12 32h2v2h-2zM14 32h2v2h-2zM18 32h2v2h-2zM20 32h2v2h-2zM22 32h2v2h-2zM24 32h2v2h-2zM26 32h2v2h-2zM28 32h2v2h-2zM12 34h2v2h-2zM16 34h2v2h-2zM18 34h2v2h-2zM20 34h2v2h-2zM22 34h2v2h-2zM24 34h2v2h-2zM26 34h2v2h-2zM28 34h2v2h-2zM10 36h2v2h-2zM12 36h2v2h-2zM16 36h2v2h-2zM18 36h2v2h-2zM20 36h2v2h-2zM22 36h2v2h-2zM24 36h2v2h-2zM26 36h2v2h-2zM10 38h2v2h-2zM12 38h2v2h-2zM14 38h2v2h-2zM16 38h2v2h-2zM18 38h2v2h-2zM20 38h2v2h-2zM22 38h2v2h-2zM24 38h2v2h-2zM26 38h2v2h-2zM10 40h2v2h-2zM12 40h2v2h-2zM14 40h2v2h-2zM16 40h2v2h-2zM18 40h2v2h-2zM20 40h2v2h-2zM22 40h2v2h-2zM24 40h2v2h-2zM10 42h2v2h-2zM12 42h2v2h-2zM14 42h2v2h-2zM16 42h2v2h-2zM18 42h2v2h-2zM20 42h2v2h-2zM22 42h2v2h-2zM24 42h2v2h-2zM10 44h2v2h-2zM12 44h2v2h-2zM14 44h2v2h-2zM16 44h2v2h-2zM18 44h2v2h-2zM20 44h2v2h-2zM22 44h2v2h-2zM12 46h2v2h-2zM14 46h2v2h-2zM16 46h2v2h-2zM18 46h2v2h-2zM20 46h2v2h-2zM22 46h2v2h-2zM14 48h2v2h-2zM16 48h2v2h-2zM18 48h2v2h-2zM20 48h2v2h-2zM22 48h2v2h-2zM18 50h2v2h-2zM20 50h2v2h-2z"/>
  <path fill="#b9b9b9" d="M32 10h2v2h-2zM38 10h2v2h-2zM40 10h2v2h-2zM30 12h2v2h-2zM32 12h2v2h-2zM34 12h2v2h-2zM36 12h2v2h-2zM38 12h2v2h-2zM30 14h2v2h-2zM32 14h2v2h-2zM34 14h2v2h-2zM36 14h2v2h-2zM30 16h2v2h-2zM32 16h2v2h-2zM34 16h2v2h-2zM30 22h2v2h-2zM32 22h2v2h-2zM34 22h2v2h-2zM30 24h2v2h-2zM32 24h2v2h-2zM34 24h2v2h-2zM36 24h2v2h-2zM30 26h2v2h-2zM32 26h2v2h-2zM34 26h2v2h-2zM36 26h2v2h-2zM38 26h2v2h-2zM30 28h2v2h-2zM32 28h2v2h-2zM34 28h2v2h-2zM36 28h2v2h-2zM38 28h2v2h-2zM40 28h2v2h-2zM30 30h2v2h-2zM32 30h2v2h-2zM34 30h2v2h-2zM36 30h2v2h-2zM38 30h2v2h-2zM40 30h2v2h-2zM42 30h2v2h-2zM30 32h2v2h-2zM32 32h2v2h-2zM34 32h2v2h-2zM36 32h2v2h-2zM38 32h2v2h-2zM40 32h2v2h-2zM42 32h2v2h-2zM44 32h2v2h-2zM30 34h2v2h-2zM32 34h2v2h-2zM34 34h2v2h-2zM36 34h2v2h-2zM38 34h2v2h-2zM40 34h2v2h-2zM42 34h2v2h-2zM44 34h2v2h-2zM28 36h2v2h-2zM30 36h2v2h-2zM32 36h2v2h-2zM34 36h2v2h-2zM36 36h2v2h-2zM38 36h2v2h-2zM40 36h2v2h-2zM42 36h2v2h-2zM44 36h2v2h-2zM46 36h2v2h-2zM28 38h2v2h-2zM30 38h2v2h-2zM32 38h2v2h-2zM34 38h2v2h-2zM36 38h2v2h-2zM38 38h2v2h-2zM40 38h2v2h-2zM42 38h2v2h-2zM44 38h2v2h-2zM46 38h2v2h-2zM26 40h2v2h-2zM28 40h2v2h-2zM30 40h2v2h-2zM32 40h2v2h-2zM34 40h2v2h-2zM36 40h2v2h-2zM38 40h2v2h-2zM40 40h2v2h-2zM42 40h2v2h-2zM44 40h2v2h-2zM46 40h2v2h-2zM26 42h2v2h-2zM28 42h2v2h-2zM30 42h2v2h-2zM32 42h2v2h-2zM34 42h2v2h-2zM36 42h2v2h-2zM38 42h2v2h-2zM40 42h2v2h-2zM42 42h2v2h-2zM44 42h2v2h-2zM24 44h2v2h-2zM26 44h2v2h-2zM28 44h2v2h-2zM30 44h2v2h-2zM32 44h2v2h-2zM34 44h2v2h-2zM36 44h2v2h-2zM38 44h2v2h-2zM40 44h2v2h-2zM42 44h2v2h-2zM44 44h2v2h-2zM10 46h2v2h-2zM24 46h2v2h-2zM26 46h2v2h-2zM28 46h2v2h-2zM30 46h2v2h-2zM32 46h2v2h-2zM34 46h2v2h-2zM36 46h2v2h-2zM38 46h2v2h-2zM40 46h2v2h-2zM42 46h2v2h-2zM12 48h2v2h-2zM24 48h2v2h-2zM26 48h2v2h-2zM28 48h2v2h-2zM30 48h2v2h-2zM32 48h2v2h-2zM34 48h2v2h-2zM36 48h2v2h-2zM38 48h2v2h-2zM40 48h2v2h-2zM12 50h2v2h-2zM14 50h2v2h-2zM16 50h2v2h-2zM22 50h2v2h-2zM24 50h2v2h-2zM26 50h2v2h-2zM28 50h2v2h-2zM30 50h2v2h-2zM32 50h2v2h-2zM34 50h2v2h-2zM36 50h2v2h-2zM38 50h2v2h-2zM14 52h2v2h-2zM16 52h2v2h-2zM18 52h2v2h-2zM20 52h2v2h-2zM22 52h2v2h-2zM24 52h2v2h-2zM26 52h2v2h-2zM28 52h2v2h-2zM30 52h2v2h-2zM32 52h2v2h-2zM34 52h2v2h-2zM36 52h2v2h-2zM18 54h2v2h-2zM20 54h2v2h-2zM22 54h2v2h-2zM24 54h2v2h-2zM26 54h2v2h-2zM28 54h2v2h-2zM30 54h2v2h-2zM32 54h2v2h-2zM34 54h2v2h-2z"/>
  <path fill="#848484" d="M40 12h2v2h-2zM38 14h2v2h-2zM36 16h2v2h-2zM36 22h2v2h-2zM38 24h2v2h-2zM40 26h2v2h-2zM42 26h2v2h-2zM42 28h2v2h-2zM44 28h2v2h-2zM46 28h2v2h-2zM44 30h2v2h-2zM46 30h2v2h-2zM48 30h2v2h-2zM46 32h2v2h-2zM48 32h2v2h-2zM50 32h2v2h-2zM46 34h2v2h-2zM48 34h2v2h-2zM50 34h2v2h-2zM48 36h2v2h-2zM50 36h2v2h-2zM52 36h2v2h-2zM48 38h2v2h-2zM50 38h2v2h-2zM52 38h2v2h-2zM48 40h2v2h-2zM50 40h2v2h-2zM52 40h2v2h-2zM46 42h2v2h-2zM48 42h2v2h-2zM50 42h2v2h-2zM52 42h2v2h-2zM46 44h2v2h-2zM48 44h2v2h-2zM50 44h2v2h-2zM52 44h2v2h-2zM44 46h2v2h-2zM46 46h2v2h-2zM48 46h2v2h-2zM50 46h2v2h-2zM52 46h2v2h-2zM42 48h2v2h-2zM44 48h2v2h-2zM46 48h2v2h-2zM48 48h2v2h-2zM50 48h2v2h-2zM40 50h2v2h-2zM42 50h2v2h-2zM44 50h2v2h-2zM46 50h2v2h-2zM48 50h2v2h-2zM38 52h2v2h-2zM40 52h2v2h-2zM42 52h2v2h-2zM44 52h2v2h-2zM46 52h2v2h-2zM36 54h2v2h-2zM38 54h2v2h-2zM40 54h2v2h-2zM42 54h2v2h-2z"/>
  <path fill="#8f171b" d="M22 18h2v2h-2zM40 18h2v2h-2zM22 20h2v2h-2zM40 20h2v2h-2zM44 20h2v2h-2zM46 22h2v2h-2zM48 24h2v2h-2z"/>
  <path fill="#cf2329" d="M24 18h2v2h-2zM26 18h2v2h-2zM28 18h2v2h-2zM30 18h2v2h-2zM32 18h2v2h-2zM34 18h2v2h-2zM36 18h2v2h-2zM38 18h2v2h-2zM24 20h2v2h-2zM26 20h2v2h-2zM28 20h2v2h-2zM30 20h2v2h-2zM32 20h2v2h-2zM34 20h2v2h-2zM36 20h2v2h-2zM38 20h2v2h-2zM42 20h2v2h-2zM44 22h2v2h-2zM46 24h2v2h-2z"/>
  <path fill="#ffffff" d="M20 28h2v2h-2zM18 30h2v2h-2zM16 32h2v2h-2zM14 34h2v2h-2zM14 36h2v2h-2z"/>
  <path fill="#7f6427" d="M44 44h2v2h-2zM46 44h2v2h-2zM48 44h2v2h-2zM42 46h2v2h-2zM50 46h2v2h-2zM42 48h2v2h-2zM50 48h2v2h-2zM42 50h2v2h-2zM50 50h2v2h-2zM44 52h2v2h-2zM46 52h2v2h-2zM48 52h2v2h-2z"/>
  <path fill="#b8913a" d="M44 46h2v2h-2zM48 46h2v2h-2zM44 48h2v2h-2zM46 48h2v2h-2zM48 48h2v2h-2zM44 50h2v2h-2zM46 50h2v2h-2zM48 50h2v2h-2z"/>
  <path fill="#e2c98a" d="M46 46h2v2h-2z"/>
</svg>
```
- **16 px:** usa o mesmo SVG. Cada pixel da arte vira meio pixel, então o desenho fica nítido em 32 px e aceitável em 16.
- **Fraqueza:**
  - o pixel art destoa do resto do site, que tem tipografia e UI vetoriais e lisas;
  - pode parecer "fan art" e não marca;
  - é mais difícil de ajustar depois.
  - O 1366 fica bem; em telas 4K os pixels ficam grandes, o que é intencional, mas nem todos gostam.

### C · Bolsa com selo de cera
**Identidade:** um selo de cera vermelho com um "H" em relevo, carimbado na bolsa. É a assinatura do Huntbook: a bolsa é a hunt, e o selo diz "registrado".
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M24 15Q27 13.5 29 15.5Q32 13 35 15.5Q37 13.5 40 15L38 23H26Z" fill="#ececec"/>
  <path d="M25 22.5H39V26H25Z" fill="#5c5c5c"/>
  <path d="M26 25.5C16 30 12.5 40 14 47C15.5 53.5 22 56 32 56C42 56 48.5 53.5 50 47C51.5 40 48 30 38 25.5Z" fill="#9a9a9a"/>
  <path d="M38 25.5C48 30 51.5 40 50 47C48.5 53.5 42 56 32 56C41 53.5 45 47 45.5 40C46 33.5 43 28.5 35.5 25.5Z" fill="#6f6f6f"/>
  <path d="M22 30.5C17 35.5 15.5 42 17 47" fill="none" stroke="#cfcfcf" stroke-width="2" stroke-linecap="round"/>
  <circle cx="32" cy="41" r="9.5" fill="#cf2329"/>
  <path d="M32 30.5l2.2 1.9 2.8-.6.9 2.7 2.7.9-.6 2.8 1.9 2.3-1.9 2.2.6 2.8-2.7.9-.9 2.7-2.8-.6L32 51.5l-2.2-1.9-2.8.6-.9-2.7-2.7-.9.6-2.8L22.1 41l1.9-2.2-.6-2.8 2.7-.9.9-2.7 2.8.6Z" fill="#cf2329"/>
  <circle cx="32" cy="41" r="6.5" fill="none" stroke="#8f171b" stroke-width="1.3"/>
  <path d="M29 37.5V44.5M35 37.5V44.5M29 41H35" stroke="#8f171b" stroke-width="2" stroke-linecap="round"/>
</svg>
```
16 px (o selo vira um disco vermelho liso):
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M24 15Q27 13.5 29 15.5Q32 13 35 15.5Q37 13.5 40 15L38 23H26Z" fill="#ececec"/>
  <path d="M26 23C16 29 12.5 40 14 47C15.5 53.5 22 56 32 56C42 56 48.5 53.5 50 47C51.5 40 48 29 38 23Z" fill="#9a9a9a"/>
  <circle cx="32" cy="41" r="9" fill="#cf2329"/>
</svg>
```
**Fraqueza:**
- o selo domina, e a 16 px vira "bolinha vermelha numa bolsa";
- o corpo cinza-médio tem menos contraste no #111 que as outras;
- o "H" só aparece de 56 px para cima.

### D · Loot transbordando
**Identidade:** a boca aberta, com 3 moedas e uma gema vermelha facetada saindo, e o cordão vermelho solto. É o momento do drop, a sensação de "valeu a hunt".
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M21 30C14 36 12 44 15 49.5C17.5 54 24 56.5 32 56.5C40 56.5 46.5 54 49 49.5C52 44 50 36 43 30Z" fill="#cfcfcf"/>
  <path d="M43 30C50 36 52 44 49 49.5C46.5 54 40 56.5 32 56.5C40 54 44 48.5 44.5 42C45 37 43 33 39 30Z" fill="#8e8e8e"/>
  <path d="M20 47Q32 52 45 47" fill="none" stroke="#6e6e6e" stroke-width="1.3" stroke-dasharray="2.2 2"/>
  <ellipse cx="32" cy="29" rx="13" ry="4.5" fill="#3a3a3a"/>
  <circle cx="25" cy="26" r="5" fill="#b8913a" stroke="#7f6427" stroke-width="1.3"/>
  <circle cx="38.5" cy="25.5" r="5" fill="#b8913a" stroke="#7f6427" stroke-width="1.3"/>
  <circle cx="31" cy="23" r="5" fill="#c9a24a" stroke="#7f6427" stroke-width="1.3"/>
  <path d="M32 9L38 15L32 24L26 15Z" fill="#cf2329"/>
  <path d="M32 9L38 15H26Z" fill="#e8555a"/>
  <path d="M32 9L35 15L32 24Z" fill="#8f171b"/>
  <path d="M29 12.5L30.5 11" stroke="#fff" stroke-width="1.2" stroke-linecap="round"/>
  <path d="M19 29.5Q32 35.5 45 29.5" fill="none" stroke="#ececec" stroke-width="2.4" stroke-linecap="round"/>
  <path d="M45 30Q50 33 48 39" fill="none" stroke="#cf2329" stroke-width="2.4" stroke-linecap="round"/>
</svg>
```
16 px (2 moedas + gema lisa, sem a boca escura e o cordão):
```svg
<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">
  <rect x=".5" y=".5" width="63" height="63" rx="14" fill="#111" stroke="#2a2a2a"/>
  <path d="M21 30C14 36 12 44 15 49.5C17.5 54 24 56.5 32 56.5C40 56.5 46.5 54 49 49.5C52 44 50 36 43 30Z" fill="#cfcfcf"/>
  <path d="M43 30C50 36 52 44 49 49.5C46.5 54 40 56.5 32 56.5C40 54 44 48.5 44.5 42C45 37 43 33 39 30Z" fill="#8e8e8e"/>
  <circle cx="25" cy="27" r="6" fill="#b8913a"/><circle cx="39" cy="27" r="6" fill="#b8913a"/>
  <path d="M32 10L39 17L32 27L25 17Z" fill="#cf2329"/>
</svg>
```
**Fraqueza:**
- tem mais elementos, e a 16 px vira um amontoado (a gema vermelha salva a leitura);
- a gema pode puxar para "jogo de cassino" ou para "loja de gemas";
- usa um tom extra de vermelho claro (`#e8555a`) na face de cima da gema.

### Leitura rápida, sem recomendar
| Versão | Alma de jogo | Leitura a 16 px | Combina com a UI lisa | Risco principal |
|---|---|---|---|---|
| A · Saco de pano | média | boa | alta | previsível |
| B · Pixel art | alta | média | baixa | parecer fan art |
| C · Selo de cera | média | média | alta | o selo domina |
| D · Loot transbordando | alta | média | média | ar de cassino |

## Mascote: ninja mercenário (30/12)
- **O que avaliei:** as 4 referências em `docs/mascote-ref/` (de outra IA). Todas em recorte de papel geométrico, nas cores vermelho, preto e creme.
- **O critério:** sem viés para nenhum lado.

### 1. O conceito
**O que ele traz:**
- **Alma e identidade**, que era exatamente a queixa sobre a bolsa. Um personagem rende um **sistema inteiro**, além do ícone:
  - o login e a propaganda;
  - o passo a passo de cadastro;
  - os estados vazios ("Ninguém publicou esta hunt ainda");
  - a página 404;
  - o "Personagem salvo".
- **A história fecha com o nome e com o slogan.** O mercenário **lê o livro antes de caçar**: "Pra nunca mais caçar no escuro". Ele trabalha no escuro, mas não caça às cegas.
  - O saco é a recompensa: a herança da Bounty Task e o loot/profit do dashboard.
  - O livro é o Huntbook.
- **A paleta das referências já é a do site** (vermelho, preto e creme).

**O que ele arrisca:**
- **Gênero.** O Tibia é fantasia medieval europeia, e "ninja" é japonês.
  - Não sei se o Rubinot tem conteúdo oriental próprio.
  - **Mitigação:** o que as referências mostram é um **mercenário encapuzado e mascarado**, que se lê como "assassino de fantasia". Os traços japoneses explícitos (katana, shuriken, kanji) são o que puxaria para fora do gênero. Evite-os.
- **Clichê.** O encapuzado vermelho mascarado é um dos mascotes mais comuns de times de eSports.
  - O cachecol vermelho esvoaçante + agachado + espada (**ref-2**) lembra o **Strider Hiryu** (Capcom).
  - O corpo vermelho e preto mascarado lembra o **Deadpool**.
  - O capuz em ponta lembra o **Assassin's Creed**.
  - Nenhum é cópia, mas a combinação da ref-2 é a mais arriscada.
  - **O que diferencia este mascote é o livro.** Nenhum desses personagens lê. Ele tem que ser o centro.
- **O fundo do site é preto.** As referências foram feitas sobre branco. **No #111, as luvas e o corpo pretos somem.**
  - Correção obrigatória: um contorno ou uma luz de borda em creme, ou o personagem sobre um disco creme.
- **Ser arte de IA:**
  - têm artefatos: borrões cinza no pescoço (ref-4), recortes brancos soltos (ref-1, ref-3) e luvas de formas diferentes;
  - a posse e os direitos de imagem gerada por IA são incertos (eu não sei a situação legal no Brasil);
  - para a marca final, **redesenhe em vetor limpo**, à mão ou com um ilustrador, usando a IA só como rascunho.

### 2. As referências
| | Pontos fortes | Pontos fracos | Ícone (16/32/56) |
|---|---|---|---|
| **ref-1** (lendo o livro + o saco) | Conta a história inteira: ler antes de caçar e o saco da recompensa. Sem espada, então é menos violenta e menos clichê. O capuz e a fenda do olho são fortes. | É larga, por causa do cachecol. O livro creme liso tapa o corpo. O símbolo do saco (um anel com barra) não lê como nada. A máscara vermelha tem uma forma estranha. | Inteira, não serve a 16 nem a 32 px: são estilhaços demais. A 56 px, só cortada no busto. |
| **ref-2** (agachado, espada, saco e livro pequeno) | É a mais dinâmica e a mais "mercenária". Tem corpo inteiro, o que é bom para ilustração grande. O símbolo do saco (disco + losango) é o melhor dos 4. | É a mais clichê (Strider e Deadpool). O livro é minúsculo, então o elo com "Huntbook" quase some. É a mais fragmentada. | Não serve como ícone em nenhum tamanho. |
| **ref-3** (busto, espada, livro vermelho e saco) | O livro com capa vermelha é o mais legível dos 4. Tem os 3 objetos. | É a mais poluída (3 adereços disputam). **O símbolo do saco parece o botão "ligar" (⏻).** A diagonal deixa vazios. | Não serve. |
| **ref-4** (busto, espada, pergaminho com caveira) | É a silhueta mais forte e limpa. O pergaminho com selo de caveira conta "contrato de recompensa" sozinho. | **Perde o livro e o saco**, que são o nome e o loot. A caveira puxa para morte/veneno/pirata e fica sombria demais para um site de registro. | O busto é melhor que os outros, mas ainda não serve a 16 px. |

**Para os 4:** nenhuma ilustração inteira funciona a 16 px. Todos precisam de uma **marca simplificada à parte**.
- **Candidata a marca:** a **cabeça de perfil**, com o capuz vermelho em ponta, o rosto preto, a fenda creme do olho e a máscara vermelha. É a forma que se repete nas 4 e é a mais reconhecível.
- **A 16 px** ela se reduz a: o triângulo vermelho do capuz + uma faixa creme (o olho) sobre o preto. Isso sobrevive.

### 3. Recomendação
- **Manter o mascote**, como **sistema**, e não como ícone:
  - **a ilustração inteira** vai no login, no cadastro, nos estados vazios e na 404;
  - **o ícone é a cabeça encapuzada dele** (no favicon, no header e na aba).
  - O saco de loot (rodada 2) sai do ícone e vira um adereço do mascote.
- **Desenvolver a ref-1, mudando:**
  1. o livro com **capa vermelha** e o "H" na lombada, à moda da ref-3, aberto e com páginas visíveis;
  2. o saco com o **disco + losango da ref-2**, ou com um selo "H" (como o "Selo de cera" da rodada 2). Nada de anel com barra, que vira o botão ⏻;
  3. **sem espada à vista.** No máximo um punhal curto de lâmina reta na cintura, no estilo da fantasia medieval;
  4. **sem katana, sem shuriken e sem kanji**;
  5. o cachecol mais curto, com uma só ponta, para caber em quadrado;
  6. **um contorno creme de 2 a 3% da largura** em toda a figura, para o fundo preto do site;
  7. as mesmas 3 cores, sem gradiente, com formas grandes.
- **A ordem de trabalho:** primeiro a ilustração na ref-1 corrigida; depois a cabeça extraída dela; por último o teste a 16, 32 e 56 px sobre o #111.

### Brief para colar na IA de imagem (próxima rodada)
```
Mascot for a gaming website called "Huntbook". A hooded mercenary (fantasy assassin, not a Japanese ninja): pointed red hood, black face wrap with a single cream eye slit, red lower mask. Side profile, upper body, calmly reading an open book with a red cover and a small cream "H" on the spine; the other hand holds a cream cloth reward sack tied at the top, with a simple red circle-and-diamond emblem. No sword, no katana, no shuriken, no kanji, no skull. One short scarf tail. Flat cut-paper geometric style, large clean shapes, only 3 colors: red #cf2329, black #111111, cream #ece6d8. Add a thin cream outline around the whole figure so it reads on a black background. Render on a pure black background, square composition, centered, no text, no gradients, no texture noise.
Also produce: the same character's head only (hood + eye slit + mask), side profile, as a bold icon that reads at 16x16 pixels.
```

## Mascote: rodada 2 (30/12)
**O que vi:**
- as 11 imagens r2-01 a r2-11, numa folha de contato: `D:\claude-scratch\shots\masc-all.png`;
- a r2-01 e a r2-09 a 16, 32, 56 e 120 px, sobre #111, #000, cinza de aba (#dee1e6) e branco: `D:\claude-scratch\shots\masc-small.png`.

### A r2-09 (só preto e cinza), sem o "H": **APROVADA como ilustração, com 1 mudança**
- **A favor:**
  - Ela é a que mais combina com o site. A UI é preta e cinza, e o vermelho fica guardado para a ação, então o mascote cinza não disputa com o botão primário. É o "nada chamativo" aplicado à marca.
  - O tom "noir" conversa com "Pra nunca mais caçar no escuro": ele vive no escuro, mas tem o livro.
  - É a versão que menos parece mascote de eSports (as vermelhas r2-02/03/04/08 são as que mais lembram).
- **Contra:**
  - **Sem nenhum vermelho, perde o elo com a marca.** Vista sozinha (num post, num banner), não lembra o Huntbook.
  - **Contraste:** o capuz cinza-médio no #000 é baixo, e quem separa a figura do fundo é **só o contorno branco**. Ele não pode afinar nem sumir no redesenho. Fique com uns 2,5% da largura.
  - O elemento mais claro é o saco branco, então o olho vai primeiro para o loot, não para o rosto nem para o livro. Isso é aceitável, porque o saco é o "valeu a hunt", mas é bom saber.
- **Tirar o "H":**
  - **Ganha:** fica menos literal e mais limpo. O "H" serifado também destoa do estilo geométrico.
  - **Perde:** o elo visual "o livro é o Huntbook".
  - O livro continua sendo lido como livro, porque as páginas abertas estão visíveis.
- **A mudança (P1):** **ponha uma fita marcadora vermelha (#cf2329)** saindo do livro, descendo uns 15% da altura do livro, com a ponta em V.
  - É **o único vermelho** do mascote.
  - Faz 3 coisas de uma vez:
    1. devolve a cor da marca;
    2. diz "livro" sem letra;
    3. retoma a fita do primeiro ícone ("marcado onde rendeu").
  - Segue a mesma regra da UI: o vermelho é só um detalhe.
- **Artefatos de IA que o redesenho em vetor precisa corrigir:**
  - a espessura do contorno varia (é mais grossa no capuz e falha na mão do livro);
  - há traços brancos soltos à esquerda do rosto e no pescoço;
  - as 2 pontas do cachecol se fundem numa forma confusa (deixe uma ponta só);
  - o contorno do braço esquerdo emenda com o saco;
  - o nó do saco está torto;
  - a borda da máscara está borrada;
  - a dobra do capuz tem um entalhe sem lógica.

### O ícone: **manter a r2-01 (cabeça vermelha) como está na cor**, e não a versão cinza
- **No teste**, a r2-01 se lê a 16 px nos 4 fundos: um triângulo vermelho com a fenda creme num quadrado preto.
  - **Uma cabeça cinza viraria um quadrado escuro** numa aba clara, e uma mancha no header preto.
  - O ícone é pequeno e precisa ser achado entre as abas, e o vermelho é o que faz isso.
- **Como sistema:**
  - **O ícone carrega a cor da marca**, que é o carimbo.
  - **A ilustração é cinza, com a fita vermelha**, que é o personagem.
  - Muitas marcas separam assim o logo e o mascote.
  - O que liga os dois é a mesma cabeça, o mesmo capuz e a mesma fenda do olho.
- **A alternativa que descartei:** a cabeça cinza com a fenda do olho vermelha. Ela fica coerente com a r2-09, mas a 16 px a fenda vermelha tem 1 px e some.
- **Artefatos da r2-01 que o vetor precisa corrigir:**
  - o contorno creme irregular;
  - as cunhas pretas internas, serrilhadas;
  - um entalhe no canto do olho;
  - a ponta do capuz torta.
- **A 16 px**, simplifique para 4 formas: o capuz, o rosto preto, a fenda creme e a máscara vermelha. Sem as cunhas.

### As outras, em uma linha
| Imagem | Leitura |
|---|---|
| r2-02 / r2-03 | o padrão vermelho; o mais parecido com mascote de eSports |
| r2-04 | vermelho claro demais, foge do #cf2329 |
| r2-05 | o vermelho mais escuro é a melhor das vermelhas |
| r2-06 | o saco cinza fica sujo e perde o destaque |
| r2-07 | capuz preto + corpo vermelho: o "meio-termo", mas o vermelho cai nas mãos e no corpo, onde não tem significado |
| r2-08 | monocromático vermelho: chamativo |
| r2-10 | fundo vermelho: só serve para pôster ou evento, nunca no site |
| r2-11 | fundo vinho: bom para banners e redes sociais |

### Brief da próxima rodada (para colar na IA)
```
Same mascot as r2-09 (black and grey only, white outline), with these changes: remove the "H" from the book spine; add one thin red (#cf2329) ribbon bookmark hanging from the open book, about 15% of the book's height, V-notched end — the ONLY red in the image. Keep the white outline at a constant thickness everywhere. Single short scarf tail. Clean, symmetrical sack knot. No stray white strokes, no blur. Pure black background, square, centered, flat shapes, no gradients, no text.
```

## Revisão: mascote e cabeça aplicados (30/12): **APROVADO** (1 P1 no favicon)
- **A escolha do dono é a cabeça cinza.** A revisão trabalha dentro dela, sem trocar a cor.
- **Login (mc1, 1366×768):**
  - o mascote de 128 px + "Huntbook" + o slogan, numa coluna central;
  - o botão "Entrar" termina em y≈620 e o card em 652, então não há rolagem a 768. **Aprovado.**
  - O `mix-blend-mode: lighten` some com o fundo do card, e o contorno branco carrega a figura.
- **Header a 32 px:** o quadrado preto do PNG se funde com o header preto e o contorno branco aparece. **Aprovado.**
- **P1 · O favicon de 16/32 hoje** é um quadrado preto com um borrão cinza-escuro: nas abas escuras some, e nas claras vira "um quadrado preto".
  - A correção não muda a cor. Mudam 3 coisas:
    1. **Fundo transparente:** o preto do arquivo vira alpha 0 (limiar de luminância < 14). É o que mais ajuda, porque nas abas claras a silhueta cinza aparece em vez de um quadrado.
    2. **Cinzas clareados só nos tamanhos pequenos:** os cinzas (< 200) × 1,75, com teto de 235; o branco do contorno fica como está. Continua sendo cinza, só com contraste.
    3. **Recorte justo:** o bbox da cabeça + 4% de margem. Aqui ganha pouco, porque a arte já preenche o quadrado.
  - **Arquivos prontos para trocar:**
    - `docs/mascote-final/proposta-favicon-16.png` e `-32.png`;
    - o gerador é `docs/mascote-final/gerar-favicon.py` (Pillow, com reduções pela metade em LANCZOS).
  - Comparação antes → depois nos 4 fundos: `D:\claude-scratch\shots\fav-proposta.png`.
  - **Limite que resta:** a 16 px a fenda do olho desaparece e a leitura é "silhueta de capuz". Se quiserem o olho, retoquem à mão 2 pixels brancos no lugar da fenda na versão de 16.
  - O `apple-touch-icon` (180) e o `logo.png` do header ficam como estão, com o fundo preto, porque lá o fundo ajuda.

## Revisão: ícone Nó aplicado (30/12)
**Veredito: APROVADO, com 2 ajustes P2 no gerador** (`tools/gerar-icone.py`). Nenhum P1.

- **32 px (aba e header):** os três braços e os três vãos se leem nos fundos claro e escuro.
- **Centralização:** o centro de massa do símbolo fica a menos de 0,15 px do centro do quadrado em todos os tamanhos. Não precisa de correção óptica.
- **Header (1366 px):** o quadrado vermelho de 32 px equilibra com "Huntbook" + "Rubinot" e não disputa com a navegação.
- **P2 · `favicon-16.png`: `end=30` → `end=27`** (manter `w=9, scale=8/9, radius=.2`). Hoje a ponta do braço de baixo quase encosta no braço da esquerda e o vão some: parece um anel fechado. Com 27 o vão abre e os traços verticais continuam em 2 px exatos.
- **P2 · `logo.png`: `scale=.72` → `scale=.8`**, só nesse arquivo: `icon(256, scale=.8)`. Iguala o símbolo ao do `favicon-32`; hoje, no mesmo tamanho de 32 px, o do header é 10% menor e mais fino.
- **Sem mudança:** `favicon-32.png` e `apple-touch-icon.png` (`.72` dá a folga certa para a máscara do iOS). O canto de 6 px do CSS combina com o `radius=.2` (6,4 px).
- **Ao regerar:** trocar o `?v=no` dos links, senão o navegador mantém os arquivos antigos.

**Exceção do vermelho: se sustenta.** O fundo é a assinatura da marca, uma peça pequena e fixa, e não um estado da interface. O contraste calculado é de cerca de 5,3:1 (branco no vermelho), 3,9:1 (vermelho no header preto) e 3:1 (vermelho na aba escura). **Limite:** o preenchimento vermelho vale só para o ícone da marca; no resto da interface, a regra continua (borda de selecionado e botão primário).

## Revisão: Nó preto como padrão (30/12)
**Veredito: APROVADO, sem mudanças.** O dono definiu o Nó preto (branco sobre #111) como padrão do site. As versões preta, vermelha e branca ficam em `docs/marca/`.

- **Borda do logo no header:** manter #2a2a2a, 1 px a 32. Ela separa o quadrado do header preto (contraste de cerca de 1,5:1, contra 1,1:1 do #111 sozinho) sem parecer um botão, já que os controles usam #606060. É discreta de propósito: quem identifica a marca é o símbolo branco.
- **Peso no header (1280 px):** o símbolo branco tem a mesma força do nome "Huntbook", e o vermelho da tela volta a marcar só o item selecionado.
- **Favicons na aba clara (#dee1e6):** o quadrado preto se destaca, e o símbolo se lê em 16 e 32 px.
- **Favicons na aba escura (#202124):** o quadrado quase se funde com a aba (cerca de 1,2:1), mas o símbolo branco (cerca de 19:1 sobre o #111) se lê sozinho. Não precisam de borda: a 16 px ela só tiraria espaço do símbolo.
- **Vermelho:** a exceção aprovada na revisão anterior **deixa de ser usada no site**. Volta a valer a regra sem exceção: vermelho só em borda de selecionado e botão primário. O Nó vermelho fica guardado em `docs/marca/vermelho/`.

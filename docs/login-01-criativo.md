# Login 01: plano criativo (contas, Minhas × Geral, visibilidade, perfil)

Agente criativo, 29/12/2026. Este documento é só uma proposta: diz o quê e como. O Diretor de UX transforma em spec.

Decisões já tomadas pelo usuário:
- o site fica hospedado na internet;
- o cadastro é aberto;
- uma hunt pública mostra **tudo**;
- uma hunt nova nasce **pública**;
- os dados passam para SQLite.

Regras que valem para todo o documento:
- **Vermelho `#cf2329`** só em três lugares: no botão primário, na borda selecionada ou com foco e na aba ativa.
- Erro sempre escrito por extenso, em `--danger`.
- Números curtos no formato `2,1kk`.
- Nenhuma regra de jogo inventada.

## 0. Princípios (as decisões de fundo)

1. **O @handle é o nome da pessoa no site**: único, curto e sem ambiguidade. Não há "nome de exibição" na v1. Dois "Lucas" no site confundiriam, enquanto `@lucas` e `@lucas_rp` não confundem. É um campo a menos no cadastro.
2. **Um personagem é identificado por nome + mundo + @dono.** Fora da visão "Minhas", todo personagem aparece com o dono.
3. **Toda tela com números diz de quem eles são**, numa linha fixa acima dos dados: `Suas hunts` ou `Hunts públicas · 9 jogadores`.
4. **O padrão "pública" não pode surpreender ninguém.** O botão de salvar diz o que vai acontecer: `Salvar hunt pública`. Isso evita um modal de confirmação.
5. **O visitante vê o que é público** e pode usar o Loot Split. Só registrar hunts exige conta.
6. **Nunca perder um formulário.** Se a sessão expirar no meio de uma Nova hunt, o app pede login por cima do formulário e salva logo depois.

## 1. Navegação e header

**Logado** (desktop):
```
[logo] Bounty Task Rubinot   Nova hunt  Histórico  Dashboard  Loot Split              (L) ▾
```
- **A aba "Personagens" sai da nav.** O lugar dela passa a ser o menu da conta, `(L) ▾`. Com isso a nav fica com 4 abas e o problema das 5 abas em 375px acaba.
- Personagens se editam pouco, e escolher um personagem continua sendo feito em Nova hunt.
- **Avatar:** um círculo de 32px, fundo `--surface-2`, com a 1ª letra do handle em text-1, 600. Sem upload.
- **Menu do avatar** (`<button aria-haspopup="menu" aria-expanded>`). A ordem é esta, com um separador fino antes de `Sair`:
  - `@lucas`, como cabeçalho, em text-3;
  - `Meu perfil` → `#perfil`;
  - `Personagens` → `#perfil/personagens`;
  - `Conta` → `#perfil/conta`;
  - `Sair`.
- As rotas antigas continuam funcionando por redirecionamento: `#personagens` → `#perfil/personagens` e `#personagens/<id>` → `#perfil/personagens/<id>`.

**Visitante:**
```
[logo] Bounty Task Rubinot   Nova hunt  Histórico  Dashboard  Loot Split        Entrar  [Criar conta]
```
- `Entrar` é um link em text-2. `[Criar conta]` é um botão de contorno, em `--line-strong`, **sem vermelho**: o vermelho fica reservado para o primário da tela de login.

**Mobile (<640px):**
- 1ª linha: a marca, e à direita o avatar de 44px (ou `Entrar`).
- 2ª linha: as 4 abas, com os rótulos curtos que já existem (`Hunt`, `Histórico`, `Dashboard`, `Split`).
- O menu do avatar vira uma folha que sobe do rodapé, com itens de 48px.

## 2. Entrar e Criar conta (telas próprias, cuidado especial)

**Rotas:**
- `#entrar`, `#criar-conta` e `#recuperar`;
- `#criar-conta/codigo` e `#criar-conta/personagem`, que são os passos 2 e 3.

Nessas rotas, o header do app é trocado por uma marca centralizada e a nav não aparece. É uma página de foco.

**Para onde vai cada um:**
- Um visitante que abre `/` vai para `#entrar`.
- Um usuário logado vai para `#hunt`.
- Um link direto para uma hunt ou perfil público abre normalmente, sem login.

### 2.1 Composição (desktop ≥ 640px)
```
                         (fundo #000 com um radial bem leve: #141414 no topo, sumindo até 60% da altura)

                                   [logo 56×56]
                               Bounty Task Rubinot                      20px / 600 / text-1
                     Seu registro de Bounty Tasks no Rubinot.           13px / text-2

                  ┌──────────────────────────────────────────┐          card 400px, --surface, borda --line, raio 12px, padding 32px
                  │   Entrar        Criar conta              │          abas: 14px/600; ativa em text-1 com sublinhado vermelho de 2px
                  │   ───────                                │          inativa em text-2; linha de base --line
                  │                                          │          24px até o 1º campo
                  │   @handle                                │          label 12px text-2, 6px até o campo
                  │   [@|lucas________________________]      │          campo 40px; o "@" fixo dentro, em text-3
                  │                                          │          16px entre campos
                  │   Senha                    Esqueci a senha│         o link fica na linha do label: 12px text-2, sublinhado no hover
                  │   [••••••••••••••••••••••••  Mostrar]    │          "Mostrar" é um botão de texto dentro do campo
                  │                                          │
                  │   [x] Manter conectado neste dispositivo │          checkbox 16px, com o padrão label.check
                  │                                          │          24px
                  │   [            Entrar             ]      │          .primary, 100% de largura, 40px, 15px/600 — o único bloco vermelho
                  └──────────────────────────────────────────┘
                         Explorar hunts públicas  ·  Loot Split           13px text-2, 24px abaixo do card, centralizado
```
- **Logo:** `logo.png` em 56×56, com `object-fit:cover` (a imagem é 99×95) e `alt=""`, porque o título ao lado já diz o nome.
- **Tipografia:** a mesma do app (`Segoe UI`/system-ui). Os campos usam 15px no desktop e 16px no mobile, para o iOS não dar zoom.
- **Foco dos campos:** borda `--accent` de 1px e um anel de 1px na mesma cor (`box-shadow:0 0 0 1px var(--accent)`). O contraste do #cf2329 sobre #0a0a0a é de 3,4:1, o que basta para indicador. Nos links e nas abas, o foco continua branco (`--focus`). **Pergunta para o diretor:** o app hoje usa foco branco também nos campos. Vale unificar?
- **Animação (sóbria):**
  - Ao carregar, o card faz `opacity 0→1` e `translateY(8px→0)` em 220ms, `cubic-bezier(.2,.7,.2,1)`. O logo vai junto, com 60ms de atraso.
  - Trocar de aba faz um cross-fade de 120ms só no conteúdo do card. A altura troca na hora, sem animar, para não dar jank.
  - Erros não tremem, porque isso não é sóbrio.
  - Com `prefers-reduced-motion: reduce`, nada anima.

### 2.2 Entrar
**Campos:**
- **@handle:** `<input name="username" autocomplete="username" autocapitalize="none" spellcheck="false">`, com o "@" como prefixo visual (um `<span aria-hidden>`).
  - Se a pessoa digitar o "@", ele é removido sozinho.
  - Maiúsculas viram minúsculas.
- **Senha:** `<input type="password" name="password" autocomplete="current-password">`.
  - O botão `Mostrar`/`Ocultar` usa `aria-pressed` e `aria-controls`, e não sai do campo ao ser clicado.
- **`Manter conectado neste dispositivo`:** vem marcado. Marcado, o cookie dura 30 dias e é renovado a cada uso. Desmarcado, o cookie é de sessão e some ao fechar o navegador.
- O `<form method="post">` tem um submit de verdade, para o gerenciador de senhas oferecer salvar. O Enter envia.
- O foco vai para o @handle no load (desktop e mobile, porque a página só serve para isso).

**Estados:**
- **Enviando:** o botão mostra `Entrando…` e fica desabilitado. Os campos continuam editáveis.
- **Errou o login:** um bloco `.err` acima do botão com `role="alert"`: `@handle ou senha incorretos.`
  - A mensagem nunca diz qual dos dois está errado.
  - A senha é apagada e o foco vai para ela. O @handle continua.
- **Muitas tentativas** (5 erros em 15 min, contados por handle e por IP): `Muitas tentativas. Tente de novo em 15 minutos.` O botão fica desabilitado até o horário, e a mensagem mostra a hora: `às 21:40`.
- **Sem servidor:** `Não consegui falar com o servidor. Confira a internet e tente de novo.`
- **Campo vazio no submit:** o erro vai abaixo do campo, como `Digite seu @handle.` ou `Digite a senha.`
- **Sucesso:** vai para a rota que pediu o login (`?volta=`) ou para `#hunt`. A troca de tela é instantânea, sem toast.

### 2.3 Criar conta (3 passos curtos)
**Passo 1: o formulário.** O card é o mesmo, com a aba "Criar conta" ativa. O @handle que já estava digitado em Entrar continua no campo.

- **@handle:**
  - De 3 a 20 caracteres, com `a–z`, `0–9`, `_` e `.`. Começa por letra.
  - `autocomplete="username"`.
  - Hint fixo: `É o seu nome no site. Aparece nas suas hunts públicas. Não dá para trocar depois.`
  - **Disponibilidade em tempo real.** A checagem dispara 400ms depois da última tecla, quando o handle já tem 3 caracteres ou mais e o formato é válido. A linha de status fica abaixo do campo, com `aria-live="polite"`:
    - `Verificando…` (text-3)
    - `✓ @lucas está livre` (`--success`)
    - `@lucas já existe. Que tal @lucas_rp?` (`--danger`), com uma sugestão clicável
  - **Caractere inválido:** o aviso é imediato, `Use só letras minúsculas, números, _ e ponto.`
  - **Tamanho curto:** só aparece no blur, `Mínimo de 3 caracteres.` Um erro de tamanho enquanto a pessoa ainda digita só irrita.
  - **Handles reservados:** `admin`, `perfil`, `entrar`, `rubinot`, `suporte` etc. A mensagem é `Esse @handle é reservado.`
- **Senha:** `autocomplete="new-password"`, com o botão `Mostrar`. **Não existe** o campo "confirmar senha", porque o `Mostrar` já cumpre esse papel.
  - **Não há medidor de força.** Medidores de força premiam `Senha@123` e punem frases longas. A regra é a recomendação atual do NIST:
    - O tamanho mínimo é 10. Enquanto a pessoa digita, o hint mostra `7 de 10 caracteres` e, quando chega no mínimo, `✓ Tamanho ok`.
    - No blur (e no servidor), a senha é comparada com uma lista de senhas comuns. Se estiver nela: `Essa senha é muito comum. Use uma frase, por exemplo três palavras.`
    - Se a senha for igual ao handle: `A senha não pode ser o seu @handle.`
- **Botão:** `Criar conta`, que mostra `Criando…` enquanto envia.
- **Sem e-mail, sem termos e sem CAPTCHA na v1.** Contra robôs:
  - um campo honeypot escondido;
  - um limite de 5 contas por IP por dia: `Muitas contas criadas desta rede hoje. Tente amanhã.`

**Passo 2: o código de recuperação** (`#criar-conta/codigo`). É o mesmo card, sem as abas.
```
  Guarde seu código de recuperação
  Sem e-mail, este código é a única forma de recuperar a conta se você esquecer a senha.

  ┌─────────────────────────────┐
  │   7KQ4-M2XD-P9TR-W3HB       │      mono 18px, letter-spacing .08em, --surface-2, borda --line, 16px de padding
  └─────────────────────────────┘
  [Copiar]  [Baixar .txt]               botões de contorno; "Copiar" vira "Copiado ✓" por 1,5 s

  [ ] Guardei o código em um lugar seguro

  [          Continuar           ]      .primary, desabilitado até a caixa ser marcada
```
- O `.txt` baixado se chama `bounty-task-rubinot-@lucas.txt` e contém o handle, o código e a data.
- O código aparece **só esta vez**. No servidor, ele é guardado com hash, como uma senha.
- A conta já existe neste passo. Se a pessoa fechar a aba, ela entra normalmente, e um banner em `Conta` diz: `Você ainda não confirmou que guardou o código de recuperação. Gere um novo.`

**Passo 3: o primeiro personagem** (`#criar-conta/personagem`).
- O título é `Qual personagem você joga?`.
- É o mini formulário que já existe na Nova hunt: nome, mundo, vocação e level.
- Os botões são `.primary` `Salvar e registrar a primeira hunt`, que leva para `#hunt` com o personagem escolhido, e o link `Pular por agora`.

### 2.4 Esqueci a senha (`#recuperar`)
- **Texto acima:** `Sem e-mail, a recuperação usa o código que você guardou ao criar a conta.`
- **Campos:**
  - @handle;
  - Código de recuperação, com `autocomplete="off"` e `autocapitalize="characters"`. Os hífens são opcionais;
  - Nova senha, com `autocomplete="new-password"` e as mesmas regras do cadastro.
- **Botão:** `Trocar senha`.
- **Erro:** `@handle ou código incorretos.` O limite é de 5 tentativas por hora.
- **Sucesso:**
  1. A pessoa já entra logada.
  2. Aparece o passo "Guarde seu **novo** código", porque o antigo foi usado e deixou de valer.
  3. Todas as outras sessões são encerradas.
- **Perdeu o código:** o rodapé do card diz `Perdeu o código? Peça a quem administra o site.` O admin gera um código temporário pelo console (seção 8).

### 2.5 Mobile (<640px)
- O card perde a borda e o fundo e ocupa a largura toda, com padding de 24px e 16px.
- A marca fica 40px abaixo do topo, com o logo de 48px.
- Os campos e o botão têm 44px de altura, com fonte de 16px.
- O `Explorar hunts públicas` fica abaixo do botão, a 32px.
- Abrir o teclado não pode esconder o botão: o layout não usa `100vh` fixo.

## 3. Minhas × Geral

**Onde fica:**
- Um `.seg` **`Minhas | Geral`** no topo do **Histórico** e do **Dashboard**, à esquerda da barra de filtros. Ele usa o mesmo componente seg, com a borda vermelha no item selecionado.
- Ele vai na URL (`#historico?v=geral`), e a última escolha fica no localStorage.
- **Padrão:** `Minhas` para quem está logado. Para o visitante, o seg não aparece, porque ele só tem Geral. No lugar do seg vai o texto `Hunts públicas de todos · Entre para ver as suas`.
- Loot Split, Nova hunt e Perfil não têm esse seg.

**Linha de "de quem é"**, sempre visível acima dos dados (13px, text-2):
- **Minhas:** `Suas hunts · públicas e particulares`
- **Geral:** `Hunts públicas · 42 hunts de 9 jogadores` e, logo depois, o hint `Suas hunts particulares não entram aqui.`

**Histórico:**

| | Minhas | Geral |
|---|---|---|
| Linhas | todas as minhas | as públicas de todos, as minhas inclusive |
| Coluna Personagem | `Thesas` | `Thesas` e, na 2ª linha, `@lucas` em text-3. As minhas trazem a tag `você` |
| Particulares | um ícone de cadeado antes da data, com `title="Particular"` e um `sr-only` "Particular". As públicas não têm ícone, porque o normal não precisa de marca | nunca aparecem |
| Filtros | os de hoje e **Visibilidade** (Todas, Públicas ou Particulares). Visibilidade só aparece se existirem dos dois tipos | Jogador (`@handle`), Personagem (em optgroups por `@handle`), Vocação, Criatura e Período |

**Dashboard:**
- **Minhas:** igual ao de hoje.
- **Geral** é o Dashboard da comunidade. A meta acima mostra `Sorcerer · 42 hunts · 9 jogadores · 14 personagens · lvl 210–890`.
  - **Filtro Vocação:** para quem está logado, o padrão é a vocação do meu último personagem. Para o visitante, é `Todas`. A média de todas as vocações juntas diz pouco.
  - **KPIs:** Raw XP/h, Balance/h e Horas, como hoje. O 4º card passa a ser `Jogadores`, com `14 personagens` em texto menor.
  - **Melhores hunts do servidor:** o mesmo top 5. Cada rótulo mostra `Lion Hydra · Thesas @lucas · 27/12`, e clicar abre a hunt.
  - **Recomendadas (Geral):** a mesma tabela. A 2ª linha mostra `6 hunts · 3 jogadores · 4h10 · lvl 380–520`. A confiança fica a mesma, com uma regra a mais: o **Alta** exige pelo menos 2 jogadores, porque a média de uma pessoa só não é a média do servidor.
  - **Comparar personagens:** lista os personagens públicos, cada um com o `@dono`. O select de Criatura entra aqui, e a combinação responde "quem rende mais em Lion Hydra entre os sorcerers".
  - **O gráfico "Raw XP/h por hunt" fica de fora.** A linha do tempo de várias pessoas misturadas não diz nada.
- **Confusão de números:** um KPI em Geral nunca aparece com o mesmo rótulo de Minhas sem a meta acima. A meta não rola para fora da tela: fica sticky junto do seg.

## 4. Visibilidade em Nova hunt

**O controle fica na barra de salvar, ao lado do botão:**
```
  Visibilidade  [🌐 Pública | 🔒 Particular]        [ Salvar hunt pública ]   Ctrl+Enter
  Pública: qualquer pessoa vê tudo, inclusive equipamento e o texto do analyzer.
```
- É um seg de 2 itens, com ícones SVG de 16px (globo e cadeado) e o texto sempre visível. O ícone sozinho nunca basta.
- **O texto do botão acompanha a escolha:** `Salvar hunt pública` ou `Salvar hunt particular`. É a proteção contra publicar sem querer, e não adiciona nenhum clique.
- **O hint muda com a escolha:**
  - Pública: `Pública: qualquer pessoa vê tudo, inclusive equipamento e o texto do analyzer.`
  - Particular: `Particular: só você vê. Não entra no Geral.`
- **Padrão:** `Pública`, a não ser que a pessoa tenha mudado o padrão em `Conta`, com a opção `Novas hunts começam como: Pública | Particular`. A cada hunt nova o controle volta ao padrão; ele não guarda a última escolha.
- **1ª vez:** na primeira hunt da conta, aparece uma vez, acima da barra, a linha `.hint` `Suas hunts são públicas por padrão. Mude aqui ou em Conta.` com o botão `Entendi`, que some para sempre. Não é modal.
- **Personagem particular** (seção 6.3): o seg fica travado em Particular, com o hint `Thesas é particular, então a hunt também é.`
- **Editar hunt:** o mesmo controle aparece na barra, com o valor atual.

**Trocar depois, na página da hunt:**
- No cabeçalho aparece o chip `🌐 Pública` ou `🔒 Particular`, seguido do botão de texto `Tornar particular` ou `Tornar pública`.
- A troca é imediata, sem confirmação, com um toast que tem `Desfazer`:
  - `Agora só você vê esta hunt.`
  - `Hunt pública: aparece no Geral e no seu perfil.`
- Ao tornar particular, o toast também avisa: `Quem já abriu o link pode ter visto.` É a verdade.

## 5. Hunt de outra pessoa (`#historico/<id>`)

**Cabeçalho:**
```
  ← Histórico
  Lion Hydra  Elite                                       🌐 Pública
  27/12/2026 · 1h12 · Thesas · Sorcerer 397 · Dimension · por @lucas      ← "@lucas" é link para #u/lucas
```
- O conteúdo é o mesmo dashboard da hunt (KPIs, lucro, comparação e detalhes), **só para leitura**.
- **No lugar de Editar e Excluir:**
  - `Copiar texto do analyzer`;
  - `Ver perfil de @lucas`;
  - `Usar como base`, só para quem está logado: abre Nova hunt com o mesmo prey, charms, talismã e equipamento, sem o analyzer. É útil e barato, mas fica como **P2**.
- **A comparação** usa o seg `Comparar com:`
  - `Deste personagem` (padrão): as outras hunts **públicas** dele na mesma criatura e com o mesmo Elite. É a regra de hoje.
  - `Minhas` (só para quem está logado e tem hunts dessa criatura): as minhas hunts nessa criatura.
  - `Geral`: todas as hunts públicas da criatura com a mesma vocação.
  - Na hunt **minha**, as opções são `Deste personagem | Geral`.
  - O "Separar por" continua dentro de cada opção.
- **Hunt particular ou inexistente:** a mensagem é a mesma nos dois casos, para não revelar se a hunt existe: `Esta hunt não existe ou é particular.` Abaixo vem o botão `Ir para o Histórico`. O visitante vê também `Entrar`, porque pode ser uma hunt dele.

## 6. Perfil (o que era Personagens)

### 6.1 Meu perfil (`#perfil`)
```
  (L)  @lucas                                          [Ver como os outros veem]
       Membro desde dez/2026 · 2 personagens · 12 hunts (9 públicas)

  [ Personagens ]  [ Estatísticas ]  [ Conta ]          ← sub-abas = links #perfil/personagens etc.
```
- **Personagens:** os cards de hoje. O que muda:
  - o chip `🔒 Particular` nos personagens particulares;
  - o botão `Novo personagem`;
  - o editor de skills e inventário, igual ao de hoje.
- **Estatísticas:** um atalho, não um dashboard novo. Mostra os 4 KPIs de "Minhas" e o link `Abrir no Dashboard`.
- **Conta:**
  - `@handle` só para leitura, com o hint `Não dá para trocar.`;
  - `Novas hunts começam como: Pública | Particular`;
  - `Trocar senha`, com a senha atual e a nova;
  - `Gerar novo código de recuperação`, que invalida o anterior e mostra o passo 2 de novo;
  - `Sair de todos os dispositivos`;
  - `Código de importação`, num `<details>` fechado (seção 8);
  - **Zona de exclusão:** `Excluir conta`. Para confirmar, a pessoa digita `@lucas` e o texto diz `Apaga a conta, os personagens e todas as hunts. Não dá para desfazer.` O botão fica em `--danger`, com contorno, e nunca é `.primary`.

### 6.2 Perfil público (`#u/<handle>`)
```
  (L)  @lucas
       Membro desde dez/2026 · 2 personagens · 9 hunts públicas

  Personagens                                   (só os públicos)
  ┌ Thesas ─────────────┐ ┌ Srjair ─────────────┐
  │ Sorcerer · 397      │ │ Knight · 512        │      card só para leitura: skills e Raw XP/h médio das hunts públicas
  │ Dimension           │ │ Dimension           │      clicar → Histórico Geral filtrado por @lucas + personagem
  └─────────────────────┘ └─────────────────────┘
  Hunts recentes                                (as 10 últimas públicas, a mesma tabela do Histórico)
```
- O inventário de um personagem público aparece no card, recolhido em `Inventário (34 itens)`. Isso segue o "mostra tudo" do usuário. **Pergunta para o usuário:** o inventário também deve ser público?
- **Vazio:** `@lucas ainda não tem hunts públicas.`
- **Handle inexistente:** `Não encontrei @lucass.` e o link `Ver todos no Histórico Geral`.

### 6.3 O mesmo nome de personagem em contas diferentes
- **A identidade do personagem é dono + nome + mundo.** Dentro de uma mesma conta, o par nome + mundo continua único, como já é hoje.
- **Onde há dono, ele é mostrado** (Geral, perfil público e hunt de outra pessoa):
  - **Listas e tabelas:** o nome em text-1 e, na 2ª linha, `@lucas` em text-3.
  - **Lugares compactos** (opção de select, rótulo de barra, tooltip): `Thesas · @lucas`.
  - **Filtros:** um `<optgroup label="@lucas">` com os personagens dele.
  - **Quando o mesmo dono e o mesmo nome aparecem em mundos diferentes:** `Thesas (Dimension) · @lucas`. O mundo só aparece quando é preciso para desfazer a ambiguidade.
- **Em Minhas, não aparece o @**, porque tudo ali é meu.
- **Ninguém é dono do nome no jogo.** Duas contas podem registrar "Thesas". O perfil e a hunt mostram sempre quem registrou, com a frase `Registrado por @lucas`, e a tela não insinua que o personagem foi verificado. A verificação de que o personagem é seu fica para depois, e antes é preciso pesquisar se o Rubinot tem algum campo público, como o comentário do personagem, que sirva para provar.
- **Personagem particular: sim, vale ter.** O editor ganha `Visibilidade do personagem: Público | Particular`.
  - Um personagem particular some do perfil público e do Geral.
  - Todas as hunts dele ficam particulares, seja qual for a escolha de cada hunt. O app avisa isso com o seg travado em Nova hunt.
  - Quando o personagem volta a ser público, cada hunt volta à visibilidade que tinha. A visibilidade efetiva de uma hunt é "pública" só quando a hunt é pública **e** o personagem é público.
  - É a forma mais simples de dizer "não quero esse char exposto".

## 7. Sessão expirada, carregamento e erros

- **Sessão expirada na Nova hunt** (o salvar devolve 401):
  - O formulário fica como está.
  - Abre um diálogo (`<dialog>`, com o foco preso dentro) com o título `Sua sessão expirou` e o texto `Entre de novo para salvar. Nada do que você preencheu foi perdido.`
  - Dentro do diálogo ficam os campos de Entrar.
  - Depois de entrar, o salvar é refeito sozinho.
- **Sessão expirada em outras telas:** a pessoa vai para `#entrar?volta=<rota>`, com o texto acima do card `Sua sessão expirou. Entre de novo.`
- **Carregando:** as tabelas mostram `Carregando…`, como hoje. Os KPIs mostram `—` em text-3. Não há skeleton animado.
- **Ação de outro usuário recusada** (403, como editar a hunt de alguém pela URL): `Você só pode editar as suas hunts.`
- **Visitante em Nova hunt:** a aba existe e mostra um card no lugar do formulário:
  ```
  Registre suas Bounty Tasks
  Cole o Hunt Analyzer, salve e acompanhe Raw XP/h, lucro e as melhores tasks.
  [ Criar conta ]   Entrar
  ```
- **Visitante no Geral vazio:** `Ainda não há hunts públicas. Crie uma conta e registre a primeira.`
- **Meu Histórico, conta nova:** `Você ainda não registrou hunts.` com o botão `Registrar a primeira hunt`. Abaixo vem o link `Ver hunts públicas`, que muda o seg para Geral.

## 8. Migração dos dados atuais (dono `"local"`)

O que existe hoje é 1 personagem (Thesas, Dimension) e 3 hunts, todos com `OwnerId="local"`.

**Antes de alguém assumir os dados**, os registros `"local"` não aparecem para ninguém. Eles contam como particulares de um dono que ainda não existe, e nada vaza quando o site entra no ar.

**Fluxo:**
1. No start, enquanto houver dados `"local"`, o servidor escreve no console: `Dados locais sem dono: 1 personagem, 3 hunts. Código para assumir: 7KQ4-M2XD (vale até reiniciar).`
2. O usuário cria a conta normalmente e vai em `Conta` → `Código de importação` (um `<details>` fechado). O texto é: `Recebeu um código de quem administra o site? Digite aqui para trazer dados existentes para a sua conta.`
3. Se o código estiver certo, os dados `"local"` passam para a conta dele e o código deixa de valer. A mensagem é: `Pronto: 1 personagem e 3 hunts agora são seus.`
   - **As 3 hunts chegam como particulares**, porque foram criadas quando tudo era privado. A mensagem continua: `Elas chegaram como particulares.` e oferece o botão `Tornar as 3 públicas`.
4. **Código errado:** `Código inválido.` O limite é de 5 tentativas por hora por conta.
5. **Nenhum dado local:** se ninguém tem dados para assumir, o `<details>` não aparece. Assim a tela não chama atenção à toa.

**A mesma conta vira a de admin**, com 2 comandos de console:
- `--reset-senha @handle` gera um código temporário. É o "Perdeu o código?".
- `--ocultar-hunt <id>` tira do ar uma hunt pública abusiva.

Isso é só console. Não há tela de admin na v1.

## 9. Microcopy (tabela única)

| Onde | Texto |
|---|---|
| Subtítulo do login | `Seu registro de Bounty Tasks no Rubinot.` |
| Abas | `Entrar` · `Criar conta` |
| Labels | `@handle` · `Senha` · `Nova senha` · `Código de recuperação` |
| Checkbox | `Manter conectado neste dispositivo` |
| Botões | `Entrar` / `Entrando…` · `Criar conta` / `Criando…` · `Trocar senha` · `Continuar` |
| Handle | `Verificando…` · `✓ @x está livre` · `@x já existe. Que tal @x_rp?` · `Use só letras minúsculas, números, _ e ponto.` · `Mínimo de 3 caracteres.` · `Esse @handle é reservado.` |
| Senha | `7 de 10 caracteres` · `✓ Tamanho ok` · `Essa senha é muito comum. Use uma frase, por exemplo três palavras.` · `A senha não pode ser o seu @handle.` |
| Login | `@handle ou senha incorretos.` · `Muitas tentativas. Tente de novo às 21:40.` · `Não consegui falar com o servidor. Confira a internet e tente de novo.` |
| Código | `Guarde seu código de recuperação` · `Sem e-mail, este código é a única forma de recuperar a conta se você esquecer a senha.` · `Guardei o código em um lugar seguro` |
| Rodapé do login | `Explorar hunts públicas` · `Loot Split` |
| Menu da conta | `Meu perfil` · `Personagens` · `Conta` · `Sair` |
| Seg | `Minhas` · `Geral` |
| Meta | `Suas hunts · públicas e particulares` · `Hunts públicas · 42 hunts de 9 jogadores` · `Suas hunts particulares não entram aqui.` |
| Visibilidade | `Pública` · `Particular` · `Salvar hunt pública` · `Salvar hunt particular` · os hints da seção 4 |
| Toasts | `Agora só você vê esta hunt.` · `Hunt pública: aparece no Geral e no seu perfil.` · `Quem já abriu o link pode ter visto.` |
| Hunt alheia | `por @lucas` · `Esta hunt não existe ou é particular.` · `Você só pode editar as suas hunts.` |
| Sair | sem confirmação. Volta para `#entrar` com a linha `Você saiu.` acima do card |

## 10. Ordem sugerida (para o técnico)

1. SQLite com as mesmas entidades, mais `User` e `Session`. Os dados `"local"` são importados como estão.
2. Cadastro, login, logout e sessão por cookie (`HttpOnly`, `Secure`, `SameSite=Lax`), com hash de senha (PBKDF2 ou Argon2), os limites de tentativa e o código de recuperação.
3. Dono em todas as rotas da API. Editar e excluir passam a exigir que a pessoa seja a dona. Nas leituras, quem não é dono só recebe o que é público.
4. As telas de Entrar e Criar conta (seção 2), o header com o avatar e o menu, e o card do visitante em Nova hunt.
5. Visibilidade na Nova hunt, na página da hunt e no Histórico Minhas.
6. O seg Minhas × Geral no Histórico e no Dashboard.
7. Os perfis `#perfil` e `#u/<handle>`, e o personagem particular.
8. O código de importação, junto com os dois comandos de console.

## 11. Riscos e perguntas para o diretor e o usuário

1. **Conteúdo público com cadastro aberto:** o texto do analyzer e os nomes de personagens são escritos pelo usuário. Na v1, a moderação é só ocultar pelo console. Falta definir se precisa de um botão "Denunciar".
2. **Ninguém verifica quem é dono de um personagem.** Alguém pode registrar "Thesas" para se passar pelo jogador. A mitigação é mostrar sempre o `@dono`. A verificação de verdade depende de pesquisar o site do Rubinot.
3. **Inventário público:** "mostra tudo" vale também para o banco do personagem? Proponho que sim, recolhido. Falta a confirmação do usuário.
4. **Foco vermelho nos campos de login, branco no resto do app:** o diretor escolhe entre unificar e manter a diferença.
5. **Sem e-mail, perder o código de recuperação significa depender do admin.** É aceitável para um grupo de amigos, mas não para um site grande. Um e-mail opcional fica para depois.
6. **O handle não pode ser trocado** para os links `#u/` não quebrarem. Se o usuário quiser trocar, a solução é um redirecionamento do handle antigo.
7. **Faixa de level no Geral:** uma média de lvl 200 com lvl 900 engana. Por enquanto a faixa de level aparece sempre na meta. Um filtro `Perto do meu level (±100)` é forte candidato para a v2.
8. **Hospedagem:** precisa de HTTPS obrigatório e de backup diário do arquivo SQLite. Isso é técnico, mas sem isso o login não é seguro.
9. **LGPD:** com o cadastro aberto, o `Excluir conta` precisa apagar tudo de verdade. Ele já está no plano.

**Fora da v1:**
- e-mail;
- login com Google ou Discord;
- seguir pessoas;
- feed;
- comentários e curtidas;
- avatar com upload;
- verificação de personagem;
- tela de admin;
- denúncia;
- troca de handle;
- "Usar como base", que é P2.

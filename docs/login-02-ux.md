# Login 02: especificação de UX/UI (contas, Minhas × Geral, visibilidade, Perfil)

Diretor de UX, 29/12/2026. A base é o `login-01-criativo.md`. Onde este documento não fala de um ponto, vale o criativo. Onde ele **corta** algo, o corte vale.

**Regras fixas:**
- Os tokens e componentes do app continuam os mesmos.
- O vermelho `#cf2329` aparece só em três lugares: no `.primary`, na borda de algo selecionado e no sublinhado da aba ativa.
- Os erros usam `--danger` e sempre têm texto.
- Os números curtos seguem o formato `2,1kk`.
- Nada sobre o jogo é inventado.

**Decisões do usuário, que não reabro:**
- o site fica hospedado na internet;
- o cadastro é aberto;
- uma hunt pública mostra tudo, inclusive o texto do analyzer;
- uma hunt nova começa pública;
- o banco é o MySQL do usuário.

## 0. Escopo da v1: o que entra e o que corta

O pedido do usuário tem quatro partes, e a v1 entrega essas quatro **completas e seguras**:
1. login e cadastro bonitos;
2. visão Minhas × Geral;
3. escolher pública ou particular ao salvar a hunt, com pública como padrão;
4. a tela Personagens vira o Perfil.

| Item do criativo | Decisão | Por quê |
|---|---|---|
| Cadastro em 3 passos (formulário, código de recuperação, 1º personagem) | **Corta para 1 passo**: @handle e senha. Depois do cadastro, a pessoa vai direto para Nova hunt, onde o `+ Novo personagem…` já existe. | Cada passo a mais é uma chance de desistir. O 1º personagem já tem um lugar natural para ser criado. |
| Código de recuperação e `#recuperar` | **Depois.** Na v1, "Esqueci a senha" explica que a recuperação é com o admin. O admin gera uma senha temporária pelo console (`--reset-senha @handle`). | Ninguém pediu isso. Para um grupo de amigos, recuperar com o admin é aceitável e tira uma tela e um segredo para guardar. |
| Disponibilidade do @handle em tempo real | **Simplifica:** checa no blur e no envio, com uma requisição só. | O resultado é o mesmo, com menos requisições e menos mensagens piscando. |
| Lista de senhas comuns | **Depois.** Na v1 a senha precisa de pelo menos 10 caracteres e não pode ser igual ao @handle. | Com esse tamanho mínimo, a segurança já é boa, sem arquivo extra. |
| Honeypot, limite de contas por IP e limite de tentativas de login | **Entra.** | É barato. Num site aberto na internet, é o mínimo de segurança. |
| Menu do avatar com Personagens dentro | **Não entra.** O **Perfil vira a 5ª aba**, no lugar de Personagens (seção 1). | O usuário disse que a tela de personagens "agora deve ser o perfil". Ela continua na nav. Escondida num menu, ficaria difícil de achar e seria mais um componente com regras de acessibilidade. |
| Avatar | **Depois.** O header mostra só `@lucas`. | Só a letra num círculo não traz informação. |
| Perfil público `#u/<handle>` | **Depois.** Clicar em `@lucas` abre o Histórico Geral filtrado por esse jogador. | O filtro já mostra o que importa (as hunts dele), sem uma tela nova. |
| Personagem particular | **Depois.** | A visibilidade fica na hunt. Um personagem só aparece no Geral se tiver hunts públicas. Com isso, a "visibilidade efetiva" deixa de ser uma combinação difícil de explicar. |
| Sub-aba Estatísticas no Perfil | **Corta.** | Esse conteúdo já está no Dashboard em Minhas. |
| Dashboard Geral | **Entra, reduzido**: KPIs, Melhores hunts e Recomendadas. Ficam fora o gráfico de linha e o Comparar personagens. | A média por classe com várias pessoas é o motivo do Geral. Ranking por jogador ninguém pediu. |
| "Comparar com: Minhas/Geral" na hunt de outra pessoa | **Depois.** | A comparação com as outras hunts públicas do mesmo personagem já basta. |
| "Usar como base" | **Depois.** | Já era P2. |
| Diálogo de login por cima da Nova hunt quando a sessão expira | **Troca** por um rascunho salvo no navegador e um redirecionamento (seção 7). | O formulário continua sem se perder, e não é preciso um `<dialog>` com foco preso. |
| Aviso de 1ª vez "públicas por padrão", texto do botão `Salvar hunt pública`, alternar pública/particular na página da hunt com Desfazer | **Entra.** | É o que protege o padrão público de surpresas. |
| Código de importação dos dados `"local"` | **Entra.** | Sem ele, as 3 hunts reais do usuário ficam sem dono. |
| Excluir conta | **Entra.** | O cadastro é aberto (LGPD). |
| Trocar senha e Sair de todos os dispositivos | **Entra.** | É barato e é o básico de uma conta. |

## 1. Header e navegação

**Logado, a partir de 960 px:**
```
[logo] Bounty Task Rubinot      Nova hunt  Histórico  Dashboard  Loot Split  Perfil          @lucas · Sair
```
- **Abas:** são 5 links, como hoje. `Perfil` (`#perfil`) fica no lugar de `Personagens`.
- **À direita:**
  - `@lucas` em 13px, text-3, como texto. Ele diz quem está logado e não é link, porque a aba Perfil já cumpre esse papel.
  - `·` seguido de `.txt` `Sair`.
- **Rótulos curtos abaixo de 640 px:** `Hunt · Histórico · Dashboard · Split · Perfil`. A soma dá uns 320 px, então cabe em 375 px. As regras de breakpoint de `personagens-02-ux.md` §1 continuam valendo.
- **Abaixo de 960 px:** o bloco `@lucas · Sair` sai do header. O `Sair` fica no cabeçalho do Perfil (§6).

**Visitante:**
```
[logo] Bounty Task Rubinot      Nova hunt  Histórico  Dashboard  Loot Split                  Entrar  [Criar conta]
```
- O visitante não tem a aba Perfil.
- `Entrar` é um `.txt`. `Criar conta` é um `.btn` de contorno, sem vermelho.
- Abaixo de 640 px, a 1ª linha mostra a marca e `Entrar` à direita (`.txt`, 44 px de altura). O `Criar conta` fica dentro da tela de entrar.

**Redirecionamentos:**
- `#personagens` → `#perfil`
- `#personagens/novo` → `#perfil/novo`
- `#personagens/<id>` → `#perfil/<id>`
- Os redirecionamentos usam `replaceState`.

## 2. Entrar e Criar conta

### Rotas e entrada

- `#entrar` e `#criar-conta`. As duas abas de dentro do card são **links** para essas rotas, não um tablist. É o mesmo padrão da nav.
- Nessas rotas, o header do app e a nav não aparecem, e a página é só o card.
- Visitante que abre `/` ou `#hunt` → vai para `#entrar`.
- Usuário logado que abre `#entrar` → vai para `#hunt`.
- Links diretos para hunts públicas, para o Histórico e para o Dashboard em Geral, e para o Loot Split abrem **sem login**.

### Composição

Vale o esboço da seção 2.1 do criativo, com estas medidas:
- **Fundo:** preto, com um radial leve `#141414` no topo.
- **Logo:** 56 px, `object-fit:cover`, `alt=""`.
- **Título:** `Bounty Task Rubinot`, 20/600.
- **Subtítulo:** `Seu registro de Bounty Tasks no Rubinot.`, 13 px, text-2.
- **Card:**
  - 400 px de largura, `--surface`, borda `--line`, raio 12, padding 32;
  - abas `Entrar` / `Criar conta`, com a ativa em text-1 e sublinhado `--accent` de 2 px.
- **Rodapé:** 24 px abaixo do card, com os links `Explorar hunts públicas` (→ `#historico?v=geral`) `·` `Loot Split` (→ `#loot`), em 13 px text-2.
- **Animação:** o card entra com `opacity` e `translateY(8px)` em 220 ms. Ao trocar de aba, há um cross-fade de 120 ms. Com `prefers-reduced-motion`, nada anima. Os erros não tremem.

**Foco (pergunta do criativo): unificar no branco.**
- O app inteiro, inclusive o login, usa o foco branco que já existe: borda text-1 e anel de 1 px.
- Motivo 1: o vermelho é reservado para "selecionado" e para o primário. Um campo em foco não é nenhum dos dois.
- Motivo 2: o branco tem contraste de cerca de 15:1, e o #cf2329 tem 3,4:1.
- Motivo 3: a tela de login não pode ter regras diferentes do resto.

**Abaixo de 640 px:**
- O card fica sem borda e sem fundo, com padding de 24 px dos lados e 16 px.
- O logo cai para 48 px e fica a 40 px do topo.
- Campos e botão têm 44 px de altura e fonte de 16 px.
- O layout não usa `100vh`, para o teclado do celular não esconder o botão.

### Entrar (`#entrar`)

`<form method="post">` com um submit de verdade, para o gerenciador de senhas funcionar. O Enter envia.

**Campos:**

| Campo | Controle | Detalhes |
|---|---|---|
| `@handle` | `input name="username" autocomplete="username" autocapitalize="none" spellcheck="false"` | Um `@` fixo dentro do campo, em text-3 (`aria-hidden`). Se a pessoa digitar `@`, ele é removido. Tudo vira minúscula. |
| `Senha` | `type=password autocomplete="current-password"` | Botão de texto `Mostrar`/`Ocultar` dentro do campo, com `aria-pressed` e `aria-controls`. |
| `Manter conectado neste dispositivo` | `label.check` | Vem marcado. Marcado, o cookie dura 30 dias e se renova a cada uso. Desmarcado, é cookie de sessão. |
| Botão | `.primary` | 100% da largura, 40 px (44 px no mobile), texto `Entrar`. |

- Ao carregar, o foco vai para o @handle.
- O link `Esqueci a senha` fica na linha do rótulo Senha. Ele abre um hint logo abaixo do campo: `Peça a quem administra o site uma senha temporária. Depois de entrar, troque em Perfil › Conta.`

**Estados:**
- **Enviando:** o botão mostra `Entrando…` e fica desabilitado.
- **Campo vazio:** o `.err` aparece no campo, com `Digite seu @handle.` ou `Digite a senha.`, e o foco vai para o primeiro campo vazio.
- **Erro de credenciais:** um `.err` acima do botão, com `role="alert"`, diz `@handle ou senha incorretos.` A senha é apagada, o foco vai para ela e o @handle continua preenchido.
- **Muitas tentativas** (5 em 15 min, por handle e por IP): `Muitas tentativas. Tente de novo às 21:40.` O botão fica desabilitado até essa hora.
- **Sem conexão com o servidor:** `Não consegui falar com o servidor. Confira a internet e tente de novo.`
- **Sucesso:** vai para o `?volta=` ou para `#hunt`, sem toast.
- **Senha temporária:** quem entra com uma senha gerada pelo admin vai para `#perfil/conta`. Lá aparece o `.banner` `Você entrou com uma senha temporária. Crie uma nova.`, com o foco em `Nova senha`.

### Criar conta (`#criar-conta`): um passo só

- Se a pessoa já tinha digitado um @handle em Entrar, ele continua no campo.
- **`@handle`:**
  - entre 3 e 20 caracteres, com `a–z`, `0–9`, `_` e `.`, começando por letra;
  - hint fixo: `É o seu nome no site. Aparece nas suas hunts públicas. Não dá para trocar depois.`;
  - o caractere inválido gera aviso na hora: `Use só letras minúsculas, números, _ e ponto.`;
  - **no blur**, com o formato válido, aparece uma linha com `aria-live="polite"`. Ela mostra `Verificando…` e, em seguida, `✓ @lucas está livre` (text-2; o ✓ não é verde, para seguir a regra de "nada chamativo") ou `@lucas já existe.` (`--danger`);
  - com menos de 3 caracteres, no blur: `Mínimo de 3 caracteres.`;
  - para nomes reservados (`admin`, `perfil`, `entrar`, `rubinot`, `suporte`, `geral`, `minhas`): `Esse @handle é reservado.`
- **`Senha`:**
  - `autocomplete="new-password"`, com o mesmo botão `Mostrar`. Não há campo de confirmação;
  - o hint acompanha a digitação: `7 de 10 caracteres`, depois `✓ Tamanho ok`;
  - se a senha for igual ao @handle: `A senha não pode ser o seu @handle.`
- **Campo honeypot** escondido.
- **Botão:** `.primary` `Criar conta`, que mostra `Criando…` enquanto envia.
- **Erros do servidor:**
  - `@lucas já existe.` no campo @handle;
  - `Muitas contas criadas desta rede hoje. Tente amanhã.` acima do botão, com `role=alert`.
- **Sucesso:** a pessoa já entra logada e vai para `#hunt`.
  - O toast diz `Conta criada. Bem-vindo, @lucas.`
  - A seção Personagem fica aberta, já com o hint de "sem personagem" que existe hoje: `Crie um personagem para não preencher vocação e mundo toda vez.`
  - Não há tela de boas-vindas.

## 3. Minhas × Geral

**Controle:**
- Um `.seg` `Minhas | Geral`, com o rótulo oculto `Visão`. Ele é o **primeiro item** da `.filters` no Histórico e no Dashboard.
- A escolha vai para a URL (`#historico?v=geral`, `#dashboard?v=geral`) e para o `localStorage`.
- O padrão para quem está logado é `Minhas`.
- O visitante não vê o seg. No lugar dele aparece o texto `Hunts públicas de todos · Entre para ver as suas`, em 13 px text-2, com `Entre` como link para `#entrar`.

**De quem são os números:** isso entra na linha de meta que já existe, como **primeiro item**. Não vira uma linha nova.
- **Histórico (`.hist-sum`):**
  - Minhas: `Suas hunts · 12 hunts · 9h40 · …`
  - Geral: `Hunts públicas · 42 hunts de 9 jogadores · …`
- **Dashboard (`.dash-meta`):**
  - Minhas: `Suas hunts · Sorcerer · …`
  - Geral: `Hunts públicas · Sorcerer · 42 hunts · 9 jogadores · lvl 210–890 · últimos 30 dias`
- Em Geral, se a pessoa logada tem hunts particulares, aparece abaixo o `.hint` `Suas hunts particulares não entram aqui.`

### Histórico

| | Minhas | Geral |
|---|---|---|
| Linhas | Todas as minhas hunts | As públicas de todos, inclusive as minhas |
| Personagem | `Thesas` | `Thesas` e, na 2ª linha, `@lucas` em text-3. Nas minhas, a 2ª linha é `você` |
| Particular | `.tag` `Particular` depois da data. As públicas ficam sem marca | Não aparecem |
| Filtros | Os de hoje, mais `Visibilidade` (`Todas`, `Públicas`, `Particulares`), que só aparece quando há hunts dos dois tipos | `Jogador`, `Personagem`, `Vocação`, `Criatura` e `Período` |

- O filtro `Jogador` usa `@handle`.
- O filtro `Personagem` agrupa os personagens com `<optgroup label="@lucas">`.
- Clicar em `@lucas`, em qualquer lugar, abre `#historico?v=geral&jogador=lucas`.

### Dashboard em Geral

- **Filtro `Vocação`:** para quem está logado, o padrão é a vocação do último personagem dele. Para o visitante, é `Todas`.
- **KPIs:** os mesmos 4 de Minhas.
- **Gráfico de linha:** **não aparece** em Geral. Com isso, `Melhores hunts` passa a ocupar a linha inteira.
- **Melhores hunts:** o rótulo de cada item fica `Lion Hydra · Thesas · @lucas · 27/12`.
- **Recomendadas:**
  - a 2ª linha fica `6 hunts · 3 jogadores · 4h10 · lvl 380–520`;
  - a confiança **Alta** passa a exigir também **2 jogadores ou mais**.
- **Comparar personagens:** não aparece em Geral.

**Filtro "Perto do meu level" (pergunta do criativo): fica para depois.** Na v1, a faixa de level sempre aparece na meta. O filtro só passa a valer a pena quando o Geral tiver gente de níveis bem diferentes, e hoje ele tem 1 jogador.

## 4. Visibilidade na Nova hunt

**Na barra de salvar, à esquerda do botão:**
```
[ Pública | Particular ]   [ Salvar hunt pública ]   Ctrl+Enter
Pública: qualquer pessoa vê tudo, inclusive equipamento e o texto do analyzer.
```
- O seg tem `role=radiogroup` e `aria-label="Visibilidade da hunt"`. É só texto, sem ícone.
- **O botão diz o que vai acontecer:**
  - `Salvar hunt pública` ou `Salvar hunt particular`;
  - na edição: `Salvar alterações (pública)` ou `Salvar alterações (particular)`.
- **Hint abaixo da barra:** 12 px, text-3, com `aria-live="polite"`. Muda com a escolha:
  - `Pública: qualquer pessoa vê tudo, inclusive equipamento e o texto do analyzer.`
  - `Particular: só você vê. Não entra no Geral.`
- **Padrão:**
  - o seg começa com o padrão da conta (`Perfil › Conta › Novas hunts começam como`), que de fábrica é `Pública`;
  - a cada hunt nova, ele volta para esse padrão;
  - na edição, ele mostra o valor que a hunt já tem.
- **Primeira hunt da conta:** acima da barra aparece uma única vez a linha `.hint` `Suas hunts são públicas por padrão. Mude aqui ou em Perfil › Conta.`, com o `.txt` `Entendi`. O `Entendi` grava a escolha na conta, e a linha não volta mais. Não é modal.
- **Abaixo de 640 px:** o seg ocupa a 1ª linha da barra, em largura total, com 44 px. O botão fica na 2ª linha, também em largura total.

**Visitante em Nova hunt:** no lugar do formulário aparece um `.empty`:
- título `Registre suas Bounty Tasks` (h2);
- texto `Cole o Hunt Analyzer, salve e acompanhe Raw XP/h, lucro e as melhores tasks.`;
- `.primary` `Criar conta` e `.txt` `Entrar`.

**Na página da hunt (só para o dono):**
- Ao lado do h2 aparece a `.tag` `Pública` ou `Particular`.
- Na barra de ações, depois de `Editar hunt`, vem o `.txt` `Tornar particular` ou `Tornar pública`.
- A troca é imediata, sem confirmação, e mostra um toast com `Desfazer`:
  - `Agora só você vê esta hunt. Quem já abriu o link pode ter visto.`
  - `Hunt pública: aparece no Geral.`
- **Card "Hunt salva"** (depois de salvar): a linha de resumo ganha `· pública` ou `· particular` no fim, por exemplo `304 abates de Bluebeak em 31min · pública`.

## 5. Hunt de outra pessoa (`#historico/<id>`)

- **Cabeçalho:**
  - a meta fica `28/12 11:52–12:23 · Thesas · Sorcerer 397 · por @lucas`;
  - `@lucas` é link para o Geral filtrado por esse jogador;
  - a `.tag` `Pública` aparece ao lado do h2.
- **Ações:**
  - só `Copiar texto`;
  - `Editar hunt`, `Excluir hunt` e `Tornar…` não aparecem.
- **Comparação:**
  - o título fica `Comparada às outras hunts públicas de Thesas`;
  - o grupo é o mesmo personagem, a mesma criatura e o mesmo Elite, só com hunts públicas;
  - o `Separar por` continua.
- **Card de salvo, inventário, preço do debuff:** a página é a mesma, só para leitura. Os números que dependem do personagem usam as hunts públicas do dono.
- **Hunt particular ou inexistente:** um `.empty` com `Esta hunt não existe ou é particular.` e o botão `Ir para o Histórico`. Para o visitante, aparece também o `.txt` `Entrar`. A mensagem é a mesma nos dois casos, para não revelar se a hunt existe.
- **URL forçada para editar a hunt de outra pessoa (403):** o toast mostra `Você só pode editar as suas hunts.` e a pessoa volta para a página da hunt.

## 6. Perfil (o que era Personagens)

**Rotas:**
- `#perfil`: a lista de personagens;
- `#perfil/<id>` e `#perfil/novo`: o editor, que continua igual;
- `#perfil/conta`.

**Cabeçalho** (`.page-h`):
- `h2` `@lucas`, em 20/600;
- a meta `Membro desde dez/2026 · 2 personagens · 12 hunts (9 públicas)`, em 12 px text-3;
- à direita, `.txt` `Sair`.
- Abaixo, sub-abas `Personagens | Conta`. São links com o mesmo estilo `.tabs` que já existe, com o sublinhado `--accent` na sub-aba ativa.

**Personagens:** iguais aos de hoje: cards, editor, inventário, excluir com `Desfazer`, e `Novo personagem`. Sem personagem particular.

**Conta:** são cards empilhados, todos na mesma coluna, com no máximo 560 px de largura.

| Card | Conteúdo |
|---|---|
| **Visibilidade** | `Novas hunts começam como` com um `.seg` `Pública \| Particular`. Salva ao mudar. Toast: `Padrão salvo.` |
| **Senha** | Campos `Senha atual` e `Nova senha` (as regras são as do cadastro), mais o `.btn` `Trocar senha`. Em caso de sucesso, aparece o toast `Senha trocada. Os outros dispositivos foram desconectados.` Se a senha atual estiver errada, o campo mostra o `.err` `Senha atual incorreta.` |
| **Dispositivos** | O `.btn` `Sair de todos os outros dispositivos`. Toast: `Os outros dispositivos foram desconectados.` |
| **Importar dados** | Só aparece quando o servidor tem dados `"local"` sem dono. O conteúdo está na tabela logo abaixo. |
| **Excluir conta** | Texto: `Apaga a conta, os personagens e todas as hunts. Não dá para desfazer.` Para confirmar, a pessoa digita o handle no campo `Digite @lucas para confirmar`. O botão `Excluir conta` fica em `.btn` com borda e texto `--danger`, e só habilita quando o texto bate. Depois de excluir, a pessoa vai para `#entrar`, que mostra `Conta excluída.` acima do card. |

**Card Importar dados, passo a passo:**
1. Texto: `Recebeu um código de quem administra o site? Ele traz os dados que já existiam para a sua conta.`
2. Campo `Código` e `.btn` `Importar`.
3. **Sucesso:** `Pronto: 1 personagem e 3 hunts agora são seus. Elas chegaram como particulares.` Logo depois, o `.btn` `Tornar as 3 públicas`.
4. **Erro:** `Código inválido.`, no máximo 5 tentativas por hora.

## 7. Sessão, carregamento e erros

- **Sessão expirada ao salvar (401):**
  1. O app guarda a Nova hunt inteira no `localStorage` (`rascunho-hunt`).
  2. Vai para `#entrar?volta=hunt`.
  3. Acima do card aparece: `Sua sessão expirou. Entre de novo: a hunt que você estava preenchendo está guardada.`
  4. Depois de entrar, o formulário é restaurado, **sem salvar sozinho**, e aparece o toast `Hunt restaurada. Confira e salve.`
- **Outras telas com 401:** vai para `#entrar?volta=<rota>`, com o texto `Sua sessão expirou. Entre de novo.`
- **Sair:** não pede confirmação. Vai para `#entrar` com `Você saiu.` acima do card.
- **Carregando:** `Carregando…` como hoje. Os KPIs mostram `—`.
- **Vazios:**
  - Geral, para o visitante: `Ainda não há hunts públicas. Crie uma conta e registre a primeira.`
  - Geral, para quem está logado: `Ainda não há hunts públicas.`
  - Minhas, numa conta nova: `Você ainda não registrou hunts.`, com o botão `Registrar a primeira hunt` e o `.txt` `Ver hunts públicas`, que troca para Geral.

## 8. O mesmo nome de personagem em contas diferentes

**Identidade no sistema:** o personagem é identificado pelo `id`. Dentro da mesma conta, o par nome + mundo continua único. Duas contas podem ter um personagem chamado "Thesas".

**Exibição:**

| Lugar | Regra | Exemplo |
|---|---|---|
| Minhas, Perfil e Nova hunt | Só o nome. Tudo ali é seu. | `Thesas` |
| Tabelas e listas em Geral | Nome em text-1 e, na 2ª linha, o @handle em text-3 (ou `você`) | `Thesas` / `@lucas` |
| Lugares compactos em Geral (rótulo de barra, tooltip, meta da hunt) | `Nome · @handle` | `Thesas · @lucas` |
| Filtros em Geral | `<optgroup label="@lucas">` com os personagens dele | |
| Mesmo dono, mesmo nome, mundos diferentes | O mundo só entra quando é preciso para não confundir | `Thesas (Dimension) · @lucas` |
| Página da hunt de outra pessoa | `por @lucas` | |

O site nunca diz que um personagem é "de" alguém de verdade. Ele só mostra quem registrou.

## 9. Recomendações para as perguntas ao usuário

1. **O inventário de um personagem é público?** Recomendo que **não**, na v1. Ele aparece só para o dono.
   - A hunt pública já mostra o equipamento que foi usado.
   - O inventário mostra o que a pessoa tem guardado, e isso não é uma hunt.
   - Como na v1 não existe perfil público, o inventário não teria onde aparecer.
2. **Sem denúncia nem moderação na v1?** Recomendo **sim, sem**. A v1 fica só com o comando de console `--ocultar-hunt <id>`.
   - Para um grupo de amigos isso basta.
   - O botão `Denunciar` entra quando aparecerem desconhecidos no Geral.
3. **E se alguém usar o nome do personagem de outra pessoa?** Recomendo **aceitar na v1** e reduzir o problema mostrando sempre o `@dono` fora de Minhas.
   - O texto é sempre "por @lucas", sem nada que sugira verificação.
   - A verificação de verdade fica para depois e depende de pesquisar se o Rubinot tem algum campo público que sirva de prova, como o comentário do personagem.

## 10. Ordem de implementação

1. Backend:
   - `User` e `Session` no MySQL;
   - cookie `HttpOnly`, `Secure` e `SameSite=Lax`;
   - hash de senha;
   - os limites de tentativa;
   - o dono em todas as rotas: editar exige ser o dono, e a leitura de quem não é o dono só recebe o que é público;
   - `--reset-senha` e `--ocultar-hunt`;
   - o código de importação.
2. A tela Entrar/Criar conta e o header nos dois estados (logado e visitante), mais o `.empty` do visitante em Nova hunt.
3. A visibilidade:
   - na barra de salvar, com o texto do botão e o aviso de 1ª vez;
   - na página da hunt, com a tag e o Tornar…;
   - na tag `Particular` do Histórico Minhas.
4. O seg Minhas × Geral no Histórico e no Dashboard, com a regra de nomes da §8.
5. O Perfil, com cabeçalho, sub-abas e Conta, mais os redirecionamentos de `#personagens`.
6. O rascunho no `localStorage` para o 401.

**Testes de UX, em 375 px e no desktop:**
- cadastrar, cair em Nova hunt, criar o personagem, ver `Salvar hunt pública`, salvar e ver a hunt no Geral numa janela anônima;
- tornar a hunt particular, conferir que a janela anônima mostra `Esta hunt não existe ou é particular.`, e desfazer;
- errar a senha 5 vezes e ver a mensagem com a hora;
- deixar a sessão expirar com a hunt preenchida, entrar de novo e conferir que o formulário foi restaurado;
- criar duas contas com o personagem "Thesas" e conferir os optgroups e o `@handle` no Geral.

## 11. Depois

- recuperação por código ou por e-mail;
- login com Discord ou Google;
- perfil público `#u/<handle>`;
- avatar;
- personagem particular;
- inventário público;
- `Perto do meu level`;
- Comparar personagens e gráfico de linha em Geral;
- "Comparar com: Minhas/Geral" na hunt de outra pessoa;
- "Usar como base";
- denúncia;
- verificação de personagem;
- troca de handle;
- lista de senhas comuns;
- tela de admin.

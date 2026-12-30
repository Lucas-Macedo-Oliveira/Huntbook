# Primeiro personagem depois de "Criar conta" (30/12/2026)

Pedido do usuário (voz):
- depois de criar a conta, um passo a passo: personagem, level, classe e skills;
- depois, "deseja adicionar seu banco também?", explicando por que isso é útil (os minor charms etc.);
- um botão "Deixar para depois".

## Decisões
- **É uma página, não um modal.** As rotas são `#bem-vindo/1` e `#bem-vindo/2`.
  - A grade de Charms (14 Major + Minor) não cabe num modal a 1366×768.
  - Uma página também aguenta F5 e Voltar.
- **Reusa os cards do editor** (os mesmos componentes do #perfil/novo), numa coluna central de 720 px. Não há formulário novo.
- **2 passos, sem tela de "concluído":**
  1. **Seu personagem:** o card Dados + o card Skills.
  2. **O que ele tem:** os Charms, com os Itens em `<details>`.
- **A Aparência fica fora do passo a passo.** O boneco padrão é o da vocação, e a pessoa troca depois no Perfil, porque o outfit não muda nenhuma recomendação.

## Quando aparece
- **Só logo depois de criar a conta, com 0 personagens.**
  - No sucesso do signup, grave `sessionStorage.onboard = 1` e vá para `#bem-vindo/1`.
  - O login nunca abre o passo a passo.
- **Recarregar a página** com a flag ainda presente volta ao mesmo passo.
- **A flag é apagada** ao terminar, ao "Deixar para depois", ao sair da conta ou se a conta já tem personagem.

## Progresso
- No topo da coluna: "**1 Personagem — 2 Charms e itens**".
  - O passo atual fica em text-1 600; o outro, em text-3.
  - Não use barra nem vermelho. Use `aria-current="step"`.
- O título do passo fica embaixo: "Cadastre seu personagem" ou "Quer adicionar o que ele tem?".

## Passo 1: Seu personagem
- Use o card **Dados** como está (Nome, Mundo, Level, Vocação) e, embaixo, o card **Skills**, que muda com a vocação.
- **Obrigatórios:** Nome, Level e Vocação. As Skills são opcionais e levam a dica "Pode preencher depois".
- O foco vai para o Nome ao abrir.
- **Barra inferior fixa**, a mesma do editor:
  - primário "**Continuar**" (Ctrl+Enter);
  - ao lado, o link text-2 "**Deixar para depois**".
- **"Continuar" salva o personagem na hora** (o mesmo POST do editor) e vai para o passo 2. Pular o passo 2 não perde o passo 1.
- **"Deixar para depois" no passo 1 não cria nada.** A pessoa vai para **Nova hunt**.

## Passo 2: Quer adicionar o que ele tem?
- **Por quê**, logo abaixo do título, em 2 linhas de 13 px text-2. Prometa só o que o site já faz:
  - "**Charms:** o Guia diz qual charm pôr em cada criatura com os níveis que você tem, e o que vale desbloquear ou subir primeiro."
  - "**Itens:** ficam guardados para a recomendação de set, que ainda vai chegar. As hunts que você salvar também preenchem isso sozinhas."
- **Card Charms aberto**, como no editor (Major e Minor, — 1 2 3).
- **Card Inventário dentro de `<details>`**, fechado: "Itens (opcional)".
- **Barra inferior:**
  - primário "**Salvar e terminar**";
  - o link "**Deixar para depois**";
  - à esquerda, "← Voltar", que leva ao passo 1 já preenchido e salvo.
- **Depois de "Salvar e terminar" ou de "Deixar para depois"**, a pessoa vai para **Nova hunt**, com esse personagem já escolhido.
  - Um aviso em aria-live e numa linha de 13 px: "Personagem salvo. Charms e itens ficam no Perfil quando quiser."

## Depois de pular: sem lembrete novo
- **Pulou o passo 1:**
  - o Perfil com 0 personagens já tem o estado vazio com "Novo personagem";
  - o botão leva ao editor normal, e não ao passo a passo.
- **Pulou o passo 2:** o card do personagem no Perfil já diz "Charms não preenchidos" e "Skills não preenchidas", e isso basta.
- Nada de banner, de selo ou de pedido repetido em outras telas. Lembrar é papel do Perfil.

## Prioridades
- **P1:**
  1. a rota `#bem-vindo/1|2` com a flag no sessionStorage, só depois do signup e só com 0 personagens;
  2. o passo 1 com os cards Dados e Skills, salvando ao "Continuar";
  3. o passo 2 com o "por quê" honesto e o card Charms;
  4. o "Deixar para depois" nos 2 passos, com o destino descrito acima (o passo 1 não cria nada);
  5. o progresso em texto, com aria-current.
- **P2:**
  6. o Inventário em `<details>`;
  7. a Nova hunt com o personagem já escolhido e o aviso "Personagem salvo";
  8. o "← Voltar" no passo 2.
- **Aceite**, a 1366×768:
  - o signup leva a `#bem-vindo/1`, e o login, mesmo de uma conta sem personagens, não leva;
  - "Deixar para depois" no passo 1 → Nova hunt, com 0 personagens no banco;
  - Continuar → F5 no passo 2 → o passo 2 continua lá e o personagem já existe;
  - Salvar e terminar → Nova hunt com o personagem escolhido;
  - nenhum texto promete uma recomendação de set já pronta;
  - não deixe contas de teste no banco: apague as que criar.

## Acabamento ("criar algo bonitinho") (P1)
- O usuário quer algo **acolhedor, não um formulário cru**, dentro da marca: preto, vermelho só no primário e na borda do que está selecionado, nada chamativo.

### Layout: a ficha ao lado do formulário
- **2 colunas**, ≈ 964 px no total, centradas (cabe a partir de 1280):
  - à esquerda, a **ficha do personagem**, de 300 px e `position: sticky` (top 24 px);
  - à direita, o formulário do passo, de 640 px. Ele substitui a coluna única de 720 px descrita acima.
- **A ficha** é um card bg-2, borda line, raio 12, padding 24, centralizado:
  - o **boneco** de 96 px num quadrado de 128 px com bg-3 e raio 12, usando o sprite que o editor de Aparência já usa;
    - **antes de escolher a vocação:** o outfit Citizen, com opacidade de 0,35;
    - **com a vocação escolhida:** o outfit padrão dela, com opacidade 1;
  - o **nome** em 20/600; antes de ser digitado, "Seu personagem" em text-3;
  - "**Knight · lvl 500 · Dimensian**" em 13 px text-2. Cada parte só aparece quando é preenchida;
  - as **skills**, em linhas de 12 px ("Sword 110 · Shielding 105"), que entram conforme são digitadas;
  - **no passo 2**, uma fileira de ícones de charm de 16 px. Cada charm aparece ao receber um nível, e o nível vai num número de 10 px no canto.
- **A ficha cresce conforme a pessoa preenche.** É a recompensa visual, e ela fica fixa entre os passos, como âncora.

### Boas-vindas
- **No passo 1, acima do progresso:**
  - "**Bem-vindo, @{usuario}.**" em 24/600;
  - embaixo, em 14 px text-2: "Vamos cadastrar seu personagem. Leva 1 minuto."
- **No passo 2**, o título "Quer adicionar o que ele tem, {Nome}?" usa o nome do personagem.

### Movimento (calmo)
- **Troca de passo:**
  - só a coluna do formulário se move: fade + translateY de 8 px para 0, em 180 ms ease-out;
  - a ficha não se mexe;
  - o foco vai para o título do passo.
- **Troca de vocação:** crossfade de 150 ms no boneco.
- **Um campo preenchido aparece na ficha** com um fade de 120 ms. O texto não pisca nem pula.
- **Com `prefers-reduced-motion`:** nenhuma transição.

### Proibido
- confete, brilho, glow, gradiente ou ilustração genérica;
- vermelho em outros lugares além do primário e da borda da vocação escolhida;
- uma tela extra de "parabéns" que atrase a chegada à Nova hunt.

### Aceite extra
- A 1366×768, a ficha fica visível nos 2 passos sem rolar a página.
- Os passos 1 e 2 cabem com a barra inferior fixa.
- Com reduced motion, nada se mexe.

## Revisão da implementação (30/12): **APROVADO** (2 P2, 2 P3)
- **O que olhei:** os prints w2 (passo 1) e w3 (passo 2), a 1366×768.
- **Cumpre:**
  - as 2 colunas, com a ficha fixa ao rolar e crescendo conforme a pessoa preenche;
  - as boas-vindas;
  - o progresso em texto;
  - os "porquês" literais;
  - os obrigatórios;
  - o "Deixar para depois" sem criar nada;
  - a regra de só aparecer depois do signup;
  - o reduced-motion.
- **Aceito:** no passo 2 o formulário rola, e a ficha fixa ao rolar continua visível. Era isso que importava.

### P2
1. **O Mundo está vazio no passo 1.** O editor mostra "Dimensian" por padrão (p5). Preencha também aqui, porque o usuário não deve ter que digitar o óbvio.
2. **No passo 2 há mais de 20 bordas vermelhas**, porque o "—" selecionado de cada charm usa o accent. Na primeira impressão do site, isso é chamativo.
   - O "—" selecionado deve usar a borda neutra (line forte) e o texto text-1.
   - O vermelho fica só nos níveis 1, 2 e 3.
   - O componente é compartilhado, então o editor do Perfil ganha a mesma correção.

### P3
3. **O sprite parece pequeno.** O boneco ocupa uns 40 px, por causa da margem transparente do sprite de 64 px. Desenhe em 2× com `image-rendering: pixelated`, de modo que o boneco encha a caixa de 128 px.
4. **"Alterações não salvas" na barra do passo a passo:** tire. No passo a passo ainda não há nada salvo para alterar, e o texto soa como um erro.

### Adendo do usuário: "bem passo a passo, de site moderno" + "Recomendado"
- **Aceito como foi feito:**
  - o subtítulo "Sua conta está criada. Agora adicione seu personagem: leva 1 minuto.";
  - a pílula "Recomendado" depois do primário (11 px text-3, borda line-strong, sem vermelho), com aria-describedby.
- **P2 · A sensação de "passo a passo moderno":**
  - hoje o progresso é uma linha de texto, e o passo 1 junta Dados e Skills numa tela que quase rola;
  - separe em **3 passos curtos, cada um sem scroll**:
    1. **Personagem:** Nome, Vocação e Level (com o Mundo já em Dimensian);
    2. **Skills:** os campos da vocação;
    3. **Charms e itens**.
  - Rotas `#bem-vindo/1|2|3`.
  - **Quando salvar:** o personagem é salvo ao sair do passo 1; os passos 2 e 3 só atualizam o que já foi salvo.
  - **"Deixar para depois"** fica em todos os passos. No passo 1 não cria nada; nos outros, mantém o que já foi salvo.
- **P2 · O progresso vira um stepper numerado**, no lugar do texto:
  - **Forma:** 3 círculos de 24 px com o número em 12/600, ligados por uma linha de 1 px na cor line, e o rótulo embaixo em 12 px.
  - **Passo atual:** borda de 1 px em text-1, número e rótulo em text-1.
  - **Passo concluído:** um ✓ em text-2 no círculo, e o círculo é clicável para voltar.
  - **Passo futuro:** em text-3.
  - **Sem vermelho e sem preenchimento colorido.** Use `aria-current="step"`. A ida e a volta da linha entre os passos não é animada.
- **O "← Voltar"** fica nos passos 2 e 3.
- **A ficha** continua igual: ela cresce nos 3 passos.

## Revisão final (30/12): **APROVADO** (1 P2, 1 P3)
- **O que olhei:** x1, x2 e x3.
- **O que está certo:**
  - os 3 passos, com o stepper numerado sem vermelho;
  - os títulos com o nome do personagem;
  - o Mundo já preenchido com Dimensian;
  - o "—" neutro, com o accent só nos níveis 1–3;
  - o sprite em 2× preenchendo a caixa;
  - a pílula "Recomendado".
- O "os itens e os charmes do personagem" do usuário confirma o passo 3 como está.

### P2
1. **A barra de botões muda de altura entre os passos:** fica em y≈613 no passo 1, ≈570 no passo 2 e no rodapé no passo 3.
   - O olho perde o "Continuar" a cada passo.
   - **Correção:** a barra fica sempre colada ao fundo da tela (fixed ou sticky bottom 0, com min-height no conteúdo), na mesma posição nos 3 passos.

### P3
2. **O passo 2 repete o texto:** o subtítulo "Como aparecem em Skills no cliente. Pode preencher depois." e a dica do card "Como aparece em Skills no cliente. O app não calcula nada com as skills." dizem quase o mesmo.
   - No passo a passo, esconda a dica do card.
   - Mantenha a linha "Preencha só a arma que você usa, ou mais de uma.".

## Revisão: alinhamento + "Editar aparência" no passo a passo (30/12): **APROVADO**
- **O que olhei:** al2, a 1440.
- **Alinhamento:** o logo, a ficha e a barra começam todos em 144, e o formulário termina em 1296, junto com a barra. Está resolvido, e o editor ficou igual.
- **Aparência:** "Editar aparência" na ficha, usando a mesma gaveta do editor. Escolher um outfit à mão desliga o outfit automático da vocação. Essa é a regra certa: não sobrescrever uma escolha manual, como no Local.
- **Observação, sem ação:** a 1440 o campo Nome fica com cerca de 790 px. É aceitável, porque segue o editor. Se incomodar, limite o card a 720 px, alinhado à esquerda (sem centralizar).

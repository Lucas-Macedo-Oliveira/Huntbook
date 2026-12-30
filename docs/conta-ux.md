# Perfil › Conta — reformulação de UX/UI

Escopo: só a aba **Conta** do Perfil (`renderConta()` em `wwwroot/index.html` e o CSS `.acc` em `wwwroot/css/app.css`).
Desktop 1280×800 e 1920×1080. Nenhum recurso novo de backend: tudo abaixo usa as rotas que já existem
(`PUT /api/me/prefs`, `POST /api/me/password`, `/logout-others`, `/import`, `/delete`, `me.tempPass`, `me.canImport`).

Larguras reais do conteúdo (`.wrap`): **1152 px** em 1280 (max 1200 − 2×24) e **1552 px** em 1920 (max 1600 − 2×24).

---

## 1. Diagnóstico da página atual

**Layout**
1. `.acc { max-width:560px }` alinhado à esquerda num conteúdo de 1152 px: **51 % da largura fica vazia** à direita. O cabeçalho do perfil e as abas vão até a borda direita ("Sair" a 1205 px); os cards param a 617 px. Página e conteúdo não conversam.
2. Quatro (ou cinco) cards empilhados com o mesmo peso visual: uma preferência, um formulário de segurança, um botão e uma ação destrutiva parecem a mesma coisa. Não há hierarquia nem agrupamento.
3. Tudo empilhado obriga rolagem em 1280×800 para algo que tem quatro controles: "Excluir conta" aparece cortado na dobra.
4. Dentro dos cards, os campos têm 320 px num card de 560 px: o vazio se repete dentro de cada card.
5. Títulos dos cards com 14 px, o mesmo tamanho do corpo. Alguns cards têm descrição, outros não.

**Visibilidade**
6. "Novas hunts começam como" não explica o que significa Pública (aparece no Geral com o seu @handle) nem que as hunts já salvas **não mudam**.
7. O retorno sai só no toast, no canto inferior esquerdo, longe do controle. Se o salvamento falha, o rádio continua marcado no valor novo e a tela mostra um estado que não é verdade.

**Senha**
8. Os campos ficam sempre abertos. O navegador pode preencher "Senha atual" sozinho ao abrir a página, e o formulário ocupa espaço o tempo todo para uma ação rara.
9. Não há botão Mostrar/Ocultar, que a tela de login já tem (`.pw`). Não há dica de tamanho antes do erro, e a regra "não pode ser o @handle" só aparece vinda do servidor.
10. A consequência ("os outros dispositivos saem") só aparece depois, no toast.
11. Depois do sucesso, `renderConta()` reconstrói a página e o foco cai no `<body>`.
12. Não há `<form>`, então Enter não envia.
13. Com senha temporária, o foco vai para "Nova senha", mas a primeira coisa a digitar é a senha temporária, em "Senha atual". O banner usa estilo inline.

**Dispositivos**
14. O título promete uma lista e entrega um botão. Não diz que este navegador continua conectado. Não tem estado de carregando e não trata erro de rede (`fetch` sem try/catch). O sucesso só aparece no toast.

**Importar**
15. Ação única e rara, enterrada entre Dispositivos e Excluir.

**Excluir conta**
16. O campo de confirmação e o botão vermelho ficam sempre à vista: a página "em repouso" já mostra a ação mais perigosa.
17. A consequência é genérica ("os personagens e todas as hunts"), sem números e sem dizer que as públicas também somem.
18. Bug: se o `fetch` lançar exceção (rede), o botão fica desabilitado para sempre. Em erro, o foco não vai para a mensagem.

**Geral**
19. Há dois "Sair" na mesma tela: um no topo do site e outro no cabeçalho do perfil.

---

## 2. Direções de layout

### A — Navegação lateral + conteúdo (padrão "Settings")

```
1280 ─────────────────────────────────────────────────────────────────────────
@zztestg  Membro desde dez/2026 · 3 personagens · 3 hunts (3 públicas)
Personagens | Conta
──────────────────────────────────────────────────────────────────────────────
┌────────────────┐  ┌──────────────────────────────────────────┐
│ Visibilidade  ▌│  │ Visibilidade                             │
│ Senha          │  │ [Pública|Particular]                     │
│ Sessões        │  ├──────────────────────────────────────────┤
│ Excluir conta  │  │ Senha …                                  │
└────────────────┘  └──────────────────────────────────────────┘   (vazio)
 220 px              ~720 px                                        ~170 px
```
1920: a navegação e o conteúdo continuam com o mesmo tamanho, e sobram cerca de 600 px vazios.
**Contra:** uma navegação para quatro itens que cabem numa tela é só enfeite. Adiciona um segundo nível de abas logo abaixo de "Personagens | Conta" e não resolve o vazio em 1920.

### B — Linhas descritivas (rótulo à esquerda, controle à direita)

```
1280 ─────────────────────────────────────────────────────────────────────────
Visibilidade                    │ ┌────────────────────────────────────────┐
Como suas novas hunts nascem.   │ │ [Pública|Particular]   texto de efeito │
────────────────────────────────┼─┴────────────────────────────────────────┘
Senha                           │ ┌────────────────────────────────────────┐
Pelo menos 10 caracteres.       │ │ [Trocar senha]                         │
────────────────────────────────┼────────────────────────────────────────────
Sessões / Excluir …             │ …
 300 px                          ~800 px
```
1920: a coluna da direita teria 1170 px, com o controle num canto e muito ar ao redor.
**Contra:** é tipograficamente elegante, mas é a mais alta: quatro linhas com divisórias, rolagem em 800 px quando abre a senha. Também repete o problema do vazio *dentro* da coluna da direita.

### C — Grade de duas colunas com "linhas de ação" ✅ (escolhida)

```
1280 (conteúdo 1152) ─────────────────────────────────────────────────────────
@zztestg  Membro desde dez/2026 · 3 personagens · 3 hunts (3 públicas)
Personagens | Conta
──────────────────────────────────────────────────────────────────────────────
[ banner senha temporária — largura total, só se me.tempPass ]
[ Importar dados …………………………………… [Código____] [Importar] — só se canImport ]
┌──────────── 564 ────────────────┐  ┌──────────── 564 ────────────────┐
│ Visibilidade das novas hunts    │  │ Sessões                         │
│ Aparecem no Geral…  [Púb|Part]  │  │ Encerra nos outros… [Desconectar│
│ ✓ Salvo                         │  │                      os outros] │
└─────────────────────────────────┘  └─────────────────────────────────┘
┌─────────────────────────────────┐  ┌─────────────────────────────────┐
│ Senha                           │  │ Excluir conta                   │
│ Pelo menos 10…   [Trocar senha] │  │ Apaga a conta, 3…[Excluir conta…]│
│ ─ ao abrir ───────────────────  │  └─────────────────────────────────┘
│ Senha atual      Nova senha     │
│ [•••••• Mostrar] [••••• Mostrar]│
│                  7/10 caracteres│
│        Cancelar [Salvar senha]  │
└─────────────────────────────────┘
```
```
1920 (conteúdo 1552) ── as mesmas duas colunas, cada uma com 764 px ─────────────
┌──────────────────── 764 ─────────────────────┐ ┌──────────────────── 764 ─────────────────────┐
│ Visibilidade…  (texto ≤ 46ch)   [Púb|Part]   │ │ Sessões…                  [Desconectar os…]  │
└──────────────────────────────────────────────┘ └──────────────────────────────────────────────┘
┌──────────────────────────────────────────────┐ ┌──────────────────────────────────────────────┐
│ Senha…                        [Trocar senha] │ │ Excluir conta…              [Excluir conta…] │
└──────────────────────────────────────────────┘ └──────────────────────────────────────────────┘
```

**Por que C:**
- **Ocupa a largura de verdade** nas duas resoluções: os cards vão de borda a borda do conteúdo, alinhados com o cabeçalho e as abas, sem esticar campos. Os campos têm teto de largura; os cards, não.
- **Linha de ação** (o que é + o que acontece à esquerda, controle à direita) é o padrão mais rápido de escanear em configurações, e escala bem: em 1920 só aumenta o espaço entre texto e controle.
- **Tudo cabe numa tela de 1280×800** em repouso, com ou sem banner e importação (§4).
- **Agrupamento semântico:** à esquerda, o que você *ajusta* (preferência, senha); à direita, o que *encerra* (sessões, conta). A ação destrutiva fica por último na leitura e no Tab, longe do botão principal da senha (outra coluna).
- **Divulgação progressiva:** a senha e a exclusão abrem só quando pedidas. A página em repouso é calma e não tem campo de senha para o navegador preencher sozinho nem campo de exclusão à vista.
- Reaproveita o que já existe: `.card` (raio 12, como `.char`), `.seg`, `.btn`, `.btn.danger`, `.primary`, `.txt`, `.pw`, `.field/.lbl/.err/.hint`.

---

## 3. Especificação da direção C

### 3.1 Estrutura (DOM, em ordem)

```
#chars
 ├─ div.acc-banner[role=note]                   (só se me.tempPass)
 ├─ section.acc-card.acc-wide#accImport          (só se me.canImport)
 └─ div.acc                                       (grade 2 colunas)
     ├─ div.acc-col
     │   ├─ section.acc-card#accVisCard   aria-labelledby=accVisT
     │   └─ section.acc-card#accPwCard    aria-labelledby=accPwT
     └─ div.acc-col
         ├─ section.acc-card#accSesCard   aria-labelledby=accSesT
         └─ section.acc-card.acc-danger#accDelCard aria-labelledby=accDelT
```

Cada card tem a **linha de ação**:
```
section.acc-card
 ├─ div.acc-row
 │   ├─ div.acc-txt
 │   │   ├─ h3.acc-t#…T           título
 │   │   └─ p.acc-d#…D            descrição (o efeito, em uma frase)
 │   └─ div.acc-ctl               controle (seg / botão)
 ├─ p.acc-st[role=status]          linha de retorno (vazia em repouso; sempre no DOM)
 └─ form.acc-more[hidden]          painel que abre (senha / exclusão)
```

### 3.2 CSS (substitui o bloco `.acc` atual, app.css ~528–530)

```css
/* Perfil › Conta */
.acc { display:grid; grid-template-columns:1fr 1fr; gap:24px; align-items:start; margin-top:8px; }
.acc-col { display:flex; flex-direction:column; gap:24px; min-width:0; }
.acc-card { background:var(--surface); border:1px solid var(--line); border-radius:12px; padding:24px; }
.acc-wide { margin:8px 0 24px; }
.acc-row { display:flex; align-items:center; gap:24px; }
.acc-txt { flex:1; min-width:0; }
.acc-t { font-size:15px; line-height:22px; font-weight:600; margin:0; color:var(--text-1); }
.acc-d { font-size:13px; line-height:20px; color:var(--text-2); margin:4px 0 0; max-width:46ch; }
.acc-ctl { flex:none; display:flex; align-items:center; gap:8px; }
.acc-st { font-size:13px; line-height:20px; margin:12px 0 0; color:var(--text-2); }
.acc-st:empty { display:none; }
.acc-st.ok { color:var(--success); } .acc-st.bad { color:var(--danger); }
.acc-more { margin-top:20px; padding-top:20px; border-top:1px solid var(--line); }
.acc-grid2 { display:grid; grid-template-columns:1fr 1fr; gap:16px; }
.acc-grid2 .field, .acc-del .field { max-width:360px; }
.acc-act { display:flex; justify-content:flex-end; align-items:center; gap:8px; margin-top:20px; }
.acc-ferr { margin:12px 0 0; }                       /* erro do formulário (429, rede) */
.acc-danger { border-color:color-mix(in srgb, var(--danger) 28%, var(--line)); }
.acc-del { display:flex; align-items:flex-end; gap:16px; }
.acc-del .field { flex:1; }
.acc-del .acc-act { margin-top:0; }
.acc-banner { display:flex; align-items:center; gap:12px; border:1px solid var(--line-strong); border-radius:12px;
              padding:14px 20px; margin:8px 0 24px; color:var(--text-1); background:var(--surface); }
.acc-imp form { display:flex; align-items:flex-start; gap:8px; }
.acc-imp input { width:200px; height:32px; text-transform:uppercase; letter-spacing:.08em; }
.hint.ok { color:var(--success); }
@media (max-width:1099px) { .acc { grid-template-columns:1fr; } } /* fora do escopo desktop; só para não quebrar */
```
Campos de senha: usar exatamente o padrão da tela de login (`div.pw > input + button.txt`). O CSS `.pw` já existe, e `input[type=password]` já tem altura de 36 px.
O anel de foco é o global (`:focus-visible` branco, 2 px, offset 2). Nenhuma regra nova de foco.

**Vermelho de destaque (#cf2329) só em:** aba ativa (já existe), borda do segmento selecionado (`.seg`, já existe) e `.primary` "Salvar nova senha" (o único botão principal da página, visível só com o painel da senha aberto). O card de exclusão usa `--danger`, não o vermelho de destaque.

### 3.3 Tipografia e espaço (resumo)
| Elemento | Tamanho / peso | Cor |
|---|---|---|
| Título do card `.acc-t` | 15/22, 600 | --text-1 |
| Descrição `.acc-d` | 13/20, 400, máx. 46ch | --text-2 |
| Rótulo `.lbl` | 12, 400 | --text-2 |
| Dica `.hint` | 12 | --text-3 (ok → --success) |
| Erro `.err` | 12 | --danger |
| Retorno `.acc-st` | 13/20 | --success / --danger / --text-2 |

Espaçamento: card com padding de 24; 24 entre cards e entre colunas; 24 entre texto e controle; 20 antes de um painel aberto; 16 entre campos; 8 entre botões.

### 3.4 Cards, estados e microcopy

#### Banner de senha temporária (só `me.tempPass`)
- Texto: **"Você entrou com uma senha temporária. Crie uma senha sua abaixo; a temporária deixa de valer na hora."**
- Sem botão. O card Senha já nasce **aberto**, com o título "Criar nova senha" e sem "Cancelar".
- Foco ao abrir a página: "Senha atual" se vazio; senão "Nova senha".
- Dica extra sob "Senha atual" (id `accCur-hint`): "É a senha temporária que você recebeu."
- Ao salvar com sucesso, o banner some (remover o nó; o retorno vai para o card Senha).

#### Importar dados (só `me.canImport`), largura total, acima da grade
- `section.acc-card.acc-wide.acc-imp`, com a linha de ação de sempre.
  - Título: **"Importar dados de antes das contas"**
  - Descrição: "Recebeu um código de quem administra o site? Ele traz para a sua conta os personagens e hunts que já existiam."
  - Controle: `form` com `label.sr-only` "Código de importação" (a classe `.sr-only` já existe), input 200 px (`autocomplete=off`, `autocapitalize=characters`, `spellcheck=false`) e `.btn` "Importar".
- Estados:
  - Vazio ao enviar: `.err` sob o input "Digite o código." e foco no input.
  - Carregando: botão desabilitado, texto "Importando…", `aria-busy=true` no form.
  - 400: erro do servidor ("Código inválido.") sob o input, foco no input.
  - 429: o texto do servidor ("Muitas tentativas. Tente de novo em 1 hora.") e botão desabilitado.
  - Rede: `.err` com `netMsg(e)`.
  - Sucesso: o conteúdo do card vira:
    título "Dados importados", status `.acc-st.ok` com tabindex=-1 e foco: "✓ 2 personagens e 5 hunts agora são seus. Elas chegaram como particulares." (manter a pluralização atual).
    Ações à direita: `.btn` "Tornar as 5 públicas" (só se houver particulares) e `.txt` "Fechar" (remove o card e manda o foco para o primeiro rádio de Visibilidade).
    Ao clicar em "Tornar…": "Publicando…" e depois o status "✓ As 5 hunts agora são públicas.", com o foco ficando no status. Atualizar `profileHead('conta')` como hoje.

#### Visibilidade das novas hunts
- Título: **"Visibilidade das novas hunts"**
- Descrição (muda com a seleção, `id=accVisD`):
  - Pública: "Aparecem no Geral para todos, com o seu @handle."
  - Particular: "Só você vê. Dá para publicar cada hunt depois."
- Controle: `.seg` (radiogroup, `aria-labelledby=accVisT`, `aria-describedby="accVisD accVisN"`), com "Pública" | "Particular".
- Nota fixa sob a linha (`p.hint#accVisN`, margem 12 0 0): "Não muda as hunts que você já salvou." Se `me.hunts > 0`, acrescentar " (3 públicas, 0 particulares)", usando `me.publicHunts` e `me.hunts − me.publicHunts`.
- Estados:
  - **Hover:** o do `.seg`. **Foco:** anel no segmento; as setas trocam a opção (comportamento nativo do rádio).
  - **Salvando:** otimista. O rádio muda na hora, a descrição troca na hora, e o `PUT` sai. Não desabilitar os rádios, para não perder o foco. Aplicar a resposta só se ainda corresponder à última escolha (cliques rápidos: o último vale).
  - **Sucesso:** `.acc-st.ok` "✓ Salvo. A próxima hunt já nasce pública." (ou "…particular."). Limpar depois de 3 s. **Sem toast.**
  - **Erro / rede:** voltar o rádio e a descrição ao valor anterior. `.acc-st.bad` "Não consegui salvar. Tente de novo." O foco continua no rádio.
  - Manter o efeito colateral atual: `if (!editHunt) { visPub = me.defaultPublic; renderVis(); }`.

#### Senha
- Repouso:
  - Título **"Senha"**.
  - Descrição: "Pelo menos 10 caracteres. Ao trocar, os outros aparelhos saem da conta."
  - Controle `.btn` "Trocar senha" (`aria-expanded=false`, `aria-controls=accPwForm`).
- **Abrir:** o painel `form#accPwForm` aparece (`hidden=false`), o botão ganha `aria-expanded=true`, e o botão "Trocar senha" **fica escondido** enquanto o painel está aberto (o painel tem "Cancelar"). Foco em "Senha atual".
- Painel (`form`, `novalidate`, `aria-labelledby=accPwT`):
  - `.acc-grid2` com dois `.field`:
    - "Senha atual": `input#accCur` type=password, autocomplete=current-password, maxlength=200, `.pw` com `.txt` "Mostrar" (`aria-pressed`, `aria-controls=accCur`), `.err#accCur-err`.
    - "Nova senha": `input#accNew` type=password, autocomplete=new-password, maxlength=200, `.pw` com "Mostrar", `.err#accNew-err` e `.hint#accNew-hint`.
    - `aria-describedby`: `accCur` → "accCur-err" (+ "accCur-hint" com senha temporária). `accNew` → "accNew-err accNew-hint".
  - **Dica de tamanho ao vivo** (`#accNew-hint`, sem aria-live, para não falar a cada tecla):
    - 0 caracteres: "Pelo menos 10 caracteres."
    - 1–9: "7 de 10 caracteres" (--text-3).
    - ≥10: "✓ Tamanho bom" (`.hint.ok`, --success).
    - Igual ao @handle (sem diferenciar maiúsculas): "Não pode ser o seu @handle." (`.hint.warn`).
    - Sem medidor de "força": o servidor só exige tamanho e ≠ @handle, e prometer mais seria mentir.
  - `p.err.acc-ferr#accPw-ferr` (role=alert, hidden): erro do formulário.
  - `.acc-act`: `.txt` "Cancelar" (`type=button`) e `.primary` "Salvar nova senha" (`type=submit`).
- **Validação ao enviar** (Enter ou clique), sem desabilitar o botão antes:
  1. Atual vazia → `accCur-err` "Digite a senha atual." e foco nela.
  2. Nova < 10 → `accNew-err` "A senha precisa de pelo menos 10 caracteres." e foco nela.
  3. Nova = @handle → `accNew-err` "A senha não pode ser o seu @handle." e foco nela.
  - `aria-invalid` como hoje (`setE`). O erro some do campo ao digitar nele.
- **Carregando:** `.primary` desabilitado com o texto "Salvando…", `aria-busy=true` no form. Os campos continuam editáveis.
- **400 com `extra.field`:** a mensagem do servidor vai para o campo indicado (`current` → atual, `next` → nova), com foco nele (como hoje).
- **429:** `#accPw-ferr` "Muitas tentativas. Tente de novo às 14:32." (`extra.until` formatado como hoje). `.primary` desabilitado até `until` (setTimeout reabilita). Foco no `#accPw-ferr` (tabindex=-1).
- **Rede:** `#accPw-ferr` com `netMsg(e)`, foco nele, botão reabilitado.
- **Sucesso:** `me = j`. Limpar os campos, voltar os toggles a "Mostrar"/password e fechar o painel. Remover o banner temporário, se houver, e voltar o título para "Senha".
  `.acc-st.ok` (tabindex=-1, **recebe o foco**): "✓ Senha trocada. Os outros aparelhos saíram da conta." Fica até a próxima ação no card.
  **Não chamar `renderConta()`**: atualizar só o card, senão o foco se perde.
- **Cancelar / Esc** (com o foco dentro do painel; não existe em senha temporária): limpar campos e erros, fechar o painel e mandar o foco para "Trocar senha".

#### Sessões
- Título: **"Sessões"**
- Descrição: "Encerra a conta em todos os outros navegadores e aparelhos. Este aqui continua conectado."
- Controle `.btn`: **"Desconectar os outros"**. Sem confirmação: é reversível (basta entrar de novo).
- Carregando: desabilitado, "Desconectando…".
- Sucesso: reabilitar e mostrar `.acc-st.ok` "✓ Pronto. Só este navegador está conectado agora." O foco fica no botão, e o status é anunciado pelo role=status.
- Erro / rede (try/catch novo): `.acc-st.bad` "Não consegui desconectar. Tente de novo."

#### Excluir conta (zona de perigo)
- Card `.acc-danger` (borda sutil em --danger).
- Título **"Excluir conta"**.
- Descrição concreta, com contagens (`chars.length`, `hunts.length`, plural correto): "Apaga a conta, 3 personagens e 3 hunts, inclusive as públicas. Não dá para desfazer." Com zero de tudo: "Apaga a conta. Não dá para desfazer."
- Controle `.btn.danger` **"Excluir conta…"** (`aria-expanded`, `aria-controls=accDelForm`).
- **Abrir (passo 1 → 2):**
  - O botão some e `form#accDelForm.acc-more.acc-del` aparece:
    - `.field` com `.lbl` "Para confirmar, digite @zztestg", `input#accDel` (autocomplete=off, spellcheck=false, autocapitalize=none, `aria-describedby=accDel-err`) e `.err#accDel-err`.
    - `.acc-act`: `.txt` "Cancelar" e `.btn.danger` **"Excluir para sempre"** (`type=submit`, **desabilitado** até `handleOf(valor) === me.handle`, como hoje).
  - Foco no input.
- Enter só envia quando o botão está habilitado.
- **Carregando:** botão "Excluindo…", desabilitado; input `readonly`.
- **Sucesso:** `reloadTo('#entrar', 'Conta excluída.')` (como hoje).
- **Erro do servidor:** `#accDel-err` com a mensagem, foco no input e botão reabilitado.
- **Rede (bug corrigido):** try/catch com `#accDel-err` = `netMsg(e)`, foco no input e botão reabilitado.
- **Cancelar / Esc:** limpar, fechar e mandar o foco para "Excluir conta…".

#### Cabeçalho do perfil
- Remover o botão "Sair" do `pageH` em `profileHead()`: o topo do site já tem "Sair" na mesma tela. Isso vale também para a aba Personagens.

### 3.5 Ordem do teclado (Tab)
1. Abas "Personagens | Conta".
2. (Importar) Código → Importar.
3. Visibilidade: um único ponto de Tab; as setas trocam Pública/Particular.
4. "Trocar senha", ou, com o painel aberto: Senha atual → Mostrar → Nova senha → Mostrar → Cancelar → Salvar nova senha.
5. "Desconectar os outros".
6. "Excluir conta…", ou, com o painel aberto: campo @handle → Cancelar → Excluir para sempre.

A ordem do DOM é igual à ordem visual: coluna esquerda inteira, depois a direita. Nada de `tabindex` positivo.

### 3.6 Foco depois de cada ação (resumo)
| Ação | Foco vai para |
|---|---|
| Abrir senha | Senha atual |
| Cancelar/Esc senha | Trocar senha |
| Erro de validação/servidor na senha | O campo com erro |
| 429 / rede na senha | `#accPw-ferr` |
| Senha trocada | Status de sucesso do card Senha |
| Mudar visibilidade (ok ou erro) | Fica no rádio |
| Desconectar os outros | Fica no botão |
| Abrir exclusão | Campo @handle |
| Cancelar/Esc exclusão | Excluir conta… |
| Erro na exclusão | Campo @handle |
| Importação ok | Status de sucesso do card |
| Fechar card de importação | Primeiro rádio de Visibilidade |
| Página aberta com senha temporária | Senha atual (ou Nova, se a atual vier preenchida) |

### 3.7 ARIA
- Cada card é um `section` com `aria-labelledby` apontando para o `h3`.
- Botões que abrem painel: `aria-expanded` e `aria-controls`.
- Rádios: `role=radiogroup` com `aria-labelledby=accVisT` e `aria-describedby` para a descrição e a nota.
- Toggles Mostrar: `aria-pressed` e `aria-controls`. O texto alterna Mostrar/Ocultar.
- `.acc-st`: `role=status`, sempre no DOM (vazio em repouso) para o anúncio funcionar.
- Erro de formulário: `role=alert`. Formulários ocupados: `aria-busy=true`.
- Ícones "✓" dentro de `<span aria-hidden="true">`.

---

## 4. Testes de aceitação

**Em 1280×800 (conteúdo 1152 px)**
1. As bordas esquerda e direita da grade coincidem com o `h2` do perfil e com a linha das abas (tolerância de 1 px). As duas colunas têm 564 px cada, e o vão entre elas é de 24 px.
2. Em repouso, sem banner nem importação: os 4 cards aparecem inteiros sem rolar. O fim da grade fica abaixo de 560 px de altura.
3. Com banner e importação ao mesmo tempo: o card Senha (aberto) termina acima de 800 px.
4. Não há rolagem horizontal. Nenhum texto de botão quebra linha. A descrição de Sessões ocupa no máximo 3 linhas.
5. Nenhum campo passa de 360 px de largura.

**Em 1920×1080 (conteúdo 1552 px)**
6. Colunas com 764 px. Descrições limitadas a 46ch. Os controles ficam alinhados à borda direita do card.
7. Abrir os dois painéis (senha e exclusão) ao mesmo tempo não cria rolagem.

**Comportamento (as duas resoluções)**
8. Clicar "Particular": a descrição troca na hora e aparece "✓ Salvo…" no card, sem toast. Com o servidor fora do ar, o rádio volta para "Pública" e aparece "Não consegui salvar. Tente de novo."
9. Ao abrir a página, nenhum campo de senha existe visível (o navegador não preenche nada).
10. "Trocar senha" abre o painel, foca "Senha atual" e esconde o próprio botão. Esc fecha o painel e devolve o foco ao botão.
11. Digitar 7 caracteres na nova senha mostra "7 de 10 caracteres"; com 10, aparece "✓ Tamanho bom" em verde; digitar o próprio @handle mostra o aviso.
12. Enter em qualquer campo envia o formulário. Senha atual errada mostra o erro sob o campo, com foco nele. Cinco erros seguidos resultam no 429, com o horário e o botão desabilitado até lá.
13. Sucesso: o painel fecha, o status em verde recebe o foco e é lido pelo leitor de tela. A página não é recarregada.
14. "Desconectar os outros" mostra "Desconectando…" e depois o status de sucesso. Outro navegador logado cai no próximo request.
15. "Excluir conta…" revela o campo. "Excluir para sempre" fica desabilitado até digitar o @handle, com ou sem "@" e sem diferenciar maiúsculas. Com a rede cortada (DevTools offline), aparece o erro e o botão volta a funcionar.
16. Com `tempPass`: o banner aparece, o card Senha nasce aberto com o título "Criar nova senha", sem Cancelar, e com foco em Senha atual. Depois do sucesso, o banner some.
17. Com `canImport`: o card largo aparece acima da grade. O sucesso mostra as contagens e o botão "Tornar as N públicas"; "Fechar" remove o card.
18. Navegando só pelo teclado, a ordem bate com §3.5. Todo foco tem o anel branco visível. O vermelho #cf2329 só aparece na aba ativa, na borda do segmento selecionado e em "Salvar nova senha".
19. O cabeçalho do perfil não tem mais "Sair". O "Sair" do topo continua.

---

## 5. Melhorias opcionais (pedem backend; fora desta spec)
- **Lista de dispositivos/sessões** (navegador, última atividade, "Sair" por item). Hoje o servidor só tem `epoch`; precisaria de uma tabela de sessões.
- **"Senha alterada em …"** na descrição do card Senha (precisaria de uma coluna `pass_changed_at`).
- **Baixar meus dados** antes de excluir a conta (exportar JSON das hunts e personagens).

---

## Decisão do Diretor de UX (29/12): **APROVADO com P3 (direção C)**
A grade de 2 colunas na largura toda resolve a queixa ("tudo jogado no canto esquerdo"). A linha de ação, a divulgação progressiva da senha e da exclusão, o retorno dentro do card e os 3 bugs corrigidos ficam como estão.

### Decisões
- **(a) Tirar o "Sair" do cabeçalho do perfil:** entra, nas duas abas. O "Sair" do topo do site fica, na mesma tela.
- **(b) `color-mix()` na borda do card de exclusão:** aceito, porque o app já usa essa função.
- **(c) A §5 (lista de dispositivos, "senha alterada em…", baixar dados):** fica fora. Na entrega, oferecer ao usuário como próximo passo. "Baixar meus dados" é o primeiro da fila, porque protege a exclusão.

### P3
1. **Vocabulário do usuário.** Ele fala "dispositivos". O título do card passa a **"Outros dispositivos"**, e o botão continua **"Desconectar os outros"**. A descrição fica igual. O título não promete uma lista, porque "outros" é a ação, não um inventário.
2. **Contagens do texto de exclusão.** Usar os números do servidor (`me.hunts`, e a contagem de personagens que o `profileHead` já mostra) em vez de `hunts.length` do cliente. Assim, o texto bate com o cabeçalho "3 personagens · 3 hunts".
3. **Teste 2:** trocar "o fim da grade fica abaixo de 560 px de altura" por "o fim da grade fica acima de 800 px (sem rolar)", que é a intenção.

### Implementation review (29/12): **APPROVED**
- Both deviations are accepted.
  - Import description at full width (no 46ch limit) in the wide card.
  - With tempPass, the Senha card comes first in the left column: it is the urgent task, and visual order = Tab order.
  - Ids xxxCard for the cards fix the duplicate id.
- P3.2 accepted as implemented: the same source as the header (`chars.length`/`hunts.length`) keeps the two equal. Condition: `hunts` must always hold **all** of the user's hunts, not a filtered view. If that changes, switch both to the server counts.
- Untested, and allowed: success with a real import code, a real tempPass, and the 429 lockout.

### Card alignment (29/12): **APPROVED**
- One grid with the cards interleaved and stretch per row; a neighbour only goes back to its natural height when a form opens in its row: approved.
- Consequence accepted: the Tab order now follows the rows (Visibilidade → Outros dispositivos → Senha → Excluir conta), which matches the visual Z order. §3.5 is updated by this note. Excluir conta is still the last item.

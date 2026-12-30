# UX review 4 — abates e "XP já no analyzer"

## 1. Um campo de abates só: fica "Abates pedidos"

**Decisão:** sai o campo `#kills` ("Abates nesta hunt"). Fica `#killsReq` ("Abates pedidos"), onde já está, em "Recompensa da task".

Por quê: os abates da hunt vêm do analyzer sozinhos (o servidor já usa a contagem quando o campo vem vazio). O tamanho da task, ninguém além do usuário sabe. Um campo que o usuário quase nunca preenche não precisa ser campo. Ele vira uma linha de texto.

- No lugar do campo, na seção Bounty Task, abaixo de Elite, fica só a linha (classe `hint`, `aria-live`):
  - com contagem: `321 abates nesta hunt (do analyzer).` + botão de texto `corrigir`
  - sem analyzer: `Abates: vêm do analyzer.`
  - sem criatura escolhida: `Abates: escolha a criatura da task.`
  - criatura fora do analyzer: o input aparece direto, com o rótulo `Abates nesta hunt` e o aviso atual (`"X" não está no analyzer. Digite os abates ou eles ficam vazios.`)
- `corrigir` mostra o input `#kills` já preenchido com a contagem e põe o foco nele. A validação, o envio (`bounty.kills`) e o hint "Manual. Apague para usar o analyzer (321)." continuam iguais. Ao salvar ou limpar, o input volta a ficar escondido.
- O que se perde: nada. A correção manual continua possível, a um clique.
- Sem "321 de 500": uma task pode durar várias hunts, então "de 500" ia parecer progresso, e o app não sabe o progresso.
- Histórico: nenhuma mudança. `bounty.kills` (Abates/h e "Abates: N") e `bounty.killsRequired` ("Pedidos: N", XP/kill) continuam sendo lidos como hoje, inclusive nas hunts antigas.

## 2. Caixa "XP já está no analyzer"

**Posição:** dentro do `.field` de "XP recebida", logo abaixo do input, no mesmo lugar dos hints `Ref. Tibia`.
**Rótulo exato:** `Já está no Hunt Analyzer colado`. Usar o padrão `label.check`, como o Elite.
**Hint** (`aria-describedby`): `Marque se você coletou a recompensa antes de copiar o analyzer.`
**Quando aparece:** só quando `#xpRew` tem valor. Se a XP fica vazia, a caixa some e o valor gravado é `null`.
**Padrão:** desmarcada, a cada hunt nova. Não copia o valor da hunt anterior, porque a XP recebida também não é copiada.
**Gravação:** `bounty.xpInAnalyzer`: `true`/`false` quando há XP, `null` quando não há. O Program.cs precisa aceitar o campo novo. Hunts antigas ficam com `null`.

**O que o app faz: só registra e mostra. Não desconta nada.**
- Não se sabe se, no Rubinot, essa XP entra em Raw XP Gain, em XP Gain ou nos dois. Também não se sabe se ela recebe o multiplicador de rate, stamina ou boost que separa XP Gain de Raw XP Gain. Descontar de qualquer um dos dois seria aplicar uma fórmula não publicada, o que FATOS-RUBINOT proíbe (19c e "O que isso muda no app"). Um número errado no histórico é pior que um número com etiqueta.
- Histórico, no bloco "Recompensa e personagem", na linha da XP:
  `XP: 1.000.000 (2.000/kill) · já no analyzer` ou `XP: 1.000.000 (2.000/kill) · fora do analyzer`. Quando o valor é `null`, não aparece nada.
- A coluna Raw XP/h da tabela fica sem marca: marcar ali seria afirmar que a XP inflou o Raw XP, e isso não se sabe.
- Se o Rubinot publicar onde essa XP entra, aí sim dá para descontar do número certo usando essa marca. O dado já fica guardado para isso.

## Revisão da implementação (pelo código)

**APROVADO.** Revisei `refreshTask()`, `#xpInWrap`, `rewardBody()`, `detailRow()`, `vocOk()`, o filtro do Perk Shaping e "Personagem" no topo. Tudo segue a decisão acima, e o pedido novo de vocação ficou bom.
- Mover "Personagem" para o topo está certo: a vocação vem antes de tudo o que ela filtra. A seção fica fechada e o resumo dela já mostra level e vocação.
- Filtrar só itens e Perk Shaping está certo. Prey, charms e imbuements não dependem de vocação.

P2 (opcional, não bloqueia):
1. Se o usuário apaga a XP com a caixa marcada e depois digita uma XP nova, a marca antiga volta junto. Correção: desmarcar `#xpIn` quando `#xpRew` ficar vazio.
2. Ao trocar a vocação, um item já equipado que é de outra vocação continua no slot sem nenhum aviso.

## Revisão: logo e paleta preto e vermelho (#cf2329)

**APROVADO com 1 ajuste P1.** Olhei em localhost:5080, largura 1009px.

**P1. Header colado na borda.** `header.top { padding:24px 0 }` sobrescreve o `padding:0 24px` do `.wrap` (o seletor é mais específico). Por isso o logo encosta na borda esquerda e o "Ctrl+Enter salvar" é cortado à direita. Isso já existia, mas o logo novo deixa o defeito visível. Correção: `padding-block:24px` no lugar de `padding:24px 0`.

(a) **Destaque vermelho e erro.** Manter `--danger:#f28b82`. A regra para não confundir os dois:
- `--accent` é só borda e fundo. Nunca é cor de texto.
- `--danger` é texto e borda de campo inválido, sempre junto da mensagem `.err` ou do aviso escrito. Ou seja, o erro nunca depende só da cor.
- Os dois não aparecem no mesmo elemento ao mesmo tempo: `.picks.bad` só acontece quando nada foi escolhido.
- Não usar o #cf2329 para erro. Uma borda de "selecionado" ficaria igual a uma de "errado".

(b) **Contraste** (WCAG):
- #cf2329 sobre #000: 3,9:1. Sobre #141414: 3,4:1. Passa no mínimo de 3:1 para borda e indicador.
- Texto branco sobre #cf2329: 5,3:1, passa AA.
- O hover em #e0303a fica em 4,5:1, no limite do AA, e clarear chama mais atenção. **P2:** usar o hover `#b81f25`, mais escuro (branco sobre ele: 6,4:1).
- O foco branco continua como está.

(c) **Onde mais usar o vermelho: em nenhum outro lugar.**
- O vermelho fica no logo, no "Salvar hunt" (o único bloco preenchido da tela) e nas bordas e sublinhados de "selecionado".
- Não pôr vermelho em títulos, links, números, colunas `.hi` do histórico, ícones nem fundos de seção.
- Um único ponto vermelho cheio por tela mantém o "nada chamativo". O resto já é preto, então o site lê como preto e vermelho.

(d) **Logo PNG com fundo cinza.** Aceito: no header preto, o cinza com textura vira um "tile" de app e combina com os cards (#0a0a0a e #141414). **P2:**
- A imagem tem 99×95 e é exibida em 32×32, levemente achatada. Adicionar `object-fit:cover` no `.logo`.
- `alt=""` está certo, porque o título ao lado já nomeia o site.
 Isso é aceitável, porque o app guarda o que a hunt teve de fato. Se incomodar, no editor do slot: `Este item não é de <vocação>.` (`hint`, sem bloquear).

## Atualização (28/12)

A decisão de não descontar nada, na seção 2 acima, foi **substituída pelo fato #48 do FATOS-RUBINOT**: o usuário observou no jogo que a XP da recompensa entra na Raw XP. Quando a caixa está marcada, o app desconta essa XP do Raw XP/h. O XP Gain continua sem desconto.

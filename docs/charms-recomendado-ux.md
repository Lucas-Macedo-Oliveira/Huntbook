# Hunts › hunt: RTC mais discreto + Charms "recomendado × com os seus" (30/12/2026)

Pedido do usuário: "diminua o RTC, menos agressivo… e nos charms mostre que você não tem os recomendados e quais seriam; no resumo, o alerta de que é com o que você tem e não o recomendado."

## (a) RTC (.grtc4)
| | Hoje | Novo, 1280–1919 | Novo, ≥1920 |
|---|---|---|---|
| Altura da barra | 84 | **60** | **68** |
| Slot da magia | 56 | **40** | **44** |
| Ícone | 48 | **32**, em 1×, nítido | 32 |
| Gap entre slots | 8 | 6 | 6 |
| Número da ordem | — | 10 px, canto superior esquerdo | 10 px |
| "RTC / ordem de uso" | — | 13/600 + 11 text-3 | igual |
| "Level 600" | — | 13 | 13 |
| "Tabela de magias" | .btn | **.btn sm** (28 px), ou link text-2 sublinhado | igual |
| "Copiar código" | primário de 40 px | **primário `.btn sm`, 32 px, padding 0 14, 13/600** | igual |

- **"Menos agressivo" quer dizer menor, e não sem cor.** O botão continua primário vermelho, porque é a ação principal da página e a regra da marca permite vermelho no primário. O que agredia era o tamanho: 40 px de altura e 48 px de ícone.
- Com a barra menor, o gFit devolve ~24 px às colunas de cima, e o gTrim aproveita sozinho.
- "Copiado ✓" continua em aria-live.

## (b) Aba Charms: "Recomendado" × "Com os seus"
**Definições:**
- `plan` = o que dá com os charms e níveis que o personagem tem.
- `ideal` = todos os charms no nível 3. Só existe quando o personagem preencheu os charms.
- **Diferença** = existe `ideal` e, em alguma criatura, `ideal.a[i].k ≠ plan.a[i].k`, ou o charm é o mesmo com o nível do personagem < 3.

**Com diferença, entram as duas coisas:**
1. **Faixa acima da tabela**, uma linha só, de 40 px:
   - aparência: surface-2, borda line-strong, raio 8, ícone "!" de 14 px em text-2; o texto em 13 text-1;
   - texto: "**Você não tem os charms recomendados para esta hunt.**" e, em seguida, chips em text-2:
     - "Desbloquear: Freeze, Enflame" (os charms do `ideal` que o personagem não tem, nível 0 ou ausente);
     - "Subir para 3: Curse (2→3)" (os do `ideal` em que o nível dele é menor que 3);
   - no fim, o link "Preencher charms ›" (Perfil), para quem quiser corrigir os níveis;
   - **sem vermelho.**
2. **Tabela:**

   | Criatura | Fraca a | Com os seus | Recomendado | Minor |
   |---|---|---|---|---|

   - **"Com os seus":** o Major de hoje, que vem de `plan`.
   - **"Recomendado"** sai de `ideal`, com o ícone 32 + o nome + "nível 3" e o motivo ("fogo · 115%").
     - Na linha em que é igual a "Com os seus", mostra só "igual", em text-3.
     - Na linha em que muda, a célula tem borda line-strong de 1 px.
   - **Larguras a 1280 (740 úteis):** Criatura 220 · Fraca a 100 · Com os seus 150 · Recomendado 150 · Minor 120.
     - Os nomes usam ellipsis + title.
     - A linha "vídeo: X" continua embaixo de "Com os seus".
   - Sem diferença, a coluna "Recomendado" e a faixa **não aparecem**, e o cabeçalho volta para "Major".
- **Aside "Como foi calculado":**
  - a linha "Com todos no nível 3 mudaria: …" **sai**, porque agora está na faixa e na coluna;
  - com tudo igual, entra a linha "Você tem os charms recomendados ✓" em text-1.

## (c) Alerta no card Charms do Resumo
- Só quando há diferença, o card continua mostrando o `plan` (o que ele tem) e ganha **uma linha fixa logo abaixo do título**:
  - 12 px em text-1, faixa surface-2, raio 6, padding 4×8, ícone "!" em text-2;
  - texto exato: **"Com os seus charms; não é o recomendado. Ver recomendado ›"**;
  - "Ver recomendado ›" é um link para `/charms`, sublinhado, como "Preencher charms".
- **Ela substitui o rodapé** "Calculado pelos abates/h da aba Criaturas." enquanto o alerta existe; esse texto vai para o ⓘ do card. Assim a altura não cresce.
- O gTrim **nunca** corta essa linha: corta antes as linhas das criaturas ("+N criaturas na aba Charms").

## (d) Sem os charms do personagem
Nesse caso não existe `ideal`, e o cálculo já é o recomendado (todos no 3).
- **Logado, sem charms preenchidos:**
  - aba Charms: no lugar da faixa, a mesma caixa neutra com "**Recomendado para esta hunt** (todos no nível 3). Preencha os seus charms para ver o que falta ›" (Perfil). O cabeçalho da coluna é "Recomendado";
  - Resumo: o rodapé atual com "Preencher charms" continua, e não há alerta.
- **Deslogado:**
  - aba Charms: "Recomendado para esta hunt (todos no nível 3).", sem link, porque o "Entre" já está no hero;
  - Resumo: sem alerta.

## (i) vazio
O bug é do coordenador: passar o gTip para position:fixed, limitado à viewport. Aceite: o ⓘ do Equipamento e o dos Charms abrem com o texto inteiro a 1400×786 (a captura do usuário) e a 1366×768, logado.

## Prioridades
- **P1:**
  1. o (i) vazio;
  2. o tamanho do RTC;
  3. a faixa + a coluna "Recomendado" na aba Charms;
  4. o alerta no Resumo, que o gTrim não corta;
  5. os estados de (d).
- **P2:** a aside sem a linha "mudaria"; "Você tem os recomendados ✓".
- **Aceite:**
  - logado com um personagem com charms incompletos (por exemplo, Curse 2 e sem Freeze) em Putrefactory, a 1400×786 e a 1366×768, e redimensionando;
  - a página não rola e o console fica sem erro.

## Revisão da implementação (30/12): **APROVADO** (1 P2, 1 P3)
- Revisei ch-resumo-1400 e ch-tab-1366.
- **Cumpre:**
  - RTC com 60 px, ícones de 32 e Copiar de 32: discreto, sem perder o primário;
  - o alerta no Resumo, fixo e com link;
  - a faixa com "Desbloquear" e "Subir para 3";
  - a coluna "Recomendado", com borda só onde muda;
  - o (i) em position:fixed;
  - a tela cheia, que não redesenha mais.
- **Desvio aceito:** a 1366 a faixa quebra em 2 linhas. Ela continua legível, e a página não rola.

### P2
1. **"Fraca a" quebra no meio do item** ("sagrado / 115%"). Use `white-space: nowrap` em cada item (um por linha) e dê à coluna min 112 px, tirando a diferença de "Criatura" (o nome já usa ellipsis).

### P3
2. **Minor sem nenhum dado do vídeo** (todas as linhas "—"): esconda a coluna Minor quando nenhuma criatura tiver Minor, e devolva os ~50 px para "Fraca a" e "Recomendado".

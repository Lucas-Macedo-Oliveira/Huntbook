# RTC usado na hunt (30/12/2026)

Pedido do usuário (voz): "adiciona uma opção para o usuário poder adicionar o RTC que ele usou. Na hunt."

## Decisão: opção (a), uma 5ª peça na fileira Prey · Charms · Talismã · Equipamento · **RTC**
- O RTC é setup da hunt e herda da última hunt, exatamente como as outras 4 peças. Por isso o lugar dele é ali, com o mesmo padrão: o título, "Igual a 20/12" ou "Novo", e o clique para editar.
- **Descartadas:**
  - (b), uma linha dentro de Equipamento: mistura coisas diferentes, e quem procura o RTC não acha;
  - (c), o card "Tipo da hunt": ele já tem Tipo, Grupo e Com quem, e cresceria.
- **Grade:** 5 colunas iguais a ≥1280. A 1366, cada peça fica com ~217 px.
  - Confira que o conteúdo de Prey (3 linhas) e de Talismã (4 linhas) cabe em 217 px sem quebrar o rótulo.
  - Se não couber, a peça RTC vira **metade da largura** e o Equipamento ocupa o resto (grid `1fr 1fr 1fr 1.5fr .5fr`). Um RTC curto cabe ali.
- **A altura da fileira não muda.** O scroll que a página já tinha não pode crescer.

## A peça RTC
- **Com código:** "RTC", o selo "Igual a 22/12" ou "Novo", e embaixo o código numa linha só, em monospace 11 px, text-2, com ellipsis e o title com o código inteiro. Mais o link "Copiar" (text-2, sublinhado) e o "Copiado ✓" em aria-live.
- **Vazio:** "Sem RTC" em text-2 + a linha "Cole o código RTC aqui ou em qualquer lugar da página", em 12 px, text-3.
- **Colar em qualquer lugar:** o handler global de Ctrl+V que já existe ganha uma regra: se o texto colado, sem espaços nas pontas, **começa com "RTC-"**, ele vai para a peça RTC, e não para o analyzer.
  - Isso é anunciado em aria-live: "RTC colado".
  - A peça pisca 1 vez, com a borda em text-1 por 600 ms. Com reduced-motion, não pisca.
- **Editar:** o clique na peça abre um popover de 360 px com:
  - um textarea de 3 linhas, monospace 12 px, com o placeholder "RTC-…";
  - os botões [Salvar] (`.btn`), [Remover] (txt) e [Cancelar].
  - Esc fecha e devolve o foco à peça.
- **Validação**, ao salvar e ao colar:
  - tira as quebras de linha e os espaços das pontas;
  - o texto precisa começar com "RTC-" e ter no máximo 2.000 caracteres.
  - **Erro de prefixo:** "Isso não é um código RTC: ele começa com 'RTC-'." (aria-invalid no campo).
  - **Erro de tamanho:** "Código RTC grande demais (máx. 2.000 caracteres)."
  - **No colar global, um texto inválido nunca vira RTC.** Ele segue o caminho normal: é tratado como analyzer, e se também não for analyzer, mostra o erro de analyzer de hoje.
- **Herança:** o RTC vem da última hunt do personagem, de qualquer tipo, como as outras peças.

## Página da hunt
- Um bloco **"RTC"**, depois de Equipamento, com o código numa linha (monospace, ellipsis, title) e **[Copiar]** (`.btn sm`, **não primário**). "Copiado ✓" sai em aria-live.
- O RTC é visível e copiável por quem pode ver a hunt, pública ou particular para os marcados.
- Sem RTC, o bloco **não aparece**.

## Perfil do personagem
- No card do personagem, uma linha em text-2: "RTC: da hunt de 22/12 · Copiar", com o último RTC salvo.
- Sem nenhum RTC, a linha não aparece.

## Fora
- Decodificar o código para mostrar os ícones das magias. Isso fica para quando o formato do RTC estiver documentado.
- Comparar com o RTC recomendado da aba Hunts.

## Prioridades
- **P1:**
  1. o campo `rtc` (validado no servidor: começa com "RTC-" e tem no máximo 2.000 caracteres);
  2. a 5ª peça, com a herança e o popover;
  3. o Ctrl+V global reconhecendo "RTC-";
  4. o bloco RTC na página da hunt, com Copiar.
- **P2:** a linha no Perfil.
- **Aceite:**
  - a 1366×768, logado: o scroll da Nova hunt não cresce;
  - colar um RTC em qualquer lugar preenche a peça, e colar um analyzer continua funcionando;
  - colar "abc" não vira RTC;
  - copiar na página da hunt devolve o código igual, byte a byte.

## Revisão da implementação (30/12): **APROVADO** (1 P2)
- Revisei r9-task e r8-page.
- **Cumpre:**
  - a 5ª peça com a herança;
  - o scroll da página não cresceu;
  - o Ctrl+V global com "RTC-";
  - a validação no servidor;
  - o bloco com Copiar na página da hunt.
- **Desvios aceitos:**
  - o drawer no lugar do popover, porque mantém o padrão das peças;
  - a grade `1fr 1fr 1fr 1.4fr .9fr`;
  - no modo Sem task, o RTC ocupa a vaga do talismã.
- Os P2 e o P3 da hunt em grupo foram corrigidos (sem recaptura): aceito pelo relato.

### P2
1. **Um código real tem até ~600 caracteres.** Na peça, limite a altura: `display:-webkit-box; -webkit-line-clamp:4; overflow:hidden`, com o title mostrando o código inteiro. Sem isso, um RTC longo estica a fileira.
   - Teste com um código de 600 caracteres a 1366: a altura da peça não pode mudar.

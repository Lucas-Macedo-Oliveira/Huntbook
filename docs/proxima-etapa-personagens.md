# Próxima etapa: aba Personagens (anotada em 28/12/2026)

Pedido do usuário (voz). Fazer só **depois** que a expansão atual (abas, Histórico, Dashboard, Loot Split) for aprovada pelo diretor de UX. O caminho é o mesmo: criativo, depois diretor de UX, depois código.

## Pedido
- **Nova aba "Personagens".** Cada personagem salvo guarda o nome, o servidor, o level e a vocação, mais as skills que **a vocação usa**:
  - Paladin (RP): distance, shield e magic level;
  - Knight (EK): sword, axe ou club, shield e magic level;
  - Sorcerer e Druid: magic level e shield;
  - Monk: fist, magic level e shielding (confirmado pelo usuário).
  - A tela só pede as skills da vocação escolhida.
- **Em Nova hunt**, o usuário escolhe um personagem salvo como preset e o app preenche nome, level e vocação. Hoje esses campos vêm da última hunt.

## Itens e banco do personagem (confirmado pelo usuário)
- Cada personagem guarda **os itens que tem**: o banco, o que está equipado e o que está guardado. Precisa da quantidade e, quando fizer sentido, de tier e imbuements, como já acontece no paperdoll.
- **A ideia final:** o usuário escolhe a hunt que vai fazer. A IA lê o banco do personagem e diz qual é o melhor conjunto **entre os itens que ele já tem** para aquela hunt.
- **Nesta etapa, só preparar o terreno.** A recomendação não é implementada. Os dados precisam ficar prontos para ela: itens com slot, vocação, tier e imbuements, e hunts com as criaturas. Assim, a IA vai poder cruzar o banco com o elemento e a fraqueza das criaturas e com o histórico de Raw XP/h e Balance/h por equipamento.
- O usuário pediu para o criativo "pensar mais, ir além". No planejamento, ele deve propor o que mais ajuda nisso. Exemplos:
  - importar o banco colando um texto do cliente;
  - marcar itens "de hunt";
  - ver quais itens do banco nunca foram usados;
  - comparar o desempenho das hunts por set de equipamento, usando os presets que já existem.

## Lembretes
- O Rubinot calcula diferente do Tibia. As skills ficam como o usuário digitou, e nenhuma fórmula do Tibia é aplicada.
- Hoje as hunts guardam `character` (level, vocação, nome, mundo). Ligar a hunt ao personagem salvo sem quebrar as hunts antigas.

## Decisão do usuário (28/12)
- O Rubinot **não** deixa copiar stash, depot ou inventário como texto, então não há importação por texto.
- Ao salvar uma hunt com um personagem selecionado, os itens do paperdoll dessa hunt **entram sozinhos no inventário** do personagem, sem duplicar. Também dá para adicionar itens à mão.
- Mais tarde, esse inventário alimenta a recomendação de itens.

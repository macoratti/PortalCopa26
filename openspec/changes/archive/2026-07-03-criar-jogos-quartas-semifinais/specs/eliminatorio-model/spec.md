## MODIFIED Requirements

### Requirement: FaseEliminatoriaService — resolução dos participantes de um confronto
O `FaseEliminatoriaService` SHALL expor um método que, dado um jogo eliminatório, retorne os participantes resolvidos (mandante e visitante) com base nos `VencedorId` dos jogos de origem. Quando um participante não estiver definido e o jogo de origem existir, o placeholder SHALL ser gerado dinamicamente como `"Venc. Jogo {NumeroNaFase} – {JogoOrigem.Fase}"`, onde `Fase` é o valor do campo `Fase` do jogo de origem, tornando o rótulo agnóstico à fase anterior.

#### Scenario: Participantes totalmente resolvidos
- **WHEN** `JogoOrigemMandante.VencedorId != null` e `JogoOrigemVisitante.VencedorId != null`
- **THEN** o método retorna as duas seleções como participantes do confronto

#### Scenario: Participante parcialmente resolvido
- **WHEN** apenas `JogoOrigemMandante.VencedorId != null`
- **THEN** o método retorna a seleção mandante e `null` para o visitante

#### Scenario: Nenhum participante resolvido
- **WHEN** ambos os VencedorIds são null
- **THEN** o método retorna `null` para mandante e visitante

#### Scenario: Placeholder referencia a fase de origem correta para Oitavas
- **WHEN** o jogo de origem é da fase "Segunda Fase"
- **THEN** o placeholder exibe "Venc. Jogo N – Segunda Fase"

#### Scenario: Placeholder referencia a fase de origem correta para Quartas
- **WHEN** o jogo de origem é da fase "Oitavas"
- **THEN** o placeholder exibe "Venc. Jogo N – Oitavas"

#### Scenario: Placeholder referencia a fase de origem correta para Semifinais
- **WHEN** o jogo de origem é da fase "Quartas"
- **THEN** o placeholder exibe "Venc. Jogo N – Quartas"

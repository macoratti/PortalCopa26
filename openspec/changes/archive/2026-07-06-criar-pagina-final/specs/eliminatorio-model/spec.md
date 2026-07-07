## ADDED Requirements

### Requirement: FaseEliminatoriaService — resolução de perdedores de Semifinal
O `FaseEliminatoriaService` SHALL expor um método público `ResolverPerdedor(Jogo jogoOrigem)` que retorna a seleção que perdeu aquele jogo de origem, comparando `VencedorId` contra `SelecaoMandante` e `SelecaoVisitante` do jogo (com fallback via `JogoOrigemMandante.Vencedor` quando `SelecaoMandante` for null).

#### Scenario: Vencedor é o mandante
- **WHEN** `jogoOrigem.VencedorId == jogoOrigem.SelecaoMandante.Id`
- **THEN** o método retorna `SelecaoVisitante` como perdedor

#### Scenario: Vencedor é o visitante
- **WHEN** `jogoOrigem.VencedorId == jogoOrigem.SelecaoVisitante.Id`
- **THEN** o método retorna `SelecaoMandante` como perdedor

#### Scenario: Jogo sem resultado
- **WHEN** `jogoOrigem.VencedorId` é `null`
- **THEN** o método retorna `null`

#### Scenario: Participante resolvido via navegação de origem (Semifinal sem SelecaoMandante fixa)
- **WHEN** `jogoOrigem.SelecaoMandante` é `null` mas `jogoOrigem.JogoOrigemMandante.Vencedor` existe
- **THEN** o método usa `JogoOrigemMandante.Vencedor` como mandante para a comparação

---

### Requirement: FaseEliminatoriaService — resolução de participantes do Terceiro Lugar
O `FaseEliminatoriaService` SHALL expor um método público `ResolverParticipantesTerceiroLugar(Jogo jogoTerceiro)` que retorna os dois perdedores das Semifinais de origem usando `ResolverPerdedor`.

#### Scenario: Ambas as Semifinais com resultado
- **WHEN** ambos `JogoOrigemMandante` e `JogoOrigemVisitante` têm `VencedorId` definido
- **THEN** o método retorna os dois perdedores como (Mandante, Visitante)

#### Scenario: Apenas uma Semifinal com resultado
- **WHEN** apenas `JogoOrigemMandante` tem `VencedorId`
- **THEN** o método retorna (perdedor da Semifinal 1, null)

#### Scenario: Nenhuma Semifinal com resultado
- **WHEN** ambos `VencedorId` são null
- **THEN** o método retorna (null, null)

---

### Requirement: FaseEliminatoriaService — SalvarResultadoTerceiroLugarAsync
O `FaseEliminatoriaService` SHALL expor um método `SalvarResultadoTerceiroLugarAsync(int jogoId, int? mandanteId, int? visitanteId, int? golsMandante, ...)` que persiste o resultado do Terceiro Lugar usando os IDs de participantes explicitamente fornecidos pela página (os perdedores das Semifinais), calculando o `VencedorId` com base nesses participantes — não nos vencedores das Semifinais de origem.

Este método SHALL aplicar as mesmas regras de validação de placar que `SalvarResultadoAsync`.
Este método SHALL NOT alterar `SalvarResultadoAsync` nem afetar o comportamento das Semifinais.

#### Scenario: Perdedor da Semifinal 1 vence o Terceiro Lugar no regulamentar
- **WHEN** `mandanteId = perdedor1.Id`, `golsMandante = 2`, `golsVisitante = 0`
- **THEN** `VencedorId` é definido como `perdedor1.Id`

#### Scenario: Resultado decidido nos pênaltis
- **WHEN** `golsMandante == golsVisitante` no regulamentar e prorrogação, `golsMandantePenaltis > golsVisitantePenaltis`
- **THEN** `VencedorId` é definido como `mandanteId` (o perdedor da Semifinal que venceu o Terceiro Lugar)

#### Scenario: Limpeza de resultado
- **WHEN** todos os campos de gols são `null`
- **THEN** `VencedorId` é definido como `null`

---

### Requirement: FaseEliminatoriaService — GetJogosFinaisAsync
O `FaseEliminatoriaService` SHALL expor um método `GetJogosFinaisAsync()` que retorna uma tupla `(JogoEliminatorioDto? TerceiroLugar, JogoEliminatorioDto? Final)` carregando os jogos com todos os includes necessários para resolução de participantes.

#### Scenario: Includes suficientes para resolver perdedores
- **WHEN** `GetJogosFinaisAsync` é chamado
- **THEN** os jogos retornados têm `JogoOrigemMandante.SelecaoMandante`, `JogoOrigemMandante.SelecaoVisitante`, `JogoOrigemMandante.Vencedor`, `JogoOrigemVisitante.SelecaoMandante`, `JogoOrigemVisitante.SelecaoVisitante` e `JogoOrigemVisitante.Vencedor` carregados

#### Scenario: Placeholder para Terceiro Lugar sem participante
- **WHEN** o perdedor de uma Semifinal não está definido
- **THEN** o DTO retorna `MandantePlaceholder = "Perd. Semifinal N"` com o número correto da Semifinal de origem

#### Scenario: Placeholder para Final sem participante
- **WHEN** o vencedor de uma Semifinal não está definido
- **THEN** o DTO retorna `MandantePlaceholder = "Venc. Semifinal N"` com o número correto da Semifinal de origem

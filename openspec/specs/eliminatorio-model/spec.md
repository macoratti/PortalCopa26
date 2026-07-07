## Requirements

### Requirement: Extensão da entidade Jogo para fases eliminatórias
A entidade `Jogo` SHALL incluir os seguintes campos adicionais, todos nullable, para suportar o bracket eliminatório:

| Campo | Tipo | Descrição |
|---|---|---|
| `JogoOrigemMandanteId` | `int?` | FK auto-referenciada — jogo cujo vencedor é o mandante |
| `JogoOrigemVisitanteId` | `int?` | FK auto-referenciada — jogo cujo vencedor é o visitante |
| `VencedorId` | `int?` | FK para `Selecao` — vencedor calculado e persistido |
| `NumeroNaFase` | `int?` | Número ordinal do jogo dentro da fase (ex.: 1 para Segundafase 1) |
| `GolsMandanteProrrogacao` | `int?` | Gols do mandante na prorrogação |
| `GolsVisitanteProrrogacao` | `int?` | Gols do visitante na prorrogação |
| `GolsMandantePenaltis` | `int?` | Gols do mandante nos pênaltis |
| `GolsVisitantePenaltis` | `int?` | Gols do visitante nos pênaltis |

#### Scenario: Jogo de fase de grupos não afetado
- **WHEN** um jogo da fase de grupos é carregado
- **THEN** todos os campos eliminatórios são `null` e o comportamento existente permanece inalterado

#### Scenario: Jogo eliminatório com auto-referência
- **WHEN** um jogo das Oitavas é configurado com `JogoOrigemMandanteId = X` e `JogoOrigemVisitanteId = Y`
- **THEN** o sistema mantém a integridade referencial: X e Y devem ser IDs válidos de jogos existentes

---

### Requirement: FaseEliminatoriaService — cálculo do vencedor
O `FaseEliminatoriaService` SHALL calcular o vencedor de um jogo eliminatório com base nas seguintes regras:

1. Se `GolsMandante > GolsVisitante` no tempo regulamentar → mandante vence.
2. Se `GolsVisitante > GolsMandante` no tempo regulamentar → visitante vence.
3. Se empatado no regulamentar e `GolsMandanteProrrogacao > GolsVisitanteProrrogacao` → mandante vence.
4. Se empatado no regulamentar e `GolsVisitanteProrrogacao > GolsMandanteProrrogacao` → visitante vence.
5. Se empatado após prorrogação e `GolsMandantePenaltis > GolsVisitantePenaltis` → mandante vence.
6. Se empatado após prorrogação e `GolsVisitantePenaltis > GolsMandantePenaltis` → visitante vence.
7. Se nenhuma condição de vitória for satisfeita → `VencedorId` permanece `null`.

#### Scenario: Vitória no tempo regulamentar
- **WHEN** `GolsMandante = 2` e `GolsVisitante = 0`
- **THEN** `VencedorId` é definido como `SelecaoMandanteId`

#### Scenario: Vitória na prorrogação
- **WHEN** regulamentar empata 1x1, prorrogação: mandante 1, visitante 0
- **THEN** `VencedorId` é definido como `SelecaoMandanteId`

#### Scenario: Vitória nos pênaltis
- **WHEN** regulamentar empata 0x0, prorrogação empata 0x0, pênaltis: mandante 4, visitante 3
- **THEN** `VencedorId` é definido como `SelecaoMandanteId`

#### Scenario: Jogo sem resultado completo
- **WHEN** `GolsMandante` ou `GolsVisitante` é null
- **THEN** `VencedorId` permanece `null`

#### Scenario: Pênaltis rejeitados quando regulamentar não terminou empatado
- **WHEN** `GolsMandante != GolsVisitante` no regulamentar e campos de pênaltis são informados
- **THEN** o serviço retorna erro de validação

#### Scenario: Prorrogação rejeitada quando regulamentar não terminou empatado
- **WHEN** `GolsMandante != GolsVisitante` no regulamentar e campos de prorrogação são informados
- **THEN** o serviço retorna erro de validação

---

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

---

### Requirement: Configuração EF Core para auto-referência em Jogo
O `AppDbContext` SHALL configurar as FKs auto-referenciadas de `Jogo` com `OnDelete(DeleteBehavior.NoAction)` para evitar ciclos de cascade, e a FK `VencedorId` para `Selecao` com `OnDelete(DeleteBehavior.SetNull)`.

#### Scenario: Migration gerada com sucesso
- **WHEN** `dotnet ef migrations add EliminatorioModel` é executado
- **THEN** a migration inclui as 8 novas colunas nullable e as 3 novas FKs sem erros

#### Scenario: WithMany sem navegação inversa
- **WHEN** as FKs `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` são configuradas
- **THEN** a fluent API usa `.WithMany()` sem argumento (nenhuma coleção inversa é declarada em `Jogo`)

---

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

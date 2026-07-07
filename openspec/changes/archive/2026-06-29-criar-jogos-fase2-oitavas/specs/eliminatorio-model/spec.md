## ADDED Requirements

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
- **WHEN** `GolsMandante != GolsVisitante` no regulamentar e `GolsMandantePenaltis` ou `GolsVisitantePenaltis` é informado
- **THEN** o serviço retorna erro de validação e `VencedorId` é definido apenas com base no resultado do regulamentar, ignorando os pênaltis

#### Scenario: Prorrogação rejeitada quando regulamentar não terminou empatado
- **WHEN** `GolsMandante != GolsVisitante` no regulamentar e campos de prorrogação são informados
- **THEN** o serviço retorna erro de validação; o vencedor é determinado somente pelo resultado do regulamentar

---

### Requirement: FaseEliminatoriaService — resolução dos participantes de um confronto
O `FaseEliminatoriaService` SHALL expor um método que, dado um jogo eliminatório, retorne os participantes resolvidos (mandante e visitante) com base nos `VencedorId` dos jogos de origem.

#### Scenario: Participantes totalmente resolvidos
- **WHEN** `JogoOrigemMandante.VencedorId != null` e `JogoOrigemVisitante.VencedorId != null`
- **THEN** o método retorna as duas seleções como participantes do confronto

#### Scenario: Participante parcialmente resolvido
- **WHEN** apenas `JogoOrigemMandante.VencedorId != null`
- **THEN** o método retorna a seleção mandante e `null` para o visitante

#### Scenario: Nenhum participante resolvido
- **WHEN** ambos os VencedorIds são null
- **THEN** o método retorna `null` para mandante e visitante

---

### Requirement: Configuração EF Core para auto-referência em Jogo
O `AppDbContext` SHALL configurar as FKs auto-referenciadas de `Jogo` com `OnDelete(DeleteBehavior.NoAction)` para evitar ciclos de cascade, e a FK `VencedorId` para `Selecao` com `OnDelete(DeleteBehavior.SetNull)`.

#### Scenario: Deleção de jogo de origem
- **WHEN** um jogo referenciado como origem é deletado
- **THEN** o banco não executa cascade (NoAction) — a integridade é responsabilidade da aplicação

#### Scenario: Migration gerada com sucesso
- **WHEN** `dotnet ef migrations add EliminatorioModel` é executado
- **THEN** a migration inclui as 8 novas colunas nullable e as 3 novas FKs sem erros

#### Scenario: WithMany sem navegação inversa
- **WHEN** as FKs `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` são configuradas
- **THEN** a fluent API usa `.WithMany()` sem argumento (nenhuma coleção inversa é declarada em `Jogo`), prevenindo shadow properties indesejadas

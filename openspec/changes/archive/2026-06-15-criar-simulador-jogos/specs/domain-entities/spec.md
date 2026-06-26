## MODIFIED Requirements

### Requirement: Entidades Simulacao e SimulacaoJogo definidas

O sistema SHALL conter as entidades `Simulacao` e `SimulacaoJogo` para persistência da simulação atual.

#### Scenario: Simulacao contém propriedades obrigatórias

- **WHEN** a entidade `Simulacao` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `Nome` (string?, nullable), `IsAtual` (bool, default false), `DataCriacao` (DateTime), `Descricao` (string?, nullable), e coleção de navegação `SimulacaoJogos`

#### Scenario: Apenas uma simulação pode ser marcada como atual

- **WHEN** `SimuladorService.ObterOuCriarSimulacaoAtualAsync()` é chamado
- **THEN** existe no máximo um registro `Simulacao` com `IsAtual = true` no banco

#### Scenario: SimulacaoJogo contém propriedades obrigatórias

- **WHEN** a entidade `SimulacaoJogo` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `SimulacaoId` (int, FK), `JogoId` (int, FK), `GolsMandante` (int?, nullable), `GolsVisitante` (int?, nullable), e propriedades de navegação `Simulacao` e `Jogo`

#### Scenario: SimulacaoJogo com gols nulos representa jogo não informado

- **WHEN** `SimulacaoJogo.GolsMandante` e `GolsVisitante` são `null`
- **THEN** o jogo é tratado como "não informado" e não contribui para a classificação simulada

#### Scenario: SimulacaoJogo com gols zero representa empate 0x0

- **WHEN** `SimulacaoJogo.GolsMandante = 0` e `GolsVisitante = 0`
- **THEN** o jogo é tratado como empate 0 a 0 e ambas as seleções recebem 1 ponto

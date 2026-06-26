## MODIFIED Requirements

### Requirement: Entidade Selecao definida
O sistema SHALL conter a entidade `Selecao` representando uma seleção participante da Copa 2026.

#### Scenario: Selecao contém propriedades obrigatórias
- **WHEN** a entidade `Selecao` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `Nome` (string), `CodigoPais` (string, 3 chars, ex: "BRA"), `FlagUrl` (string), `Confederacao` (string), `GrupoId` (int, FK), e coleções de navegação `Jogadores`, `JogosMandante` e `JogosVisitante`

#### Scenario: Bandeira pode usar URL do seed
- **WHEN** `FlagUrl` é preenchida pelo seed
- **THEN** o valor é uma URL válida apontando para a imagem da bandeira (campo mantido sem alterações nesta change; a página `/selecoes` exibe a bandeira via API pública da FIFA a partir de `CodigoPais`, não via `FlagUrl`)

#### Scenario: Selecao possui nome do técnico, opcional
- **WHEN** a entidade `Selecao` é inspecionada
- **THEN** ela possui a propriedade `Tecnico` (string, nullable, máximo 100 caracteres)

#### Scenario: Seleção sem técnico informado na fonte oficial
- **WHEN** a seleção não consta no arquivo oficial de técnicos
- **THEN** `Tecnico` permanece `null`, sem valor inventado

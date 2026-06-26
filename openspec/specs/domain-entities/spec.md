## ADDED Requirements

### Requirement: Entidade Grupo definida
O sistema SHALL conter a entidade `Grupo` representando um grupo da fase de grupos da Copa 2026.

#### Scenario: Grupo contém propriedades obrigatórias
- **WHEN** a entidade `Grupo` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `Nome` (string, ex: "Grupo A"), `Descricao` (string, nullable), e coleção de navegação `Selecoes`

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

### Requirement: Entidade Jogador definida
O sistema SHALL conter a entidade `Jogador` representando um jogador de uma seleção.

#### Scenario: Jogador contém propriedades obrigatórias
- **WHEN** a entidade `Jogador` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `Nome` (string), `Posicao` (string), `Idade` (int), `Gols` (int, default 0), `ParticipacoesCopas` (int, default 0), `SelecaoId` (int, FK), e propriedade de navegação `Selecao`

### Requirement: Entidade Jogo definida
O sistema SHALL conter a entidade `Jogo` representando uma partida da Copa 2026.

#### Scenario: Jogo contém propriedades obrigatórias
- **WHEN** a entidade `Jogo` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `DataHora` (DateTime), `Estadio` (string), `Cidade` (string), `Fase` (string, ex: "Grupos"), `GrupoId` (int?, FK nullable), `SelecaoCasaId` (int, FK), `SelecaoForaId` (int, FK), `GolsCasa` (int?, nullable), `GolsFora` (int?, nullable), e propriedades de navegação correspondentes

#### Scenario: Jogo sem resultado tem gols nulos
- **WHEN** um jogo ainda não foi realizado
- **THEN** `GolsCasa` e `GolsFora` são `null`

### Requirement: Entidade RankingFifa definida
O sistema SHALL conter a entidade `RankingFifa` representando a posição de uma seleção no ranking FIFA.

#### Scenario: RankingFifa contém propriedades obrigatórias
- **WHEN** a entidade `RankingFifa` é inspecionada
- **THEN** ela possui: `Id` (int, PK), `Posicao` (int), `SelecaoNome` (string), `CodigoPais` (string), `Pontuacao` (decimal), `Confederacao` (string)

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

### Requirement: Relacionamentos mapeados via Fluent API
O sistema SHALL mapear todos os relacionamentos entre entidades usando Fluent API no `AppDbContext`, evitando annotations no modelo para facilitar migração futura.

#### Scenario: FK configurada entre Selecao e Grupo
- **WHEN** a configuração do EF Core é inspecionada
- **THEN** `Selecao.GrupoId` está configurada com `OnDelete: Restrict` (não cascata)

#### Scenario: FK configurada entre Jogo e duas Selecoes
- **WHEN** a configuração do EF Core é inspecionada
- **THEN** `Jogo.SelecaoCasaId` e `Jogo.SelecaoForaId` estão configuradas como FKs sem delete cascade para evitar múltiplos caminhos de cascata

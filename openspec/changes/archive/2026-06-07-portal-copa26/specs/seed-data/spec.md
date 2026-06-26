## ADDED Requirements

### Requirement: SeedData executado no startup da aplicação
O sistema SHALL executar o método de seed automaticamente durante o startup, inserindo dados apenas se o banco estiver vazio, garantindo idempotência.

#### Scenario: Seed executado na primeira inicialização
- **WHEN** a aplicação inicia com banco vazio
- **THEN** os dados iniciais são inseridos e a aplicação continua normalmente

#### Scenario: Seed não duplica dados em reinicializações
- **WHEN** a aplicação é reiniciada com dados já existentes
- **THEN** nenhum registro duplicado é inserido (verificação via `Any()` antes de cada bloco de seed)

### Requirement: Seed popula 32 seleções distribuídas em 8 grupos
O sistema SHALL inserir todas as 32 seleções classificadas para a Copa do Mundo 2026 com suas informações básicas e atribuição de grupo.

#### Scenario: 8 grupos criados com nomes corretos
- **WHEN** o seed é executado
- **THEN** existem exatamente 8 grupos: "Grupo A" até "Grupo H" no banco de dados

#### Scenario: 32 seleções criadas com dados básicos
- **WHEN** o seed é executado
- **THEN** existem 32 seleções, cada uma com `Nome`, `CodigoPais` (3 chars), `Confederacao` e `GrupoId` preenchidos

#### Scenario: Seleções incluem Brasil, Argentina e principais potências
- **WHEN** o banco é consultado após o seed
- **THEN** Brasil (BRA), Argentina (ARG), França (FRA), Alemanha (GER), Inglaterra (ENG) e Espanha (ESP) estão presentes

### Requirement: Seed popula jogos da fase de grupos
O sistema SHALL inserir os jogos da fase de grupos com data, estádio, cidade e as seleções participantes.

#### Scenario: Jogos da fase de grupos inseridos
- **WHEN** o seed é executado
- **THEN** existem 48 jogos da fase de grupos (6 jogos × 8 grupos) com `Fase = "Grupos"`, `DataHora`, `Estadio`, `Cidade` preenchidos e `GolsCasa`/`GolsFora` nulos

### Requirement: Seed popula ranking FIFA com top 32 seleções
O sistema SHALL inserir o ranking FIFA com as posições, pontuações e confederações das seleções participantes da Copa.

#### Scenario: Ranking FIFA inserido com posição e pontuação
- **WHEN** o seed é executado
- **THEN** existem pelo menos 20 registros em `RankingFifa` com `Posicao`, `SelecaoNome`, `CodigoPais`, `Pontuacao` e `Confederacao` preenchidos

### Requirement: Seed popula elencos resumidos das principais seleções
O sistema SHALL inserir um conjunto representativo de jogadores para as principais seleções, cobrindo as posições básicas (goleiro, defensores, meio-campistas, atacantes).

#### Scenario: Jogadores inseridos para seleções principais
- **WHEN** o seed é executado
- **THEN** cada seleção possui pelo menos 5 jogadores com `Nome`, `Posicao`, `Idade`, `Gols` e `ParticipacoesCopas` preenchidos

#### Scenario: Posições cobertas no elenco
- **WHEN** os jogadores de qualquer seleção são listados
- **THEN** existem jogadores com posição "Goleiro", "Defensor", "Meio-campista" e "Atacante"

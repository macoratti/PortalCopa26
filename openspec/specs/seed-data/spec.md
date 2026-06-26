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

### Requirement: Seed do Ranking FIFA cobre todas as 48 seleções participantes
O `SeedData.SeedRankingFifa` SHALL conter entradas para todas as 48 seleções participantes da Copa do Mundo 2026, com posição e pontuação extraídas exclusivamente do arquivo `copa2026_ranking_fifa.txt`. Nenhum dado deve ser inventado ou omitido.

#### Scenario: Cobertura completa das 48 seleções
- **WHEN** o banco é inicializado via `SeedData.InitializeAsync`
- **THEN** a tabela `RankingFifa` contém exatamente 48 registros, um por seleção participante

#### Scenario: Dados fiéis ao arquivo oficial
- **WHEN** os dados de ranking são consultados
- **THEN** cada seleção apresenta posição e pontuação idênticas às listadas em `copa2026_ranking_fifa.txt`

#### Scenario: Seleções anteriormente ausentes do seed
- **WHEN** o banco é inicializado
- **THEN** seleções como Gana (GHA), Bósnia e Herzegovina (BIH), Nova Zelândia (NZL) e Curaçao (CUW) possuem registros de ranking com os valores corretos do arquivo oficial

#### Scenario: Sem dados inventados
- **WHEN** os dados de ranking são verificados
- **THEN** nenhum registro contém posição, pontuação ou seleção que não esteja no arquivo `copa2026_ranking_fifa.txt`

### Requirement: Seed popula elencos resumidos das principais seleções
O sistema SHALL inserir os jogadores de todas as seleções lendo diretamente o arquivo `./fontes/copa2026_selecoes_jogadores.txt` em tempo de execução, em vez de usar dados hardcoded no código, garantindo que qualquer correção feita no arquivo de fontes seja refletida na próxima recriação do banco.

#### Scenario: Jogadores inseridos a partir do arquivo de fontes
- **WHEN** o seed é executado com `Jogadores` vazio
- **THEN** o sistema lê `./fontes/copa2026_selecoes_jogadores.txt`, interpretando cada linha iniciada com `# ` como o nome da seleção dos jogadores seguintes e cada linha seguinte no formato `Nome|Idade|Posicao|GolsSelecao`, inserindo um `Jogador` por linha de jogador associado à `Selecao` correspondente

#### Scenario: Banco apagado e recriado reflete correções do arquivo de fontes
- **WHEN** o arquivo `copa2026.db` é apagado, o arquivo `./fontes/copa2026_selecoes_jogadores.txt` é alterado e a aplicação é reiniciada
- **THEN** a tabela `Jogadores` é repopulada com os valores atuais do arquivo, sem exigir alteração de código

#### Scenario: Posições cobertas no elenco
- **WHEN** os jogadores de qualquer seleção são listados
- **THEN** existem jogadores com posição "Goleiro", "Defensor", "Meio-campista" e "Atacante"

#### Scenario: Valores de gols pela seleção dentro de faixa plausível
- **WHEN** os jogadores são inseridos a partir do arquivo de fontes
- **THEN** nenhum jogador possui `GolsSelecao` maior que 200, refletindo os valores corrigidos no arquivo oficial

### Requirement: Caminho do arquivo de fontes resolvido sem hardcoding de caminho absoluto
O sistema SHALL localizar o arquivo `./fontes/copa2026_selecoes_jogadores.txt` subindo a árvore de diretórios a partir do diretório de execução, sem depender de um caminho absoluto ou de um número fixo de níveis `..`.

#### Scenario: Arquivo de fontes localizado a partir do diretório de execução
- **WHEN** a aplicação inicia a partir do diretório do projeto (`src/PortalCopa26/PortalCopa26`)
- **THEN** o sistema encontra a pasta `fontes` na raiz do repositório e carrega o arquivo `copa2026_selecoes_jogadores.txt` com sucesso

#### Scenario: Arquivo de fontes ausente
- **WHEN** nenhuma pasta `fontes` contendo o arquivo esperado é encontrada subindo a árvore de diretórios
- **THEN** o sistema lança um erro claro indicando o nome do arquivo procurado e o diretório de busca inicial, em vez de inserir dados vazios ou inventados

### Requirement: Seed popula o técnico de cada seleção a partir do arquivo de fontes
O sistema SHALL popular `Selecao.Tecnico` lendo `./fontes/copa2026_pais_tecnicos.txt` em tempo de execução, sem inventar valores para seleções ausentes do arquivo.

#### Scenario: Técnico atribuído a partir do arquivo de fontes
- **WHEN** o seed é executado e `copa2026_pais_tecnicos.txt` contém uma linha no formato `Pais|Tecnico` cujo `Pais` corresponde a uma seleção existente
- **THEN** o campo `Tecnico` dessa seleção é preenchido com o valor lido

#### Scenario: Seleção ausente do arquivo de técnicos permanece sem técnico
- **WHEN** o nome de uma seleção não aparece em `copa2026_pais_tecnicos.txt`
- **THEN** o campo `Tecnico` dessa seleção permanece `null`, e nenhum valor fictício é atribuído

#### Scenario: Seed de técnicos é idempotente
- **WHEN** a aplicação é reiniciada com seleções já existentes no banco
- **THEN** o seed de técnicos não duplica registros nem sobrescreve dados com valores inconsistentes, seguindo a mesma verificação de idempotência usada pelos demais blocos de seed

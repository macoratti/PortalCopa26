## MODIFIED Requirements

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

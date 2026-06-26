## Why

O PortalCopa26 não possui a página Ranking FIFA, uma das capacidades centrais do portal. Sem ela, o usuário não consegue consultar a classificação oficial das seleções participantes, que é informação fundamental para contextualizar os grupos, cabeças de chave e o nível competitivo de cada equipe.

## What Changes

- Criar a página `/ranking` com rota Blazor dedicada
- Criar o componente `RankingTop3` para destacar visualmente as três primeiras posições (ouro, prata, bronze)
- Criar o componente `RankingTabela` que exibe a listagem completa com posição, bandeira, nome, pontuação FIFA e grupo
- Criar o componente `RankingPesquisa` com campo de busca para filtrar seleções por nome
- Criar o componente `RankingLinhaTabela` para a linha individual da tabela, reutilizável e com destaque visual para top-3
- Criar o `IRankingService` e `RankingService` para encapsular o acesso aos dados do ranking
- Criar DTO `RankingDto` com os campos necessários para a view (posição, nome, código, URL da bandeira, pontuação, grupo)
- Atualizar `SeedData` para preencher corretamente os dados de ranking conforme `copa2026_ranking_fifa.txt`
- Adicionar entrada de navegação para a página Ranking no `NavMenu`

## Capabilities

### New Capabilities

- `ranking-fifa`: Página de consulta do Ranking FIFA com Top 3 destacado, tabela completa, barra de pontuação relativa, badge de grupo e pesquisa por nome de seleção.

### Modified Capabilities

- `seed-data`: O `SeedData` existente já possui `SeedRankingFifa`, mas precisa ser revisado para garantir cobertura completa de todas as 48 seleções participantes conforme o arquivo `copa2026_ranking_fifa.txt`. A entidade `RankingFifa` já existe no modelo e no contexto.

## Impact

- **Novos arquivos**: `Components/Pages/Ranking/Ranking.razor`, `RankingTop3.razor`, `RankingTabela.razor`, `RankingPesquisa.razor`, `RankingLinhaTabela.razor`, `Services/RankingService.cs`, `Services/IRankingService.cs`, `Models/RankingDto.cs`
- **Arquivos modificados**: `Components/Layout/NavMenu.razor`, `Data/SeedData.cs` (revisão do seed), `Program.cs` (registro do serviço)
- **Entidades existentes reutilizadas**: `RankingFifa`, `Selecao`, `Grupo` — sem alterações no modelo de dados ou migrações
- **Dependências**: nenhuma nova dependência externa; bandeiras via `flagcdn.com` já utilizado no projeto

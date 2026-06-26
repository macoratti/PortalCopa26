## ADDED Requirements

### Requirement: Strip de estatísticas exibe contagens do torneio
O componente `EstatisticasCopa.razor` SHALL exibir 4 cards com contagens obtidas do banco de dados via `ILandingPageService`: número de seleções, número de grupos, número de jogos e número de estádios. Os valores exibidos refletem o estado real do banco — no seed inicial, jogos da fase eliminatória não existem ainda (somente fase de grupos), portanto `TotalJogos` pode retornar 72 em vez de 102. O componente não deve fixar valores hardcoded; deve sempre exibir o que o banco retorna.

#### Scenario: Cards exibem valores reais do banco
- **WHEN** o componente é carregado com dados do banco
- **THEN** exibe exatamente 4 stat-cards com ícones coloridos (azul, dourado, verde, vermelho) e os respectivos valores numéricos e rótulos ("Seleções", "Grupos", "Jogos", "Estádios"); os valores são os retornados pelo serviço, sem hardcode

#### Scenario: Layout em grid de 4 colunas
- **WHEN** o componente é renderizado em desktop
- **THEN** os 4 cards aparecem lado a lado em uma linha usando CSS class `stat-strip`

#### Scenario: Banco retorna zero registros
- **WHEN** o banco de dados está vazio ou não inicializado
- **THEN** os cards exibem "0" sem lançar exceção

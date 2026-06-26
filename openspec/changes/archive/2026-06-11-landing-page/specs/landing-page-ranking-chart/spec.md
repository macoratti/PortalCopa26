## ADDED Requirements

### Requirement: Gráfico de barras horizontais exibe Top 10 ranking FIFA
O componente `RankingFifaChart.razor` SHALL renderizar um elemento `<canvas>` e, após a renderização do DOM (`OnAfterRenderAsync`), chamar via `IJSRuntime` a função JS `criarGraficoRanking` passando labels (posição + nome da seleção) e dados (pontuação FIFA) dos 10 primeiros colocados no ranking.

#### Scenario: Gráfico criado após renderização do componente
- **WHEN** o componente é exibido pela primeira vez
- **THEN** `OnAfterRenderAsync(firstRender: true)` invoca `criarGraficoRanking` (função global definida em `wwwroot/js/charts.js`) com os 10 primeiros itens do ranking ordenados por `Posicao`, e o gráfico é renderizado no canvas

#### Scenario: Gráfico destruído ao navegar para fora
- **WHEN** o componente é descartado (`IAsyncDisposable.DisposeAsync`)
- **THEN** a função JS `destruirGrafico` é chamada, evitando o erro "Canvas already in use"

#### Scenario: Cores diferenciadas para top 3
- **WHEN** o gráfico é renderizado
- **THEN** as 3 primeiras barras usam cores ouro (#f5a623), prata (#adb5c7) e bronze (#cd7f32); as demais usam azul padrão (rgba(74,136,220,0.75))

#### Scenario: Ranking vazio
- **WHEN** o banco não possui dados de ranking
- **THEN** o componente não lança exceção e o canvas permanece vazio (sem chamar a função JS ou passando arrays vazios)

#### Scenario: Componente é reutilizável via parâmetros
- **WHEN** o componente recebe `Labels` (string[]) e `Dados` (decimal[]) como parâmetros `[Parameter]`
- **THEN** renderiza o gráfico com os dados fornecidos, sem depender diretamente do serviço (a página/componente pai é responsável por fornecer os dados)

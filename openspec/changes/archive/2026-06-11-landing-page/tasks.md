## 1. Infraestrutura e Assets

- [x] 1.1 Em `Components/App.razor`, fixar a versão do Chart.js CDN já existente para `chart.js@4.4.4/dist/chart.umd.min.js` (o script já está presente, apenas atualizar a URL)
- [x] 1.2 Estender `wwwroot/js/charts.js` (arquivo já existente e já carregado pelo `App.razor`) adicionando as funções `criarGraficoRanking(elementId, labels, dados)` e `destruirGrafico(elementId)` — barras horizontais, cores ouro/prata/bronze para top 3, tema escuro (#1c2840). Manter a função `renderizarGrafico` existente intacta.
- [x] 1.3 Substituir o conteúdo de `wwwroot/app.css` (arquivo na raiz de wwwroot, sem subpasta) com o CSS do protótipo (CSS variables, .hero, .stat-strip, .game-card, .badge, .nav, .footer, etc.). O arquivo é referenciado no App.razor como `@Assets["app.css"]`.
- [x] 1.4 Em `Components/App.razor`, alterar `<html lang="en">` para `<html lang="pt-BR">`

## 2. Serviço de Dados

- [x] 2.1 Criar `Services/ILandingPageService.cs` com interface contendo: `GetEstatisticasAsync()`, `GetProximosJogosAsync(int maxDias = 2)`, `GetTopRankingAsync(int top = 10)`. Adicionar `@using PortalCopa26.Services` ao `Components/_Imports.razor` para que os componentes Blazor possam injetar o serviço e usar os DTOs sem `using` local.
- [x] 2.2 Criar DTOs em `Services/` (ou pasta `Models/Dtos/`): `EstatisticasDto`, `JogoResumoDto` (com campos DataHora, NomeMandante, CodigoPaisMandante, NomeVisitante, CodigoPaisVisitante, Estadio, Cidade, GrupoLetra, Hora) e `RankingItemDto` (Posicao, NomeSelecao, Pontuacao)
- [x] 2.3 Criar `Services/LandingPageService.cs` implementando `ILandingPageService` com `AppDbContext` injetado; implementar os 3 métodos async com queries EF Core incluindo `.Include()` necessários. Para `GetProximosJogosAsync`: buscar todos os jogos futuros com `.ToListAsync()` e aplicar a lógica de "primeiros N dias distintos" em memória (`.GroupBy(j => j.DataHora.Date).OrderBy(g => g.Key).Take(maxDias).SelectMany(...)`) — a tradução desta lógica para SQL não é suportada diretamente pelo EF Core.
- [x] 2.4 Registrar `builder.Services.AddScoped<ILandingPageService, LandingPageService>()` em `Program.cs`

## 3. Componente HeroSection

- [x] 3.1 Criar `Components/Pages/LandingPage/HeroSection.razor` com layout `hero-inner` de 3 colunas: bloco de texto (eyebrow, título, descrição, botões), logo FIFA centralizado e host cards (USA, CAN, MEX)
- [x] 3.2 Implementar fallback `onerror` em imagens de bandeira/logo usando `@onclick` ou atributo HTML inline para ocultar img e mostrar span fallback
- [x] 3.3 Usar `<NavLink href="/simulador">` e `<NavLink href="/jogos">` nos botões de ação

## 4. Componente EstatisticasCopa

- [x] 4.1 Criar `Components/Pages/LandingPage/EstatisticasCopa.razor` com `@inject ILandingPageService` e `OnInitializedAsync` carregando `EstatisticasDto`
- [x] 4.2 Renderizar 4 stat-cards com ícones emoji coloridos, valores numéricos e rótulos (Seleções, Grupos, Jogos, Estádios) usando CSS class `stat-strip`

## 5. Componente ProximosJogos

- [x] 5.1 Criar `Components/Pages/LandingPage/ProximosJogos.razor` com `@inject ILandingPageService` e carregamento em `OnInitializedAsync`
- [x] 5.2 Agrupar `List<JogoResumoDto>` por data (`DataHora.Date`) e renderizar `day-group` com `day-label` (data formatada em pt-BR) e badge de contagem
- [x] 5.3 Para cada jogo, renderizar `game-card` com: `<img>` de bandeira (`https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}`), nome da seleção, "— : —", horário, badge do grupo, estádio e cidade
- [x] 5.4 Exibir mensagem "Nenhum jogo programado" quando a lista estiver vazia

## 6. Componente RankingFifaChart

- [x] 6.1 Criar `Components/Pages/LandingPage/RankingFifaChart.razor` implementando `IAsyncDisposable` com parâmetros `[Parameter] public string[] Labels` e `[Parameter] public decimal[] Dados`
- [x] 6.2 Renderizar `<canvas id="rankingChart" style="position:relative;height:340px">` dentro de um `.card`
- [x] 6.3 Implementar `OnAfterRenderAsync(bool firstRender)` injetando `IJSRuntime` e chamando `JS.InvokeVoidAsync("criarGraficoRanking", "rankingChart", Labels, Dados)` apenas no `firstRender`
- [x] 6.4 Implementar `DisposeAsync` chamando `JS.InvokeVoidAsync("destruirGrafico", "rankingChart")` para limpar o canvas

## 7. Componente SimuladorPainel

- [x] 7.1 Criar `Components/Pages/LandingPage/SimuladorPainel.razor` com card de fundo gradiente azul-navy, ícone 🎮, título "Simule a Copa!", texto descritivo e botões "Iniciar Simulação" (`/simulador`) e "Ver Grupos" (`/grupos`)

## 8. Composição da Home Page

- [x] 8.1 Substituir o conteúdo de `Components/Pages/Home.razor` pela composição dos 5 componentes com `@rendermode InteractiveServer` e `<PageTitle>PortalCopa26 — Copa do Mundo FIFA 2026</PageTitle>`
- [x] 8.2 Carregar `EstatisticasDto` e `List<RankingItemDto>` em `OnInitializedAsync` da `Home.razor` e passar os dados do ranking como parâmetros para `RankingFifaChart`
- [x] 8.3 Usar layout `.page` para `EstatisticasCopa`, `ProximosJogos` e o grid de 2 colunas (ranking + simulador CTA)

## 9. Layout e Navegação

- [x] 9.1 Adaptar `Components/Layout/NavMenu.razor` para o tema escuro do portal: marca "Portal**Copa26**" com accent dourado, links de navegação (Home, Jogos, Grupos, Equipes, Ranking, Simulador) e badge "⚽ FIFA 2026"
- [x] 9.2 Adaptar `Components/Layout/MainLayout.razor` para remover a sidebar padrão e o `top-row` do template, deixando apenas `@Body` e o footer. O background escuro (`body { background: #151f2e }`) e demais estilos globais devem estar no `wwwroot/app.css` (já aplicado na task 1.3) — não usar `<style>` inline no MainLayout.
- [x] 9.3 Criar ou adaptar footer no `MainLayout.razor` com links, marca e texto "Copa do Mundo FIFA 2026 · USA · Canadá · México"

## 10. Validação

- [x] 10.1 Executar `dotnet build` para verificar compilação sem erros
- [ ] 10.2 Verificar no browser: Hero renderiza com logo FIFA e host cards, EstatisticasCopa exibe os valores reais do banco (48 seleções, 12 grupos, jogos conforme seed, 16 estádios), ProximosJogos lista os jogos do dia 2026-06-11
- [ ] 10.3 Verificar gráfico Chart.js: 10 barras horizontais renderizadas, top 3 com cores ouro/prata/bronze
- [ ] 10.4 Verificar que navegar para outra rota e voltar para `/` não causa erro "Canvas already in use"

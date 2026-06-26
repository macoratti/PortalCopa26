## Why

A fundação do PortalCopa26 está pronta (EF Core, SQLite, SeedData, modelos), mas a aplicação ainda exibe as páginas padrão do template Blazor. A Landing Page é a porta de entrada do portal — sem ela, o usuário não tem acesso visual ao torneio nem ao simulador, e os dados já persistidos no banco não têm qualquer utilidade para o usuário final.

## What Changes

- Substituir a página `Home.razor` padrão pela Landing Page oficial do portal
- Criar serviços de acesso a dados específicos para a Landing Page (`LandingPageService`)
- Criar 5 componentes Blazor reutilizáveis em `Components/Pages/LandingPage/`:
  - `HeroSection.razor` — hero com logo FIFA, países-sede e CTAs
  - `EstatisticasCopa.razor` — strip de 4 cards com estatísticas (48 seleções, 12 grupos, 102 jogos, 16 estádios)
  - `ProximosJogos.razor` — listagem dos próximos jogos agrupados por data, com bandeiras via API FIFA
  - `RankingFifaChart.razor` — gráfico de barras horizontais Chart.js (Top 10 ranking FIFA) via JSInterop
  - `SimuladorPainel.razor` — CTA card para o simulador
- Adicionar integração Chart.js via CDN no `App.razor` ou `_Host`
- Criar módulo JS de suporte para JSInterop (`wwwroot/js/chartInterop.js`)
- Registrar `LandingPageService` no contêiner DI em `Program.cs`
- Adaptar `MainLayout.razor` e `NavMenu.razor` para o tema escuro do protótipo validado

## Capabilities

### New Capabilities

- `landing-page-hero`: Hero section com logo FIFA, apresentação do portal, países-sede (USA, CAN, MEX) e botões de ação
- `landing-page-stats`: Strip de estatísticas com contagem de seleções, grupos, jogos e estádios do banco
- `landing-page-proximos-jogos`: Listagem dos próximos jogos (data atual em diante), agrupados por data, com bandeiras
- `landing-page-ranking-chart`: Gráfico de barras horizontais Chart.js exibindo Top 10 ranking FIFA via JSInterop
- `landing-page-simulador-cta`: Painel de chamada para o simulador
- `landing-page-service`: Serviço de dados para a Landing Page com queries EF Core encapsuladas

### Modified Capabilities

- `home-page`: A `Home.razor` existente (template padrão) é substituída pela nova Landing Page composta

## Impact

- **Arquivos novos**: `Services/LandingPageService.cs`, `Components/Pages/LandingPage/HeroSection.razor`, `EstatisticasCopa.razor`, `ProximosJogos.razor`, `RankingFifaChart.razor`, `SimuladorPainel.razor`, `wwwroot/js/chartInterop.js`
- **Arquivos modificados**: `Components/Pages/Home.razor`, `Components/Layout/MainLayout.razor`, `Components/Layout/NavMenu.razor`, `Components/App.razor`, `Program.cs`
- **Dependências novas**: Chart.js 4.4.4 via CDN (sem pacote NuGet adicional)
- **JSInterop**: `IJSRuntime` injetado em `RankingFifaChart.razor`; módulo JS isolado para criação/destruição do gráfico

## MODIFIED Requirements

### Requirement: Home.razor é a Landing Page principal do portal
A `Home.razor` SHALL substituir o conteúdo padrão do template Blazor pela Landing Page do PortalCopa26, composta pelos 5 componentes (`HeroSection`, `EstatisticasCopa`, `ProximosJogos`, `RankingFifaChart`, `SimuladorPainel`) com renderização `@rendermode InteractiveServer`.

#### Scenario: Landing Page composta pelos 5 componentes
- **WHEN** o usuário acessa a rota `/`
- **THEN** a página renderiza em sequência: HeroSection, EstatisticasCopa, e em layout de duas colunas RankingFifaChart + SimuladorPainel, com ProximosJogos entre EstatisticasCopa e o layout de duas colunas

#### Scenario: Página tem título correto no browser
- **WHEN** a Home é carregada
- **THEN** o `<PageTitle>` exibe "PortalCopa26 — Copa do Mundo FIFA 2026"

#### Scenario: Rendermode configurado como InteractiveServer
- **WHEN** a página é servida
- **THEN** usa `@rendermode InteractiveServer` para habilitar interatividade Blazor (necessário para JSInterop do gráfico)

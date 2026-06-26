## ADDED Requirements

### Requirement: LandingPageService fornece dados encapsulados para a Landing Page
A interface `ILandingPageService` e sua implementação `LandingPageService` SHALL encapsular todas as queries EF Core necessárias para os componentes da Landing Page, expondo métodos async que retornam DTOs simples (não entidades EF).

#### Scenario: Obter estatísticas do torneio
- **WHEN** `GetEstatisticasAsync()` é chamado
- **THEN** retorna `EstatisticasDto` com `TotalSelecoes`, `TotalGrupos`, `TotalJogos` e `TotalEstadios` contados no banco via queries EF Core

#### Scenario: Obter próximos jogos
- **WHEN** `GetProximosJogosAsync(int maxDias)` é chamado com `maxDias = 2`
- **THEN** retorna lista de `JogoResumoDto` com jogos cujo `DataHora >= DateTime.Today`, ordenados por `DataHora` ascendente, incluindo `SelecaoMandante`, `SelecaoVisitante` e `Grupo`, limitados aos `maxDias` primeiros dias distintos

#### Scenario: Obter top 10 do ranking FIFA
- **WHEN** `GetTopRankingAsync(int top)` é chamado com `top = 10`
- **THEN** retorna lista de `RankingItemDto` com `Posicao`, `NomeSelecao` e `Pontuacao`, ordenados por `Posicao` ascendente, limitados ao `top` solicitado

#### Scenario: Banco vazio não causa exceção
- **WHEN** qualquer método do serviço é chamado com banco sem dados
- **THEN** retorna DTO com zeros ou lista vazia sem lançar exceção

#### Scenario: Serviço registrado como Scoped no DI
- **WHEN** a aplicação é iniciada
- **THEN** `ILandingPageService` está registrado como `Scoped` no contêiner DI e pode ser injetado nos componentes Blazor via `@inject`

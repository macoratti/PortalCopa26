## Why

O PortalCopa26 possui apenas a fase de grupos implementada. Para cobrir o torneio completo é necessário avançar para as fases eliminatórias, começando pela Segunda Fase (16 jogos) e pelas Oitavas de Final (8 jogos), com propagação automática dos vencedores entre fases.

## What Changes

- Estender o modelo `Jogo` para suportar fases eliminatórias: referência ao jogo de origem do mandante e do visitante, suporte a prorrogação e pênaltis, e campo para resultado da disputa de pênaltis.
- Criar `SeedJogosSegundaFase` com os 16 jogos oficiais a partir de `fontes/copa2026_jogos_segunda_fase.txt`.
- Criar `SeedJogosOitavas` com os 8 jogos das Oitavas referenciando os jogos da Segunda Fase como origem — sem seleções fixas.
- Adicionar migração EF Core para as novas colunas do modelo `Jogo`.
- Criar `FaseEliminatoriaService` (ou estender `JogosService`) com lógica de determinação do vencedor e resolução dinâmica dos participantes de cada confronto.
- Criar páginas `Components/Pages/Fase2.razor` e `Components/Pages/Oitavas.razor` seguindo o layout do protótipo `../prototipo/jogos.html`.
- Adicionar entradas **Fase2** e **Oitavas** ao menu de navegação principal.
- Atualizar `SeedData.InitializeAsync` para chamar os novos métodos de seed.

## Capabilities

### New Capabilities

- `segunda-fase-jogos`: Cadastro e exibição dos 16 jogos da Segunda Fase com registro de resultado, incluindo prorrogação e pênaltis.
- `oitavas-jogos`: Exibição dos 8 confrontos das Oitavas de Final com participantes resolvidos dinamicamente a partir dos vencedores da Segunda Fase.
- `eliminatorio-model`: Extensão do modelo `Jogo` e serviço para suportar fases eliminatórias (vencedor, jogo de origem, prorrogação, pênaltis) de forma reutilizável para todas as fases futuras.

### Modified Capabilities

- `seed-data`: Integração dos novos métodos de seed ao fluxo de inicialização existente.
- `domain-entities`: Adição de campos eliminatórios à entidade `Jogo`.

## Impact

- **Modelo**: `Jogo.cs` — 8 novos campos nullable (`JogoOrigemMandanteId`, `JogoOrigemVisitanteId`, `VencedorId`, `NumeroNaFase`, `GolsMandanteProrrogacao`, `GolsVisitanteProrrogacao`, `GolsMandantePenaltis`, `GolsVisitantePenaltis`).
- **Banco de dados**: nova migração EF Core + SQLite (8 colunas + 3 novas FKs).
- **SeedData.cs**: dois novos métodos privados integrados ao `InitializeAsync`.
- **Serviço**: novo `FaseEliminatoriaService` registrado no DI.
- **UI**: duas novas páginas Razor (`Components/Pages/Fase2.razor`, `Components/Pages/Oitavas.razor`) + duas entradas no `NavMenu`.
- **Sem breaking changes** nas funcionalidades existentes (fase de grupos, simulador, ranking).

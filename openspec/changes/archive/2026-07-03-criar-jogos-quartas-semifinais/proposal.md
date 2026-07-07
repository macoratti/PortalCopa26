## Why

O portal cobre a fase de grupos, Segunda Fase e Oitavas de Final, mas o bracket da Copa 2026 avança para Quartas de Final e Semifinais — fases que precisam de páginas dedicadas para exibição, entrada de placares e propagação automática de vencedores.

## What Changes

- Adicionar seed de 4 jogos das Quartas de Final, referenciando os jogos das Oitavas como origem.
- Adicionar seed de 2 jogos das Semifinais, referenciando os jogos das Quartas como origem.
- Criar página `/quartas` (`Components/Pages/Quartas/Quartas.razor`) com exibição e entrada de placares.
- Criar página `/semifinais` (`Components/Pages/Semifinais/Semifinais.razor`) com exibição e entrada de placares.
- Adicionar entradas "Quartas" e "Semifinais" no `NavMenu.razor`.
- Generalizar o método `ToDto` em `FaseEliminatoriaService` para que os placeholders referenciem a fase de origem correta (atualmente hardcoded como "Segunda Fase").
- Estender `InitializeAsync` em `SeedData` com verificações e seeds para Quartas e Semifinais.

## Capabilities

### New Capabilities

- `quartas-jogos`: Página das Quartas de Final — exibe os 4 confrontos com placeholders dinâmicos, suporta entrada de placar (regulamentar, prorrogação, pênaltis) e propaga vencedores para as Semifinais.
- `semifinais-jogos`: Página das Semifinais — exibe os 2 confrontos com placeholders dinâmicos, suporta entrada de placar e propaga vencedores para as fases seguintes.

### Modified Capabilities

- `oitavas-jogos`: Nenhuma alteração de requisito. O comportamento da página Oitavas não é alterado.
- `eliminatorio-model`: O método `ToDto` do `FaseEliminatoriaService` passa a resolver o rótulo do placeholder dinamicamente a partir da fase do `JogoOrigem`, em vez de usar "Segunda Fase" fixo — alteração de implementação sem mudança de contrato.

## Impact

- `SeedData.cs`: Dois novos métodos de seed assíncronos (`SeedJogosQuartasAsync`, `SeedJogosSemifinaisAsync`) adicionados ao `InitializeAsync`.
- `FaseEliminatoriaService.cs`: Ajuste no método `ToDto` para inferir o rótulo do placeholder da fase de origem.
- `NavMenu.razor`: Dois novos `<NavLink>` inseridos após "Oitavas".
- Dois novos arquivos Razor em `Components/Pages/Quartas/` e `Components/Pages/Semifinais/`.
- Banco de dados: sem alteração de schema — os jogos novos usam as colunas existentes.

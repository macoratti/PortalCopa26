## Why

O torneio possui dois jogos finais — Terceiro Lugar e Grande Final — que ainda não têm página dedicada no portal. Sem ela, o usuário não consegue consultar os confrontos, registrar resultados nem acompanhar o campeão.

## What Changes

- Nova página `/final` com dois cards de jogo: Terceiro Lugar (Miami, 18/07) e Grande Final (Nova York, 19/07).
- Os participantes de cada jogo são resolvidos automaticamente a partir dos resultados das Semifinais: perdedores para o Terceiro Lugar, vencedores para a Final.
- Formulários para registro de placar (regulamentar, prorrogação e pênaltis) em cada jogo.
- Propagação automática do vencedor/perdedor ao salvar ou limpar um resultado.
- Exibição do campeão em destaque com animação após conclusão da Final.
- Imagens dos estádios exibidas no cabeçalho de cada card.
- Link "Final" adicionado ao NavMenu após "Semifinais".
- Seed idempotente para os dois jogos (Terceiro Lugar e Final).
- Novos métodos no `FaseEliminatoriaService` para resolução correta de perdedores.

## Capabilities

### New Capabilities

- `final-page`: Página `/final` com exibição e registro de resultados do Terceiro Lugar e da Grande Final, propagação de participantes a partir das Semifinais, e painel do Campeão.

### Modified Capabilities

- `seed-data`: Adição do seed idempotente dos jogos de Terceiro Lugar e Final referenciando as Semifinais de origem.
- `eliminatorio-model`: Extensão do `FaseEliminatoriaService` com métodos para resolver perdedores de Semifinais e buscar os jogos finais com includes adequados.

## Impact

- `Services/FaseEliminatoriaService.cs`: novos métodos públicos e privados.
- `Data/SeedData.cs`: seed dos dois jogos finais.
- `Components/Pages/Final/Final.razor` + `Final.razor.css`: novos arquivos.
- `Components/Layout/NavMenu.razor`: adição do link.
- Banco de dados: dois novos registros na tabela `Jogos`.

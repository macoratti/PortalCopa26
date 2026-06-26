## Context

O PortalCopa26 já possui a entidade `RankingFifa` mapeada no `AppDbContext`, o seed `SeedRankingFifa` em `SeedData.cs` e o componente `RankingFifaChart` na Landing Page — mas nenhuma página dedicada ao Ranking FIFA. O modelo `RankingFifa` referencia `Selecao`, que por sua vez referencia `Grupo`, fornecendo todos os dados necessários para a view. O padrão consolidado do projeto usa serviços injetáveis (ex.: `JogosService`, `GruposService`, `SelecaoService`) e componentes Razor decompostos por responsabilidade, sem acesso direto ao `DbContext` em páginas.

## Goals / Non-Goals

**Goals:**
- Criar página `/ranking` seguindo o visual do protótipo `ranking.html` com tema escuro e contraste claro nas fontes
- Exibir Top 3 com medalhas (ouro, prata, bronze), bandeiras e pontuação em cards destacados
- Exibir tabela completa com barra de pontuação relativa, badge de grupo e bandeira de cada seleção
- Permitir filtro em tempo real por nome de seleção
- Usar bandeiras via `flagcdn.com` (padrão já adotado no seed)
- Revisar `SeedRankingFifa` para garantir cobertura correta de todas as 48 seleções conforme o arquivo oficial
- Registrar `RankingService` no container de DI do `Program.cs`

**Non-Goals:**
- Não criar novas migrações de banco (modelo `RankingFifa` já existe)
- Não implementar ordenação dinâmica de colunas
- Não exibir variação de posição no ranking (campo `Variacao` existe no modelo mas não é exibido)
- Não criar área administrativa para edição do ranking

## Decisions

### D1 — Decomposição em componentes
Seguindo o padrão de `Components/Pages/Jogos/` e `Components/Pages/Grupos/`, a página de Ranking será decomposta em:

| Componente | Responsabilidade |
|---|---|
| `Ranking.razor` | Página principal — orquestra os subcomponentes, injeta `IRankingService` |
| `RankingTop3.razor` | Cards com medalhas para as 3 primeiras posições |
| `RankingPesquisa.razor` | Campo de busca com evento `OnBusca` |
| `RankingTabela.razor` | Tabela completa filtrada |
| `RankingLinhaTabela.razor` | Linha individual da tabela com bandeira, barra e badge |

**Alternativa considerada**: colocar todo o conteúdo em `Ranking.razor`. Rejeitada — viola o padrão do projeto e dificulta manutenção.

### D2 — Interface de serviço
Criar `IRankingService` + `RankingService` para isolar o acesso ao `AppDbContext`, seguindo o padrão de `ILandingPageService`/`LandingPageService`. O serviço retorna `List<RankingDto>` já ordenado por `Posicao`.

**Alternativa considerada**: usar `GruposService` ou `SelecaoService` para obter dados cruzados. Rejeitada — mistura responsabilidades; o ranking tem lógica própria de projeção e ordenação.

### D3 — DTO de ranking
Criar `RankingDto` com os campos necessários para a view:

```csharp
public record RankingDto(
    int Posicao,
    string Nome,
    string CodigoPais,
    string FlagUrl,
    decimal Pontuacao,
    string GrupoLetra
);
```

Projeção feita no serviço via `Select` com `Include` de `Selecao.Grupo`. Não expor entidades de domínio nas páginas.

### D4 — Filtro no lado cliente (Blazor state)
O filtro por nome é aplicado na propriedade computada em `Ranking.razor` com binding bidirecional. Toda a lista é carregada uma vez no `OnInitializedAsync`; a filtragem é feita em memória sem nova query.

**Alternativa considerada**: filtro via query ao banco a cada keystroke. Rejeitada — a lista tem no máximo 48 itens; overhead de query seria desnecessário.

### D5 — Revisão do SeedRankingFifa
O seed atual omite seleções como `GHA` (Gana), `BIH` (Bósnia), `NZL` (Nova Zelândia) e `CUW` (Curaçao). O seed será corrigido para mapear todas as 48 seleções participantes com suas posições e pontuações conforme `copa2026_ranking_fifa.txt`. Seleções que aparecem no arquivo mas não participam da Copa (posições > 48 participantes) não são incluídas no seed.

### D6 — Barra de pontuação relativa
A largura da barra é calculada como `Math.Round((pontuacao / maxPontuacao) * 100)`. O `maxPontuacao` é derivado do valor de `Pontuacao` do primeiro elemento da lista retornada pelo serviço (elemento de menor `Posicao`, já que a lista é ordenada por `Posicao` crescente). O cálculo de `maxPontuacao` é responsabilidade de `Ranking.razor`, que armazena o valor em `_maxPontuacao = _rankingCompleto.FirstOrDefault()?.Pontuacao ?? 0` e o repassa como parâmetro para `RankingTabela`, que por sua vez o repassa para cada `RankingLinhaTabela`.

## Risks / Trade-offs

- **[Risk] SeedData já executado em banco existente** → A revisão do seed só afeta instalações novas ou após reset do banco. Para ambientes existentes com dados incompletos, o usuário precisará deletar o arquivo `.db` para re-seed. Mitigação: documentar no tasks.md (task 5.5).
- **[Risk] Bandeiras com código não-padrão** → Algumas seleções usam códigos ISO alternativos (ex.: `gb-eng` para Inglaterra, `gb-sct` para Escócia). O seed já os usa corretamente; o DTO preserva o `FlagUrl` cadastrado.
- **[Risk] NullReferenceException no ThenInclude** → Se qualquer `RankingFifa` do banco referenciar uma `Selecao` sem `Grupo` associado (inconsistência de seed), a projeção para `RankingDto.GrupoLetra` lança `NullReferenceException` em runtime. Mitigação: `RankingService` deve filtrar com `.Where(r => r.Selecao != null && r.Selecao.Grupo != null)` antes da projeção, e `Ranking.razor` deve tratar lista vazia antes de calcular `_maxPontuacao`.
- **[Trade-off] Sem paginação** → A lista de 48 itens é pequena o suficiente para dispensar paginação, mas se o escopo crescer para o ranking global (98+ países do arquivo), seria necessário revisar.

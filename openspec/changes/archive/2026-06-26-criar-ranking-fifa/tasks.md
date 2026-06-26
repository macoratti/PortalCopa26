## 1. DTO e Serviço

- [x] 1.1 Criar `Models/RankingDto.cs` com os campos `Posicao`, `Nome`, `CodigoPais`, `FlagUrl`, `Pontuacao` (decimal) e `GrupoLetra` (string)
- [x] 1.2 Criar `Services/IRankingService.cs` com método `Task<List<RankingDto>> GetRankingAsync()`
- [x] 1.3 Criar `Services/RankingService.cs` implementando `IRankingService`, consultando `AppDbContext.RankingFifa` com `Include(r => r.Selecao).ThenInclude(s => s.Grupo)`, projetando para `RankingDto` e ordenando por `Posicao`; filtrar registros onde `Selecao == null` ou `Selecao.Grupo == null` antes da projeção para evitar `NullReferenceException`
- [x] 1.4 Registrar `IRankingService` como `Scoped` em `Program.cs`

## 2. Revisão do SeedData

- [x] 2.1 Revisar `SeedData.SeedRankingFifa` para cobrir todas as 48 seleções participantes, corrigindo posições e pontuações conforme `fontes/copa2026_ranking_fifa.txt` e adicionando entradas ausentes (GHA, BIH, NZL, CUW e demais omitidas)

## 3. Componentes Razor

- [x] 3.1 Criar `Components/Pages/Ranking/RankingPesquisa.razor` com `<input>` de busca e `EventCallback<string> OnBusca`; a comparação de texto no filtro SHALL usar `StringComparison.CurrentCultureIgnoreCase` para tratar corretamente diacríticos de nomes em português (ex.: "Bósnia", "Argélia")
- [x] 3.2 Criar `Components/Pages/Ranking/RankingTop3.razor` com parâmetro `List<RankingDto> Top3` exibindo 3 cards em grid com medalha emoji, bandeira, nome e pontuação no formato pt-BR; aplicar fundos coloridos semi-transparentes (dourado/prata/bronze); adicionar `onerror="this.style.display='none'"` no elemento `<img>` da bandeira para ocultá-la sem quebrar o layout quando não carregar
- [x] 3.3 Criar `Components/Pages/Ranking/RankingLinhaTabela.razor` com parâmetros `RankingDto Item` e `decimal MaxPontuacao`; renderizar `<tr>` com classe `rank-1/2/3` conforme posição, bandeira pequena, barra de pontuação relativa, valor formatado e badge do grupo
- [x] 3.4 Criar `Components/Pages/Ranking/RankingTabela.razor` com parâmetros `List<RankingDto> Items` e `decimal MaxPontuacao`; renderizar tabela com cabeçalho (`#`, `Seleção`, `Pontuação FIFA`, `Grupo`) e iterar `RankingLinhaTabela` para cada item
- [x] 3.5 Criar `Components/Pages/Ranking/Ranking.razor` com rota `@page "/ranking"`: incluir `<PageTitle>Ranking FIFA</PageTitle>` e subtítulo "Classificação oficial das seleções participantes da Copa do Mundo FIFA 2026"; injetar `IRankingService`; carregar dados no `OnInitializedAsync` em `_rankingCompleto`; calcular `_maxPontuacao = _rankingCompleto.FirstOrDefault()?.Pontuacao ?? 0`; manter `_filtro` (string) atualizado via callback de `RankingPesquisa`; expor propriedade computada `_rankingFiltrado` que aplica `Contains(_filtro, StringComparison.CurrentCultureIgnoreCase)` sobre `_rankingCompleto`; passar `_rankingCompleto.Take(3)` para `RankingTop3` e `_rankingFiltrado` + `_maxPontuacao` para `RankingTabela`

## 4. Navegação

- [x] 4.1 Adicionar item "Ranking" com link `/ranking` no `Components/Layout/NavMenu.razor` entre o item "Seleções" e o item "Simulador" (quarta posição no menu: Home → Jogos → Grupos → Seleções → **Ranking** → Simulador)

## 5. Verificação Visual

- [x] 5.1 Confirmar que fontes e textos têm cor clara (contraste adequado com fundo escuro) conforme o protótipo `ranking.html`
- [x] 5.2 Verificar que as três primeiras posições na tabela recebem destaque visual distinto
- [x] 5.3 Verificar que a pesquisa filtra em tempo real sem recarregar a página
- [x] 5.4 Confirmar que as bandeiras carregam via `flagcdn.com` para todas as 48 seleções
- [x] 5.5 Se o banco SQLite existente estiver incompleto (seed anterior sem cobertura total), deletar o arquivo `.db` e reiniciar a aplicação para forçar re-seed completo

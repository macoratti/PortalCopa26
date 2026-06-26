## 1. Atualização do Modelo de Domínio

- [x] 1.1 Atualizar `Models/Simulacao.cs`: campo `Nome` para `string?`, adicionar `bool IsAtual { get; set; } = false`
- [x] 1.2 Atualizar `Models/SimulacaoJogo.cs`: `GolsMandante` e `GolsVisitante` para `int?`
- [x] 1.3 Atualizar `Data/AppDbContext.cs` em `OnModelCreating`: na configuração da entidade `Simulacao`, remover `.IsRequired()` do campo `Nome` (manter apenas `.HasMaxLength(200)`); a propriedade `IsAtual` não requer configuração explícita — EF infere `bit NOT NULL DEFAULT 0`
- [x] 1.4 Deletar `copa2026.db` se existir (o projeto usa `EnsureCreatedAsync`, não migrations — o banco é recriado automaticamente no próximo startup com o schema e seed atualizados)

## 2. DTOs do Simulador

- [x] 2.1 Criar `Models/SimuladorDtos.cs` com: `GrupoSimuladorDto` (Id, Letra, Nome, Selecoes), `SelecaoSimuladorDto` (Id, Nome, CodigoPais, PosicaoRankingFifa), `SimuladorJogoDto` (JogoId, DataHora, NomeMandante, CodigoPaisMandante, NomeVisitante, CodigoPaisVisitante, GolsMandante int?, GolsVisitante int?), `ClassificacaoItemDto` (Posicao, CodigoPais, NomePais, Jogos, Vitorias, Empates, Derrotas, GolsPro, GolsContra, SaldoGols, Pontos, Classificacao enum)
- [x] 2.2 Criar enum `StatusClassificacao` com valores `Avanca`, `Wildcard`, `Eliminado` no mesmo arquivo ou em `Models/`

## 3. SimuladorService

- [x] 3.1 Criar `Services/SimuladorService.cs` com método `ObterOuCriarSimulacaoAtualAsync()` que retorna `int simulacaoId` (busca `IsAtual == true` ou cria novo registro)
- [x] 3.2 Implementar `GetGruposAsync()` retornando `List<GrupoSimuladorDto>` com grupos ordenados por `Letra`, incluindo seleções com posição no ranking FIFA via join com `RankingFifa`
- [x] 3.3 Implementar `GetJogosPorGrupoAsync(string letraGrupo)` retornando `List<SimuladorJogoDto>` com jogos do grupo filtrados por `Fase == "Grupos"`, ordenados por `DataHora`
- [x] 3.4 Implementar `GetPlacaresPorJogoAsync(int simulacaoId)` retornando `Dictionary<int, (int? GolsMandante, int? GolsVisitante)>` com placares salvos
- [x] 3.5 Implementar `SalvarPlacarAsync(int simulacaoId, int jogoId, int? golsMandante, int? golsVisitante)`: insere novo `SimulacaoJogo` ou atualiza existente; se ambos nulos, remove o registro
- [x] 3.6 Implementar `LimparGrupoAsync(int simulacaoId, string letraGrupo)` removendo todos os `SimulacaoJogo` do grupo
- [x] 3.7 Implementar `LimparTudoAsync(int simulacaoId)` removendo todos os `SimulacaoJogo` da simulação
- [x] 3.8 Implementar `CalcularClassificacao(List<SimuladorJogoDto> jogos, List<SelecaoSimuladorDto> selecoes)` com critérios: (1) pontos DESC, (2) saldo de gols DESC, (3) gols marcados DESC, (4) confronto direto entre empatados, (5) ranking FIFA ASC; atribuir `StatusClassificacao` conforme posição (1º/2º = Avanca, 3º = Wildcard, 4º = Eliminado)
- [x] 3.9 Registrar `SimuladorService` como `Scoped` em `Program.cs`

## 4. Componentes Blazor

- [x] 4.1 Criar `Components/Pages/Simulador/SimuladorJogo.razor` com parâmetros `SimuladorJogoDto Jogo` e `EventCallback<(int JogoId, int? GolsMandante, int? GolsVisitante)> OnPlacarAlterado`; manter campos privados `_golsMandante` e `_golsVisitante` inicializados a partir de `Jogo.GolsMandante`/`Jogo.GolsVisitante` em `OnParametersSet` — necessário para enviar o par completo no callback independente de qual input for alterado; exibir bandeiras via URL FIFA, inputs `type="number" min="0" max="30"`, campo vazio → `null`
- [x] 4.2 Criar `Components/Pages/Simulador/ClassificacaoGrupo.razor` com parâmetro `List<ClassificacaoItemDto> Classificacao`; tabela Bootstrap `table table-sm table-hover` envolvida em `table-responsive`; colunas `#`, `Seleção` (bandeira + nome), `J`, `V`, `E`, `D`, `SG`, `Pts`; célula `#` com classe `table-success` para `Avanca` e `table-warning` para `Wildcard`; saldo de gols positivo exibe `+`
- [x] 4.3 Criar `Components/Pages/Simulador/SimuladorGrupo.razor` com parâmetros `GrupoSimuladorDto Grupo`, `List<SimuladorJogoDto> Jogos`, `List<ClassificacaoItemDto> Classificacao`, `EventCallback<(int, int?, int?)> OnPlacarAlterado`; layout Bootstrap `row` com `col-md-6` para jogos e `col-md-6` para classificação
- [x] 4.4 Criar `Components/Pages/Simulador/SimuladorResumo.razor` com parâmetros `int TotalJogos` e `int JogosSimulados`; exibir contagem e `progress-bar` Bootstrap com percentual
- [x] 4.5 Criar `Components/Pages/Simulador/Simulador.razor` com rota `@page "/simulador"`, `@rendermode InteractiveServer`; injetar `SimuladorService`; carregar simulação e placares em `OnInitializedAsync`; exibir painel de instruções, tabs de grupos (A–L), botões "Limpar Grupo" e "Limpar Tudo", `SimuladorResumo` e `SimuladorGrupo` para o grupo ativo; ao receber `OnPlacarAlterado`, chamar `SalvarPlacarAsync` e recalcular classificação do grupo

## 5. Navegação

- [x] 5.1 Verificar e garantir que `NavMenu.razor` contém link "Simulador" com `href="/simulador"`

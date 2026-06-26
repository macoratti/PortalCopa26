## 1. Extrair ClassificacaoCalculator

- [x] 1.1a Criar `Services/ClassificacaoCalculator.cs` com método estático `Calcular(List<SimuladorJogoDto> jogos, List<SelecaoSimuladorDto> selecoes)` contendo a lógica existente extraída de `SimuladorService` (pontos, saldo de gols geral, gols marcados geral, ranking FIFA)
- [x] 1.1b Implementar confronto direto no `ClassificacaoCalculator.Calcular`: para cada subgrupo de times empatados em pontos, filtrar apenas os jogos disputados *entre eles*; calcular saldo de gols e gols marcados exclusivamente nesses jogos; aplicar como critérios 2 e 3 antes do saldo geral (critério 4) e gols marcados geral (critério 5)
- [x] 1.2 Refatorar `SimuladorService.CalcularClassificacao` para delegar ao `ClassificacaoCalculator.Calcular`, mantendo a assinatura pública idêntica
- [x] 1.3 Verificar que a página Simulador continua funcionando corretamente após a refatoração

## 2. Implementar GruposService

- [x] 2.1 Criar `Services/GruposService.cs` com método `GetGruposAsync()` retornando `List<GrupoSimuladorDto>` com os 12 grupos e seleções ordenados
- [x] 2.2 Implementar `GetJogosPorGrupoAsync(string letraGrupo)` lendo `Jogo.GolsMandante` e `Jogo.GolsVisitante` da tabela `Jogos`
- [x] 2.3 Implementar `GetClassificacaoDoGrupoAsync(string letraGrupo)` que carrega jogos com resultados oficiais, seleções do grupo — incluindo join com `RankingFifa` para popular `PosicaoRankingFifa` — e delega o cálculo ao `ClassificacaoCalculator.Calcular`
- [x] 2.4 Implementar `SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante)` que atualiza `Jogo.GolsMandante` e `Jogo.GolsVisitante` no banco via EF Core
- [x] 2.5 Registrar `GruposService` como `Scoped` em `Program.cs`

## 3. Criar GruposClassificacaoTabela

- [x] 3.1 Criar `Components/Pages/Grupos/GruposClassificacaoTabela.razor` com parâmetro `[Parameter, EditorRequired] List<ClassificacaoItemDto> Classificacao`
- [x] 3.2 Implementar tabela Bootstrap responsiva com colunas `#`, `Seleção` (bandeira + nome), `J`, `V`, `E`, `D`, `GP`, `GC`, `SG`, `Pts`
- [x] 3.3 Aplicar classe CSS `qualify` na célula de posição para `StatusClassificacao.Avanca` e `playoff` para `StatusClassificacao.Wildcard`
- [x] 3.4 Exibir saldo de gols com prefixo `+` quando positivo
- [x] 3.5 Implementar legenda de classificação abaixo da tabela com itens: verde (Classificado), laranja (Melhor Terceiro), cinza (Eliminado)

## 4. Criar GruposJogoItem

- [x] 4.1 Criar `Components/Pages/Grupos/GruposJogoItem.razor` com parâmetros `SimuladorJogoDto Jogo` e `EventCallback<(int JogoId, int? GolsMandante, int? GolsVisitante)> OnResultadoConfirmado`
- [x] 4.2 Implementar layout com bandeiras, nomes das seleções e dois inputs `number` (min=0, max=30) para mandante e visitante
- [x] 4.3 Exibir data e hora do jogo formatadas em português
- [x] 4.4 Implementar botão "Salvar" habilitado apenas quando ambos os campos estiverem preenchidos, disparando `OnResultadoConfirmado`
- [x] 4.5 Implementar botão "Limpar" visível apenas quando o jogo tem resultado registrado, disparando `OnResultadoConfirmado` com `(JogoId, null, null)`
- [x] 4.6 Implementar bandeiras via `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` com `onerror` para ocultar imagem quebrada

## 5. Criar página Grupos.razor

- [x] 5.1 Criar `Components/Pages/Grupos/Grupos.razor` com `@page "/grupos"` e `@rendermode InteractiveServer`
- [x] 5.2 Implementar cabeçalho com título "Grupos" e subtítulo "Copa do Mundo FIFA 2026 · 12 grupos"
- [x] 5.3 Implementar navegação por abas (A–L) com Bootstrap `nav-tabs`, aplicando classe `active` na aba do grupo selecionado
- [x] 5.4 Implementar `OnInitializedAsync` que carrega `GetGruposAsync()` e inicializa com Grupo A ativo, carregando jogos e classificação
- [x] 5.5 Implementar handler de troca de grupo que recarrega jogos (`GetJogosPorGrupoAsync`) e classificação (`GetClassificacaoDoGrupoAsync`) do grupo selecionado via `GruposService`
- [x] 5.6 Renderizar `GruposJogoItem` para cada jogo do grupo ativo com callback `OnResultadoConfirmado`
- [x] 5.7 Renderizar `GruposClassificacaoTabela` com a classificação atual do grupo ativo
- [x] 5.8 Implementar handler `SalvarResultado` que chama `GruposService.SalvarResultadoAsync`, recarrega os jogos via `GetJogosPorGrupoAsync` (atualizar `_jogosGrupoAtivo`) e atualiza a classificação via `GetClassificacaoDoGrupoAsync` (atualizar `_classificacao`)
- [x] 5.9 Adicionar botão "Simular" que navega para `/simulador` via `NavigationManager` ou link Bootstrap

## 6. Integração e NavMenu

- [x] 6.1 Link "Grupos" apontando para `/grupos` já existe no `NavMenu.razor` — nenhuma alteração necessária
- [x] 6.2 Verificar layout responsivo da página Grupos em mobile (colunas de jogos e classificação colapsam corretamente)
- [x] 6.3 Verificar que salvar resultado oficial não cria/altera registros em `SimulacaoJogos`
- [x] 6.4 Verificar que a classificação é atualizada imediatamente após salvar ou limpar um resultado

## ADDED Requirements

### Requirement: ClassificacaoCalculator encapsula lógica de classificação compartilhada
O sistema SHALL conter a classe estática `ClassificacaoCalculator` em `Services/ClassificacaoCalculator.cs` com método `Calcular(List<SimuladorJogoDto> jogos, List<SelecaoSimuladorDto> selecoes)` que retorna `List<ClassificacaoItemDto>` ordenada pelos critérios oficiais da Copa 2026.

#### Scenario: Critérios de desempate aplicados na ordem correta
- **WHEN** `ClassificacaoCalculator.Calcular` é chamado com jogos com placares
- **THEN** a lista retornada é ordenada por: (1) pontos DESC, (2) saldo de gols no confronto direto DESC (apenas entre times com pontos iguais), (3) gols marcados no confronto direto DESC, (4) saldo de gols geral DESC, (5) gols marcados geral DESC, (6) posição no ranking FIFA ASC

#### Scenario: Confronto direto é calculado apenas entre times empatados em pontos
- **WHEN** dois ou mais times têm o mesmo número de pontos
- **THEN** o `ClassificacaoCalculator` filtra apenas os jogos disputados *entre esses times* e calcula saldo de gols e gols marcados somente nesses jogos para aplicar como critérios 2 e 3; times que não se enfrentaram no subgrupo tratam confronto direto como 0

#### Scenario: Confronto direto não afeta times com pontuações distintas
- **WHEN** todos os times do grupo têm pontuações diferentes entre si
- **THEN** o confronto direto não é aplicado e a ordenação segue direto para saldo de gols geral (critério 4)

#### Scenario: Jogos sem placar são ignorados
- **WHEN** um `SimuladorJogoDto` tem `GolsMandante = null` ou `GolsVisitante = null`
- **THEN** esse jogo não contribui para os contadores de nenhuma seleção

#### Scenario: Status de avanço atribuído por posição
- **WHEN** a lista é calculada para um grupo
- **THEN** posições 1 e 2 recebem `StatusClassificacao.Avanca`; posição 3 recebe `StatusClassificacao.Wildcard`; posição 4 recebe `StatusClassificacao.Eliminado`

---

### Requirement: GruposService fornece dados dos grupos e classificação oficial
O sistema SHALL conter `GruposService` em `Services/GruposService.cs` que acessa `AppDbContext` para leitura de grupos, jogos e cálculo de classificação oficial, delegando o cálculo ao `ClassificacaoCalculator`.

#### Scenario: Lista de grupos ordenada por letra
- **WHEN** `GruposService.GetGruposAsync()` é chamado
- **THEN** retorna `List<GrupoSimuladorDto>` com os 12 grupos ordenados por `Letra`, cada um com suas seleções e posição no ranking FIFA

#### Scenario: Jogos do grupo carregados com resultado oficial
- **WHEN** `GruposService.GetJogosPorGrupoAsync(letraGrupo)` é chamado
- **THEN** retorna `List<SimuladorJogoDto>` com `GolsMandante` e `GolsVisitante` lidos da tabela `Jogos` (podem ser `null` se não realizados), ordenados por `DataHora`

#### Scenario: Classificação oficial calculada a partir de resultados em Jogos
- **WHEN** `GruposService.GetClassificacaoDoGrupoAsync(letraGrupo)` é chamado
- **THEN** carrega os jogos com resultados oficiais (`Jogo.GolsMandante`, `Jogo.GolsVisitante`) e as seleções do grupo com join em `RankingFifa` para popular `PosicaoRankingFifa`, e delega o cálculo ao `ClassificacaoCalculator.Calcular`, retornando `List<ClassificacaoItemDto>`

#### Scenario: Join com RankingFifa é obrigatório para desempate
- **WHEN** `GruposService.GetClassificacaoDoGrupoAsync` constrói a lista de `SelecaoSimuladorDto`
- **THEN** `PosicaoRankingFifa` está preenchida para cada seleção (via `Selecao.RankingFifa.Posicao`), permitindo que o `ClassificacaoCalculator` aplique o critério de ranking FIFA como desempate final; seleções sem ranking recebem `int.MaxValue` implicitamente

#### Scenario: Resultado oficial é persistido na tabela Jogos
- **WHEN** `GruposService.SalvarResultadoAsync(jogoId, golsMandante, golsVisitante)` é chamado
- **THEN** os campos `GolsMandante` e `GolsVisitante` do `Jogo` com `Id == jogoId` são atualizados e salvos no banco via EF Core

#### Scenario: Resultado nulo limpa placar do jogo
- **WHEN** `GruposService.SalvarResultadoAsync(jogoId, null, null)` é chamado
- **THEN** `Jogo.GolsMandante` e `Jogo.GolsVisitante` são definidos como `null`, retornando o jogo ao estado "não realizado"

#### Scenario: GruposService registrado no container de DI
- **WHEN** a aplicação inicializa
- **THEN** `GruposService` está registrado como `Scoped` em `Program.cs` e é injetável em componentes Blazor

---

### Requirement: Página Grupos acessível via rota /grupos
O sistema SHALL disponibilizar a rota `/grupos` que renderiza o componente `Grupos.razor` com render mode `InteractiveServer`.

#### Scenario: Usuário acessa /grupos
- **WHEN** o usuário navega para `/grupos`
- **THEN** a página é exibida com título "Grupos" e subtítulo "Copa do Mundo FIFA 2026 · 12 grupos"

#### Scenario: NavMenu contém link para Grupos
- **WHEN** o usuário visualiza o menu de navegação
- **THEN** existe um link "Grupos" apontando para `/grupos`

#### Scenario: Grupo A é exibido por padrão
- **WHEN** a página é carregada sem seleção prévia
- **THEN** a aba "Grupo A" está ativa, exibindo jogos e classificação do Grupo A

---

### Requirement: Navegação por abas entre os 12 grupos
O sistema SHALL renderizar 12 abas (A–L) na parte superior da página Grupos permitindo ao usuário selecionar qualquer grupo.

#### Scenario: Troca de grupo atualiza jogos e classificação
- **WHEN** o usuário clica em uma aba de grupo
- **THEN** a aba selecionada fica ativa, e a área de conteúdo exibe os jogos e a classificação do grupo correspondente, carregados via `GruposService`

#### Scenario: Aba ativa é visualmente destacada
- **WHEN** uma aba está ativa
- **THEN** recebe a classe Bootstrap `active` e contraste visual distinto das demais abas

---

### Requirement: GruposClassificacaoTabela exibe classificação completa com GP e GC
O sistema SHALL conter o componente `GruposClassificacaoTabela.razor` em `Components/Pages/Grupos/` que recebe `List<ClassificacaoItemDto>` e renderiza uma tabela Bootstrap responsiva com todas as colunas.

#### Scenario: Tabela exibe todas as colunas obrigatórias
- **WHEN** `GruposClassificacaoTabela` é renderizado
- **THEN** a tabela contém colunas: `#`, `Seleção` (com bandeira), `J`, `V`, `E`, `D`, `GP`, `GC`, `SG`, `Pts`

#### Scenario: Classificados são destacados visualmente
- **WHEN** um item tem `Classificacao == StatusClassificacao.Avanca`
- **THEN** o número da posição exibe classe CSS `qualify` (fundo verde)

#### Scenario: Terceiro colocado wildcard é destacado
- **WHEN** um item tem `Classificacao == StatusClassificacao.Wildcard`
- **THEN** o número da posição exibe classe CSS `playoff` (fundo laranja/amarelo)

#### Scenario: Saldo de gols positivo exibe sinal de mais
- **WHEN** `SaldoGols > 0`
- **THEN** o valor é exibido como `+{valor}` (ex: `+3`)

#### Scenario: Bandeira carregada via API pública da FIFA
- **WHEN** a linha de uma seleção é renderizada
- **THEN** a imagem usa `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` com `onerror` para ocultar imagem quebrada

---

### Requirement: Legenda de classificação exibida abaixo da tabela
O sistema SHALL exibir uma legenda abaixo da tabela `GruposClassificacaoTabela` explicando os critérios de avanço de fase.

#### Scenario: Legenda contém os três status de classificação
- **WHEN** a legenda é renderizada
- **THEN** exibe: item verde "Classificado (1º e 2º de cada grupo)", item laranja "Melhor Terceiro (8 melhores terceiros avançam)", item cinza "Eliminado"

---

### Requirement: GruposJogoItem exibe jogo com input de resultado oficial
O sistema SHALL conter o componente `GruposJogoItem.razor` em `Components/Pages/Grupos/` que recebe `SimuladorJogoDto Jogo` e `EventCallback<(int JogoId, int? GolsMandante, int? GolsVisitante)> OnResultadoConfirmado`.

#### Scenario: Jogo sem resultado exibe placeholders e botão Salvar desabilitado
- **WHEN** `Jogo.GolsMandante` e `Jogo.GolsVisitante` são `null`
- **THEN** os inputs de placar estão vazios (placeholder `—`) e o botão "Salvar" está desabilitado até que ambos os campos sejam preenchidos

#### Scenario: Jogo com resultado exibe placar preenchido
- **WHEN** `Jogo.GolsMandante` e `Jogo.GolsVisitante` têm valores
- **THEN** os inputs exibem os valores e o botão "Salvar" está habilitado

#### Scenario: Confirmar resultado dispara callback
- **WHEN** o usuário preenche ambos os campos e clica em "Salvar"
- **THEN** `OnResultadoConfirmado` é invocado com `(JogoId, GolsMandante, GolsVisitante)`

#### Scenario: Limpar resultado dispara callback com nulos
- **WHEN** o usuário clica em "Limpar" em um jogo com resultado registrado
- **THEN** `OnResultadoConfirmado` é invocado com `(JogoId, null, null)`, retornando o jogo ao estado "não realizado"

#### Scenario: Inputs aceitam apenas inteiros não negativos
- **WHEN** o campo de gols é renderizado
- **THEN** o input é do tipo `number` com `min="0"` e `max="30"`

#### Scenario: Bandeiras exibidas via API pública da FIFA
- **WHEN** `GruposJogoItem` é renderizado
- **THEN** as bandeiras usam `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` com `onerror` para ocultar imagem quebrada

---

### Requirement: Botão Simular integra com a página Simulador
O sistema SHALL exibir na página Grupos um botão "Simular" que redireciona o usuário para `/simulador`.

#### Scenario: Clicar em Simular navega para /simulador
- **WHEN** o usuário clica no botão "Simular"
- **THEN** é redirecionado para a página `/simulador` sem recarregar a aplicação (NavigationManager ou link Bootstrap)

---

### Requirement: Salvamento de resultado atualiza classificação imediatamente
O sistema SHALL recalcular e re-renderizar a classificação do grupo ativo após cada salvamento de resultado oficial.

#### Scenario: Classificação atualiza após salvar resultado
- **WHEN** o usuário salva um resultado via `GruposJogoItem`
- **THEN** `Grupos.razor` chama `GruposService.SalvarResultadoAsync` e em seguida `GruposService.GetClassificacaoDoGrupoAsync`, atualizando `ClassificacaoAtual` e disparando re-render da `GruposClassificacaoTabela`

#### Scenario: Resultado oficial não interfere na simulação
- **WHEN** um resultado oficial é salvo via `GruposService`
- **THEN** nenhum `SimulacaoJogo` é criado, alterado ou removido; o `SimuladorService` não é invocado

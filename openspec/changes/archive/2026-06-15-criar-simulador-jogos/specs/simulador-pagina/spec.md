## ADDED Requirements

### Requirement: Página Simulador acessível via rota /simulador

O sistema SHALL conter a página `Simulador.razor` com rota `@page "/simulador"` e render mode `InteractiveServer`.

#### Scenario: Página é carregada ao navegar para /simulador

- **WHEN** o usuário navega para `/simulador`
- **THEN** a página exibe um cabeçalho com título "Simulador" e subtítulo explicativo, seguido de um painel de instruções, tabs de grupo e o conteúdo do grupo ativo

#### Scenario: Simulação é restaurada automaticamente ao carregar a página

- **WHEN** `Simulador.razor` executa `OnInitializedAsync`
- **THEN** chama `SimuladorService.ObterOuCriarSimulacaoAtualAsync()`, carrega todos os placares salvos e preenche os inputs dos jogos com os valores armazenados

#### Scenario: Grupo ativo padrão é o Grupo A

- **WHEN** a página é carregada sem parâmetro de grupo
- **THEN** o Grupo A está ativo e seus jogos e classificação são exibidos

### Requirement: Componente SimuladorGrupo exibe jogos e classificação de um grupo

O sistema SHALL conter o componente `SimuladorGrupo.razor` que recebe `GrupoSimuladorDto Grupo`, `List<SimuladorJogoDto> Jogos`, `List<ClassificacaoItemDto> Classificacao` e `EventCallback<(int, int?, int?)> OnPlacarAlterado`.

#### Scenario: Jogos do grupo são listados

- **WHEN** `SimuladorGrupo` é renderizado
- **THEN** exibe um `SimuladorJogo` para cada jogo do grupo na coluna esquerda (desktop) ou acima (mobile)

#### Scenario: Classificação do grupo é exibida ao lado dos jogos

- **WHEN** `SimuladorGrupo` é renderizado no desktop
- **THEN** a tabela `ClassificacaoGrupo` aparece na coluna direita usando `row`/`col-md-6` do Bootstrap

#### Scenario: Layout colapsa em coluna única no mobile

- **WHEN** a viewport é menor que o breakpoint `md` do Bootstrap
- **THEN** jogos e classificação são exibidos em coluna única (jogos acima, classificação abaixo)

### Requirement: Componente SimuladorJogo permite entrada do placar

O sistema SHALL conter o componente `SimuladorJogo.razor` que recebe `SimuladorJogoDto Jogo` e `EventCallback<(int JogoId, int? GolsMandante, int? GolsVisitante)> OnPlacarAlterado`.

#### Scenario: Jogo sem placar exibe placeholders vazios

- **WHEN** `Jogo.GolsMandante` e `Jogo.GolsVisitante` são `null`
- **THEN** os inputs de placar estão vazios (placeholder "—") e nenhum resultado é mostrado

#### Scenario: Placar é exibido quando informado

- **WHEN** `Jogo.GolsMandante` e `Jogo.GolsVisitante` têm valores (inclusive 0)
- **THEN** os inputs mostram os valores e o resultado é refletido na classificação

#### Scenario: Alteração de placar dispara callback imediatamente

- **WHEN** o usuário altera o valor de um input de gols
- **THEN** `OnPlacarAlterado` é invocado com `(JogoId, novoGolsMandante, novoGolsVisitante)`; se o campo for apagado, o valor correspondente é `null`

#### Scenario: Bandeiras das seleções são exibidas via URL da FIFA

- **WHEN** `SimuladorJogo` é renderizado
- **THEN** a bandeira do mandante usa `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPaisMandante}` e a do visitante `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPaisVisitante}`

#### Scenario: Inputs aceitam apenas números inteiros não negativos

- **WHEN** o campo de gols é renderizado
- **THEN** o input é do tipo `number` com `min="0"` e `max="30"`

### Requirement: Componente ClassificacaoGrupo exibe tabela de classificação

O sistema SHALL conter o componente `ClassificacaoGrupo.razor` que recebe `List<ClassificacaoItemDto> Classificacao` e renderiza uma tabela Bootstrap responsiva.

#### Scenario: Tabela exibe todas as colunas obrigatórias

- **WHEN** `ClassificacaoGrupo` é renderizado
- **THEN** a tabela contém colunas: `#`, `Seleção` (com bandeira), `J`, `V`, `E`, `D`, `SG`, `Pts`

#### Scenario: Classificados são destacados visualmente

- **WHEN** uma linha tem `Classificacao = Avanca`
- **THEN** a célula da posição (`#`) recebe a classe Bootstrap `table-success` (verde)

#### Scenario: Wildcards são destacados visualmente

- **WHEN** uma linha tem `Classificacao = Wildcard`
- **THEN** a célula da posição (`#`) recebe a classe Bootstrap `table-warning` (amarelo/dourado)

#### Scenario: Eliminados não recebem destaque

- **WHEN** uma linha tem `Classificacao = Eliminado`
- **THEN** a linha não recebe classe de destaque

#### Scenario: Saldo de gols positivo exibe sinal de mais

- **WHEN** o saldo de gols de uma seleção é positivo
- **THEN** é exibido com prefixo `+` (ex: `+3`)

#### Scenario: Tabela é responsiva com scroll horizontal

- **WHEN** `ClassificacaoGrupo` é renderizado
- **THEN** a tabela está envolvida em `<div class="table-responsive">` para garantir scroll horizontal no mobile

### Requirement: Componente SimuladorResumo exibe progresso da simulação

O sistema SHALL conter o componente `SimuladorResumo.razor` que recebe `int TotalJogos`, `int JogosSimulados` e exibe um resumo do progresso.

#### Scenario: Totais de jogos simulados são exibidos

- **WHEN** `SimuladorResumo` é renderizado
- **THEN** exibe o número de jogos com placar informado e o total de jogos da fase de grupos (72)

#### Scenario: Barra de progresso reflete percentual simulado

- **WHEN** `JogosSimulados` é maior que zero
- **THEN** uma `progress-bar` Bootstrap exibe o percentual `JogosSimulados / TotalJogos * 100`

### Requirement: Tabs de grupo permitem navegação entre grupos

O sistema SHALL exibir, na página `Simulador.razor`, botões de tab para os 12 grupos (A a L).

#### Scenario: Tab do grupo ativo é destacada

- **WHEN** o grupo ativo é o Grupo B
- **THEN** o botão "Grupo B" tem a classe `active` e os demais não

#### Scenario: Clicar em uma tab muda o grupo ativo

- **WHEN** o usuário clica no botão "Grupo C"
- **THEN** o grupo ativo muda para C, os jogos e a classificação do Grupo C são exibidos

### Requirement: Ações de limpeza estão disponíveis na página

O sistema SHALL exibir botões "Limpar Grupo" e "Limpar Tudo" na página `Simulador.razor`.

#### Scenario: Limpar Grupo remove placares do grupo ativo

- **WHEN** o usuário clica em "Limpar Grupo"
- **THEN** `SimuladorService.LimparGrupoAsync` é chamado, os inputs do grupo ativo ficam vazios e a classificação é recalculada

#### Scenario: Limpar Tudo remove todos os placares

- **WHEN** o usuário clica em "Limpar Tudo"
- **THEN** `SimuladorService.LimparTudoAsync` é chamado, todos os grupos têm seus placares zerados

### Requirement: Link "Simulador" presente no NavMenu

O sistema SHALL exibir o link "Simulador" apontando para `/simulador` no `NavMenu.razor`.

#### Scenario: Link está presente na navegação principal

- **WHEN** `NavMenu.razor` é renderizado
- **THEN** existe um item de navegação com texto "Simulador" e `href="/simulador"`

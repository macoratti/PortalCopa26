## ADDED Requirements

### Requirement: Página Seleções acessível via rota /selecoes
O sistema SHALL disponibilizar a rota `/selecoes` que renderiza o componente `Selecoes.razor` exibindo as 48 seleções participantes da Copa do Mundo FIFA 2026.

#### Scenario: Usuário acessa /selecoes
- **WHEN** o usuário navega para `/selecoes`
- **THEN** a página é exibida com o título "Seleções" e o subtítulo "48 seleções participantes da Copa do Mundo FIFA 2026"

#### Scenario: NavMenu contém link para Seleções
- **WHEN** o usuário visualiza o menu de navegação
- **THEN** existe um link "Seleções" apontando para `/selecoes` (já existente em `NavMenu.razor`)

### Requirement: SelecaoService fornece dados sem acesso direto ao AppDbContext em componentes
O sistema SHALL implementar `SelecaoService` responsável por todo acesso a dados desta capacidade (lista de seleções com grupo e ranking, detalhe de uma seleção com elenco), de forma que nenhum componente Razor injete ou acesse `AppDbContext` diretamente.

#### Scenario: GetSelecoesAsync retorna as 48 seleções com grupo e código FIFA
- **WHEN** `SelecaoService.GetSelecoesAsync()` é chamado
- **THEN** retorna 48 seleções ordenadas por nome, cada uma com `Nome`, `CodigoPais`, `Letra` do grupo e `Id`

#### Scenario: GetDetalheAsync retorna seleção com técnico, ranking e elenco completo
- **WHEN** `SelecaoService.GetDetalheAsync(selecaoId)` é chamado para uma seleção válida
- **THEN** retorna `Nome`, `CodigoPais`, `Letra` do grupo, `Tecnico` (pode ser `null`), posição no ranking FIFA (quando existir) e a lista completa de jogadores convocados (conforme o arquivo de fontes) com `Nome`, `Posicao`, `Idade` e `GolsSelecao`

#### Scenario: GetDetalheAsync chamado com id de seleção inexistente
- **WHEN** `SelecaoService.GetDetalheAsync(selecaoId)` é chamado com um `selecaoId` que não corresponde a nenhuma seleção
- **THEN** o método retorna `null`, e o componente que abriu o modal trata esse retorno fechando o modal sem exibir erro ao usuário

### Requirement: Busca por nome ou código da seleção
O sistema SHALL permitir filtrar a listagem de seleções por um texto de busca que combina com o nome da seleção ou com o código FIFA, de forma case-insensitive.

#### Scenario: Busca por nome filtra a listagem
- **WHEN** o usuário digita parte do nome de uma seleção no campo de busca (ex: "bra")
- **THEN** apenas seleções cujo nome ou código FIFA contém o texto digitado (ignorando maiúsculas/minúsculas) são exibidas

#### Scenario: Busca sem resultados exibe mensagem
- **WHEN** o texto de busca não corresponde a nenhuma seleção
- **THEN** a página exibe a mensagem "Nenhuma seleção encontrada." e nenhum card é exibido

### Requirement: Filtro por grupo de A a L
O sistema SHALL permitir filtrar a listagem de seleções por grupo, com botões "Todos" e "Grp A" até "Grp L".

#### Scenario: Filtro por grupo específico
- **WHEN** o usuário seleciona o filtro "Grp C"
- **THEN** apenas as seleções do Grupo C são exibidas e o botão "Grp C" fica marcado como ativo

#### Scenario: Filtro "Todos" remove o filtro de grupo
- **WHEN** o usuário seleciona o filtro "Todos"
- **THEN** seleções de todos os grupos voltam a ser exibidas (respeitando a busca textual, se houver)

#### Scenario: Busca e filtro de grupo combinados
- **WHEN** um filtro de grupo e um texto de busca estão ativos simultaneamente
- **THEN** apenas seleções que atendem a ambos os critérios são exibidas

### Requirement: Card da seleção exibe bandeira, nome, grupo e código FIFA
O sistema SHALL renderizar um card por seleção no grid contendo a bandeira, o nome, o grupo ("Grupo X") e o código FIFA.

#### Scenario: Card exibe dados básicos da seleção
- **WHEN** um card de seleção é renderizado
- **THEN** exibe a bandeira (via API pública da FIFA usando `CodigoPais`), o nome da seleção, o texto "Grupo {Letra}" e um badge com o `CodigoPais`

#### Scenario: Falha ao carregar bandeira não quebra o layout
- **WHEN** a imagem da bandeira falha ao carregar
- **THEN** a imagem é ocultada sem quebrar o restante do card

#### Scenario: Clique no card abre o modal da seleção
- **WHEN** o usuário clica em um card de seleção
- **THEN** o modal de detalhe daquela seleção é aberto

### Requirement: Modal de detalhe exibe dados da seleção e elenco completo
O sistema SHALL exibir, ao selecionar uma seleção, um modal contendo bandeira, nome, grupo, técnico, posição no ranking FIFA e a lista dos jogadores convocados.

#### Scenario: Cabeçalho do modal exibe dados da seleção
- **WHEN** o modal de uma seleção é aberto
- **THEN** exibe a bandeira, o nome da seleção, o grupo, o nome do técnico e a posição no ranking FIFA (quando disponível)

#### Scenario: Seleção sem técnico informado na fonte oficial
- **WHEN** a seleção não possui `Tecnico` preenchido
- **THEN** o modal exibe o texto "Técnico não informado" em vez de omitir o campo ou inventar um nome

#### Scenario: Seleção sem posição no ranking FIFA
- **WHEN** a seleção não possui registro associado em `RankingFifa`
- **THEN** o modal exibe o texto "Ranking não disponível" no lugar da posição, em vez de omitir o campo ou inventar uma posição

#### Scenario: Elenco exibe os jogadores convocados com nome, posição, idade e gols
- **WHEN** o modal de uma seleção é aberto
- **THEN** a tabela de elenco exibe todos os jogadores convocados conforme o arquivo de fontes (normalmente 26, podendo haver seleções com elenco menor), cada um com `Nome`, `Posicao`, `Idade` e `GolsSelecao`

#### Scenario: Modal pode ser fechado pelo botão, clique fora ou tecla Escape
- **WHEN** o usuário clica no botão de fechar, clica fora do modal ou pressiona Escape
- **THEN** o modal é fechado

### Requirement: Posição do jogador exibida com badge colorido por categoria
O sistema SHALL exibir a posição de cada jogador na tabela de elenco com um badge cuja cor depende da categoria da posição (goleiro, defensor, meio-campista, atacante).

#### Scenario: Cada categoria de posição usa uma classe visual distinta
- **WHEN** jogadores com posição "Goleiro", "Defensor", "Meio-campista" e "Atacante" são exibidos na tabela de elenco
- **THEN** cada categoria usa uma classe CSS distinta (`pos-gk`, `pos-df`, `pos-mf`, `pos-at`, respectivamente)

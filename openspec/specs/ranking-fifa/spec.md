## ADDED Requirements

### Requirement: Exibir página de Ranking FIFA
O sistema SHALL disponibilizar a rota `/ranking` com a página de consulta do Ranking FIFA das seleções participantes da Copa do Mundo 2026.

#### Scenario: Acesso à página de Ranking
- **WHEN** o usuário navega para `/ranking`
- **THEN** a página é renderizada com título "Ranking FIFA" e subtítulo descritivo

#### Scenario: Carregamento dos dados de ranking
- **WHEN** a página é inicializada
- **THEN** o sistema carrega todos os registros de `RankingFifa` via `IRankingService` e exibe os dados ordenados por posição crescente

---

### Requirement: Exibir Top 3 em destaque
O sistema SHALL exibir as três primeiras posições do ranking em cards visuais distintos, com medalha emoji (🥇, 🥈, 🥉), bandeira da seleção, nome e pontuação FIFA.

#### Scenario: Renderização dos cards Top 3
- **WHEN** a página carrega o ranking
- **THEN** são exibidos 3 cards lado a lado (grid 3 colunas) para as posições 1, 2 e 3
- **THEN** cada card exibe o emoji de medalha correspondente, a bandeira (via `FlagUrl`), o nome da seleção e a pontuação no formato brasileiro (ex.: `1.877,72`)
- **THEN** os cards têm fundo com transparência colorida: dourado para 1º, prata para 2º, bronze para 3º

#### Scenario: Bandeira indisponível no Top 3
- **WHEN** a imagem de bandeira não carrega
- **THEN** a imagem é ocultada sem quebrar o layout do card

---

### Requirement: Exibir tabela completa do ranking
O sistema SHALL exibir a tabela completa com todas as seleções participantes ordenadas por posição, contendo colunas: `#` (posição), Seleção (bandeira + nome), Pontuação FIFA (barra + valor), e Grupo (badge).

#### Scenario: Estrutura da tabela
- **WHEN** a página renderiza a tabela
- **THEN** a tabela possui cabeçalho com as colunas: `#`, `Seleção`, `Pontuação FIFA`, `Grupo`
- **THEN** cada linha exibe posição numérica, bandeira ao lado do nome, valor da pontuação no formato pt-BR e badge do grupo (ex.: `Grp J`)

#### Scenario: Barra de pontuação relativa
- **WHEN** a tabela é exibida
- **THEN** cada linha contém uma barra horizontal cuja largura percentual é proporcional à pontuação em relação ao valor máximo (posição 1)
- **THEN** a barra da seleção de maior pontuação ocupa 100% da largura disponível

#### Scenario: Destaque visual para Top 3 na tabela
- **WHEN** a tabela é renderizada
- **THEN** as linhas correspondentes às posições 1, 2 e 3 recebem classes CSS distintas (`rank-1`, `rank-2`, `rank-3`) para diferenciação visual

#### Scenario: Bandeira na tabela
- **WHEN** a linha da tabela é renderizada
- **THEN** a bandeira é exibida com tamanho reduzido (flag-xs) ao lado do nome da seleção

---

### Requirement: Pesquisar seleções no ranking
O sistema SHALL permitir filtrar as seleções exibidas na tabela através de um campo de busca por nome.

#### Scenario: Busca por nome parcial
- **WHEN** o usuário digita texto no campo de busca
- **THEN** a tabela exibe apenas as seleções cujo nome contenha o texto digitado, usando `StringComparison.CurrentCultureIgnoreCase` para tratar corretamente diacríticos em português (ex.: "bosnia" deve encontrar "Bósnia e Herzegovina")
- **THEN** o filtro é aplicado em tempo real sem recarregar a página

#### Scenario: Campo de busca vazio
- **WHEN** o campo de busca está vazio
- **THEN** a tabela exibe todas as seleções

#### Scenario: Busca sem resultados
- **WHEN** o texto buscado não corresponde a nenhuma seleção
- **THEN** a tabela exibe zero linhas (sem mensagem de erro obrigatória, mas sem crash)

---

### Requirement: Navegação para Ranking no menu
O sistema SHALL incluir link de navegação para a página `/ranking` no menu principal (`NavMenu.razor`).

#### Scenario: Link de ranking visível no menu
- **WHEN** o usuário visualiza qualquer página do portal
- **THEN** o menu de navegação exibe o item "Ranking" com link para `/ranking`

---

### Requirement: Serviço de dados do Ranking FIFA
O sistema SHALL disponibilizar `IRankingService` com implementação `RankingService` que retorna `List<RankingDto>` com dados de ranking ordenados por posição.

#### Scenario: Retorno de dados pelo serviço
- **WHEN** `IRankingService.GetRankingAsync()` é chamado
- **THEN** retorna lista de `RankingDto` contendo `Posicao`, `Nome`, `CodigoPais`, `FlagUrl`, `Pontuacao` e `GrupoLetra` para todas as seleções com registro de ranking
- **THEN** a lista está ordenada por `Posicao` de forma crescente

#### Scenario: Seleções com dados incompletos são excluídas
- **WHEN** `IRankingService.GetRankingAsync()` é chamado e existe algum registro `RankingFifa` sem `Selecao` ou sem `Grupo` associado
- **THEN** esses registros são filtrados e não retornados na lista, evitando `NullReferenceException` na projeção para `RankingDto`

#### Scenario: Registro no container de DI
- **WHEN** a aplicação é iniciada
- **THEN** `IRankingService` está registrado como `Scoped` no `Program.cs`

---

### Requirement: Componentes Razor decompostos por responsabilidade
O sistema SHALL implementar a interface de Ranking com componentes Razor separados: `RankingTop3`, `RankingPesquisa`, `RankingTabela` e `RankingLinhaTabela`, todos na pasta `Components/Pages/Ranking/`.

#### Scenario: Componente Top 3 parametrizado
- **WHEN** `RankingTop3` é utilizado
- **THEN** recebe uma lista dos 3 primeiros itens como parâmetro e não acessa o serviço diretamente

#### Scenario: Componente de pesquisa com EventCallback
- **WHEN** `RankingPesquisa` é utilizado
- **THEN** expõe um `EventCallback<string>` chamado `OnBusca` que é disparado a cada alteração no campo de texto

#### Scenario: Componente de tabela parametrizado
- **WHEN** `RankingTabela` é utilizado
- **THEN** recebe `List<RankingDto>` como parâmetro e a pontuação máxima como decimal para calcular a barra relativa

#### Scenario: Componente de linha parametrizado
- **WHEN** `RankingLinhaTabela` é utilizado
- **THEN** recebe um `RankingDto` e o `MaxPontuacao` como parâmetros e renderiza uma linha `<tr>` completa

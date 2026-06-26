## ADDED Requirements

### Requirement: Página Jogos acessível via rota /jogos
O sistema SHALL disponibilizar a rota `/jogos` que renderiza o componente `Jogos.razor` com o cabeçalho "Jogos · Fase de grupos · 72 partidas".

#### Scenario: Usuário acessa /jogos
- **WHEN** o usuário navega para `/jogos`
- **THEN** a página é exibida com o título "Jogos" e subtítulo com o período da fase de grupos

#### Scenario: NavMenu contém link para Jogos
- **WHEN** o usuário visualiza o menu de navegação
- **THEN** existe um link "Jogos" apontando para `/jogos`

---

### Requirement: JogosService fornece lista completa de jogos
O sistema SHALL implementar `JogosService` que acessa `AppDbContext` e retorna `List<JogoDto>` com todos os jogos da fase de grupos, ordenados por `DataHora` ascendente, incluindo dados de grupo, seleções e estádio.

#### Scenario: GetJogosAsync retorna todos os jogos ordenados
- **WHEN** `JogosService.GetJogosAsync()` é chamado
- **THEN** retorna todos os jogos com `Fase == "Grupos"`, ordenados por `DataHora` crescente, com `NomeGrupo`, `LetraGrupo`, `NomeMandante`, `CodigoPaisMandante`, `NomeVisitante`, `CodigoPaisVisitante`, `Estadio` e `Cidade` preenchidos via joins em `Grupo`, `SelecaoMandante` e `SelecaoVisitante`

#### Scenario: Nenhum acesso ao DbContext em componentes Razor
- **WHEN** os componentes da página Jogos são inspecionados
- **THEN** nenhum deles injeta ou acessa `AppDbContext` diretamente; todo acesso passa por `JogosService`

---

### Requirement: Listagem agrupada por data com JogosDataHeader
O sistema SHALL agrupar os jogos exibidos por data (dia/mês/ano), renderizando um `JogosDataHeader` para cada data distinta seguido pelos `JogoCard`s daquela data.

#### Scenario: Jogos do mesmo dia agrupados sob mesmo cabeçalho
- **WHEN** existem múltiplos jogos no mesmo dia
- **THEN** todos aparecem sob o mesmo `JogosDataHeader` sem repetição do cabeçalho

#### Scenario: JogosDataHeader exibe data formatada e contagem
- **WHEN** um `JogosDataHeader` é renderizado
- **THEN** exibe a data no formato longo em português (ex: "quinta-feira, 11 de junho de 2026") e um badge com o número de jogos daquele dia

---

### Requirement: JogoCard exibe informações completas da partida
O sistema SHALL renderizar um `JogoCard` para cada jogo contendo: bandeira e nome da seleção mandante, placar ou "— : —" se não realizado, badge de status (Agendado/Encerrado), horário, badge do grupo, estádio e cidade, bandeira e nome da seleção visitante.

#### Scenario: Jogo agendado exibe placar vazio e badge Agendado
- **WHEN** `GolsMandante` e `GolsVisitante` são `null`
- **THEN** o placar exibido é "— : —" e o badge mostra "Agendado"

#### Scenario: Jogo encerrado exibe placar e badge Encerrado
- **WHEN** `GolsMandante` e `GolsVisitante` têm valores inteiros
- **THEN** o placar exibido é "{GolsMandante} : {GolsVisitante}" e o badge mostra "Encerrado"

#### Scenario: Bandeira carregada via API pública da FIFA
- **WHEN** um `JogoCard` é renderizado
- **THEN** a imagem da bandeira usa a URL `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPaisMandante}` (ou `CodigoPaisVisitante`) com tratamento de erro para ocultar imagem quebrada

#### Scenario: Badge do grupo exibe a letra do grupo
- **WHEN** um `JogoCard` é renderizado
- **THEN** o badge exibe "Grp {LetraGrupo}" (ex: "Grp A")

---

### Requirement: JogosFiltro permite filtrar por grupo
O sistema SHALL renderizar um componente `JogosFiltro` com um botão "Todos" e botões para cada grupo (A a L), além de um botão "Ver Grupos" que navega para `/grupos`.

#### Scenario: Botão Todos exibe todos os jogos
- **WHEN** o usuário clica em "Todos"
- **THEN** todos os 72 jogos da fase de grupos são exibidos (agrupados por data)

#### Scenario: Filtro por grupo exibe apenas jogos daquele grupo
- **WHEN** o usuário clica em "Grupo A"
- **THEN** apenas os jogos com `LetraGrupo == "A"` são exibidos

#### Scenario: Botão ativo é destacado visualmente
- **WHEN** um filtro de grupo está selecionado
- **THEN** o botão correspondente possui a classe CSS `active` e os demais não

#### Scenario: Botão Ver Grupos navega para /grupos
- **WHEN** o usuário clica em "Ver Grupos"
- **THEN** o navegador é redirecionado para `/grupos`

---

### Requirement: Mensagem quando nenhum jogo encontrado
O sistema SHALL exibir uma mensagem informativa quando a lista filtrada estiver vazia.

#### Scenario: Lista vazia após filtro
- **WHEN** o filtro aplicado não retorna nenhum jogo
- **THEN** é exibida a mensagem "Nenhum jogo encontrado para este grupo." no lugar da lista

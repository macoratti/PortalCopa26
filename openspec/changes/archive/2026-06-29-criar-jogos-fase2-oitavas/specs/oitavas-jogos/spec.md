## ADDED Requirements

### Requirement: Exibição dos confrontos das Oitavas de Final
O sistema SHALL exibir os 8 confrontos das Oitavas de Final na página `Pages/Oitavas.razor`. Os participantes de cada confronto SHALL ser resolvidos dinamicamente a partir dos `VencedorId` dos jogos da Segunda Fase de origem. Cada confronto SHALL mostrar: seleções participantes (ou "A definir"), estádio, cidade, data e horário de Brasília.

#### Scenario: Oitava sem vencedores da Segunda Fase definidos
- **WHEN** os dois jogos da Segunda Fase de origem ainda não possuem vencedor
- **THEN** o confronto exibe "A definir x A definir" no lugar das seleções

#### Scenario: Oitava com um vencedor definido
- **WHEN** apenas um dos jogos de origem possui vencedor
- **THEN** o confronto exibe a seleção vencedora e "A definir" para o outro lado

#### Scenario: Oitava com ambos vencedores definidos
- **WHEN** ambos os jogos de origem possuem vencedor
- **THEN** o confronto exibe as duas seleções como participantes

#### Scenario: Exibição de informações do jogo
- **WHEN** a página Oitavas é carregada
- **THEN** cada confronto exibe estádio, cidade, data e horário de Brasília conforme os dados oficiais

---

### Requirement: Participantes das Oitavas não são fixos no banco
O sistema SHALL armazenar nos jogos das Oitavas apenas referências aos jogos da Segunda Fase de origem (`JogoOrigemMandanteId` e `JogoOrigemVisitanteId`). Os campos `SelecaoMandanteId` e `SelecaoVisitanteId` SHALL permanecer nulos para esses jogos.

#### Scenario: Inserção de jogo de Oitava no seed
- **WHEN** o seed de Oitavas é executado
- **THEN** os jogos de Oitava são inseridos sem `SelecaoMandanteId` e `SelecaoVisitanteId`, mas com `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` preenchidos

#### Scenario: Consulta dos participantes das Oitavas
- **WHEN** o serviço busca os participantes de uma Oitava
- **THEN** resolve `JogoOrigemMandante.VencedorId` e `JogoOrigemVisitante.VencedorId` como mandante e visitante respectivamente

---

### Requirement: Rótulos de origem exibidos na UI
Quando um dos participantes de uma Oitava ainda não estiver definido, o sistema SHALL exibir o rótulo de origem no formato "Venc. Jogo N – [Fase]" como placeholder identificável.

#### Scenario: Placeholder de origem
- **WHEN** `JogoOrigemMandante.VencedorId` é nulo
- **THEN** a UI exibe "Venc. Jogo [NumeroNaFase] – Segunda Fase" no lugar da seleção

---

### Requirement: Entrada de menu para Oitavas de Final
O sistema SHALL incluir uma opção "Oitavas" no menu de navegação principal que navega para `/oitavas`.

#### Scenario: Navegação pelo menu
- **WHEN** o usuário clica em "Oitavas" no menu
- **THEN** a página `Oitavas.razor` é exibida

## ADDED Requirements

### Requirement: Exibição dos confrontos das Semifinais
O sistema SHALL exibir os 2 confrontos das Semifinais na página `Pages/Semifinais/Semifinais.razor`. Os participantes de cada confronto SHALL ser resolvidos dinamicamente a partir dos `VencedorId` dos jogos das Quartas de origem. Cada confronto SHALL mostrar: seleções participantes (ou placeholder identificável), estádio, cidade, data e horário de Brasília.

#### Scenario: Semifinal sem vencedores das Quartas definidos
- **WHEN** os dois jogos das Quartas de origem ainda não possuem vencedor
- **THEN** o confronto exibe "Venc. Jogo N – Quartas" para ambos os lados no lugar das seleções

#### Scenario: Semifinal com um vencedor definido
- **WHEN** apenas um dos jogos de origem possui vencedor
- **THEN** o confronto exibe a seleção vencedora e "Venc. Jogo N – Quartas" para o outro lado

#### Scenario: Semifinal com ambos vencedores definidos
- **WHEN** ambos os jogos de origem possuem vencedor
- **THEN** o confronto exibe as duas seleções com nome, bandeira e código do país

#### Scenario: Exibição de informações do jogo
- **WHEN** a página Semifinais é carregada
- **THEN** cada confronto exibe estádio, cidade, data e horário de Brasília conforme os dados oficiais

---

### Requirement: Participantes das Semifinais não são fixos no banco
O sistema SHALL armazenar nos jogos das Semifinais apenas referências aos jogos das Quartas de origem (`JogoOrigemMandanteId` e `JogoOrigemVisitanteId`). Os campos `SelecaoMandanteId` e `SelecaoVisitanteId` SHALL permanecer nulos para esses jogos.

#### Scenario: Inserção de jogo de Semifinal no seed
- **WHEN** o seed de Semifinais é executado
- **THEN** os 2 jogos de Semifinal são inseridos sem `SelecaoMandanteId` e `SelecaoVisitanteId`, mas com `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` preenchidos referenciando as Quartas

#### Scenario: Seed idempotente
- **WHEN** o seed de Semifinais é executado mais de uma vez
- **THEN** nenhum jogo duplicado é criado

---

### Requirement: Entrada de resultado das Semifinais
O sistema SHALL permitir que o usuário informe o resultado de cada jogo das Semifinais diretamente na página, incluindo gols no tempo regulamentar, prorrogação e pênaltis. O botão de registro SHALL estar desabilitado enquanto ambos os participantes não estiverem definidos.

#### Scenario: Usuário informa gols do tempo regulamentar
- **WHEN** o usuário preenche `GolsMandante` e `GolsVisitante` e salva
- **THEN** o sistema persiste o resultado, recalcula `VencedorId` e atualiza a exibição

#### Scenario: Usuário informa prorrogação após empate
- **WHEN** o regulamentar termina empatado e o usuário preenche os campos de prorrogação
- **THEN** o sistema persiste os gols da prorrogação e recalcula o vencedor

#### Scenario: Usuário informa pênaltis após empate na prorrogação
- **WHEN** a prorrogação termina empatada e o usuário preenche os gols de pênaltis
- **THEN** o sistema persiste os pênaltis, determina o vencedor e persiste `VencedorId`

#### Scenario: Resultado removido retorna ao placeholder
- **WHEN** o usuário limpa o resultado de um jogo das Semifinais
- **THEN** `GolsMandante`, `GolsVisitante` e `VencedorId` voltam a ser `null` e o confronto exibe novamente os placeholders

---

### Requirement: Seed de jogos das Semifinais com dados oficiais
O sistema SHALL inserir os 2 jogos das Semifinais com datas, horários, estádios e cidades conforme os dados oficiais do arquivo `fontes/copa2026_jogos_semifinal.txt`.

#### Scenario: Dados dos 2 confrontos das Semifinais no seed
- **WHEN** o seed de Semifinais é executado em banco vazio para essa fase
- **THEN** os seguintes jogos são inseridos com `NumeroNaFase` conforme a tabela:

  | NumeroNaFase | Estádio | Cidade | Data/Hora | Origem Mandante | Origem Visitante |
  |---|---|---|---|---|---|
  | 1 | AT&T Stadium | Dallas | 14/07/2026 16:00 | Quartas NumeroNaFase=1 | Quartas NumeroNaFase=2 |
  | 2 | Mercedes-Benz Stadium | Atlanta | 15/07/2026 16:00 | Quartas NumeroNaFase=3 | Quartas NumeroNaFase=4 |

---

### Requirement: Entrada de menu para Semifinais
O sistema SHALL incluir uma opção "Semifinais" no menu de navegação principal que navega para `/semifinais`.

#### Scenario: Navegação pelo menu
- **WHEN** o usuário clica em "Semifinais" no menu
- **THEN** a página `Semifinais.razor` é exibida

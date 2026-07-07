## ADDED Requirements

### Requirement: Exibição dos confrontos das Quartas de Final
O sistema SHALL exibir os 4 confrontos das Quartas de Final na página `Pages/Quartas/Quartas.razor`. Os participantes de cada confronto SHALL ser resolvidos dinamicamente a partir dos `VencedorId` dos jogos das Oitavas de origem. Cada confronto SHALL mostrar: seleções participantes (ou placeholder identificável), estádio, cidade, data e horário de Brasília.

#### Scenario: Quarta sem vencedores das Oitavas definidos
- **WHEN** os dois jogos das Oitavas de origem ainda não possuem vencedor
- **THEN** o confronto exibe "Venc. Jogo N – Oitavas" para ambos os lados no lugar das seleções

#### Scenario: Quarta com um vencedor definido
- **WHEN** apenas um dos jogos de origem possui vencedor
- **THEN** o confronto exibe a seleção vencedora e "Venc. Jogo N – Oitavas" para o outro lado

#### Scenario: Quarta com ambos vencedores definidos
- **WHEN** ambos os jogos de origem possuem vencedor
- **THEN** o confronto exibe as duas seleções com nome, bandeira e código do país

#### Scenario: Exibição de informações do jogo
- **WHEN** a página Quartas é carregada
- **THEN** cada confronto exibe estádio, cidade, data e horário de Brasília conforme os dados oficiais

---

### Requirement: Participantes das Quartas não são fixos no banco
O sistema SHALL armazenar nos jogos das Quartas apenas referências aos jogos das Oitavas de origem (`JogoOrigemMandanteId` e `JogoOrigemVisitanteId`). Os campos `SelecaoMandanteId` e `SelecaoVisitanteId` SHALL permanecer nulos para esses jogos.

#### Scenario: Inserção de jogo de Quarta no seed
- **WHEN** o seed de Quartas é executado
- **THEN** os 4 jogos de Quarta são inseridos sem `SelecaoMandanteId` e `SelecaoVisitanteId`, mas com `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` preenchidos referenciando as Oitavas

#### Scenario: Seed idempotente
- **WHEN** o seed de Quartas é executado mais de uma vez
- **THEN** nenhum jogo duplicado é criado

---

### Requirement: Entrada de resultado das Quartas de Final
O sistema SHALL permitir que o usuário informe o resultado de cada jogo das Quartas diretamente na página, incluindo gols no tempo regulamentar, prorrogação e pênaltis. O botão de registro SHALL estar desabilitado enquanto ambos os participantes não estiverem definidos.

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
- **WHEN** o usuário limpa o resultado de um jogo das Quartas
- **THEN** `GolsMandante`, `GolsVisitante` e `VencedorId` voltam a ser `null` e o confronto exibe novamente os placeholders

---

### Requirement: Propagação automática do vencedor das Quartas para as Semifinais
Ao salvar o resultado de um jogo das Quartas, o sistema SHALL recalcular o `VencedorId` e refleti-lo imediatamente nas Semifinais que referenciam esse jogo como origem.

#### Scenario: Vencedor propagado para Semifinal
- **WHEN** o resultado de um jogo das Quartas é salvo com vencedor determinado
- **THEN** a Semifinal que referencia esse jogo como origem exibe a seleção vencedora como participante

#### Scenario: Resultado alterado atualiza Semifinal
- **WHEN** o usuário altera o resultado de um jogo das Quartas já salvo
- **THEN** o `VencedorId` é recalculado e a Semifinal correspondente reflete a mudança

#### Scenario: Resultado removido devolve placeholder à Semifinal
- **WHEN** o usuário limpa o resultado de um jogo das Quartas
- **THEN** a Semifinal que dependia desse vencedor volta a exibir o placeholder correspondente

---

### Requirement: Seed de jogos das Quartas de Final com dados oficiais
O sistema SHALL inserir os 4 jogos das Quartas com datas, horários, estádios e cidades conforme os dados oficiais do arquivo `fontes/copa2026_jogos_quartas.txt`.

#### Scenario: Dados dos 4 confrontos das Quartas no seed
- **WHEN** o seed de Quartas é executado em banco vazio para essa fase
- **THEN** os seguintes jogos são inseridos com `NumeroNaFase` conforme a tabela:

  | NumeroNaFase | Estádio | Cidade | Data/Hora | Origem Mandante | Origem Visitante |
  |---|---|---|---|---|---|
  | 1 | Gillette Stadium | Boston | 09/07/2026 17:00 | Oitavas NumeroNaFase=1 | Oitavas NumeroNaFase=2 |
  | 2 | SoFi Stadium | Los Angeles | 10/07/2026 16:00 | Oitavas NumeroNaFase=3 | Oitavas NumeroNaFase=4 |
  | 3 | Hard Rock Stadium | Miami | 11/07/2026 18:00 | Oitavas NumeroNaFase=5 | Oitavas NumeroNaFase=6 |
  | 4 | Arrowhead Stadium | Kansas City | 11/07/2026 22:00 | Oitavas NumeroNaFase=7 | Oitavas NumeroNaFase=8 |

---

### Requirement: Entrada de menu para Quartas de Final
O sistema SHALL incluir uma opção "Quartas" no menu de navegação principal que navega para `/quartas`.

#### Scenario: Navegação pelo menu
- **WHEN** o usuário clica em "Quartas" no menu
- **THEN** a página `Quartas.razor` é exibida

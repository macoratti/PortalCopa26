## ADDED Requirements

### Requirement: Exibição dos jogos da Segunda Fase
O sistema SHALL exibir os 16 jogos da Segunda Fase na página `Pages/Fase2.razor`, seguindo o layout do protótipo `../prototipo/jogos.html`. Cada jogo SHALL mostrar: seleção mandante, seleção visitante, estádio, cidade, data, horário de Brasília e placar (ou "x" se ainda não realizado).

#### Scenario: Carregamento da página Fase2
- **WHEN** o usuário navega para `/fase2`
- **THEN** a página exibe os 16 jogos da Segunda Fase ordenados por data e hora

#### Scenario: Jogo sem resultado
- **WHEN** um jogo da Segunda Fase não possui `GolsMandante` e `GolsVisitante`
- **THEN** o placar é exibido como "x" (ex.: "Brasil x Japão")

#### Scenario: Jogo com resultado no tempo regulamentar
- **WHEN** um jogo da Segunda Fase possui `GolsMandante` e `GolsVisitante` sem prorrogação
- **THEN** o placar é exibido com os gols (ex.: "2 x 1")

#### Scenario: Jogo com prorrogação
- **WHEN** um jogo possui resultado de prorrogação (`GolsMandanteProrrogacao` e `GolsVisitanteProrrogacao`)
- **THEN** o placar exibe o total acumulado (regulamentar + prorrogação) com indicação "(Prorrogação)" — ex.: regulamentar 1x1, prorrogação acrescenta 1x0, placar exibido: "2 x 1 (Prorrogação)"

#### Scenario: Jogo decidido nos pênaltis
- **WHEN** um jogo possui resultado de pênaltis (`GolsMandantePenaltis` e `GolsVisitantePenaltis`)
- **THEN** o placar exibe os gols dos pênaltis com indicação "(Pênaltis)"

---

### Requirement: Entrada de resultado da Segunda Fase
O sistema SHALL permitir que o usuário informe o resultado de cada jogo da Segunda Fase diretamente na página Fase2. O resultado pode incluir gols no tempo regulamentar, prorrogação e pênaltis.

#### Scenario: Usuário informa gols do tempo regulamentar
- **WHEN** o usuário preenche `GolsMandante` e `GolsVisitante` e salva
- **THEN** o sistema persiste o resultado, recalcula o `VencedorId` e atualiza a exibição

#### Scenario: Usuário informa prorrogação após empate
- **WHEN** o regulamentar termina empatado e o usuário preenche os campos de prorrogação
- **THEN** o sistema persiste os gols da prorrogação e recalcula o vencedor

#### Scenario: Usuário informa pênaltis após empate na prorrogação
- **WHEN** prorrogação termina empatada e o usuário preenche os gols de pênaltis
- **THEN** o sistema persiste os pênaltis (mandante ≠ visitante), determina o vencedor e persiste `VencedorId`

#### Scenario: Placar inválido — pênaltis com empate
- **WHEN** o usuário informa gols de pênaltis com valores iguais (ex.: 5 x 5)
- **THEN** o sistema rejeita e exibe mensagem de erro

---

### Requirement: Propagação automática do vencedor para as Oitavas
Ao salvar o resultado de um jogo da Segunda Fase, o sistema SHALL recalcular o `VencedorId` do jogo e refletir imediatamente nas páginas que exibem as Oitavas de Final.

#### Scenario: Vencedor propagado para Oitavas
- **WHEN** o resultado de um jogo da Segunda Fase é salvo com vencedor determinado
- **THEN** a Oitava que referencia esse jogo como origem exibe a seleção vencedora como participante

#### Scenario: Resultado alterado atualiza Oitavas
- **WHEN** o usuário altera o resultado de um jogo já salvo
- **THEN** o `VencedorId` é recalculado e a Oitava correspondente reflete a mudança

---

### Requirement: Entrada de menu para Segunda Fase
O sistema SHALL incluir uma opção "Fase 2" no menu de navegação principal que navega para `/fase2`.

#### Scenario: Navegação pelo menu
- **WHEN** o usuário clica em "Fase 2" no menu
- **THEN** a página `Fase2.razor` é exibida

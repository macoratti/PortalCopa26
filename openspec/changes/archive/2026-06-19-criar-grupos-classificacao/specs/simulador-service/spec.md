## MODIFIED Requirements

### Requirement: SimuladorService calcula a classificação do grupo

O sistema SHALL implementar o cálculo de classificação por grupo delegando ao `ClassificacaoCalculator.Calcular(jogos, selecoes)` em vez de conter a lógica internamente.

#### Scenario: Classificação é calculada com critérios básicos

- **WHEN** `SimuladorService.CalcularClassificacao(jogosComPlacar, selecoes)` é chamado com placares parciais ou completos
- **THEN** delega para `ClassificacaoCalculator.Calcular` e retorna `List<ClassificacaoItemDto>` ordenada pelos critérios oficiais de desempate

#### Scenario: Jogos sem placar são ignorados no cálculo

- **WHEN** um `SimuladorJogoDto` tem `GolsMandante = null` ou `GolsVisitante = null`
- **THEN** esse jogo não contribui para os totais de nenhuma seleção (tratamento delegado ao `ClassificacaoCalculator`)

#### Scenario: Status de classificação é atribuído corretamente

- **WHEN** a classificação de um grupo é calculada
- **THEN** o 1º e 2º colocados recebem `Classificacao = Avanca`; o 3º recebe `Classificacao = Wildcard`; o 4º recebe `Classificacao = Eliminado`

#### Scenario: Comportamento público de SimuladorService não muda

- **WHEN** `Simulador.razor` chama `SimuladorService.CalcularClassificacao`
- **THEN** o resultado é idêntico ao comportamento anterior — a refatoração é transparente para os consumidores

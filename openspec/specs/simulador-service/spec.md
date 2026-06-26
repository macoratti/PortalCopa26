## ADDED Requirements

### Requirement: SimuladorService gerencia a simulação atual

O sistema SHALL conter um `SimuladorService` que encapsula todo o acesso ao banco relacionado à simulação, expondo métodos assíncronos para carregar, salvar e limpar a simulação atual.

#### Scenario: Simulação atual é criada automaticamente na primeira carga

- **WHEN** `SimuladorService.ObterOuCriarSimulacaoAtualAsync()` é chamado e não existe nenhum registro `Simulacao` com `IsAtual = true`
- **THEN** o serviço cria um novo registro `Simulacao` com `Nome = null`, `IsAtual = true`, `DataCriacao = DateTime.UtcNow` e retorna seu `Id`

#### Scenario: Simulação atual é reutilizada em chamadas subsequentes

- **WHEN** `SimuladorService.ObterOuCriarSimulacaoAtualAsync()` é chamado e já existe um registro `Simulacao` com `IsAtual = true`
- **THEN** o serviço retorna o `Id` do registro existente sem criar um novo

#### Scenario: Placares da simulação atual são carregados

- **WHEN** `SimuladorService.GetPlacaresPorJogoAsync(simulacaoId)` é chamado
- **THEN** retorna `Dictionary<int, (int? GolsMandante, int? GolsVisitante)>` mapeando `JogoId` para o placar salvo; jogos sem placar registrado retornam `(null, null)`

#### Scenario: Placar de um jogo é salvo ou atualizado

- **WHEN** `SimuladorService.SalvarPlacarAsync(simulacaoId, jogoId, golsMandante, golsVisitante)` é chamado
- **THEN** se existir um `SimulacaoJogo` para `(simulacaoId, jogoId)`, seus campos são atualizados; caso contrário, um novo `SimulacaoJogo` é inserido

#### Scenario: Placar nulo é salvo corretamente

- **WHEN** `SimuladorService.SalvarPlacarAsync(simulacaoId, jogoId, null, null)` é chamado
- **THEN** o registro `SimulacaoJogo` correspondente é removido do banco (jogo volta ao estado "não informado")

#### Scenario: Grupo pode ser limpo

- **WHEN** `SimuladorService.LimparGrupoAsync(simulacaoId, letraGrupo)` é chamado
- **THEN** todos os registros `SimulacaoJogo` pertencentes a jogos do grupo indicado são removidos da simulação

#### Scenario: Toda a simulação pode ser reiniciada

- **WHEN** `SimuladorService.LimparTudoAsync(simulacaoId)` é chamado
- **THEN** todos os registros `SimulacaoJogo` da simulação são removidos

### Requirement: SimuladorService carrega dados estruturais dos grupos

O sistema SHALL fornecer, via `SimuladorService`, os dados de grupos, seleções e jogos da fase de grupos necessários para renderizar a página do simulador.

#### Scenario: Grupos e seleções são carregados em ordem

- **WHEN** `SimuladorService.GetGruposAsync()` é chamado
- **THEN** retorna `List<GrupoSimuladorDto>` com os 12 grupos ordenados por `Letra`, cada um contendo a lista de seleções com `Id`, `Nome`, `CodigoPais` e posição no ranking FIFA

#### Scenario: Jogos da fase de grupos são carregados por grupo

- **WHEN** `SimuladorService.GetJogosPorGrupoAsync(letraGrupo)` é chamado
- **THEN** retorna `List<SimuladorJogoDto>` com os jogos do grupo filtrados por `Fase == "Grupos"`, ordenados por `DataHora`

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

### Requirement: SimuladorService registrado no container de DI

O sistema SHALL registrar `SimuladorService` como serviço `Scoped` em `Program.cs`.

#### Scenario: SimuladorService é injetável em componentes Blazor

- **WHEN** `Simulador.razor` declara `@inject SimuladorService SimuladorService`
- **THEN** o container de DI resolve a dependência sem erro

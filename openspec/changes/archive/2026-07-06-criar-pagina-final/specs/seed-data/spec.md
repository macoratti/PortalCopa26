## ADDED Requirements

### Requirement: Seed dos jogos de Terceiro Lugar e Final
O `SeedData.InitializeAsync` SHALL executar `SeedJogosFinaisAsync` somente se não existirem jogos com `Fase == "Terceiro Lugar"` ou `Fase == "Final"`. O método SHALL inserir dois jogos referenciando as Semifinais de origem por `NumeroNaFase`.

| Fase | Estádio | Cidade | Data/Hora | Fonte da data/hora |
|---|---|---|---|---|
| Terceiro Lugar | Hard Rock Stadium | Miami | 18/07/2026 18:00 | `fontes/copa2026_jogo_terceiro_lugar.txt` |
| Final | MetLife Stadium | Nova York/New Jersey | 19/07/2026 16:00 | Requisito do projeto (calendário FIFA) |

Nota: O arquivo `fontes/copa2026_jogo_final.txt` não registra horário. O horário 16:00 é derivado do calendário oficial FIFA e explicitamente indicado nos requisitos do projeto. O estádio MetLife Stadium é inferido de `fontes/copa2026_fases.txt` + `fontes/copa2026_cidades_sede_estadios.txt`.

Ambos os jogos SHALL referenciar `JogoOrigemMandante = Semifinal NumeroNaFase=1` e `JogoOrigemVisitante = Semifinal NumeroNaFase=2`.

#### Scenario: Primeira execução — jogos inseridos
- **WHEN** o banco não contém jogos de Terceiro Lugar ou Final
- **THEN** os dois jogos são inseridos com `NumeroNaFase = 1`, estádios e datas corretos

#### Scenario: Execuções subsequentes — idempotente
- **WHEN** jogos de Terceiro Lugar e Final já existem
- **THEN** o bloco de seed é ignorado sem inserir duplicatas

#### Scenario: Semifinais ausentes — seed abortado com aviso
- **WHEN** a tabela `Jogos` não contém duas Semifinais ao executar `SeedJogosFinaisAsync`
- **THEN** o método registra um aviso no console e retorna sem inserir jogos

#### Scenario: Dados de estádio conforme fonte oficial
- **WHEN** o seed é executado
- **THEN** o Terceiro Lugar usa Hard Rock Stadium (Miami) e a Final usa MetLife Stadium (Nova York/New Jersey), conforme fontes oficiais do projeto

## ADDED Requirements

### Requirement: Seed popula o técnico de cada seleção a partir do arquivo de fontes
O sistema SHALL popular `Selecao.Tecnico` lendo `./fontes/copa2026_pais_tecnicos.txt` em tempo de execução, sem inventar valores para seleções ausentes do arquivo.

#### Scenario: Técnico atribuído a partir do arquivo de fontes
- **WHEN** o seed é executado e `copa2026_pais_tecnicos.txt` contém uma linha no formato `Pais|Tecnico` cujo `Pais` corresponde a uma seleção existente
- **THEN** o campo `Tecnico` dessa seleção é preenchido com o valor lido

#### Scenario: Seleção ausente do arquivo de técnicos permanece sem técnico
- **WHEN** o nome de uma seleção não aparece em `copa2026_pais_tecnicos.txt`
- **THEN** o campo `Tecnico` dessa seleção permanece `null`, e nenhum valor fictício é atribuído

#### Scenario: Seed de técnicos é idempotente
- **WHEN** a aplicação é reiniciada com seleções já existentes no banco
- **THEN** o seed de técnicos não duplica registros nem sobrescreve dados com valores inconsistentes, seguindo a mesma verificação de idempotência usada pelos demais blocos de seed

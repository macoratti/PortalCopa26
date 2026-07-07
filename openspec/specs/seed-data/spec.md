## Requirements

### Requirement: SeedData executado no startup da aplicação
O sistema SHALL executar o método de seed automaticamente durante o startup, inserindo dados apenas se o banco estiver vazio, garantindo idempotência.

#### Scenario: Seed executado na primeira inicialização
- **WHEN** a aplicação inicia com banco vazio
- **THEN** os dados iniciais são inseridos e a aplicação continua normalmente

#### Scenario: Seed não duplica dados em reinicializações
- **WHEN** a aplicação é reiniciada com dados já existentes
- **THEN** nenhum registro duplicado é inserido (verificação via `Any()` antes de cada bloco de seed)

### Requirement: Seed popula 32 seleções distribuídas em 8 grupos
O sistema SHALL inserir todas as 32 seleções classificadas para a Copa do Mundo 2026 com suas informações básicas e atribuição de grupo.

#### Scenario: 8 grupos criados com nomes corretos
- **WHEN** o seed é executado
- **THEN** existem exatamente 8 grupos: "Grupo A" até "Grupo H" no banco de dados

#### Scenario: 32 seleções criadas com dados básicos
- **WHEN** o seed é executado
- **THEN** existem 32 seleções, cada uma com `Nome`, `CodigoPais` (3 chars), `Confederacao` e `GrupoId` preenchidos

#### Scenario: Seleções incluem Brasil, Argentina e principais potências
- **WHEN** o banco é consultado após o seed
- **THEN** Brasil (BRA), Argentina (ARG), França (FRA), Alemanha (GER), Inglaterra (ENG) e Espanha (ESP) estão presentes

### Requirement: Seed popula jogos da fase de grupos
O sistema SHALL inserir os jogos da fase de grupos com data, estádio, cidade e as seleções participantes.

#### Scenario: Jogos da fase de grupos inseridos
- **WHEN** o seed é executado
- **THEN** existem 48 jogos da fase de grupos (6 jogos × 8 grupos) com `Fase = "Grupos"`, `DataHora`, `Estadio`, `Cidade` preenchidos e `GolsCasa`/`GolsFora` nulos

### Requirement: Seed do Ranking FIFA cobre todas as 48 seleções participantes
O `SeedData.SeedRankingFifa` SHALL conter entradas para todas as 48 seleções participantes da Copa do Mundo 2026, com posição e pontuação extraídas exclusivamente do arquivo `copa2026_ranking_fifa.txt`. Nenhum dado deve ser inventado ou omitido.

#### Scenario: Cobertura completa das 48 seleções
- **WHEN** o banco é inicializado via `SeedData.InitializeAsync`
- **THEN** a tabela `RankingFifa` contém exatamente 48 registros, um por seleção participante

#### Scenario: Dados fiéis ao arquivo oficial
- **WHEN** os dados de ranking são consultados
- **THEN** cada seleção apresenta posição e pontuação idênticas às listadas em `copa2026_ranking_fifa.txt`

#### Scenario: Seleções anteriormente ausentes do seed
- **WHEN** o banco é inicializado
- **THEN** seleções como Gana (GHA), Bósnia e Herzegovina (BIH), Nova Zelândia (NZL) e Curaçao (CUW) possuem registros de ranking com os valores corretos do arquivo oficial

#### Scenario: Sem dados inventados
- **WHEN** os dados de ranking são verificados
- **THEN** nenhum registro contém posição, pontuação ou seleção que não esteja no arquivo `copa2026_ranking_fifa.txt`

### Requirement: Seed popula elencos resumidos das principais seleções
O sistema SHALL inserir os jogadores de todas as seleções lendo diretamente o arquivo `./fontes/copa2026_selecoes_jogadores.txt` em tempo de execução, em vez de usar dados hardcoded no código, garantindo que qualquer correção feita no arquivo de fontes seja refletida na próxima recriação do banco.

#### Scenario: Jogadores inseridos a partir do arquivo de fontes
- **WHEN** o seed é executado com `Jogadores` vazio
- **THEN** o sistema lê `./fontes/copa2026_selecoes_jogadores.txt`, interpretando cada linha iniciada com `# ` como o nome da seleção dos jogadores seguintes e cada linha seguinte no formato `Nome|Idade|Posicao|GolsSelecao`, inserindo um `Jogador` por linha de jogador associado à `Selecao` correspondente

#### Scenario: Banco apagado e recriado reflete correções do arquivo de fontes
- **WHEN** o arquivo `copa2026.db` é apagado, o arquivo `./fontes/copa2026_selecoes_jogadores.txt` é alterado e a aplicação é reiniciada
- **THEN** a tabela `Jogadores` é repopulada com os valores atuais do arquivo, sem exigir alteração de código

#### Scenario: Posições cobertas no elenco
- **WHEN** os jogadores de qualquer seleção são listados
- **THEN** existem jogadores com posição "Goleiro", "Defensor", "Meio-campista" e "Atacante"

#### Scenario: Valores de gols pela seleção dentro de faixa plausível
- **WHEN** os jogadores são inseridos a partir do arquivo de fontes
- **THEN** nenhum jogador possui `GolsSelecao` maior que 200, refletindo os valores corrigidos no arquivo oficial

### Requirement: Caminho do arquivo de fontes resolvido sem hardcoding de caminho absoluto
O sistema SHALL localizar o arquivo `./fontes/copa2026_selecoes_jogadores.txt` subindo a árvore de diretórios a partir do diretório de execução, sem depender de um caminho absoluto ou de um número fixo de níveis `..`.

#### Scenario: Arquivo de fontes localizado a partir do diretório de execução
- **WHEN** a aplicação inicia a partir do diretório do projeto (`src/PortalCopa26/PortalCopa26`)
- **THEN** o sistema encontra a pasta `fontes` na raiz do repositório e carrega o arquivo `copa2026_selecoes_jogadores.txt` com sucesso

#### Scenario: Arquivo de fontes ausente
- **WHEN** nenhuma pasta `fontes` contendo o arquivo esperado é encontrada subindo a árvore de diretórios
- **THEN** o sistema lança um erro claro indicando o nome do arquivo procurado e o diretório de busca inicial, em vez de inserir dados vazios ou inventados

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

---

### Requirement: Seed dos dados iniciais do torneio — fases eliminatórias
O `SeedData.InitializeAsync` SHALL executar, além dos seeds existentes, dois novos métodos de seed protegidos por guardas para evitar duplicação:

- `SeedJogosSegundaFase(estadios, selecoes)` — insere os 16 jogos da Segunda Fase.
- `SeedJogosOitavasAsync(context, estadios)` — insere os 8 jogos das Oitavas referenciando os jogos da Segunda Fase por `NumeroNaFase`.

Os dois métodos SHALL ser executados somente se não existirem jogos com `Fase == "Segunda Fase"` e `Fase == "Oitavas"` respectivamente.

#### Scenario: Primeira execução — seed completo
- **WHEN** o banco está vazio e `InitializeAsync` é chamado
- **THEN** os 16 jogos da Segunda Fase e 8 das Oitavas são inseridos após a fase de grupos

#### Scenario: Execução posterior — seed não duplica
- **WHEN** jogos da Segunda Fase já existem no banco
- **THEN** `SeedJogosSegundaFase` é ignorado (guarda `Any(j => j.Fase == "Segunda Fase")`)

#### Scenario: Oitavas inseridas após Segunda Fase
- **WHEN** `SeedJogosSegundaFase` é executado com sucesso
- **THEN** `SeedJogosOitavasAsync` consulta os IDs dos jogos da Segunda Fase por `NumeroNaFase` e preenche `JogoOrigemMandanteId` e `JogoOrigemVisitanteId`

---

### Requirement: SeedJogosSegundaFase — dados exclusivos da fonte oficial
O método `SeedJogosSegundaFase` SHALL usar exclusivamente os dados do arquivo `fontes/copa2026_jogos_segunda_fase.txt`. Não SHALL inventar confrontos, datas, horários, cidades ou estádios.

Os 16 jogos SHALL incluir (NumeroNaFase | Mandante | Visitante | Cidade | Data):

| NumeroNaFase | Mandante | Visitante | Cidade | Data |
|---|---|---|---|---|
| 1 | Alemanha | Paraguai | Boston | 29/06 17:30 |
| 2 | França | Suécia | Nova York/New Jersey | 30/06 18:00 |
| 3 | África do Sul | Canadá | Los Angeles | 28/06 16:00 |
| 4 | Holanda | Marrocos | Monterrey | 29/06 22:00 |
| 5 | Portugal | Croácia | Toronto | 02/07 20:00 |
| 6 | Espanha | Áustria | Los Angeles | 02/07 16:00 |
| 7 | Estados Unidos | Bósnia e Herzegovina (`CodigoPais = "BIH"`) | San Francisco (Levi's Stadium) | 01/07 21:00 |
| 8 | Bélgica | Senegal | Seattle | 01/07 17:00 |
| 9 | Brasil | Japão | Houston | 29/06 14:00 |
| 10 | Costa do Marfim | Noruega | Dallas | 30/06 14:00 |
| 11 | México | Equador | Cidade do México | 30/06 22:00 |
| 12 | Inglaterra | RD Congo | Atlanta | 01/07 13:00 |
| 13 | Argentina | Cabo Verde | Miami | 03/07 19:00 |
| 14 | Austrália | Egito | Dallas | 03/07 15:00 |
| 15 | Suíça | Argélia | Vancouver | 03/07 00:00 |
| 16 | Colômbia | Gana | Kansas City | 03/07 22:30 |

#### Scenario: Seleções localizadas por CodigoPais
- **WHEN** o seed mapeia a seleção "Bósnia" (arquivo fonte)
- **THEN** a lookup usa `CodigoPais = "BIH"` retornando "Bósnia e Herzegovina"

---

### Requirement: SeedJogosOitavas — referências dinâmicas
O método `SeedJogosOitavasAsync` SHALL inserir 8 jogos com `Fase == "Oitavas"` usando exclusivamente os dados de `fontes/copa2026_jogos_oitavas.txt`. Os campos `SelecaoMandanteId` e `SelecaoVisitanteId` SHALL ser `null`. Os campos `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` SHALL referenciar os IDs dos jogos da Segunda Fase correspondentes.

| NumeroNaFase | JogoOrigemMandante (F2 N) | JogoOrigemVisitante (F2 N) | Cidade | Data |
|---|---|---|---|---|
| 1 | 1 | 2 | Filadélfia | 04/07 18:00 |
| 2 | 3 | 4 | Houston | 04/07 14:00 |
| 3 | 5 | 6 | Dallas | 06/07 16:00 |
| 4 | 7 | 8 | Seattle | 06/07 21:00 |
| 5 | 9 | 10 | Nova York/New Jersey | 05/07 17:00 |
| 6 | 11 | 12 | Cidade do México | 05/07 21:00 |
| 7 | 13 | 14 | Atlanta | 07/07 13:00 |
| 8 | 15 | 16 | Vancouver | 07/07 17:00 |

#### Scenario: Jogos de Oitavas sem seleções fixas
- **WHEN** o seed de Oitavas é executado
- **THEN** nenhum jogo de Oitava possui `SelecaoMandanteId` ou `SelecaoVisitanteId` preenchido

---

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

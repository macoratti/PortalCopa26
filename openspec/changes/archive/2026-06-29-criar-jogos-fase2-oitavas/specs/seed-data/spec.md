## MODIFIED Requirements

### Requirement: Seed dos dados iniciais do torneio
O `SeedData.InitializeAsync` SHALL executar, além dos seeds existentes, dois novos métodos de seed protegidos por guardas para evitar duplicação:

- `SeedJogosSegundaFase(context, estadios, selecoes)` — insere os 16 jogos da Segunda Fase.
- `SeedJogosOitavas(context)` — insere os 8 jogos das Oitavas referenciando os jogos da Segunda Fase por `NumeroNaFase`.

Os dois métodos SHALL ser executados somente se não existirem jogos com `Fase == "Segunda Fase"` e `Fase == "Oitavas"` respectivamente.

#### Scenario: Primeira execução — seed completo
- **WHEN** o banco está vazio e `InitializeAsync` é chamado
- **THEN** os 16 jogos da Segunda Fase e 8 das Oitavas são inseridos após a fase de grupos

#### Scenario: Execução posterior — seed não duplica
- **WHEN** jogos da Segunda Fase já existem no banco
- **THEN** `SeedJogosSegundaFase` é ignorado (guarda `Any(j => j.Fase == "Segunda Fase")`)

#### Scenario: Oitavas inseridas após Segunda Fase
- **WHEN** `SeedJogosSegundaFase` é executado com sucesso
- **THEN** `SeedJogosOitavas` consulta os IDs dos jogos da Segunda Fase por `NumeroNaFase` e preenche `JogoOrigemMandanteId` e `JogoOrigemVisitanteId`

---

### Requirement: SeedJogosSegundaFase — dados exclusivos da fonte oficial
O método `SeedJogosSegundaFase` SHALL usar exclusivamente os dados do arquivo `fontes/copa2026_jogos_segunda_fase.txt`. Não SHALL inventar confrontos, datas, horários, cidades ou estádios.

Os 16 jogos SHALL incluir:

| NumeroNaFase | Mandante | Visitante | Cidade | Data |
|---|---|---|---|---|
| 1 | Alemanha | Paraguai | Boston | 29/06 17:30 |
| 2 | França | Suécia | Nova York/New Jersey | 30/06 18:00 |
| 3 | África do Sul | Canadá | Los Angeles | 28/06 16:00 |
| 4 | Holanda | Marrocos | Monterrey | 29/06 22:00 |
| 5 | Portugal | Croácia | Toronto | 02/07 20:00 |
| 6 | Espanha | Áustria | Los Angeles | 02/07 16:00 |
| 7 | Estados Unidos | Bósnia e Herzegovina (`CodigoPais = "BIH"`) | Santa Clara → `EstadioSede.Cidade = "San Francisco"` (Levi's Stadium) | 01/07 21:00 |
| 8 | Bélgica | Senegal | Seattle | 01/07 17:00 |
| 9 | Brasil | Japão | Houston | 29/06 14:00 |
| 10 | Costa do Marfim | Noruega | Dallas | 30/06 14:00 |
| 11 | México | Equador | Cidade do México | 30/06 22:00 |
| 12 | Inglaterra | RD Congo | Atlanta | 01/07 13:00 |
| 13 | Argentina | Cabo Verde | Miami | 03/07 19:00 |
| 14 | Austrália | Egito | Dallas | 03/07 15:00 |
| 15 | Suíça | Argélia | Vancouver | 03/07 00:00 |
| 16 | Colômbia | Gana | Kansas City | 03/07 22:30 |

#### Scenario: Confrontos corretos
- **WHEN** o seed é executado
- **THEN** existem exatamente 16 jogos com `Fase == "Segunda Fase"` e os confrontos correspondem à tabela acima

#### Scenario: Estádios mapeados corretamente
- **WHEN** o seed é executado
- **THEN** cada jogo referencia o `EstadioSede` correspondente — a busca usa o `EstadioSede` existente no banco; "Santa Clara" no fonte mapeia para `Cidade = "San Francisco"` (Levi's Stadium); "Nova York/Nova Jersey" no fonte mapeia para `Cidade = "Nova York/New Jersey"` (MetLife Stadium)

#### Scenario: Seleções localizadas por CodigoPais
- **WHEN** o seed mapeia a seleção "Bósnia" (arquivo fonte)
- **THEN** a lookup usa `CodigoPais = "BIH"` retornando "Bósnia e Herzegovina" — nenhuma seleção é buscada por nome literal do arquivo fonte

---

### Requirement: SeedJogosOitavas — referências dinâmicas
O método `SeedJogosOitavas` SHALL inserir 8 jogos com `Fase == "Oitavas"` usando exclusivamente os dados de `fontes/copa2026_jogos_oitavas.txt`. Os campos `SelecaoMandanteId` e `SelecaoVisitanteId` SHALL ser `null`. Os campos `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` SHALL referenciar os IDs dos jogos da Segunda Fase correspondentes.

| NumeroNaFase | JogoOrigemMandante (Segundafase N) | JogoOrigemVisitante (Segundafase N) | Cidade | Data |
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

#### Scenario: Referências de origem corretas
- **WHEN** o seed de Oitavas é executado
- **THEN** cada jogo de Oitava possui `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` apontando para jogos da Segunda Fase com os `NumeroNaFase` corretos

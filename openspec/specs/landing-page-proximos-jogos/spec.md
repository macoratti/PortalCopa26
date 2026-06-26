## ADDED Requirements

### Requirement: Listagem dos próximos jogos agrupada por data
O componente `ProximosJogos.razor` SHALL exibir os jogos com `DataHora >= DateTime.Today`, ordenados por data/hora ascendente, agrupados pelos 2 primeiros dias distintos com jogos futuros, obtidos via `ILandingPageService`.

#### Scenario: Jogos agrupados pelos 2 primeiros dias
- **WHEN** existem jogos futuros no banco para mais de 2 datas distintas
- **THEN** exibe apenas os grupos dos 2 primeiros dias distintos, com cabeçalho de data formatado em português e badge com contagem de jogos do dia

#### Scenario: Card de jogo exibe informações completas
- **WHEN** um game-card é renderizado
- **THEN** exibe: bandeira da seleção mandante, nome da seleção mandante, "— : —" como placar (jogo futuro), bandeira da seleção visitante, nome da seleção visitante, horário, letra do grupo, nome do estádio e cidade

#### Scenario: Bandeiras carregadas da API FIFA via CodigoPais
- **WHEN** o card de jogo é renderizado
- **THEN** a URL da bandeira é construída como `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` usando o `CodigoPais` da entidade `Selecao`

#### Scenario: Sem jogos futuros disponíveis
- **WHEN** não há jogos com `DataHora >= DateTime.Today` no banco
- **THEN** o componente exibe uma mensagem "Nenhum jogo programado" sem lançar exceção

#### Scenario: Link "Ver todos" aponta para página de jogos
- **WHEN** o usuário clica em "Ver todos"
- **THEN** é navegado para `/jogos`

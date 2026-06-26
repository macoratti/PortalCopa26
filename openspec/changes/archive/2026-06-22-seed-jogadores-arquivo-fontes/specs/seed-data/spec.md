## MODIFIED Requirements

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

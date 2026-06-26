## Why

O portal ainda não possui a página de Jogos, que é uma das capacidades centrais da aplicação. Usuários precisam consultar as partidas da fase de grupos com filtros por grupo, visualização agrupada por data e detalhes do estádio e cidade.

## What Changes

- Criação da página **Jogos** (`Components/Pages/Jogos/Jogos.razor`) com rota `/jogos`
- Criação do componente **JogosFiltro** para seleção de grupo (Todos + Grupos A–L) com botão "Ver Grupos"
- Criação do componente **JogosDataHeader** para exibir o cabeçalho de cada data com badge de quantidade de jogos
- Criação do componente **JogoCard** para exibir cada partida (times, bandeiras, horário, grupo, estádio, cidade, status)
- Criação do **JogosService** para acesso aos dados de jogos via EF Core
- A lista de jogos é agrupada por data e ordenada por data+hora
- Filtro por grupo atualiza a lista reativamente sem navegação
- Bandeiras das seleções carregadas via API pública da FIFA

## Capabilities

### New Capabilities

- `jogos-lista`: Listagem, agrupamento por data, ordenação e filtro por grupo dos jogos da fase de grupos

### Modified Capabilities

<!-- Nenhuma capability existente tem requisitos alterados -->

## Impact

- Novos arquivos em `Components/Pages/Jogos/` e `Services/`
- Leitura das entidades `Jogo`, `Grupo`, `Selecao`, `Estadio` já populadas pelo Seed Data
- Nenhuma alteração em migrations ou modelos de domínio existentes
- Nenhuma dependência externa nova além das já presentes (Bootstrap 5, FIFA flag API)

## Why

O elenco de jogadores (incluindo gols pela seleção) estava hardcoded em `SeedData.cs`, gerado uma única vez a partir de `./fontes/copa2026_selecoes_jogadores.txt`. Quando o arquivo de fontes foi corrigido (valores de gols corrompidos como `Mahrez|11738` e `Messi|200120`), o banco `copa2026.db` precisou ser apagado e o seed continuou inserindo os valores antigos hardcoded, divergindo da fonte oficial. O seed de jogadores deve ler diretamente do arquivo de fontes para que qualquer correção nos dados oficiais seja refletida automaticamente na próxima vez que o banco for recriado, sem exigir regeneração de código C#.

## What Changes

- `SeedData.SeedJogadores` passa a ler `./fontes/copa2026_selecoes_jogadores.txt` linha a linha em vez de usar uma lista de jogadores hardcoded.
- Linhas iniciadas com `# ` são tratadas como cabeçalho de seleção (nome oficial em português) e mapeadas para o `CodigoPais` correspondente via dicionário fixo.
- Demais linhas no formato `Nome|Idade|Posicao|GolsSelecao` são convertidas em entidades `Jogador`, associadas à seleção do cabeçalho mais recente.
- Adicionado `ResolveFontesFilePath`, que localiza a pasta `fontes` subindo a árvore de diretórios a partir do diretório de execução (sem caminho absoluto hardcoded), lançando erro claro se o arquivo não for encontrado.
- Como consequência, ao apagar `copa2026.db` e reiniciar a aplicação, a tabela `Jogadores` é repopulada com os valores de gols já corrigidos do arquivo (ex.: Mahrez = 38, Messi = 20), sem nenhum valor de gols acima de 200.

## Capabilities

### New Capabilities
(nenhuma)

### Modified Capabilities
- `seed-data`: o requirement de seed de jogadores passa a exigir leitura a partir do arquivo `./fontes/copa2026_selecoes_jogadores.txt` como fonte de verdade, em vez de dados hardcoded no código.

## Impact

- Código: `src/PortalCopa26/PortalCopa26/Data/SeedData.cs` (método `SeedJogadores` reescrito, novo método `ResolveFontesFilePath`, novo dicionário `CodigoPorSelecaoArquivo`).
- Dados: `./fontes/copa2026_selecoes_jogadores.txt` torna-se dependência de runtime do seed (antes só era usado para gerar o código manualmente).
- Nenhuma migration ou mudança de schema é necessária.

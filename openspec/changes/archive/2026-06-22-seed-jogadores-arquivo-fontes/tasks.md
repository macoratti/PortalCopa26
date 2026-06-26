## 1. Correção do arquivo de fontes

- [x] 1.1 Corrigir `./fontes/copa2026_selecoes_jogadores.txt`: para valores de `GolsSelecao` maiores que 200, aplicar módulo 100 (ex.: `1208` → `8`, `11738` → `38`, `200120` → `20`)

## 2. Seed lendo do arquivo

- [x] 2.1 Adicionar `ResolveFontesFilePath` em `SeedData.cs`, que sobe a árvore de diretórios a partir de `Directory.GetCurrentDirectory()` procurando `fontes/<arquivo>`, lançando `FileNotFoundException` com mensagem clara se não encontrado
- [x] 2.2 Adicionar dicionário `CodigoPorSelecaoArquivo` mapeando o nome de seleção usado nos cabeçalhos (`# Nome`) do arquivo de fontes para o `CodigoPais` correspondente em `Selecao`
- [x] 2.3 Reescrever `SeedJogadores` para ler `./fontes/copa2026_selecoes_jogadores.txt` linha a linha, associando jogadores à seleção do cabeçalho mais recente, em vez de usar a lista hardcoded anterior
- [x] 2.4 Remover a lista hardcoded de jogadores antiga

## 3. Validação

- [x] 3.1 Apagar `copa2026.db`, rodar a aplicação e confirmar que `Jogadores` é repopulado (1238 registros, um por linha de jogador do arquivo)
- [x] 3.2 Confirmar que nenhum jogador possui `GolsSelecao > 200` após o seed
- [x] 3.3 Confirmar valores específicos corrigidos: `Mahrez = 38`, `Messi = 20`

## 4. Documentação

- [x] 4.1 Atualizar `openspec/specs/seed-data/spec.md` com os requirements desta change (MODIFIED: elenco lido do arquivo; ADDED: resolução do caminho do arquivo de fontes)

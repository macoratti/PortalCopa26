## Context

`SeedData.cs` populava `Jogadores` a partir de uma lista C# gerada manualmente a partir de `./fontes/copa2026_selecoes_jogadores.txt`. O arquivo de fontes é a fonte oficial (ver `CLAUDE.md`), mas o código não tinha vínculo em tempo de execução com ele — qualquer correção no `.txt` exigia regenerar manualmente o código C#. Isso já causou divergência real: valores de gols corrompidos no `.txt` (ex.: `Mahrez|11738`, `Messi|200120`) foram corrigidos no arquivo, mas o seed hardcoded continuaria inserindo os valores antigos após apagar o banco.

## Goals / Non-Goals

**Goals:**
- Seed de `Jogadores` lê os dados diretamente de `./fontes/copa2026_selecoes_jogadores.txt` em tempo de execução.
- Continuar idempotente: só popula se `Jogadores` estiver vazio (comportamento existente preservado).
- Resolver o caminho do arquivo sem hardcodar caminho absoluto e sem depender de um número fixo de `..` (a app pode ser executada a partir de diferentes diretórios de trabalho).

**Non-Goals:**
- Não migrar os demais seeds (Grupos, Seleções, Jogos, RankingFifa) para leitura de arquivo — fora do escopo desta change.
- Não copiar `./fontes` para o diretório de publicação/deploy — assume-se execução em ambiente de desenvolvimento com o repositório completo disponível.

## Decisions

- **Leitura linha a linha com cabeçalho `# Nome da Seleção`**: o arquivo já usa esse formato; cada bloco de jogadores pertence à seleção do cabeçalho mais recente. Evita reescrever o formato do arquivo de fontes (que é dado oficial, não deve ser inventado/alterado).
- **Dicionário fixo `nome do arquivo -> CodigoPais`**: os nomes de seleção no arquivo (ex.: "República Islâmica do Irã", "Tchéquia") não são idênticos ao `Selecao.Nome` usado no seed de seleções (ex.: "Irã", "República Tcheca"). Em vez de tentar normalizar nomes automaticamente (frágil e arriscado para um arquivo de dados oficiais), um dicionário explícito faz o mapeamento 1:1, com falha clara (`KeyNotFoundException`) se um cabeçalho novo aparecer sem mapeamento.
- **`ResolveFontesFilePath` sobe a árvore de diretórios a partir de `Directory.GetCurrentDirectory()`** procurando uma pasta `fontes` com o arquivo esperado, em vez de um caminho relativo fixo como `../../../fontes`. Isso é mais resiliente a partir de onde a app é iniciada (ex.: `dotnet run` na pasta do projeto vs. na raiz da solução), mantendo a regra do projeto de evitar caminhos absolutos hardcoded.

## Risks / Trade-offs

- [Arquivo de fontes ausente em ambiente de deploy] → `ResolveFontesFilePath` lança `FileNotFoundException` com mensagem clara em vez de falhar silenciosamente ou inserir dados vazios; aceitável pois fora do escopo desta change (ver Non-Goals) e consistente com "não inventar dados".
- [Nome de seleção no arquivo sem entrada no dicionário] → falha rápida com `KeyNotFoundException` no startup, sinalizando a necessidade de atualizar o dicionário; preferível a silenciosamente ignorar jogadores.
- [Seed não roda novamente em bancos já existentes] → comportamento já existente (guard `AnyAsync()`); para aplicar a correção é necessário apagar `copa2026.db`, o que já é o fluxo que motivou esta change.

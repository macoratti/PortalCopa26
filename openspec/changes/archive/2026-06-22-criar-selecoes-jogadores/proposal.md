## Why

O Portal ainda não permite consultar as 48 seleções da Copa 2026 nem seus elencos convocados. O protótipo `../prototipo/equipes.html` já define o layout e comportamento esperados (busca, filtro por grupo, modal com elenco); falta portar essa experiência para o Blazor Web App usando os dados oficiais já carregados no banco (`Selecao`, `Jogador`, `Grupo`, `RankingFifa`).

## What Changes

- Criar a página `Selecoes` (rota `/selecoes`, já referenciada no `NavMenu`) listando as 48 seleções em grid de cards com bandeira, nome, grupo e código FIFA.
- Adicionar busca por nome/código e filtro por grupo (A–L), replicando o comportamento do protótipo.
- Adicionar modal de detalhe da seleção exibindo bandeira, nome, grupo, técnico, posição no ranking FIFA e a lista dos jogadores convocados (nome, posição, idade, gols pela seleção).
- Criar `SelecaoService` para centralizar o acesso a dados (lista de seleções para o grid e detalhe de uma seleção com elenco), sem acesso a `AppDbContext` em componentes Razor.
- **Modificar a entidade `Selecao`**: adicionar a propriedade `Tecnico` (string, nullable) para suportar a exibição do nome do técnico no modal.
- **Modificar o seed de dados**: popular `Selecao.Tecnico` a partir de `./fontes/copa2026_pais_tecnicos.txt`, que agora cobre as 48 seleções (atualizado com técnicos pesquisados em fontes noticiosas de junho/2026, já que a versão original do arquivo cobria apenas 27). Seleções eventualmente ausentes do arquivo (ex: edições futuras) permanecem com `Tecnico = null`, e a UI exibe um texto neutro ("Técnico não informado") em vez de inventar um nome, conforme as diretrizes do projeto.
- Adicionar estilos CSS (grid de cards, modal, badges de posição, busca) ao `app.css`, portando as classes equivalentes do `site.css` do protótipo.

## Capabilities

### New Capabilities
- `selecoes-pagina`: página `/selecoes` com grid de seleções, busca, filtro por grupo, `SelecaoService` e modal de elenco/detalhe da seleção.

### Modified Capabilities
- `domain-entities`: a entidade `Selecao` passa a possuir a propriedade `Tecnico` (string?, nullable).
- `seed-data`: o seed passa a popular `Selecao.Tecnico` a partir de `./fontes/copa2026_pais_tecnicos.txt`, mantendo idempotência e sem inventar técnicos para seleções ausentes do arquivo.

## Impact

- `Models/Selecao.cs` (novo campo `Tecnico`)
- `Data/AppDbContext.cs` (mapeamento do novo campo)
- `Data/SeedData.cs` (leitura de `copa2026_pais_tecnicos.txt` e atribuição de `Tecnico`)
- `Data/Migrations/` (nova migration para o campo `Tecnico`, para manter o histórico do EF Core consistente; ver `design.md` Decision #4 sobre o uso atual de `EnsureCreatedAsync`)
- Novos arquivos em `Components/Pages/Selecoes/` (página + componentes) e `Services/SelecaoService.cs`
- `wwwroot/app.css` (novas classes visuais)
- Nenhuma migração de dados externa; usa exclusivamente `./fontes`

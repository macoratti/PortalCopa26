## Context

O banco já contém `Grupo`, `Selecao`, `Jogador`, `RankingFifa` totalmente populados pelo `SeedData` (48 seleções, 12 grupos, elenco por seleção lido de `./fontes/copa2026_selecoes_jogadores.txt`). A maioria das seleções tem 26 jogadores, mas o arquivo de fontes tem 4 exceções com elenco menor (Brasil: 23, Escócia: 22, Estados Unidos: 24, e mais uma seleção: 25) — confirmado durante a implementação; a UI deve exibir o elenco exatamente como vier do arquivo, sem completar com dados fictícios. Falta apenas: (1) o nome do técnico em `Selecao`, e (2) a camada de apresentação (página, componentes, serviço).

O protótipo `../prototipo/equipes.html` (relativo à raiz do repositório `prd`, ou seja `D:\copa2026\prototipo\equipes.html`) + `css/site.css` + `js/site.js` definem o comportamento de referência: grid de cards, busca client-side, filtro por grupo, e modal com tabela de elenco. O `NavMenu.razor` já possui um link "Seleções" para `/selecoes`, então essa é a rota e o rótulo esperados (não `/equipes` / "Equipes").

O arquivo `./fontes/copa2026_pais_tecnicos.txt` originalmente listava 27 das 48 seleções (grupos A–G, exceto Nova Zelândia). Foi atualizado nesta change com as 21 seleções restantes (técnicos confirmados em junho/2026), cobrindo agora as 48 seleções. O seed e a UI continuam preparados para o caso de uma seleção ficar sem técnico no arquivo (`Tecnico = null` → "Técnico não informado"), como salvaguarda para futuras atualizações do arquivo.

## Goals / Non-Goals

**Goals:**
- Página `/selecoes` com grid de 48 seleções, busca e filtro por grupo, visualmente equivalente ao protótipo.
- Modal de detalhe com bandeira, nome, grupo, técnico (quando disponível), ranking FIFA e elenco completo conforme a fonte (nome, posição, idade, gols pela seleção; tipicamente 26 jogadores, com 4 exceções de tamanho menor no arquivo).
- `SelecaoService` como único ponto de acesso a `AppDbContext` para esta capacidade.
- Adicionar `Selecao.Tecnico` e popular via seed a partir de `./fontes/copa2026_pais_tecnicos.txt` (agora cobrindo as 48 seleções), sem inventar dados caso alguma seleção fique ausente do arquivo no futuro.

**Non-Goals:**
- Não adicionar campo "Copas"/participações em copas ao `Jogador` (não pedido no escopo e não existe no model atual nem na fonte de jogadores).
- Não criar tela de edição/cadastro de seleções ou jogadores (somente leitura).
- Não buscar bandeiras/técnicos de APIs externas em tempo de execução.

## Decisions

### 1. Estrutura de pastas segue o padrão já existente do projeto e o nome literal definido no CLAUDE.md, não a sugestão do pedido original
O pedido sugere `Components/Times/{CartaoTime,FiltroTime,ModalTime,TabelaElencoTime}.razor`. O `CLAUDE.md` (seção "Estrutura base") já define explicitamente `Components/Pages/Selecoes` como pasta desta capacidade, e o projeto estabeleceu o padrão "uma pasta por capacidade dentro de `Components/Pages/<Capacidade>`" (ver `Components/Pages/Grupos/`, `Components/Pages/Jogos/`). Os componentes ficam em `Components/Pages/Selecoes/`, com nomenclatura alinhada à entidade `Selecao` e ao padrão observado em `Jogos/` (página com prefixo plural da capacidade, card no singular):
- `Selecoes.razor` (página, rota `/selecoes`)
- `SelecaoCard.razor` (card da seleção no grid, análogo a `JogoCard.razor`)
- `SelecoesFiltro.razor` (busca + filtro de grupo, análogo a `JogosFiltro.razor`)
- `SelecaoModal.razor` (modal de detalhe)
- `SelecaoElencoTabela.razor` (tabela de jogadores dentro do modal)

Rejeitada a localização em `Components/Times` (fora do padrão `Pages/<Capacidade>` e do nome definido no CLAUDE.md) e também o nome de pasta `Equipes/` considerado em uma versão anterior deste design (divergia do CLAUDE.md sem justificativa). O título "Equipes" sugerido no pedido original não é usado como rótulo de UI: o `NavMenu.razor` já existente usa o link "Seleções" para `/selecoes`, então o cabeçalho da página também usa "Seleções" para manter consistência.

### 2. Filtro e busca no servidor via `SelecaoService`, não client-side em JS
O protótipo faz busca/filtro em JavaScript sobre um array já carregado. Como o projeto usa Blazor Server (`@rendermode InteractiveServer`, ver `Grupos.razor`), busca e filtro serão reexecutados via chamadas a `SelecaoService` (parâmetros de busca/grupo), mantendo o padrão "sem lógica de domínio na página" já usado em `GruposService`/`JogosService`. Para 48 registros isso é trivial em performance.

### 3. Bandeiras via API pública da FIFA, não via `Selecao.FlagUrl`
`JogoCard.razor` já usa `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` diretamente, ignorando o campo `Selecao.FlagUrl` (que guarda URLs do flagcdn.com do seed antigo). Para consistência visual e de padrão com a página Jogos já existente, `SelecaoCard`/`SelecaoModal` usam o mesmo padrão de URL da API da FIFA a partir de `CodigoPais`, em vez de `FlagUrl`. `FlagUrl` permanece no model sem mudanças (fora de escopo remover).

### 4. Novo campo `Selecao.Tecnico` (string?, nullable) + nova migration documental
Adicionado como propriedade simples (sem nova entidade), pois é 1:1 com a seleção e não tem necessidade de histórico. Mapeado como `HasMaxLength(100)` opcional no `AppDbContext`.

Estado real do projeto: já existe uma migration (`Data/Migrations/20260607131011_InitialCreate.cs`), mas `SeedData.InitializeAsync` chama `context.Database.EnsureCreatedAsync()`, não `MigrateAsync()`. `EnsureCreatedAsync` cria o schema diretamente a partir do modelo atual e ignora a pasta `Migrations/` e a tabela de histórico.

Durante a implementação, ao inspecionar `InitialCreate.cs` para gerar a migration `AddTecnicoToSelecao`, foi constatado que a migration existente **já está dessincronizada do modelo atual** (referencia colunas que não existem mais, ex: `UrlBandeira` em vez de `FlagUrl`, `SelecaoCasaId`/`SelecaoForaId` em vez de `SelecaoMandanteId`/`SelecaoVisitanteId`, `Gols` em vez de `GolsSelecao`, `ParticipacoesCopas` que não existe no model, `GolsCasa`/`GolsFora` em vez de `GolsMandante`/`GolsVisitante`) — dívida técnica pré-existente, não causada por esta change, que explica por que o projeto depende de `EnsureCreatedAsync` em vez de `MigrateAsync`. Adicionalmente, o `dotnet ef` neste ambiente de desenvolvimento falhou com `MissingMethodException` (incompatibilidade entre o SDK preview do .NET 11 instalado e os pacotes EF Core 10.0.8 do projeto), mesmo após atualizar a ferramenta e fixar o SDK via `global.json` temporário.

Decisão (confirmada com o usuário): **não gerar a migration `AddTecnicoToSelecao`** nesta change — ela não seria aplicada em runtime de qualquer forma (`EnsureCreatedAsync` ignora o histórico de migrations) e a baseline já está incorreta, então gerar uma nova migration sobre ela não traria valor real, só uma falsa aparência de histórico consistente. A alteração de schema passa a vigorar em desenvolvimento apagando o `copa2026.db` local: na próxima inicialização, `EnsureCreatedAsync` recria o banco já com a coluna `Tecnico`, a partir do `Selecao.cs` atualizado. Corrigir a dessincronização da migration `InitialCreate` fica fora do escopo desta change (tech debt pré-existente).

### 5. Seed de técnicos reaproveita o dicionário `CodigoPorSelecaoArquivo` existente, com uma única entrada adicional
`SeedData` já mantém o dicionário `CodigoPorSelecaoArquivo` (grafia de país → `CodigoPais`), usado para o seed de jogadores a partir de `copa2026_selecoes_jogadores.txt`. Conferidas as agora 48 linhas de `copa2026_pais_tecnicos.txt` (após a atualização desta change, ver Context) contra esse dicionário: **47 das 48 grafias já são chaves existentes** (`Tchéquia`, `Côte d'Ivoire`, `República Islâmica do Irã` e `República Democrática do Congo` incluídos — já mapeados para `CZE`, `CIV`, `IRN` e `COD` respectivamente, esta última usada em vez de "RD Congo" para casar com a chave do dicionário). A única grafia ausente é `"Países Baixos"` (o dicionário só tem `"Holanda"` → `NED`).

Decisão: reaproveitar diretamente `CodigoPorSelecaoArquivo` para resolver `Pais → CodigoPais` no seed de técnicos (sem criar um segundo dicionário dedicado), adicionando a entrada `["Países Baixos"] = "NED"` a esse mesmo dicionário. Isso evita duplicar ~47 mapeamentos idênticos e mantém uma única fonte de verdade para grafia-de-país → código FIFA.

### 6. Posição do jogador → classe CSS via mapa fixo
`Jogador.Posicao` é salvo em português (`Goleiro`, `Defensor`, `Meio-campista`, `Atacante`), enquanto o protótipo usa siglas (`GK`/`DF`/`MF`/`AT`) para escolher a classe CSS `pos-gk|df|mf|at`. O componente `SelecaoElencoTabela` mapeia diretamente os valores em português para essas classes (sem reintroduzir siglas).

### 7. Classes CSS do modal prefixadas com `selecao-` para evitar colisão com o Bootstrap
Durante a implementação, constatou-se que os nomes `.modal` e `.modal-body` portados do protótipo colidem com classes do próprio componente Modal nativo do Bootstrap (`bootstrap.min.css`, já carregado pelo projeto), que define `.modal { display: none; ... }`. Como nenhuma regra própria sobrescrevia `display`, o modal ficava com `display:none` herdado do Bootstrap mesmo com a classe `.open` aplicada no overlay (overlay visível, conteúdo interno invisível) — encontrado ao testar a abertura/fechamento do modal com Playwright. Corrigido renomeando as classes customizadas para `.selecao-modal-overlay`, `.selecao-modal`, `.selecao-modal-head`, `.selecao-modal-body` e `.selecao-modal-close` (sem alterar a lógica de abertura/fechamento).

### 8. Elenco de tamanho variável (não sempre 26)
Ao testar o modal, constatou-se que `copa2026_selecoes_jogadores.txt` não tem 26 jogadores para todas as 48 seleções: Brasil tem 23, Escócia 22, Estados Unidos 24, e mais uma seleção 25 (as demais 44 têm 26). `SelecaoElencoTabela` exibe o elenco exatamente como vier do arquivo (sem padding ou truncamento), em conformidade com a regra do CLAUDE.md de não inventar dados — o texto de proposal/design/specs que mencionava "26 jogadores" foi ajustado para refletir essa variação real da fonte oficial.

## Risks / Trade-offs

- [Risco] Como o app usa `EnsureCreatedAsync` (não `MigrateAsync`), a migration `AddTecnicoToSelecao` gerada nesta change não altera, por si só, um `copa2026.db` já existente → Mitigação: apagar o arquivo `copa2026.db` local em desenvolvimento para que `EnsureCreatedAsync` recrie o schema com o novo campo a partir do modelo atualizado; a migration permanece no histórico para uso futuro com `MigrateAsync` (ex: produção).
- [Risco] Caso o arquivo `copa2026_pais_tecnicos.txt` fique incompleto em uma atualização futura, a ausência de técnico poderia ser percebida como "dado faltando por bug" → Mitigação: texto explícito "Técnico não informado" no modal, documentado como comportamento esperado nas specs (não se aplica à cobertura atual, que já é de 48/48).
- [Trade-off] Buscar/filtrar via round-trip ao servidor (Blazor Server) em vez de JS client-side é menos "instantâneo" que o protótipo, mas evita duplicar lógica de domínio em JS e mantém o padrão arquitetural do projeto.

## Migration Plan

1. Adicionar `Tecnico` em `Models/Selecao.cs` e mapeamento em `AppDbContext`.
2. Gerar migration EF Core (`dotnet ef migrations add AddTecnicoToSelecao`) — mantém o histórico consistente; não é aplicada em runtime enquanto `SeedData` usar `EnsureCreatedAsync`.
3. Atualizar `SeedData` para popular `Tecnico` a partir de `copa2026_pais_tecnicos.txt`, adicionando `["Países Baixos"] = "NED"` a `CodigoPorSelecaoArquivo`.
4. Em ambiente de desenvolvimento, apagar `copa2026.db` (se existir) para que `EnsureCreatedAsync` recrie o schema com o novo campo.
5. Implementar `SelecaoService`, página e componentes.
6. Adicionar estilos ao `app.css`.

Sem necessidade de rollback além de reverter a migration, já que não há dados de produção em jogo.

## Open Questions

Nenhuma pendente — decisões acima cobrem as ambiguidades identificadas (estrutura de pastas, origem da bandeira, técnico ausente, mapeamento de posição).

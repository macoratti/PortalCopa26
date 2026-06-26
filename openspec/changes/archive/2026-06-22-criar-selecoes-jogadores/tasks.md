## 1. Modelo de dados

- [x] 1.1 Adicionar propriedade `Tecnico` (string?, nullable) em `Models/Selecao.cs`
- [x] 1.2 Mapear `Tecnico` em `AppDbContext.OnModelCreating` (`HasMaxLength(100)`, opcional)
- [x] 1.3 ~~Gerar migration EF Core~~ — pulada por decisão do usuário: `dotnet ef` falhou no ambiente (incompatibilidade SDK 11 preview/EF Core 10.0.8) e a migration `InitialCreate` existente já está dessincronizada do modelo atual (tech debt pré-existente); ver design.md Decision #4
- [x] 1.4 Em desenvolvimento, apagar `copa2026.db` local (se existir) para que `EnsureCreatedAsync` recrie o schema com o novo campo na próxima inicialização

## 2. Seed de técnicos

- [x] 2.1 Adicionar a entrada `["Países Baixos"] = "NED"` ao dicionário `CodigoPorSelecaoArquivo` já existente em `SeedData` e reaproveitá-lo para resolver `Pais → CodigoPais` no seed de técnicos (as outras 47 grafias de `copa2026_pais_tecnicos.txt`, incluindo `Tchéquia`, `Côte d'Ivoire`, `República Islâmica do Irã` e `República Democrática do Congo`, já são chaves existentes nesse dicionário; `copa2026_pais_tecnicos.txt` foi atualizado nesta change para cobrir as 48 seleções)
- [x] 2.2 Implementar leitura de `./fontes/copa2026_pais_tecnicos.txt` (`Pais|Tecnico`) em `SeedData`, atribuindo `Tecnico` à seleção correspondente
- [x] 2.3 Garantir que seleções ausentes do arquivo permaneçam com `Tecnico = null` (sem inventar dados)
- [x] 2.4 Garantir idempotência (não repopular se já houver técnicos atribuídos)

## 3. SelecaoService

- [x] 3.1 Criar `Services/SelecaoService.cs`
- [x] 3.2 Implementar `GetSelecoesAsync(string? busca, string? letraGrupo)` retornando DTO com `Id`, `Nome`, `CodigoPais`, `Letra` do grupo
- [x] 3.3 Implementar `GetDetalheAsync(int selecaoId)` retornando DTO com `Nome`, `CodigoPais`, `Letra`, `Tecnico`, posição no ranking FIFA e lista de jogadores (`Nome`, `Posicao`, `Idade`, `GolsSelecao`)
- [x] 3.4 Criar DTOs necessários (`SelecaoListaDto`, `SelecaoDetalheDto`, `JogadorDto`) em `Models/` (seguindo a convenção real do projeto — `JogoDto`/`SimuladorDtos` também ficam em `Models/`, não em `Services/`)

## 4. Página e componentes

- [x] 4.1 Criar `Components/Pages/Selecoes/Selecoes.razor` na rota `/selecoes`, com cabeçalho "Seleções" / "48 seleções participantes da Copa do Mundo FIFA 2026"
- [x] 4.2 Criar `SelecoesFiltro.razor` com campo de busca e botões de filtro de grupo ("Todos", "Grp A" .. "Grp L")
- [x] 4.3 Criar `SelecaoCard.razor` exibindo bandeira (API FIFA via `CodigoPais`), nome, "Grupo {Letra}" e badge do código FIFA; clique abre o modal
- [x] 4.4 Criar `SelecaoModal.razor` com cabeçalho (bandeira, nome, grupo, técnico ou "Técnico não informado", posição no ranking FIFA ou "Ranking não disponível") e fechamento por botão/clique fora/Escape (Escape via `@onkeydown` + `autofocus` no overlay, clique fora via `@onclick` no overlay + `@onclick:stopPropagation` no modal interno — sem JSInterop)
- [x] 4.5 Criar `SelecaoElencoTabela.razor` exibindo os jogadores convocados (nome, posição com badge `pos-gk|df|mf|at`, idade, gols pela seleção)
- [x] 4.6 Ligar busca e filtro de grupo da página a `SelecaoService.GetSelecoesAsync`, atualizando o grid sem recarregar a página
- [x] 4.7 Exibir mensagem "Nenhuma seleção encontrada." quando a busca/filtro não retornar resultados

## 5. Estilos

- [x] 5.1 Portar para `wwwroot/app.css` as classes do protótipo necessárias e ainda ausentes: `.team-grid`, `.team-card` (+ hover/img/name/sub), `.search-bar`, `.pos`/`.pos-gk`/`.pos-df`/`.pos-mf`/`.pos-at`. O modal (`.modal-overlay`/`.modal`/`.modal-head`/`.modal-body`/`.modal-close` no protótipo) foi portado com as classes **prefixadas** `.selecao-modal-overlay`/`.selecao-modal`/`.selecao-modal-head`/`.selecao-modal-body`/`.selecao-modal-close` — `.modal`/`.modal-body` colidiam com classes do Modal nativo do Bootstrap já carregado (`display:none` herdado, modal invisível; achado e corrigido durante a verificação, ver design.md Decision #7). Os estilos de tabela (`table`, `th.c`/`td.c`, `.text-gold`, `.fw-7`) do protótipo **não** foram portados: `SelecaoElencoTabela.razor` usa as classes Bootstrap já adotadas pelo projeto (`table table-sm table-hover`, `text-center`, `fw-bold`), seguindo o padrão real de `GruposClassificacaoTabela.razor` e a diretriz do CLAUDE.md de priorizar Bootstrap sobre CSS customizado
- [x] 5.2 Conferir reaproveitamento das classes já existentes (`.toolbar`, `.filter-btn`, `.flag-md`, `.badge-group`) sem duplicar regras — `.toolbar`/`.filter-btn`/`.badge-group` reaproveitados; `.flag-md` não usado (bandeiras dimensionadas via seletores `.team-card img`/`.modal-head img`, como no protótipo)

## 6. Verificação

- [x] 6.1 Build do projeto sem erros (`dotnet build`)
- [x] 6.2 Rodar a aplicação e confirmar: 48 cards exibidos, filtro por cada grupo A–L funcionando, busca por nome e por código FIFA funcionando — verificado via Playwright (headless): 48 cards no carregamento inicial, filtro "Grp C" retorna exatamente Brasil/Escócia/Haiti/Marrocos, busca "bra" retorna só Brasil
- [x] 6.3 Abrir o modal de pelo menos uma seleção e confirmar que o nome do técnico é exibido corretamente (ex: Brasil → Carlo Ancelotti); se alguma seleção ficar sem técnico no arquivo de fontes, confirmar texto "Técnico não informado" nesse caso — confirmado para Brasil ("Técnico: Carlo Ancelotti · Ranking FIFA #6"); fechamento testado pelo botão **e** por clique fora, ambos funcionando
- [x] 6.4 Confirmar exibição dos jogadores no elenco com posição, idade e gols corretos — Brasil exibiu 23 linhas (não 26: o arquivo de fontes tem elenco menor para Brasil/Escócia/Estados Unidos/+1, ver design.md Decision #8), badges de posição com cores corretas (DEFENSOR azul, MEIO-CAMPISTA verde, ATACANTE vermelho, GOLEIRO dourado)
- [x] 6.5 Confirmar visualmente que o layout aproxima-se do protótipo `../prototipo/equipes.html` (`D:\copa2026\prototipo\equipes.html`, fora do repositório `prd`) — confirmado via screenshot (grid de cards, busca, filtros e modal visualmente equivalentes ao protótipo)

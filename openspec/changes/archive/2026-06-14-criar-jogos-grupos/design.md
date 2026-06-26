## Context

A aplicação já possui os modelos de domínio (`Jogo`, `Grupo`, `Selecao`, `Estadio`), migrações e Seed Data funcionais. Falta a camada de apresentação para a página de Jogos. O protótipo HTML em `../prototipo/jogos.html` define o layout visual de referência: filtros de grupo no topo, lista de jogos agrupada por data com cards individuais por partida.

## Goals / Non-Goals

**Goals:**
- Criar a página `/jogos` com listagem e filtro por grupo dos jogos da fase de grupos
- Componentes Blazor reutilizáveis: `JogosFiltro`, `JogosDataHeader`, `JogoCard`
- Filtro reativo por grupo sem recarregar a página
- Agrupamento por data e ordenação por data+hora
- Acesso a dados exclusivamente via `JogosService`

**Non-Goals:**
- Jogos de fases eliminatórias (apenas fase de grupos nesta versão)
- Edição ou entrada de resultados (pertence ao Simulador)
- Paginação (72 jogos é volume gerenciável em uma única lista)
- Busca textual

## Decisions

### D1: Filtro reativo via parâmetro de estado em Jogos.razor
O filtro de grupo é mantido como `string grupoSelecionado` no componente pai `Jogos.razor`. Quando `JogosFiltro` emite `EventCallback<string> OnGrupoChanged`, o pai aplica o filtro na lista já carregada em memória.

**Alternativa considerada**: Refazer a query ao banco a cada filtro.
**Decisão**: Filtro em memória — 72 jogos cabem confortavelmente; evita round-trip desnecessário ao banco.

### D2: JogosService retorna lista completa e ordenada
`JogosService.GetJogosAsync()` retorna `List<JogoDto>` com todos os joins resolvidos (Grupo, SelecaoCasa, SelecaoFora). A ordenação por `DataHora` ocorre na query EF (`OrderBy`). Agrupamento por data ocorre no componente Blazor via LINQ (`GroupBy(j => j.DataHora.Date)`).

**Alternativa considerada**: Retornar `IQueryable` e filtrar na view.
**Decisão**: DTO hidratado — isola lógica de acesso, facilita testes futuros, segue a diretriz de não acessar DbContext em componentes.

### D3: DTO em vez de entidade diretamente
`JogoDto` expõe apenas os campos necessários à view, seguindo o mesmo padrão de nomenclatura de `JogoResumoDto` existente (`Mandante`/`Visitante`): `Id`, `DataHora`, `NomeGrupo`, `LetraGrupo`, `NomeMandante`, `CodigoPaisMandante`, `NomeVisitante`, `CodigoPaisVisitante`, `Estadio`, `Cidade`, `GolsMandante` (int?), `GolsVisitante` (int?).

**Motivo**: Evita exposição de navegação circular e lazy-loading em componentes Razor. Manter `Mandante`/`Visitante` alinha com o padrão já estabelecido em `LandingPageDtos.cs`.

### D4: Bandeiras construídas no componente a partir do `CodigoPais`
`JogoCard` monta a URL da bandeira como `https://api.fifa.com/api/v3/picture/flags-sq-4/{CodigoPais}` usando os campos `CodigoPaisMandante` e `CodigoPaisVisitante` do `JogoDto`, com `onerror` para suprimir imagem quebrada.

**Alternativa considerada**: Usar `Selecao.FlagUrl` já populado no Seed Data (aponta para `flagcdn.com`).
**Decisão**: Construir via `CodigoPais` + API FIFA, alinhado ao protótipo e ao CLAUDE.md. O `JogoDto` não precisa carregar `FlagUrl` da entidade; basta o `CodigoPais` já incluído.

### D5: Rota `/jogos` com NavLink no menu de navegação
A página é registrada em `/jogos` e o link é adicionado ao componente de navegação existente (`NavMenu`).

## Risks / Trade-offs

- **[API externa de bandeiras indisponível]** → Imagem ocultada com `onerror`, degradação graciosa; nenhum fallback de texto necessário pois o nome da seleção já aparece no card.
- **[72 jogos em memória]** → Volume pequeno, sem impacto de performance mensurável no filtro em memória.
- **[Seed Data incompleto]** → Se o Seed Data não populou `Jogo`, a lista aparece vazia; nenhum tratamento especial além de mensagem "Nenhum jogo encontrado".

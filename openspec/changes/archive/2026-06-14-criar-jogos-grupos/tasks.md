## 1. DTO e Serviço

- [x] 1.1 Criar `JogoDto` em `Models/` com campos: `Id`, `DataHora`, `NomeGrupo`, `LetraGrupo`, `NomeMandante`, `CodigoPaisMandante`, `NomeVisitante`, `CodigoPaisVisitante`, `Estadio`, `Cidade`, `GolsMandante` (int?), `GolsVisitante` (int?)
- [x] 1.2 Criar `Services/JogosService.cs` com método `GetJogosAsync()` que retorna `List<JogoDto>` usando EF Core com joins em `Grupo`, `SelecaoMandante` e `SelecaoVisitante`, filtro `Fase == "Grupos"` e `OrderBy(j => j.DataHora)`
- [x] 1.3 Registrar `JogosService` no contêiner de injeção de dependência em `Program.cs`

## 2. Componentes Blazor

- [x] 2.1 Criar `Components/Pages/Jogos/JogosFiltro.razor` com botões "Todos" + "Grupo A" a "Grupo L", estado ativo por CSS class `active`, `EventCallback<string> OnGrupoChanged` e botão "Ver Grupos" com `href="/grupos"`
- [x] 2.2 Criar `Components/Pages/Jogos/JogosDataHeader.razor` com parâmetros `DateTime Data` e `int TotalJogos`, exibindo data formatada em pt-BR (formato longo) e badge com contagem de jogos
- [x] 2.3 Criar `Components/Pages/Jogos/JogoCard.razor` com parâmetro `JogoDto Jogo`, exibindo bandeiras via `FlagUrl` da API pública da FIFA (campo `CodigoPaisMandante`/`CodigoPaisVisitante` para construir `https://api.fifa.com/api/v3/picture/flags-sq-4/{codigo}`), nomes de seleções, placar `GolsMandante : GolsVisitante` ou "— : —" quando `GolsMandante` e `GolsVisitante` são `null`, badge de status (Agendado/Encerrado), horário, badge "Grp {LetraGrupo}", estádio e cidade
- [x] 2.4 Criar `Components/Pages/Jogos/Jogos.razor` com rota `@page "/jogos"`, injeção de `JogosService`, carregamento em `OnInitializedAsync`, estado `grupoSelecionado`, filtro em memória com LINQ sobre `LetraGrupo`, agrupamento por `.Date` e renderização de `JogosFiltro`, `JogosDataHeader` e `JogoCard`

## 3. Navegação e Layout

- [x] 3.1 Link "Jogos" para `/jogos` já presente no `NavMenu.razor` — nenhuma ação necessária

## 4. Estado vazio

- [x] 4.1 Exibir mensagem "Nenhum jogo encontrado para este grupo." quando a lista filtrada estiver vazia

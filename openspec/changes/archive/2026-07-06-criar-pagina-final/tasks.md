## 1. Serviço — Resolução de Perdedores e Novo Método de Persistência

- [x] 1.1 Adicionar método público `ResolverPerdedor(Jogo jogoOrigem)` ao `FaseEliminatoriaService`: resolve mandante/visitante do jogo de origem (`SelecaoMandante ?? JogoOrigemMandante?.Vencedor`), compara com `VencedorId` e retorna o outro; retorna `null` se `VencedorId` for null
- [x] 1.2 Adicionar método público `ResolverParticipantesTerceiroLugar(Jogo jogoTerceiro)` que chama `ResolverPerdedor` nos dois jogos de origem (`JogoOrigemMandante` e `JogoOrigemVisitante`) e retorna `(Selecao? Mandante, Selecao? Visitante)`
- [x] 1.3 Extrair lógica de cálculo de vencedor de `CalcularVencedor` para método privado `CalcularVencedorComParticipantes(Jogo jogo, Selecao? mandante, Selecao? visitante)` que opera com participantes explícitos
- [x] 1.4 Adicionar método público `SalvarResultadoTerceiroLugarAsync(int jogoId, int? mandanteId, int? visitanteId, int? golsMandante, int? golsVisitante, int? golsMandanteProrrogacao, int? golsVisitanteProrrogacao, int? golsMandantePenaltis, int? golsVisitantePenaltis)`: aplica as mesmas validações de `SalvarResultadoAsync`, carrega o jogo, carrega as seleções por `mandanteId`/`visitanteId` e usa `CalcularVencedorComParticipantes` para determinar o `VencedorId` correto. NÃO alterar `SalvarResultadoAsync`.

## 2. Serviço — GetJogosFinaisAsync

- [x] 2.1 Adicionar método público `GetJogosFinaisAsync()` que retorna `(JogoEliminatorioDto? TerceiroLugar, JogoEliminatorioDto? Final)` com query filtrando `Fase == "Terceiro Lugar" || Fase == "Final"`
- [x] 2.2 Adicionar includes de primeiro nível: `JogoOrigemMandante` com `ThenInclude(Vencedor)`, `ThenInclude(SelecaoMandante)`, `ThenInclude(SelecaoVisitante)` e equivalentes para `JogoOrigemVisitante`
- [x] 2.3 Adicionar includes de segundo nível: `JogoOrigemMandante` com `ThenInclude(jo => jo!.JogoOrigemMandante!.Vencedor)` e `ThenInclude(jo => jo!.JogoOrigemVisitante!.Vencedor)` (e equivalentes para `JogoOrigemVisitante`) — necessário porque as Semifinais não têm `SelecaoMandante` fixo
- [x] 2.4 Adicionar método privado `ToDtoTerceiroLugar(Jogo j)` que usa `ResolverParticipantesTerceiroLugar` para mandante/visitante e gera placeholders `"Perd. Semifinal N"` (onde N = `j.JogoOrigemMandante.NumeroNaFase`)
- [x] 2.5 Adicionar método privado `ToDtoFinal(Jogo j)` que resolve mandante como `j.SelecaoMandante ?? j.JogoOrigemMandante?.Vencedor` e visitante como `j.SelecaoVisitante ?? j.JogoOrigemVisitante?.Vencedor`, gerando placeholders `"Venc. Semifinal N"`

## 3. Seed — Jogos do Terceiro Lugar e Final

- [x] 3.1 Adicionar bloco idempotente em `SeedData.InitializeAsync`: guard `!AnyAsync(j => j.Fase == "Terceiro Lugar" || j.Fase == "Final")`, chamar `SeedJogosFinaisAsync`
- [x] 3.2 Implementar `SeedJogosFinaisAsync`: buscar Semifinais por `NumeroNaFase` (1 e 2) via dicionário; se count < 2, logar aviso e retornar sem inserir
- [x] 3.3 Inserir jogo de Terceiro Lugar: Hard Rock Stadium, Miami, 18/07/2026 18:00, `NumeroNaFase = 1`, `JogoOrigemMandante = semifinais[1]`, `JogoOrigemVisitante = semifinais[2]`
- [x] 3.4 Inserir jogo da Final: MetLife Stadium, Nova York/New Jersey, 19/07/2026 16:00 (horário conforme requisito do projeto — não constante em fontes), `NumeroNaFase = 1`, mesmas referências de Semifinal

## 4. Página — Final.razor

- [x] 4.1 Criar `Components/Pages/Final/Final.razor` com `@page "/final"` e `@rendermode InteractiveServer`
- [x] 4.2 Injetar `FaseEliminatoriaService`, chamar `GetJogosFinaisAsync()` no `OnInitializedAsync` e armazenar em `(_terceiroLugar, _jogoFinal)`
- [x] 4.3 Renderizar card do Terceiro Lugar com cabeçalho de estádio usando a URL: `https://digitalhub.fifa.com/transform/de6d7cbc-3a06-4540-8023-900f9b75c6ed/Saudi-Arabia-v-Uruguay-Group-H-FIFA-World-Cup-2026?&io=transform:fill,width:1024&quality=75` com `onerror="this.style.display='none'"`; exibir data/hora, bandeiras e nomes (ou placeholders)
- [x] 4.4 Renderizar card da Final com cabeçalho de estádio usando a URL: `https://digitalhub.fifa.com/transform/931fdcec-f7f8-4301-88c8-74d46568eb6e/FWC-2026-MetLife-Stadium-football-300824?focuspoint=0.5,0.5&io=transform:fill,width:1024&quality=75` com `onerror="this.style.display='none'"`; exibir data/hora, bandeiras e nomes (ou placeholders)
- [x] 4.5 Implementar formulário de placar em cada card (regulamentar + prorrogação + pênaltis), desabilitado quando `MandanteCodigoPais` ou `VisitanteCodigoPais` for null (participante não definido)
- [x] 4.6 Implementar handler de salvar para o Terceiro Lugar: (1) recarregar `_terceiroLugar` via `GetJogosFinaisAsync` para obter o jogo com includes, (2) chamar `ResolverParticipantesTerceiroLugar` no jogo de origem para obter os IDs corretos dos perdedores, (3) chamar `SalvarResultadoTerceiroLugarAsync` com `mandanteId` e `visitanteId` explícitos dos perdedores — garantindo `VencedorId` correto
- [x] 4.7 Implementar handler de salvar para a Final: chamar `SalvarResultadoAsync` existente (lógica padrão de vencedor; os vencedores das Semifinais são resolvidos pelo include)
- [x] 4.8 Implementar botão "Limpar" para cada jogo que chama o respectivo handler com todos os campos de gols como `null`, restaurando `VencedorId = null` e os placeholders
- [x] 4.9 Implementar painel do Campeão condicional (`_jogoFinal?.VencedorCodigoPais is not null`): fundo dourado, taça (🏆), bandeira ampliada (96px), nome da seleção campeã, número de títulos lido do dicionário estático `Dictionary<string, int>` definido na página (BRA=5, GER=4, ITA=4, ARG=3, FRA=2, URU=2, ENG=1, ESP=1; seleções ausentes retornam 0)
- [x] 4.10 Corrigir interpolação de valores decimais em CSS de animação usando `.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture)` para garantir ponto como separador (evitar bug pt-BR com vírgula)

## 5. Estilos — Final.razor.css

- [x] 5.1 Criar `Components/Pages/Final/Final.razor.css` seguindo o padrão visual do protótipo `../prototipo/jogos.html`: estilos para cards de jogo, cabeçalho de estádio (altura fixa, overlay com gradiente) e layout de matchup
- [x] 5.2 Adicionar estilos para formulário de placar (inputs, labels, botões), reutilizando nomes de classes já definidos em `Semifinais.razor.css` quando aplicável
- [x] 5.3 Adicionar estilos para painel do Campeão: fundo com gradiente dourado, borda dourada, animação de troféu (`@keyframes trophy-pulse`)
- [x] 5.4 Adicionar keyframes e variáveis CSS para animação de confete (`--delay`, `--left`); garantir uso de `CultureInfo.InvariantCulture` ao gerar os valores inline

## 6. Navegação

- [x] 6.1 Adicionar `<NavLink href="/final">Final</NavLink>` no `NavMenu.razor` após o link de Semifinais

## 7. Validação

- [x] 7.1 Build sem erros de compilação
- [x] 7.2 Navegar para `/final` e confirmar que placeholders são exibidos antes dos resultados das Semifinais
- [x] 7.3 Registrar resultado nas Semifinais e confirmar que participantes do Terceiro Lugar e da Final são propagados automaticamente
- [x] 7.4 Registrar resultado no Terceiro Lugar e confirmar que `VencedorId` aponta para o time correto (o perdedor da Semifinal que venceu o jogo — não o vencedor da Semifinal)
- [x] 7.5 Registrar resultado na Final e confirmar que o painel do Campeão é exibido com fundo dourado, taça, bandeira, nome e número de títulos corretos
- [x] 7.6 Alterar resultado da Final e confirmar que o campeão é recalculado
- [x] 7.7 Limpar resultado e confirmar que placeholders voltam a ser exibidos
- [x] 7.8 Confirmar que nenhum jogo duplicado é criado em reinicializações
- [x] 7.9 Confirmar que as imagens dos estádios são exibidas (Terceiro Lugar e Final)

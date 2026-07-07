## 1. Generalizar placeholder em FaseEliminatoriaService

- [x] 1.1 No método `ToDto` em `FaseEliminatoriaService.cs`, substituir a string hardcoded `"Segunda Fase"` em `mandantePlaceholder` e `visitantePlaceholder` pelo valor dinâmico `j.JogoOrigemMandante.Fase` e `j.JogoOrigemVisitante.Fase` respectivamente

## 2. Seed de Quartas de Final

- [x] 2.1 Em `SeedData.cs`, adicionar método privado `SeedJogosQuartasAsync(AppDbContext context, List<EstadioSede> estadios)` que carrega os jogos das Oitavas por `NumeroNaFase` e insere os 4 jogos das Quartas com `JogoOrigemMandante`/`JogoOrigemVisitante` e dados oficiais (data, estádio, cidade) conforme `fontes/copa2026_jogos_quartas.txt`
- [x] 2.2 Em `InitializeAsync`, adicionar verificação `!await context.Jogos.AnyAsync(j => j.Fase == "Quartas")` e chamar `SeedJogosQuartasAsync` após o seed de Oitavas

## 3. Seed de Semifinais

- [x] 3.1 Em `SeedData.cs`, adicionar método privado `SeedJogosSemifinaisAsync(AppDbContext context, List<EstadioSede> estadios)` que carrega os jogos das Quartas por `NumeroNaFase` e insere os 2 jogos das Semifinais com `JogoOrigemMandante`/`JogoOrigemVisitante` e dados oficiais conforme `fontes/copa2026_jogos_semifinal.txt`
- [x] 3.2 Em `InitializeAsync`, adicionar verificação `!await context.Jogos.AnyAsync(j => j.Fase == "Semifinais")` e chamar `SeedJogosSemifinaisAsync` após o seed de Quartas

## 4. Página Quartas de Final

- [x] 4.1 Criar pasta `src/PortalCopa26/PortalCopa26/Components/Pages/Quartas/`
- [x] 4.2 Criar `Quartas.razor` com rota `/quartas`, `@rendermode InteractiveServer`, injetando `FaseEliminatoriaService` e seguindo o padrão de layout de `Oitavas.razor` (cabeçalho, aviso de pendentes com link `href="/oitavas"`, agrupamento por data, game-cards com placeholders dinâmicos, formulário de placar com regulamentar/prorrogação/pênaltis, botão limpar)
- [x] 4.3 No `@code` de `Quartas.razor`, usar `FaseService.GetJogosEliminatoriosAsync("Quartas")` para carregar os jogos e `FaseService.SalvarResultadoAsync` para persistir resultados

## 5. Página Semifinais

- [x] 5.1 Criar pasta `src/PortalCopa26/PortalCopa26/Components/Pages/Semifinais/`
- [x] 5.2 Criar `Semifinais.razor` com rota `/semifinais`, `@rendermode InteractiveServer`, injetando `FaseEliminatoriaService` e seguindo o mesmo padrão de layout com aviso de pendentes com link `href="/quartas"`, usando `FaseService.GetJogosEliminatoriosAsync("Semifinais")` e `FaseService.SalvarResultadoAsync`

## 6. Navegação

- [x] 6.1 Em `NavMenu.razor`, adicionar `<NavLink href="/quartas">Quartas</NavLink>` e `<NavLink href="/semifinais">Semifinais</NavLink>` após o link de Oitavas

## 7. Validação

- [x] 7.1 Executar `dotnet build` e confirmar build sem erros
- [x] 7.2 Executar a aplicação e verificar que as rotas `/quartas` e `/semifinais` carregam com os 4 e 2 confrontos respectivamente exibindo placeholders
- [x] 7.3 Verificar que o menu exibe "Quartas" e "Semifinais" e que a navegação funciona
- [x] 7.4 Registrar um placar em uma Oitava e confirmar que o placeholder correspondente nas Quartas é substituído pela seleção vencedora
- [x] 7.5 Registrar um placar em uma Quarta e confirmar que o placeholder correspondente nas Semifinais é substituído
- [x] 7.6 Alterar ou limpar um resultado e confirmar que o chaveamento é recalculado corretamente sem duplicar jogos

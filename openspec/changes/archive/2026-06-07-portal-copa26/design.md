## Context

O PortalCopa26 é um portal informativo da Copa do Mundo 2026 construído com .NET 10 Blazor Web App. Atualmente não existe nenhum código-fonte; apenas um protótipo HTML validado em `D:\Copa2026\prototipo` e as decisões arquiteturais documentadas em `CLAUDE.md`. Esta fase estabelece a fundação técnica sobre a qual todas as features de UI serão construídas.

**Constraints:**
- Projeto único (single-project architecture) com organização por pastas
- .NET 10 / Blazor Web App com render mode configurável
- EF Core + SQLite (sem servidor externo)
- Código organizado para suportar extração futura para camadas separadas
- SeedData com dados reais da Copa 2026

## Goals / Non-Goals

**Goals:**
- Solução e projeto Blazor Web App funcionais e compilando
- Todas as 7 entidades do domínio mapeadas com EF Core
- DbContext configurado com Fluent API e SQLite
- Migration inicial gerada e aplicada no startup
- SeedData com dados reais (32 seleções, 8 grupos, jogos da fase de grupos, ranking FIFA top 20+, elencos resumidos)
- Registro correto de todos os serviços no container de DI
- Estrutura de pastas `Pages/`, `Components/`, `Models/`, `Services/`, `Data/` criada

**Non-Goals:**
- Qualquer página ou componente de UI
- Lógica de simulação
- Integração Chart.js / JSInterop
- Autenticação, autorização, área administrativa
- APIs externas

## Decisions

### D1: Formato da solução — `.slnx`
Usar o novo formato `.slnx` (XML enxuto) em vez de `.sln` conforme especificado em CLAUDE.md.
**Alternativa considerada:** `.sln` clássico — descartado por instrução explícita do projeto.

### D2: Estrutura de pastas dentro do projeto
```
PortalCopa26/
├── Data/           # AppDbContext, migrations, SeedData
├── Models/         # Entidades do domínio
├── Services/       # Interfaces e implementações de serviços
├── Pages/          # Páginas Razor (.razor)
└── Components/     # Componentes Blazor reutilizáveis
```
Cada pasta é um namespace bem definido; mover para projetos separados futuramente requer apenas ajuste de referências.

### D3: Aplicação da migration — startup automático
`app.MigrateAsync()` (ou `Database.EnsureCreated`) no `Program.cs` garante que o banco SQLite seja criado/atualizado na primeira execução sem etapa manual.
**Alternativa considerada:** Migration via CLI only — descartada para simplificar o desenvolvimento local.

### D4: SeedData via `HasData` vs. serviço de seed
Usar um método `SeedData.Initialize(context)` chamado no startup, verificando `if (!context.Selecoes.Any())`. Mais flexível que `HasData` para volumes maiores e dados inter-relacionados com IDs gerados.
**Alternativa considerada:** `modelBuilder.Entity<T>().HasData()` — descartada porque requer IDs fixos e torna migrations pesadas.

### D5: Relacionamentos das entidades
- `Selecao` pertence a `Grupo` (N:1)
- `Jogador` pertence a `Selecao` (N:1)
- `Jogo` referencia duas `Selecao` (SelecaoCasa / SelecaoFora) + `Grupo` (fase de grupos)
- `SimulacaoJogo` pertence a `Simulacao` e referencia dois `Selecao`
- `RankingFifa` é independente (snapshot do ranking)

### D6: Render mode Blazor
Usar `InteractiveServer` como padrão para simplificar o desenvolvimento inicial; componentes que precisem de interatividade declarando explicitamente o render mode.

## Risks / Trade-offs

- **[Risco] SeedData volumoso pode aumentar o tempo de startup** → Mitigação: verificar `Any()` antes de inserir; seed roda apenas uma vez.
- **[Risco] IDs fixos no seed podem conflitar com registros criados pelo usuário** → Mitigação: usar IDs auto-incremento; seed verifica existência antes de inserir.
- **[Trade-off] Projeto único vs. camadas** → Flexibilidade no curto prazo vs. separação explícita de responsabilidades. Aceito conscientemente; namespaces compensam parcialmente.
- **[Risco] `copa2026.db` na pasta de execução pode ser perdido em deploys** → Mitigação: documentar path configurável via `appsettings.json`.

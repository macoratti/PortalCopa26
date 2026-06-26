## Context

O PortalCopa26 é uma Blazor Web App (.NET 10) com EF Core + SQLite já configurados. Todos os modelos (Selecao, Jogo, RankingFifa, Grupo, EstadioSede) estão mapeados e o banco possui dados via SeedData. A página `Home.razor` atual é o template padrão do Blazor sem qualquer conteúdo do portal.

O protótipo HTML validado (em `../prototipo/index.html`) serve como referência visual exata: tema escuro (#151f2e), paleta azul/dourada, CSS variables, hero 3 colunas, stat strip, game cards, gráfico de barras horizontais Chart.js.

**Restrições:**
- Renderização server-side (Interactive Server) — JSInterop via `IJSRuntime` disponível
- Sem autenticação, sem API externa, sem SignalR custom
- Chart.js deve ser carregado via CDN (sem pacote NuGet) — integrado pelo `<script>` no `App.razor`

## Goals / Non-Goals

**Goals:**
- Compor a Landing Page a partir de 5 componentes Blazor isolados e reutilizáveis
- Encapsular todas as queries EF Core em `LandingPageService` (sem DbContext direto em componentes)
- Integrar Chart.js via JSInterop com suporte a create/destroy para evitar vazamentos no canvas
- Reproduzir fielmente o visual do protótipo validado usando CSS customizado + Bootstrap 5
- Manter a arquitetura pronta para migração futura para projeto separado (sem acoplamento direto ao `AppDbContext` nos componentes)

**Non-Goals:**
- Implementar outras páginas (Jogos, Grupos, Seleções, Ranking completo, Simulador)
- Responsividade avançada além do básico herdado do CSS do protótipo
- Autenticação, área admin, integrações com APIs externas
- Testes unitários automáticos

## Decisions

### 1. Organização dos componentes em subpasta dedicada

**Decisão:** Criar `Components/Pages/LandingPage/` para os 5 componentes, com `Home.razor` como orquestrador.

**Alternativa considerada:** Colocar tudo em `Home.razor` diretamente — rejeitado porque viola a diretriz do CLAUDE.md de evitar concentrar implementação em uma única página e impede reutilização futura.

**Razão:** Cada componente encapsula sua própria lógica de renderização, facilitando testes e reuso em outras páginas.

---

### 2. LandingPageService como único ponto de acesso ao banco

**Decisão:** Criar `Services/LandingPageService.cs` com `ILandingPageService` e DTOs de retorno simples. Registrar como `Scoped` no DI.

**Alternativa considerada:** Injetar `AppDbContext` diretamente nos componentes — rejeitado pelas diretrizes do CLAUDE.md e porque cria acoplamento difícil de migrar.

**Razão:** Serviço isolado permite substituir a fonte de dados (ex.: API externa) sem alterar os componentes. DTOs evitam expor entidades EF diretamente na UI.

---

### 3. JSInterop consolidado no charts.js existente

**Decisão:** O projeto já possui `wwwroot/js/charts.js` carregado pelo `App.razor` com a função `renderizarGrafico` genérica. As funções novas `criarGraficoRanking(elementId, labels, dados)` e `destruirGrafico(elementId)` serão **adicionadas a esse arquivo existente**, sem criar um segundo arquivo JS. O CDN do Chart.js já presente no `App.razor` será fixado para `@4.4.4`. Chamar via `IJSRuntime.InvokeVoidAsync`.

**Alternativa considerada:** Criar `wwwroot/js/chartInterop.js` separado — rejeitado porque exigiria uma segunda `<script>` tag no `App.razor` e duplicaria a estrutura, sem benefício real enquanto o arquivo existente serve ao mesmo propósito.

**Alternativa considerada:** Usar `IJSObjectReference` com módulo ES6 (`import()`) — mais moderno mas requer que o Chart.js também seja módulo ES6; CDN do Chart.js 4.x usa UMD global, então a abordagem com funções globais é mais simples e compatível.

**Razão:** Consolidar no arquivo existente evita duplicação e mantém um único ponto de manutenção para o JS de gráficos. A função `destruirGrafico` evita o erro "Canvas already in use" durante hot-reload ou navegação Blazor. `OnAfterRenderAsync(firstRender)` garante que o canvas existe antes de chamar JS.

---

### 4. CSS do protótipo portado para app.css local

**Decisão:** Copiar e adaptar o `site.css` do protótipo para `wwwroot/app.css` (arquivo na raiz do wwwroot, já referenciado no `App.razor` como `@Assets["app.css"]`), mantendo as CSS variables e classes do protótipo.

**Alternativa considerada:** Recriar o visual usando apenas Bootstrap 5 — rejeitado porque o protótipo usa CSS customizado extenso que reproduz um design system específico que Bootstrap sozinho não cobre.

**Razão:** O protótipo já foi validado. Reusar o CSS garante fidelidade visual sem retrabalho.

---

### 5. Próximos jogos: filtragem por data atual

**Decisão:** `LandingPageService` filtra jogos com `DataHora >= DateTime.Today`, ordena por `DataHora`, agrupa nos 2 primeiros dias distintos (replicando lógica do protótipo JS).

**Razão:** Dado que hoje é 2026-06-11 (dia de início da Copa), haverá jogos imediatos disponíveis no banco. A lógica espelha exatamente o comportamento do protótipo.

## Risks / Trade-offs

- **[Risco] Canvas Chart.js em navegação SPA** → O componente `RankingFifaChart` deve chamar `destruirGrafico` em `IAsyncDisposable.DisposeAsync` para evitar "Canvas already in use" ao navegar de volta para Home.

- **[Risco] API FIFA para bandeiras pode estar indisponível** → Usar `onerror` no `<img>` com fallback para span com código do país (igual ao protótipo). Não impede o funcionamento da página.

- **[Risco] SeedData ainda não executado no ambiente** → `Program.cs` já chama `SeedData.InitializeAsync` na startup; se o banco estiver vazio, os componentes devem exibir estado vazio sem exceção (usar `?.` e coleções vazias como padrão).

- **[Trade-off] CSS duplicado** → O CSS do protótipo será portado para o projeto. Futuramente, ao implementar outras páginas, esse CSS já estará disponível e reutilizável — sem custo extra de manutenção inicial.

## Migration Plan

1. Fixar versão do Chart.js CDN para `@4.4.4` no `App.razor` (já presente, apenas atualizar URL) e corrigir `<html lang="pt-BR">`
2. Estender `wwwroot/js/charts.js` com `criarGraficoRanking` e `destruirGrafico`
3. Substituir `wwwroot/app.css` com o CSS do protótipo (arquivo na raiz do wwwroot)
4. Criar `Services/ILandingPageService.cs` e `Services/LandingPageService.cs`
5. Registrar serviço em `Program.cs`
6. Criar os 5 componentes em `Components/Pages/LandingPage/`
7. Substituir `Components/Pages/Home.razor` para compor os 5 componentes
8. Adaptar `MainLayout.razor` e `NavMenu.razor` para o tema do portal

**Rollback:** Restaurar `Home.razor` ao conteúdo padrão do template. Sem migração de banco necessária.

## Open Questions

- Nenhuma pendência crítica para implementação.

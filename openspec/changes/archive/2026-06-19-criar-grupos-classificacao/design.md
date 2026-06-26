## Context

O portal já conta com a página Simulador (`/simulador`) que calcula classificação de grupos a partir de resultados hipotéticos armazenados em `SimulacaoJogos`. A página Grupos precisa de funcionalidade equivalente, porém operando sobre os resultados **oficiais** gravados diretamente na tabela `Jogos` (`GolsMandante`/`GolsVisitante`).

A entidade `ClassificacaoItemDto` já contém todos os campos necessários (`GolsPro`, `GolsContra`, `SaldoGols`). O `SimuladorService.CalcularClassificacao` implementa a lógica central de ordenação. O componente `ClassificacaoGrupo.razor` renderiza a tabela mas omite as colunas GP e GC.

## Goals / Non-Goals

**Goals:**
- Implementar `GruposService` para leitura e escrita de resultados oficiais na tabela `Jogos`
- Criar página `/grupos` com navegação por abas, tabela de classificação completa (incluindo GP/GC), lista de jogos com inputs de resultado e botão Simular
- Extrair lógica de cálculo de classificação para classe `ClassificacaoCalculator` reutilizável
- Refatorar `SimuladorService` para delegar ao `ClassificacaoCalculator`
- Criar componente `GruposClassificacaoTabela.razor` com colunas GP e GC visíveis

**Non-Goals:**
- Alterar a lógica do Simulador ou o fluxo de `SimulacaoJogos`
- Critério de desempate por cartões (critério 7) — não há entidade `Cartao` no modelo; o critério 8 (sorteio) é inaplicável no sistema; implementar critérios 1–6 mais critério de ranking FIFA
- Autenticação ou autorização para registro de resultados
- Paginação ou histórico de resultados

## Decisions

### D1 — Extrair `ClassificacaoCalculator` como classe estática interna

**Decisão:** Mover `CalcularClassificacao` de `SimuladorService` para uma classe interna `ClassificacaoCalculator` em `Services/ClassificacaoCalculator.cs` com método estático `Calcular(List<SimuladorJogoDto>, List<SelecaoSimuladorDto>)`.

**Alternativa considerada:** Duplicar a lógica em `GruposService` com leve adaptação.

**Razão:** Evita duplicação de lógica de negócio crítica (ordenação por desempate). A extração mantém o `SimuladorService` funcionando via delegação sem quebrar o comportamento existente. Uma classe estática é suficiente — não há estado, não há necessidade de interface por enquanto.

---

### D2 — `GruposService` lê e escreve na tabela `Jogos`

**Decisão:** `GruposService` atualiza `Jogo.GolsMandante` e `Jogo.GolsVisitante` diretamente na tabela `Jogos` ao salvar resultados oficiais.

**Alternativa considerada:** Criar uma tabela separada `ResultadoOficial`.

**Razão:** O modelo `Jogo` já tem campos `GolsMandante`/`GolsVisitante` nulos por design ("jogo não realizado"). Usar esses campos é consistente com a `spec domain-entities` e com o que `JogosService` já expõe via `JogoDto`. Não há ambiguidade — `Simulacao/SimulacaoJogos` é para simulações; `Jogos` é para resultados reais.

---

### D3 — `GruposClassificacaoTabela.razor` é um novo componente separado

**Decisão:** Criar `GruposClassificacaoTabela.razor` em `Components/Pages/Grupos/` em vez de alterar `ClassificacaoGrupo.razor`.

**Alternativa considerada:** Adicionar parâmetro `bool ExibirGolsDetalhados` no `ClassificacaoGrupo.razor` existente.

**Razão:** O contexto de uso é diferente — a tabela de grupos exibe GP/GC e tem legenda de wildcard expandida. Modificar o componente existente com flags booleanas acumula complexidade. Um novo componente focalizado é mais legível e alinhado com as diretrizes SOLID do projeto.

---

### D4 — Navegação por abas com estado local no componente

**Decisão:** O grupo ativo é mantido em variável de estado local do componente (`grupoAtivo`), iniciando com "A". Não há query string ou rota parametrizada.

**Alternativa considerada:** `@page "/grupos/{Letra}"` como rota parametrizada.

**Razão:** A carga inicial já carrega todos os grupos (apenas metadados). Ao mudar de aba, apenas os dados daquele grupo (jogos + classificação) são recarregados via `GruposService`. Manter estado local simplifica a implementação e evita reloads de página. A navegação por abas é suficientemente fluida com `@rendermode InteractiveServer`.

---

### D5 — Salvar resultado dispara recálculo imediato no servidor

**Decisão:** Ao confirmar um placar no `GruposJogoItem`, o componente invoca callback para `Grupos.razor`, que chama `GruposService.SalvarResultadoAsync` e em seguida `GruposService.GetClassificacaoDoGrupoAsync` para atualizar a classificação exibida.

**Razão:** Com `InteractiveServer`, o recálculo no servidor e re-render são baratos. Não há necessidade de calcular no cliente. Mantém a lógica de negócio centralizada no serviço.

## Risks / Trade-offs

- **[Risco] Concorrência no SQLite** → Mitigation: SQLite em modo WAL é suficiente para um portal informativo de baixa concorrência; não há transações longas.
- **[Trade-off] Critérios 7 e 8 (cartões e sorteio) não implementados** → O sistema aplicará ranking FIFA como critério final, sinalizando empate técnico quando necessário. Aceitável para a v1.
- **[Risco] Refactor de `SimuladorService`** → Mitigation: A extração para `ClassificacaoCalculator` é uma delegação simples — o comportamento público de `SimuladorService` não muda, apenas delega internamente. Risco baixo.

## Migration Plan

1. Criar `ClassificacaoCalculator.cs` e ajustar `SimuladorService` para delegar (sem mudança de API pública)
2. Criar `GruposService.cs` e registrar em `Program.cs`
3. Criar componentes `Grupos.razor`, `GruposClassificacaoTabela.razor`, `GruposJogoItem.razor`
4. Adicionar link `/grupos` no `NavMenu`

Rollback: remoção dos arquivos novos; `SimuladorService` é restaurável via git pois a mudança é aditiva/delegação.

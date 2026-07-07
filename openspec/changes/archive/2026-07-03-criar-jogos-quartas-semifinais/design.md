## Context

O portal já possui a estrutura eliminatória completa: entidade `Jogo` com campos de auto-referência (`JogoOrigemMandanteId`, `JogoOrigemVisitanteId`, `VencedorId`), `FaseEliminatoriaService` parametrizado por fase, e páginas Oitavas.razor como padrão estabelecido. O único ponto de acoplamento a corrigir é o rótulo do placeholder em `ToDto`, que usa a string `"Segunda Fase"` hardcoded em vez de inferir o nome da fase do `JogoOrigem`.

## Goals / Non-Goals

**Goals:**
- Adicionar seed idempotente para Quartas (4 jogos) e Semifinais (2 jogos), referenciando as fases anteriores via `JogoOrigemMandante/Visitante`.
- Criar `Quartas.razor` e `Semifinais.razor` reutilizando o padrão da página Oitavas.
- Generalizar `FaseEliminatoriaService.ToDto` para que o placeholder derive o nome da fase do próprio `JogoOrigem.Fase`.
- Adicionar `NavLink` para `/quartas` e `/semifinais` no `NavMenu.razor`.

**Non-Goals:**
- Final e disputa de terceiro lugar.
- Alterações de schema ou novas entidades.
- Modificar lógica ou layout da página Oitavas.

## Decisions

### 1. Reutilizar `GetJogosEliminatoriosAsync(fase)` sem alteração de assinatura

`FaseEliminatoriaService.GetJogosEliminatoriosAsync` já aceita o parâmetro `fase`. Chamar com `"Quartas"` e `"Semifinais"` funciona sem qualquer alteração de assinatura. O mesmo vale para `SalvarResultadoAsync` e `CalcularVencedor`.

**Alternativa descartada**: criar métodos específicos por fase — desnecessário, aumentaria código duplicado.

### 2. Generalizar placeholder em `ToDto` via `JogoOrigem.Fase`

Substituir:
```csharp
$"Venc. Jogo {j.JogoOrigemMandante.NumeroNaFase} – Segunda Fase"
```
por:
```csharp
$"Venc. Jogo {j.JogoOrigemMandante.NumeroNaFase} – {j.JogoOrigemMandante.Fase}"
```

Isso torna a lógica agnóstica à fase anterior sem introduzir parâmetros extras ou condicionais.

**Alternativa descartada**: passar o nome da fase anterior como parâmetro — adiciona acoplamento desnecessário ao chamador.

### 3. Seed idempotente via verificação de fase

Seguir o padrão de `SeedJogosOitavasAsync`: verificar `!await context.Jogos.AnyAsync(j => j.Fase == "Quartas")` e `"Semifinais"` antes de inserir. O dicionário de jogos da fase anterior é carregado por `NumeroNaFase`.

### 4. Páginas Razor como cópias do padrão Oitavas

`Quartas.razor` e `Semifinais.razor` seguem a estrutura de `Oitavas.razor` com ajustes no título, badge, rótulo de fase e fase passada ao serviço. Não há componentes compartilhados a extrair agora — as diferenças (títulos, contadores, hrefs do aviso de pendentes) não justificam abstração prematura. O CLAUDE.md orienta "evitar duplicação de código", porém também "não introduzir abstrações além do necessário"; com apenas 3 páginas eliminatórias em escopo nesta change (nenhuma com comportamento divergente), a extração de um componente genérico de bracket seria abstração prematura. Essa decisão deve ser revisada quando a Final e o terceiro lugar forem implementados.

## Risks / Trade-offs

- **Placeholder mostra `JogoOrigem.Fase` literal**: se o valor do campo `Fase` no banco mudar de capitalização ("Oitavas" vs "oitavas"), o label fica inconsistente → Mitigação: os seeds controlam os valores e devem ser consistentes.
- **Seed de Semifinais depende dos ids dos jogos das Quartas**: se o seed de Quartas falhar silenciosamente, o de Semifinais também falhará → Mitigação: as verificações são independentes; se Quartas já existe o seed é pulado.
- **Sem testes automatizados**: a validação é feita via build e inspeção visual → Risco baixo dado que a lógica central já está coberta pelo serviço existente.

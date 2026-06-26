## Context

O projeto já possui as entidades `Simulacao` e `SimulacaoJogo` no banco, mas modeladas para suportar múltiplas simulações nomeadas. O requisito agora é diferente: uma única simulação "atual" persistida automaticamente, sem nome, restaurada ao retornar à página.

O protótipo `simulador.html` usa `localStorage` para persistência — precisamos substituir por SQLite via `SimuladorService`. A lógica de classificação (critérios RN-01) deve ser implementada inteiramente em C# no servidor, não em JavaScript.

A página deve exibir, por grupo ativo: os jogos com inputs de placar e a tabela de classificação ao vivo, em layout de duas colunas no desktop e coluna única no mobile (Bootstrap `row`/`col`).

## Goals / Non-Goals

**Goals:**
- Simulação da fase de grupos com entrada de placares e classificação em tempo real
- Persistência automática no SQLite sem exigir nome ou ação explícita do usuário
- Restauração automática da simulação ao entrar na página
- Aplicar critérios RN-01 (pontos → saldo → gols marcados → confronto direto → ranking FIFA)
- Destacar 1º/2º classificados (avançam diretamente) e 3º colocados (wildcards)
- Layout responsivo Bootstrap; componentes Blazor reutilizáveis

**Non-Goals:**
- Mata-mata / oitavas de final
- Múltiplas simulações salvas / histórico de simulações
- Nome ou identificação da simulação pelo usuário
- Cálculo automático dos wildcards entre grupos (apenas destaca o 3º de cada grupo)

## Decisions

### D1 — Simulação "atual" via registro único com flag

**Decisão:** Manter exatamente um registro `Simulacao` com `Nome = null` e `IsAtual = true` para representar a simulação em curso. O `SimuladorService` garante a criação desse registro na primeira carga e o reutiliza sempre.

**Alternativa considerada:** Criar sempre um novo registro e carregar o mais recente por `DataCriacao DESC`. Rejeitado: acumularia registros orfãos sem mecanismo de limpeza.

**Alternativa considerada:** Armazenar o ID da simulação atual em `appsettings.json` ou como singleton. Rejeitado: não persiste entre reinicializações e cria acoplamento desnecessário.

### D2 — Gols nullable em SimulacaoJogo

**Decisão:** `GolsMandante` e `GolsVisitante` são `int?`. `null` significa "placar não informado" (jogo exibido como "— : —"). `0` significa zero gols (jogo com resultado).

**Alternativa considerada:** Usar `int` com valor sentinela (ex: -1). Rejeitado: semanticamente confuso e requer validação extra.

### D3 — Cálculo de classificação 100% server-side em C#

**Decisão:** O `SimuladorService` expõe `CalcularClassificacao(IEnumerable<SimulacaoJogoDto> jogos, IEnumerable<SelecaoDto> selecoes)` que retorna a tabela ordenada. Os componentes Blazor apenas renderizam o resultado — zero JS para o cálculo.

**Alternativa considerada:** Recalcular via JS/JSInterop para evitar round-trip. Rejeitado: o Blazor Server já mantém estado no servidor; duplicar a lógica em JS seria manutenção dupla.

### D4 — Auto-save via EventCallback no componente SimuladorJogo

**Decisão:** `SimuladorJogo.razor` dispara `EventCallback<(int JogoId, int? GolsMandante, int? GolsVisitante)> OnPlacarAlterado` a cada mudança de input. O componente mantém `_golsMandante` e `_golsVisitante` como campos privados para preservar o estado atual de ambos os inputs — necessário para enviar o par completo no callback independente de qual campo foi alterado. A página pai `Simulador.razor` chama `SimuladorService.SalvarPlacarAsync()` e recalcula a classificação do grupo ativo. Sem debounce — save síncrono por ser SQLite local.

**Alternativa considerada:** Callback individual por gol `(int JogoId, int? Gols, string Lado)`. Rejeitado: exige que o pai reconstrua o par de gols a partir de dois callbacks assíncronos, introduzindo estado parcial desnecessário.

**Alternativa considerada:** Debounce de 500ms para evitar writes excessivos. Descartado para primeira versão: SQLite local é rápido o suficiente e simplifica o código.

### D5 — Estrutura de componentes

```
Components/Pages/Simulador/
├── Simulador.razor          ← página raiz, rota /simulador, estado global
├── SimuladorGrupo.razor     ← jogos de um grupo (lista de SimuladorJogo)
├── SimuladorJogo.razor      ← linha de um jogo com inputs de placar
├── ClassificacaoGrupo.razor ← tabela de classificação de um grupo
└── SimuladorResumo.razor    ← painel de totais simulados (jogos com placar, sem placar)
```

`Simulador.razor` mantém: grupo ativo, dicionário `scores[jogoId] = (int?, int?)`, classificação calculada. Os filhos recebem apenas o que precisam via parâmetros e disparam callbacks.

### D6 — DTOs específicos para o simulador

Usar DTOs dedicados ao invés dos modelos EF diretamente nas views:
- `SimuladorJogoDto`: `JogoId`, `NomeMandante`, `CodigoPaisMandante`, `NomeVisitante`, `CodigoPaisVisitante`, `GolsMandante (int?)`, `GolsVisitante (int?)`
- `ClassificacaoItemDto`: `Posicao`, `CodigoPais`, `NomePais`, `Jogos`, `Vitorias`, `Empates`, `Derrotas`, `GolsPro`, `GolsContra`, `SaldoGols`, `Pontos`, `Classificacao (enum: Avanca/Wildcard/Eliminado)`

## Risks / Trade-offs

**[Risco] Critérios RN-01 incompletos (confronto direto, fair play, ranking)** → Mitigação: implementar pontos, saldo e gols pro na v1 (suficiente para 95% dos casos práticos). Confronto direto e ranking FIFA como critérios adicionais, documentado nos comentários do serviço.

**[Risco] Schema do banco desatualizado ao atualizar modelos** → O projeto usa `EnsureCreatedAsync()` em `SeedData.cs`, não `MigrateAsync()`. `EnsureCreated` não aplica migrations incrementais — cria o schema do zero a partir do model atual somente se o banco não existir. Para bancos existentes, as alterações de modelo (`IsAtual`, gols nullable) não são aplicadas automaticamente. Mitigação: deletar `copa2026.db` antes de rodar — o startup recria o banco e reaplicar o seed automaticamente.

**[Risco] Performance no Blazor Server com 72 jogos** → Sem risco real: dados carregados uma vez em `OnInitializedAsync`, classificação calculada em memória com LINQ sobre ≤ 6 jogos por grupo.

## Schema Plan

O projeto não usa o fluxo de `dotnet ef migrations` para atualizar bancos existentes — `SeedData.InitializeAsync` chama `EnsureCreatedAsync`, que cria o schema a partir do model atual apenas na primeira execução (banco inexistente).

Procedimento para esta change:

1. Modificar `Models/Simulacao.cs`: `Nome` → `string?`, adicionar `bool IsAtual { get; set; } = false`
2. Modificar `Models/SimulacaoJogo.cs`: `GolsMandante`, `GolsVisitante` → `int?`
3. Atualizar `Data/AppDbContext.cs` `OnModelCreating`: remover `.IsRequired()` de `Simulacao.Nome` (sem isso o EF continua tratando o campo como NOT NULL apesar do model C# ter `string?`)
4. Deletar o arquivo `copa2026.db` se existir — o startup recria o banco com o schema correto e reaplicar o seed de dados automaticamente

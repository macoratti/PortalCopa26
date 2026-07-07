## Context

O PortalCopa26 já possui fase de grupos totalmente implementada com entidade `Jogo` contendo seleções mandante/visitante como FKs diretas para `Selecao`. Nas fases eliminatórias os participantes são dinâmicos — não se conhece quem joga até que o jogo anterior tenha um vencedor. A entidade atual não suporta esse modelo.

A Copa 2026 usa um bracket de 16 jogos (Segunda Fase) que produz vencedores para 8 confrontos (Oitavas). Esse padrão se repete para Quartas, Semifinais, 3º lugar e Final. A solução precisa ser genérica o suficiente para acomodar todas essas fases sem retrabalho.

## Goals / Non-Goals

**Goals:**
- Estender `Jogo` minimamente para suportar bracket eliminatório via auto-referência.
- Seed dos 16 jogos da Segunda Fase e 8 das Oitavas com dados oficiais.
- Páginas Fase2 e Oitavas com exibição e entrada de resultados (incluindo prorrogação e pênaltis).
- Propagação automática do vencedor: ao salvar resultado de um jogo, o vencedor é calculado e as páginas dependentes refletem imediatamente.
- Reutilizável para Quartas, Semis, 3º lugar e Final sem nova migração.

**Non-Goals:**
- Simulador do mata-mata.
- Quartas de Final, Semifinais, 3º Lugar, Final (fora do escopo desta change).
- Autenticação, área administrativa ou APIs externas.

## Decisions

### D1 — Auto-referência no modelo Jogo para jogos de origem

**Decisão:** Adicionar dois campos nullable `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` em `Jogo` como FKs auto-referenciadas.

**Alternativa considerada:** Tabela separada `JogoEliminatorio` com os campos adicionais.

**Motivo da escolha:** Minimiza alterações — uma única migração, sem nova entidade. Todos os campos do bracket ficam na mesma tabela `Jogos`, simplificando queries. A relação é rara (somente jogos eliminatórios usam esses campos), então a presença de nulls na fase de grupos é aceitável.

**Configuração EF Core:** As três FKs auto-referenciadas e as FKs para `Selecao` podem criar ciclos de cascade no SQL Server; no SQLite isso não é problema, mas a configuração explícita usa `OnDelete(DeleteBehavior.NoAction)` para as duas novas FKs de origem, igual ao padrão já adotado para mandante/visitante. Como `Jogo` não declara coleção inversa de auto-referência, a fluent API deve usar `WithMany()` sem argumento para as FKs `JogoOrigemMandanteId` e `JogoOrigemVisitanteId` — sem isso o EF Core cria shadow properties ou falha na migration.

---

### D2 — Armazenar VencedorId no banco

**Decisão:** Adicionar `VencedorId` (nullable FK para `Selecao`) à entidade `Jogo`. O serviço recalcula e persiste o vencedor ao salvar um resultado.

**Alternativa considerada:** Propriedade computada (não persistida) calculada em tempo de leitura.

**Motivo da escolha:** Permite resolver dinamicamente os participantes das Oitavas com uma query simples (`JogoOrigemMandante.VencedorId`), sem lógica recursiva em cada carregamento. Essencial para propagação entre fases.

---

### D3 — Resolução dinâmica de participantes via VencedorId da origem

**Decisão:** Os jogos das Oitavas não armazenam `SelecaoMandanteId`/`SelecaoVisitanteId` diretamente. O `FaseEliminatoriaService` resolve os participantes percorrendo `JogoOrigemMandante.VencedorId` e `JogoOrigemVisitante.VencedorId`.

**Alternativa considerada:** Copiar `VencedorId` para `SelecaoMandanteId`/`SelecaoVisitanteId` do jogo da Oitava a cada mudança.

**Motivo da escolha:** Copiar cria estado derivado duplicado que pode ficar inconsistente. A resolução via origem é a única fonte de verdade.

---

### D4 — Campos de prorrogação e pênaltis na mesma entidade Jogo

**Decisão:** Adicionar nullable `GolsMandanteProrrogacao`, `GolsVisitanteProrrogacao`, `GolsMandantePenaltis`, `GolsVisitantePenaltis` diretamente em `Jogo`.

**Motivo:** Evita tabela adicional. Apenas jogos eliminatórios usarão esses campos. Simples de persistir e de exibir na UI.

---

### D5 — FaseEliminatoriaService separado de JogosService

**Decisão:** Criar `FaseEliminatoriaService` com lógica exclusiva de fases eliminatórias: salvar resultado (regular + prorroga + pênaltis), calcular vencedor, retornar participantes resolvidos.

**Motivo:** Mantém `JogosService` focado na fase de grupos. Separação de responsabilidades e facilita testes unitários futuros.

---

### D6 — Seed usa NumeroNaFase para mapear referências

**Decisão:** Em `SeedJogosOitavas`, os confrontos referenciados como "Venc. Segundafase N" são resolvidos consultando os jogos recém-inseridos da Segunda Fase por seu `NumeroNaFase` (campo int added ao modelo). Esse campo é preenchido apenas para jogos eliminatórios e é único dentro da fase.

**Motivo:** Garante que o seed seja declarativo e sem hardcode de IDs do banco. Também facilita display na UI ("Vencedor do Jogo 1 da Segunda Fase").

## Risks / Trade-offs

| Risco | Mitigação |
|---|---|
| Auto-referência circular no EF Core | Usar `OnDelete(DeleteBehavior.NoAction)` para `JogoOrigemMandanteId` e `JogoOrigemVisitanteId`; testar migration antes de aplicar. |
| Jogo sem vencedor exibido nas Oitavas | UI mostra "A definir" quando `VencedorId` é null; o slot da Oitava exibe "Venc. Jogo N" como placeholder. |
| Resultado de pênaltis com gols iguais no regulamentar | O serviço valida: pênaltis só são aplicáveis se regulamentar terminar empatado; campo `GolsMandantePenaltis` ≠ `GolsVisitantePenaltis` é obrigatório se informados. |
| Dados de cidades/estádios das Oitavas com abreviações | Mapeamento explícito no seed (ex.: "Azteca" → EstadioSede "Estádio Azteca"; "Vancouver Place" → "BC Place"; "Seattle Field" → "Lumen Field"). |
| "Santa Clara" no arquivo fonte não existe como `EstadioSede.Cidade` | O banco registra o Levi's Stadium com `Cidade = "San Francisco"`. O seed de Segundafase 7 (Estados Unidos x Bósnia) deve usar `EstadioSede` com `Cidade = "San Francisco"`. A cidade exibida na UI seguirá o valor do banco. |
| "Nova Jersey" / "Nova York/Nova Jersey" no arquivo fonte vs. "Nova York/New Jersey" no banco | O `SeedEstadiosSede` existente registra MetLife Stadium com `Cidade = "Nova York/New Jersey"`. O seed e a UI devem usar esse valor para manter consistência com o dado já persistido. |
| "Bósnia" no arquivo fonte vs. "Bósnia e Herzegovina" no banco | `SeedData.cs` registra `Nome = "Bósnia e Herzegovina"`. O seed de Segundafase 7 deve localizar a seleção por `CodigoPais = "BIH"`, não por nome, seguindo o padrão já adotado em `SeedJogos`. |

## Migration Plan

1. Adicionar campos ao modelo `Jogo`.
2. Adicionar configuração EF Core no `AppDbContext` para as novas FKs auto-referenciadas.
3. Rodar `dotnet ef migrations add EliminatorioModel`.
4. Atualizar `SeedData.InitializeAsync` com os dois novos métodos de seed, protegidos por guarda (`if (!context.Jogos.Any(j => j.Fase == "Segunda Fase"))`).
5. Excluir o arquivo `.db` de desenvolvimento para forçar recriação completa, ou aplicar migration incremental.
6. Rollback: remover migration e reverter campos — sem impacto nos dados de fase de grupos.

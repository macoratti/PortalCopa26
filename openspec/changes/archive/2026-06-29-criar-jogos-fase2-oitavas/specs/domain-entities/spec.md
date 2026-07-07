## MODIFIED Requirements

### Requirement: Entidade Jogo com suporte a fases eliminatórias
A entidade `Jogo` SHALL incluir os novos campos definidos em `eliminatorio-model`, além de duas propriedades de navegação para os jogos de origem e uma para o vencedor. Os campos existentes (fase de grupos) não SHALL sofrer alteração de comportamento.

#### Scenario: Propriedades de navegação das origens
- **WHEN** um jogo eliminatório é carregado com `.Include(j => j.JogoOrigemMandante).Include(j => j.JogoOrigemVisitante)`
- **THEN** as navegações retornam os jogos da fase anterior corretamente

#### Scenario: Propriedade de navegação do vencedor
- **WHEN** um jogo com `VencedorId != null` é carregado com `.Include(j => j.Vencedor)`
- **THEN** a navegação retorna a seleção vencedora

#### Scenario: Campos de grupos não impactados
- **WHEN** o jogo é da fase de grupos (campos eliminatórios null)
- **THEN** `GolsMandante` e `GolsVisitante` continuam operando como antes

---

### Requirement: Configuração fluente no AppDbContext para novos relacionamentos de Jogo
O `AppDbContext.OnModelCreating` SHALL configurar:

- `JogoOrigemMandanteId`: FK auto-referenciada para `Jogo` usando `.HasOne(j => j.JogoOrigemMandante).WithMany().HasForeignKey(j => j.JogoOrigemMandanteId).OnDelete(DeleteBehavior.NoAction)`.
- `JogoOrigemVisitanteId`: FK auto-referenciada para `Jogo` usando `.HasOne(j => j.JogoOrigemVisitante).WithMany().HasForeignKey(j => j.JogoOrigemVisitanteId).OnDelete(DeleteBehavior.NoAction)`.
- `VencedorId`: FK para `Selecao` usando `.HasOne(j => j.Vencedor).WithMany().HasForeignKey(j => j.VencedorId).OnDelete(DeleteBehavior.SetNull)`.

`Jogo` não SHALL declarar coleção inversa de jogos de origem. `Selecao` não SHALL declarar coleção de jogos vencidos. O `WithMany()` sem argumento é obrigatório para os três relacionamentos.

#### Scenario: Configuração sem ciclos de cascade
- **WHEN** a migração é gerada
- **THEN** não há erros de ciclo de cascade na configuração do banco

#### Scenario: Selecao pode ser deletada sem deletar jogos
- **WHEN** o vencedor de um jogo é deletado (cenário hipotético)
- **THEN** `VencedorId` é definido como `null` (SetNull) e o jogo persiste

## Context

O portal já possui páginas para todas as fases eliminatórias anteriores (Segunda Fase, Oitavas, Quartas, Semifinais). A arquitetura usa `FaseEliminatoriaService` como única camada de acesso a dados nas páginas Razor. A entidade `Jogo` possui campos auto-referenciais (`JogoOrigemMandanteId`, `JogoOrigemVisitanteId`) e `VencedorId` para propagação de resultados.

**Problema específico do Terceiro Lugar**: O jogo de Terceiro Lugar não utiliza os vencedores das Semifinais — utiliza os *perdedores*. O campo `JogoOrigemMandante.Vencedor` retorna o vencedor da Semifinal, não o participante do Terceiro Lugar. A resolução dos participantes exige lógica adicional.

**Problema do VencedorId no Terceiro Lugar**: O método `CalcularVencedor` resolve mandante como `SelecaoMandante ?? JogoOrigemMandante?.Vencedor`. Para o Terceiro Lugar, `JogoOrigemMandante.Vencedor` é o vencedor da Semifinal — não o perdedor que realmente joga. Chamar `SalvarResultadoAsync` existente para este jogo faria `VencedorId` apontar para o time errado.

## Goals / Non-Goals

**Goals:**
- Exibir Terceiro Lugar e Final com participantes resolvidos a partir das Semifinais
- Resolver participantes do Terceiro Lugar como perdedores das Semifinais
- Salvar VencedorId correto para o Terceiro Lugar (vencedor daquele jogo, não da Semifinal)
- Formulários de placar com regulamentar, prorrogação e pênaltis
- Painel do Campeão após a Final ser definida
- Seed idempotente para os dois jogos
- Imagens dos estádios no cabeçalho dos cards (URLs fixas fornecidas nos requisitos)

**Non-Goals:**
- Autenticação ou restrição de acesso
- Histórico de alterações de placar
- Notificações em tempo real
- Criação de nova migration ou nova entidade
- Alteração da lógica de `SalvarResultadoAsync` existente

## Decisions

### D1 — Método `ResolverPerdedor` separado do fluxo genérico

**Decisão**: Criar método público `ResolverPerdedor(Jogo jogoOrigem)` que compara `VencedorId` contra mandante/visitante do jogo de origem e retorna o outro.

**Alternativa descartada**: Parâmetro booleano `isPerdedor` no método existente — aumenta acoplamento e confunde o contrato.

**Razão**: O Terceiro Lugar é semanticamente diferente das demais fases. O método separado torna a intenção explícita e não contamina o fluxo genérico.

---

### D2 — Novo método `SalvarResultadoTerceiroLugarAsync` com participantes explícitos

**Decisão**: Criar método separado `SalvarResultadoTerceiroLugarAsync(int jogoId, int? mandanteId, int? visitanteId, gols...)` que carrega as seleções por ID e calcula o vencedor com os participantes corretos (os perdedores das Semifinais), sem tocar em `SalvarResultadoAsync`.

**Alternativa descartada**: Sobrecarga de `SalvarResultadoAsync` com parâmetros opcionais — arriscaria alterar o comportamento da chamada existente nas páginas de Semifinais.

**Alternativa descartada**: Alterar `CalcularVencedor` — viola a restrição "não alterar a lógica das Semi-Finais".

**Razão**: Encapsulamento claro; a lógica de pênaltis/prorrogação é reutilizada via método privado `CalcularVencedorComParticipantes(Jogo jogo, Selecao? mandante, Selecao? visitante)` extraído de `CalcularVencedor`.

---

### D3 — Includes explícitos no `GetJogosFinaisAsync`

**Decisão**: O método carrega `JogoOrigemMandante` e `JogoOrigemVisitante` com ThenInclude para `Vencedor`, `SelecaoMandante`, `SelecaoVisitante` e um segundo nível (`JogoOrigemMandante.JogoOrigemMandante.Vencedor`, `JogoOrigemMandante.JogoOrigemVisitante.Vencedor` e equivalentes).

**Razão**: `ResolverPerdedor` compara `VencedorId` com `SelecaoMandante.Id` e `SelecaoVisitante.Id` do jogo de origem. Sem esses includes, a comparação opera com `null` e retorna resultado incorreto. O segundo nível é necessário porque as Semifinais têm seus próprios `JogoOrigemMandante` (que são jogos de Quartas).

---

### D4 — Seed referencia Semifinais por `NumeroNaFase`

**Decisão**: `SeedJogosFinaisAsync` busca Semifinais por `NumeroNaFase` (1 e 2) e atribui `JogoOrigemMandante = semifinais[1]`, `JogoOrigemVisitante = semifinais[2]` para ambos os jogos finais.

**Razão**: Padrão já usado em Oitavas, Quartas e Semifinais — consistência.

---

### D5 — Estádios e datas conforme fontes oficiais

**Decisão**: Terceiro Lugar → Hard Rock Stadium, Miami, 18/07/2026 18:00 (de `fontes/copa2026_jogo_terceiro_lugar.txt`). Final → MetLife Stadium, Nova York/New Jersey, 19/07/2026 16:00.

**Nota sobre o horário da Final**: `fontes/copa2026_jogo_final.txt` e `fontes/copa2026_fases.txt` não registram o horário da Final. O horário 16:00 é derivado do calendário oficial FIFA e foi explicitamente indicado nos requisitos do projeto. O estádio MetLife Stadium é confirmado pela combinação de `fontes/copa2026_fases.txt` (Nova York) e `fontes/copa2026_cidades_sede_estadios.txt`.

**Razão**: Fonte oficial prevalece; onde ausente na fonte, o requisito do projeto é autoridade.

---

### D6 — URLs das imagens de estádio fixas nos artefatos da página

**Decisão**: As imagens dos estádios são referenciadas por URLs públicas fixas fornecidas nos requisitos:
- Terceiro Lugar: `https://digitalhub.fifa.com/transform/de6d7cbc-3a06-4540-8023-900f9b75c6ed/Saudi-Arabia-v-Uruguay-Group-H-FIFA-World-Cup-2026?&io=transform:fill,width:1024&quality=75`
- Final: `https://digitalhub.fifa.com/transform/931fdcec-f7f8-4301-88c8-74d46568eb6e/FWC-2026-MetLife-Stadium-football-300824?focuspoint=0.5,0.5&io=transform:fill,width:1024&quality=75`

Comportamento em caso de erro: `onerror="this.style.display='none'"` oculta a imagem sem quebrar o layout.

**Razão**: Não há campo de URL de imagem de estádio no modelo de dados. As URLs são estáticas e conhecidas em tempo de desenvolvimento.

---

### D7 — Títulos históricos como dicionário estático na página

**Decisão**: O número de títulos mundiais de cada seleção é mantido como `Dictionary<string, int>` hardcoded na página `Final.razor`, indexado por `CodigoPais` (ex: `BRA=5, GER=4, ITA=4, ARG=3, FRA=2, URU=2, ENG=1, ESP=1`). Seleções não listadas exibem `0`.

**Alternativa descartada**: Adicionar campo `TitulosHistoricos` ao modelo `Selecao` — violaria a restrição "não criar novas entidades" e "não alterar o banco de dados".

**Razão**: Os dados de títulos são históricos, estáticos e não precisam de persistência. O dicionário na página é suficiente e mantém o banco inalterado.

## Risks / Trade-offs

- **Includes EF Core profundos**: Para 2 jogos, o impacto de performance é irrelevante. → Aceitável.
- **Locale decimal em CSS**: `double.ToString()` usa pt-BR (vírgula). CSS exige ponto. → Usar `CultureInfo.InvariantCulture` nas interpolações de delay de animação.
- **Dependência de Semifinais para seed**: Se Semifinais não existirem, os jogos finais não são inseridos. → Guard defensivo com log de aviso.
- **URLs de imagem externas**: As imagens dependem do servidor FIFA. O `onerror` garante degradação sem quebrar a UI. → Aceitável.

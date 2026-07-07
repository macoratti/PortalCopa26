## 1. Modelo de Dados — Extensão da entidade Jogo

- [x] 1.1 Adicionar campos eliminatórios em `Models/Jogo.cs`: `JogoOrigemMandanteId`, `JogoOrigemVisitanteId`, `VencedorId`, `NumeroNaFase`, `GolsMandanteProrrogacao`, `GolsVisitanteProrrogacao`, `GolsMandantePenaltis`, `GolsVisitantePenaltis` (todos nullable)
- [x] 1.2 Adicionar propriedades de navegação em `Jogo.cs`: `JogoOrigemMandante`, `JogoOrigemVisitante`, `Vencedor` (do tipo `Jogo?` e `Selecao?`)
- [x] 1.3 Configurar FKs auto-referenciadas em `AppDbContext.OnModelCreating`: usar `.HasOne(j => j.JogoOrigemMandante).WithMany().HasForeignKey(j => j.JogoOrigemMandanteId).OnDelete(DeleteBehavior.NoAction)` (idem para `JogoOrigemVisitante`); configurar `VencedorId` com `.HasOne(j => j.Vencedor).WithMany().HasForeignKey(j => j.VencedorId).OnDelete(DeleteBehavior.SetNull)` — `WithMany()` sem argumento é obrigatório pois `Jogo` e `Selecao` não declaram coleção inversa para esses relacionamentos
- [x] 1.4 Gerar migração EF Core: `dotnet ef migrations add EliminatorioModel`
- [x] 1.5 Verificar migration gerada — confirmar 8 novas colunas nullable e 3 novas FKs sem erro de cascade

## 2. Serviço Eliminatório

- [x] 2.1 Criar `Services/FaseEliminatoriaService.cs` com método `CalcularVencedor(Jogo jogo): Selecao?` seguindo as 7 regras de determinação do vencedor (regulamentar → prorrogação → pênaltis)
- [x] 2.2 Implementar `SalvarResultadoAsync(int jogoId, int? golsMandante, int? golsVisitante, int? golsMandanteProrrogacao, int? golsVisitanteProrrogacao, int? golsMandantePenaltis, int? golsVisitantePenaltis)` — persiste resultado e recalcula `VencedorId`
- [x] 2.3 Implementar `GetJogosEliminatoriosAsync(string fase): List<JogoEliminatorioDto>` — retorna jogos da fase com participantes resolvidos dinamicamente (lê `JogoOrigemMandante.VencedorId` e `JogoOrigemVisitante.VencedorId`)
- [x] 2.4 Criar `Models/JogoEliminatorioDto.cs` com: `JogoId`, `Fase`, `NumeroNaFase`, `MandanteNome`, `VisitanteNome`, `MandantePlaceholder`, `VisitantePlaceholder`, `Estadio`, `Cidade`, `DataHora`, `GolsMandante`, `GolsVisitante`, `GolsMandanteProrrogacao`, `GolsVisitanteProrrogacao`, `GolsMandantePenaltis`, `GolsVisitantePenaltis`, `VencedorNome`
- [x] 2.5 Registrar `FaseEliminatoriaService` no DI em `Program.cs`

## 3. Seed Data

- [x] 3.1 Implementar `SeedJogosSegundaFase(AppDbContext context, List<EstadioSede> estadios, List<Selecao> selecoes)` em `SeedData.cs` com os 16 jogos oficiais do arquivo `fontes/copa2026_jogos_segunda_fase.txt`, mapeando seleções por `CodigoPais` (não por nome — evita divergência entre nomes no arquivo fonte e no banco; ex.: "Bósnia" no fonte = `CodigoPais "BIH"`) e estádios por cidade (Levi's Stadium usa `Cidade = "San Francisco"` mesmo que o fonte diga "Santa Clara")
- [x] 3.2 Implementar `SeedJogosOitavas(AppDbContext context)` em `SeedData.cs` — consulta jogos da Segunda Fase por `NumeroNaFase` e cria os 8 confrontos com `JogoOrigemMandanteId`/`JogoOrigemVisitanteId` conforme `fontes/copa2026_jogos_oitavas.txt`
- [x] 3.3 Integrar os dois métodos em `SeedData.InitializeAsync` com guardas independentes: `if (!await context.Jogos.AnyAsync(j => j.Fase == "Segunda Fase"))` e `if (!await context.Jogos.AnyAsync(j => j.Fase == "Oitavas"))`. Em re-execução (banco já populado com grupos mas sem Segunda Fase), o bloco `if (!Grupos.Any())` não roda — carregar `estadios` e `selecoes` via `context.EstadioSedes.ToListAsync()` e `context.Selecoes.ToListAsync()` antes de invocar `SeedJogosSegundaFase`, fora daquele bloco
- [x] 3.4 Mapear cidades/estádios das Oitavas e Segunda Fase para `EstadioSede` existente: "Azteca" → "Estádio Azteca" (Cidade do México), "Vancouver Place" → "BC Place" (Vancouver), "Seattle Field" → "Lumen Field" (Seattle), "Nova Jersey" → MetLife Stadium (`Cidade = "Nova York/New Jersey"`), "Santa Clara" → Levi's Stadium (`Cidade = "San Francisco"`)

## 4. Página Fase2

- [x] 4.1 Criar `Components/Pages/Fase2.razor` com rota `@page "/fase2"`, injetando `FaseEliminatoriaService`
- [x] 4.2 Implementar layout da página seguindo `../prototipo/jogos.html` — cards de jogo com: bandeiras, seleções, estádio, cidade, data, horário de Brasília, placar
- [x] 4.3 Adicionar formulário inline de entrada de resultado por jogo: campos para gols (regulamentar, prorrogação, pênaltis) com lógica condicional (prorrogação aparece só se regulamentar empatado, pênaltis só se prorrogação empatada)
- [x] 4.4 Implementar handler `SalvarResultado` que chama `FaseEliminatoriaService.SalvarResultadoAsync` e recarrega os dados
- [x] 4.5 Validar: pênaltis com valores iguais não são aceitos (mensagem de erro inline)

## 5. Página Oitavas

- [x] 5.1 Criar `Components/Pages/Oitavas.razor` com rota `@page "/oitavas"`, injetando `FaseEliminatoriaService`
- [x] 5.2 Implementar layout seguindo `../prototipo/jogos.html` — cards com: participantes (ou placeholder "Venc. Jogo N – Segunda Fase"), estádio, cidade, data, horário de Brasília
- [x] 5.3 Exibir participante resolvido quando `VencedorId != null`, ou placeholder quando `null`
- [x] 5.4 Exibir placar se jogo de Oitava já tiver resultado; caso contrário exibir "x"

## 6. Navegação

- [x] 6.1 Adicionar item "Fase 2" ao `NavMenu` (ou componente de menu equivalente) com `href="/fase2"`
- [x] 6.2 Adicionar item "Oitavas" ao `NavMenu` com `href="/oitavas"`

## 7. Verificação

- [x] 7.1 Excluir `.db` de desenvolvimento e executar a aplicação — confirmar que 16 jogos da Segunda Fase e 8 das Oitavas são criados corretamente no seed
- [x] 7.2 Verificar página Fase2: 16 jogos exibidos com seleções, estádio, cidade, data e horário corretos
- [x] 7.3 Verificar página Oitavas: 8 confrontos exibidos com placeholders ("A definir") antes de resultados serem informados
- [ ] 7.4 Informar resultado de um jogo da Segunda Fase e confirmar que a Oitava correspondente atualiza automaticamente o nome da seleção
- [ ] 7.5 Alterar resultado já salvo e confirmar que o vencedor é recalculado corretamente na página Oitavas

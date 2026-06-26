## Why

O portal possui fundação, landing page e listagem de jogos implementados, mas o Simulador — funcionalidade central para engajamento do usuário — ainda não existe. Implementar o simulador da fase de grupos permite que o usuário informe placares, veja a classificação calculada em tempo real e retome a simulação em qualquer momento.

## What Changes

- Nova rota `/simulador` com página Blazor do simulador
- Novos componentes: `SimuladorGrupo`, `SimuladorJogo`, `ClassificacaoGrupo`, `SimuladorResumo`
- Novo `SimuladorService` com lógica de classificação e critérios de desempate (RN-01)
- Persistência automática da simulação atual no SQLite (sem exigir nome)
- Atualização do modelo `Simulacao`: campo `Nome` torna-se nullable (simulação atual não tem nome)
- Atualização do modelo `SimulacaoJogo`: `GolsMandante` e `GolsVisitante` tornam-se `int?` para distinguir "não informado" de "0"
- Nova migration EF Core para refletir as mudanças nas entidades de simulação

## Capabilities

### New Capabilities

- `simulador-service`: Serviço de simulação — carrega grupos e jogos, persiste placares automaticamente, calcula classificação aplicando os critérios RN-01 (pontos, saldo, gols, confronto direto, ranking FIFA)
- `simulador-pagina`: Página `/simulador` com tabs de grupo, componentes de entrada de placar e tabela de classificação ao vivo

### Modified Capabilities

- `domain-entities`: `Simulacao.Nome` torna-se `string?`; `SimulacaoJogo.GolsMandante` e `GolsVisitante` tornam-se `int?`

## Impact

- `Models/Simulacao.cs` — `Nome` nullable
- `Models/SimulacaoJogo.cs` — `GolsMandante`, `GolsVisitante` nullable
- `Data/AppDbContext.cs` — sem mudança estrutural; nova migration necessária
- `Services/SimuladorService.cs` — novo arquivo
- `Components/Pages/Simulador/` — novos componentes Razor
- `Program.cs` — registro do `SimuladorService`
- `Components/Layout/NavMenu.razor` — link "Simulador" para `/simulador`

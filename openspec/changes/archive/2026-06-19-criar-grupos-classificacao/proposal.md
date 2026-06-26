## Why

A página Grupos ainda não existe no portal, e o protótipo estático (`grupos.html`) define a experiência visual esperada. A funcionalidade é essencial para que os usuários acompanhem a classificação oficial da fase de grupos em tempo real, com base nos resultados registrados diretamente na página — funcionalidade distinta e independente do Simulador já implementado.

## What Changes

- **Novo** `GruposService` com cálculo de classificação oficial baseado nos resultados da tabela `Jogos` (não `SimulacaoJogos`)
- **Nova** página `Grupos.razor` com rota `/grupos`, navegação por abas para os 12 grupos, tabela de classificação completa, lista de jogos do grupo e edição de resultados oficiais
- **Novo** componente `GruposClassificacaoTabela.razor` — extensão/variante da tabela de classificação com colunas GP e GC adicionais, reaproveitando `ClassificacaoItemDto` existente
- **Novo** componente `GruposJogoItem.razor` para exibir cada jogo da fase de grupos com inputs de placar oficial
- **Nova** entrada no `NavMenu` linkando para `/grupos`
- Lógica de cálculo de classificação extraída em método compartilhável para evitar duplicação entre `GruposService` e `SimuladorService`

## Capabilities

### New Capabilities
- `grupos-classificacao`: Página de grupos com classificação oficial por grupo, navegação por abas, visualização e edição de resultados da fase de grupos, legenda de qualificação e botão de integração com o Simulador

### Modified Capabilities
- `simulador-service`: Extrair ou expor o método `CalcularClassificacao` de forma compartilhável para reutilização no `GruposService`, evitando duplicação da lógica de desempate

## Impact

- Novo arquivo: `Components/Pages/Grupos/Grupos.razor`
- Novo arquivo: `Components/Pages/Grupos/GruposClassificacaoTabela.razor`
- Novo arquivo: `Components/Pages/Grupos/GruposJogoItem.razor`
- Novo arquivo: `Services/GruposService.cs`
- Modificado: `Components/Layout/NavMenu.razor` (novo link `/grupos`)
- Modificado: `Program.cs` (registro de `GruposService`)
- Possível refactor: `Services/SimuladorService.cs` (extrair lógica de classificação para método interno reutilizável ou classe utilitária `ClassificacaoCalculator`)
- Sem impacto em: `SimulacaoJogos`, fluxo do Simulador, dados de seed existentes

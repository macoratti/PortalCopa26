## Why

O PortalCopa26 precisa de uma fundação sólida antes que qualquer funcionalidade de UI possa ser implementada. Criar a solução, configurar o stack tecnológico (.NET 10 Blazor, EF Core, SQLite) e definir as entidades do domínio agora garante que todas as features futuras partam de uma base consistente e bem estruturada.

## What Changes

- Criação da solução `PortalCopa26.slnx` e projeto Blazor Web App em `src/PortalCopa26/`
- Configuração do EF Core com SQLite como banco de dados local
- Definição do `AppDbContext` com todos os DbSets necessários
- Criação das entidades do domínio: `Grupo`, `Selecao`, `Jogador`, `Jogo`, `RankingFifa`, `Simulacao`, `SimulacaoJogo`
- Configuração de relacionamentos e constraints via Fluent API
- Implementação de SeedData com dados reais da Copa do Mundo 2026
- Registro de serviços no container de DI (DbContext, serviços futuros)
- Geração da migration inicial e criação do banco de dados

## Capabilities

### New Capabilities

- `project-foundation`: Solução .NET 10, projeto Blazor Web App e estrutura de pastas (Pages, Components, Models, Services, Data)
- `domain-entities`: Entidades do domínio Copa 2026 com relacionamentos mapeados via EF Core
- `database-setup`: DbContext, configuração SQLite, migrations e criação do banco
- `seed-data`: Carga inicial com seleções, grupos, jogadores, jogos e ranking FIFA da Copa 2026

### Modified Capabilities

## Impact

- Cria toda a estrutura `src/PortalCopa26/` do zero
- Adiciona dependências NuGet: `Microsoft.EntityFrameworkCore.Sqlite`, `Microsoft.EntityFrameworkCore.Design`
- Gera arquivo `copa2026.db` na raiz do projeto em runtime
- Todas as features de UI futuras dependem destas entidades e do DbContext

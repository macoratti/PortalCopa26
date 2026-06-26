## 1. Estrutura da Solução e Projeto

- [x] 1.1 Criar a estrutura de pastas `src/PortalCopa26/` na raiz do workspace
- [x] 1.2 Criar o projeto Blazor Web App `PortalCopa26` com `dotnet new blazor` em `src/PortalCopa26/PortalCopa26/`
- [x] 1.3 Criar a solução `PortalCopa26.slnx` em `src/PortalCopa26/` e adicionar o projeto
- [x] 1.4 Criar as pastas `Models/`, `Services/`, `Data/`, `Pages/`, `Components/` dentro do projeto
- [x] 1.5 Verificar que `dotnet build` compila sem erros

## 2. Pacotes NuGet

- [x] 2.1 Adicionar `Microsoft.EntityFrameworkCore.Sqlite` ao projeto
- [x] 2.2 Adicionar `Microsoft.EntityFrameworkCore.Design` ao projeto
- [x] 2.3 Verificar versões compatíveis com .NET 10

## 3. Entidades do Domínio

- [x] 3.1 Criar `Models/Grupo.cs` com propriedades `Id`, `Nome`, `Descricao` e coleção `Selecoes`
- [x] 3.2 Criar `Models/Selecao.cs` com propriedades `Id`, `Nome`, `CodigoPais`, `Confederacao`, `GrupoId`, `UrlBandeira` e coleções de navegação
- [x] 3.3 Criar `Models/Jogador.cs` com propriedades `Id`, `Nome`, `Posicao`, `Idade`, `Gols`, `ParticipacoesCopas`, `SelecaoId` e navegação `Selecao`
- [x] 3.4 Criar `Models/Jogo.cs` com propriedades `Id`, `DataHora`, `Estadio`, `Cidade`, `Fase`, `GrupoId`, `SelecaoCasaId`, `SelecaoForaId`, `GolsCasa`, `GolsFora` e navegações
- [x] 3.5 Criar `Models/RankingFifa.cs` com propriedades `Id`, `Posicao`, `SelecaoNome`, `CodigoPais`, `Pontuacao`, `Confederacao`
- [x] 3.6 Criar `Models/Simulacao.cs` com propriedades `Id`, `Nome`, `DataCriacao`, `Descricao` e coleção `Jogos`
- [x] 3.7 Criar `Models/SimulacaoJogo.cs` com propriedades `Id`, `SimulacaoId`, `JogoId`, `GolsCasa`, `GolsFora` e navegações

## 4. DbContext e Configuração EF Core

- [x] 4.1 Criar `Data/AppDbContext.cs` com todos os DbSets (`Grupos`, `Selecoes`, `Jogadores`, `Jogos`, `RankingFifa`, `Simulacoes`, `SimulacoesJogos`)
- [x] 4.2 Configurar relacionamento `Selecao → Grupo` (N:1, `OnDelete: Restrict`) via Fluent API em `OnModelCreating`
- [x] 4.3 Configurar relacionamento `Jogador → Selecao` (N:1) via Fluent API
- [x] 4.4 Configurar relacionamentos `Jogo → SelecaoCasa` e `Jogo → SelecaoFora` sem cascade delete via Fluent API
- [x] 4.5 Configurar relacionamento `Jogo → Grupo` (nullable FK) via Fluent API
- [x] 4.6 Configurar relacionamentos `SimulacaoJogo → Simulacao` e `SimulacaoJogo → Jogo` via Fluent API
- [x] 4.7 Adicionar string de conexão `"DefaultConnection": "Data Source=copa2026.db"` em `appsettings.json`

## 5. Registro de Serviços e Startup

- [x] 5.1 Registrar `AppDbContext` com `AddDbContext` e `UseSqlite` lendo `ConnectionStrings:DefaultConnection` em `Program.cs`
- [x] 5.2 Adicionar chamada para aplicar migrations automaticamente no startup (`app.Services.CreateScope()` + `context.Database.MigrateAsync()`)

## 6. Migration Inicial

- [x] 6.1 Executar `dotnet ef migrations add InitialCreate` para gerar a migration inicial em `Data/Migrations/`
- [x] 6.2 Verificar que a migration gerada contém `CreateTable` para todas as 7 tabelas
- [x] 6.3 Executar `dotnet ef database update` para validar a migration localmente

## 7. SeedData

- [x] 7.1 Criar `Data/SeedData.cs` com método estático `Initialize(AppDbContext context)`
- [x] 7.2 Implementar seed dos 8 grupos (Grupo A até Grupo H) com verificação `if (!context.Grupos.Any())`
- [x] 7.3 Implementar seed das 32 seleções com `Nome`, `CodigoPais`, `Confederacao`, `GrupoId` e `UrlBandeira`
- [x] 7.4 Implementar seed dos 48 jogos da fase de grupos com `DataHora`, `Estadio`, `Cidade`, `Fase`, `SelecaoCasaId`, `SelecaoForaId`
- [x] 7.5 Implementar seed do ranking FIFA com top 32 seleções (posição, pontuação, confederação)
- [x] 7.6 Implementar seed dos elencos com pelo menos 5 jogadores por seleção principal (cobrindo Goleiro, Defensor, Meio-campista, Atacante)
- [x] 7.7 Chamar `SeedData.Initialize(context)` no startup, após aplicar migrations

## 8. Validação Final

- [x] 8.1 Executar `dotnet run` e verificar que a aplicação inicia sem erros
- [x] 8.2 Verificar que o arquivo `copa2026.db` foi criado com todas as tabelas
- [x] 8.3 Verificar via SQLite browser ou query que os dados de seed foram inseridos corretamente
- [x] 8.4 Reiniciar a aplicação e confirmar que nenhum dado duplicado foi inserido

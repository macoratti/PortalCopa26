## ADDED Requirements

### Requirement: AppDbContext configurado com SQLite
O sistema SHALL conter um `AppDbContext` derivado de `DbContext` com DbSets para todas as entidades e string de conexão SQLite configurada via `appsettings.json`.

#### Scenario: DbSets declarados para todas as entidades
- **WHEN** `AppDbContext` é inspecionado
- **THEN** ele expõe: `Grupos`, `Selecoes`, `Jogadores`, `Jogos`, `RankingFifa`, `Simulacoes`, `SimulacoesJogos` como `DbSet<T>`

#### Scenario: String de conexão lida do appsettings
- **WHEN** `Program.cs` é inspecionado
- **THEN** o DbContext é registrado com `options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection"))`

#### Scenario: appsettings contém connection string
- **WHEN** `appsettings.json` é inspecionado
- **THEN** existe a chave `ConnectionStrings:DefaultConnection` com valor `"Data Source=copa2026.db"`

### Requirement: Migration inicial gerada
O sistema SHALL conter uma migration EF Core inicial com o nome `InitialCreate` que cria todas as tabelas do domínio.

#### Scenario: Migration InitialCreate existe no projeto
- **WHEN** a pasta `Data/Migrations/` é inspecionada
- **THEN** existe um arquivo de migration com nome contendo `InitialCreate`

#### Scenario: Migration cria todas as tabelas esperadas
- **WHEN** a migration `InitialCreate` é inspecionada
- **THEN** ela contém operações `CreateTable` para: `Grupos`, `Selecoes`, `Jogadores`, `Jogos`, `RankingFifa`, `Simulacoes`, `SimulacoesJogos`

### Requirement: Banco de dados criado automaticamente no startup
O sistema SHALL aplicar migrations pendentes automaticamente quando a aplicação inicia, criando o banco SQLite se não existir.

#### Scenario: Banco criado na primeira execução
- **WHEN** a aplicação é executada pela primeira vez (sem `copa2026.db`)
- **THEN** o arquivo `copa2026.db` é criado na pasta de execução e todas as tabelas estão presentes

#### Scenario: Startup não falha se banco já existe
- **WHEN** a aplicação é executada com `copa2026.db` já existente e atualizado
- **THEN** a aplicação inicia normalmente sem erros de migration

### Requirement: DbContext registrado no container de DI
O sistema SHALL registrar `AppDbContext` como serviço scoped no container de injeção de dependência do ASP.NET Core.

#### Scenario: DbContext injetável em componentes e serviços
- **WHEN** um serviço ou componente Blazor declara `AppDbContext` no construtor
- **THEN** o container de DI resolve a dependência corretamente com lifetime scoped

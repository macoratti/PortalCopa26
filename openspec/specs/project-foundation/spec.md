## ADDED Requirements

### Requirement: Solução e projeto Blazor criados na estrutura correta
O sistema SHALL conter uma solução `PortalCopa26.slnx` e um projeto `PortalCopa26` do tipo Blazor Web App (.NET 10) localizados em `src/PortalCopa26/` conforme estrutura definida em CLAUDE.md.

#### Scenario: Estrutura de pastas criada
- **WHEN** o desenvolvedor clona o repositório e acessa `src/PortalCopa26/`
- **THEN** as pastas `Pages/`, `Components/`, `Models/`, `Services/` e `Data/` existem dentro do projeto

#### Scenario: Solução abre e compila sem erros
- **WHEN** o desenvolvedor executa `dotnet build` na raiz da solução
- **THEN** a build conclui com 0 erros e 0 warnings críticos

#### Scenario: Aplicação inicia corretamente
- **WHEN** o desenvolvedor executa `dotnet run` no projeto
- **THEN** a aplicação sobe em `https://localhost:5001` (ou porta padrão) e retorna HTTP 200 na rota raiz

### Requirement: Pacotes NuGet configurados
O projeto SHALL referenciar os pacotes necessários para EF Core com SQLite e ferramentas de design.

#### Scenario: Pacotes EF Core presentes no .csproj
- **WHEN** o desenvolvedor inspeciona o arquivo `.csproj`
- **THEN** `Microsoft.EntityFrameworkCore.Sqlite` e `Microsoft.EntityFrameworkCore.Design` estão referenciados com versões compatíveis com .NET 10

### Requirement: Estrutura de namespaces preparada para migração futura
O código SHALL usar namespaces que reflitam a estrutura de pastas (`PortalCopa26.Models`, `PortalCopa26.Data`, `PortalCopa26.Services`), permitindo extração futura para projetos separados sem renomear tipos.

#### Scenario: Namespace correto nos arquivos de entidade
- **WHEN** qualquer arquivo em `Models/` é inspecionado
- **THEN** o namespace declarado é `PortalCopa26.Models`

#### Scenario: Namespace correto nos arquivos de dados
- **WHEN** qualquer arquivo em `Data/` é inspecionado
- **THEN** o namespace declarado é `PortalCopa26.Data`

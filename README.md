# PortalCopa26 ⚽🏆

> Portal informativo e interativo da Copa do Mundo FIFA 2026, desenvolvido com .NET 10 e Blazor Web App durante o mini-curso **Spec-Driven Development na prática com OpenSpec e Claude Code**.

Aplicação criada utilizando Inteligência Artificial para especificar, implementar e evoluir funcionalidades de forma incremental e orientada por especificações.

---

## Descrição

O **PortalCopa26** é uma aplicação web que reúne, em um único lugar, todas as informações do maior torneio de futebol do planeta. Permite consultar jogos, grupos, seleções e ranking FIFA, além de simular resultados da fase de grupos e acompanhar o avanço do mata-mata jogo a jogo.

A aplicação é inteiramente construída sobre dados oficiais da Copa do Mundo 2026 — 48 seleções, 12 grupos, 16 estádios e 102 partidas — sem inventar confrontos, datas ou resultados.

---

## Objetivo

| Capacidade | Descrição |
|---|---|
| Consulta de Jogos | Listagem completa dos 102 jogos com filtros por fase e data |
| Grupos | Classificação em tempo real dos 12 grupos |
| Seleções | Perfil das 48 seleções com elenco e técnico |
| Ranking FIFA | Top 48 com gráfico e pesquisa |
| Simulador | Simule a fase de grupos e veja a classificação calculada instantaneamente |
| Mata-Mata | Acompanhe e registre resultados das fases eliminatórias até a Final |

---

## Tecnologias

| Camada | Tecnologia |
|---|---|
| Framework | .NET 10 / Blazor Web App |
| Renderização | InteractiveServer (SignalR) |
| ORM | Entity Framework Core 10 |
| Banco de dados | SQLite |
| Front-end | Bootstrap 5 · CSS Scoped |
| Gráficos | Chart.js via JSInterop |
| Flags & imagens | FIFA API · FIFA Digital Hub |
| Metodologia | Spec-Driven Development (SDD) |
| Ferramentas SDD | OpenSpec · Claude Code |

---

## Arquitetura

A aplicação segue uma arquitetura de **projeto único em camadas lógicas**, desenhada para facilitar uma futura migração para camadas físicas sem grandes refatorações.

```
Blazor Pages / Components
        │
        ▼
    Services  ◄── injeção de dependência nativa do ASP.NET Core
        │
        ▼
  AppDbContext (EF Core)
        │
        ▼
     SQLite
```

**Regras arquiteturais em vigor:**

- Nenhuma página ou componente Razor acessa `DbContext` diretamente — todo acesso é mediado por serviços
- Serviços são registrados como `Scoped` alinhados ao ciclo de vida do SignalR
- Dados do torneio são carregados via `SeedData.InitializeAsync` no startup, com guardas idempotentes por fase
- Simulações ficam isoladas em tabelas próprias e nunca contaminam os dados oficiais

---

## Estrutura de Pastas

```
src/PortalCopa26/PortalCopa26/
├── Components/
│   ├── Layout/
│   │   ├── MainLayout.razor        # Layout raiz com NavMenu e footer
│   │   └── NavMenu.razor           # Barra de navegação responsiva
│   └── Pages/
│       ├── LandingPage/            # Hero, estatísticas, próximos jogos, gráfico ranking
│       ├── Jogos/                  # Lista de jogos com filtros
│       ├── Grupos/                 # Tabelas de classificação dos grupos
│       ├── Selecoes/               # Cards, filtros, modal de elenco
│       ├── Ranking/                # Top 3, tabela completa, pesquisa
│       ├── Simulador/              # Simulador da fase de grupos
│       ├── Fase2/                  # Segunda Fase (32 avos)
│       ├── Oitavas/                # Oitavas de Final
│       ├── Quartas/                # Quartas de Final
│       ├── Semifinais/             # Semifinais
│       └── Final/                  # Terceiro Lugar + Grande Final
├── Data/
│   ├── AppDbContext.cs             # Contexto EF Core com fluent API completa
│   ├── SeedData.cs                 # Seed idempotente de todas as fases
│   └── Migrations/                 # Migrations geradas pelo EF Core
├── Models/                         # Entidades e DTOs
├── Services/                       # Lógica de negócio e acesso a dados
└── wwwroot/                        # CSS global, Bootstrap 5, Chart.js
```

```
openspec/
├── specs/                          # Especificações vivas por capacidade
└── changes/archive/                # Histórico de mudanças implementadas

fontes/                             # Dados oficiais do torneio (fonte da verdade)
docs/                               # Documentação de regras e estrutura de dados
```

---

## Funcionalidades Implementadas

### Landing Page — `/`

- Hero section com logo da Copa 2026
- Painel de estatísticas: 48 seleções, 12 grupos, 16 estádios, 102 jogos
- Próximos jogos do torneio
- Gráfico de barras com Top 10 do Ranking FIFA (Chart.js + JSInterop)
- Painel de acesso rápido ao simulador

### Jogos — `/jogos`

- Listagem de todos os 102 jogos
- Agrupamento por data
- Filtros por fase e rodada
- Exibição de bandeiras via API oficial da FIFA

### Grupos — `/grupos`

- Tabelas de classificação dos 12 grupos (A–L)
- Colunas: J, V, E, D, GP, GC, SG, Pts
- Indicadores visuais de classificação (avança, wildcard, eliminado)

### Seleções — `/selecoes`

- Cards de todas as 48 seleções com bandeira, confederação e grupo
- Filtro por confederação (CONMEBOL, UEFA, CONCACAF, CAF, AFC, OFC)
- Modal de detalhes com elenco completo (posição, idade, gols pela seleção) e técnico
- Dados de jogadores carregados dinamicamente do arquivo de fontes

### Ranking FIFA — `/ranking`

- Tabela completa das 48 seleções participantes com posição e pontuação
- Destaque visual para o Top 3
- Pesquisa em tempo real por nome de seleção

### Simulador — `/simulador`

- Simulação da fase de grupos com 72 jogos
- Placares inseridos interativamente por grupo (A até L)
- Classificação recalculada em tempo real com critérios de desempate oficiais
- Resultados persistidos em banco de dados (sobrevivem ao reload e ao reinício da aplicação)
- Ações: Limpar Grupo · Limpar Tudo
- Contador de jogos simulados

### Mata-Mata Completo

| Página | Rota | Jogos | Participantes |
|---|---|---|---|
| Segunda Fase | `/fase2` | 16 | 32 — top 2 de cada grupo + 8 melhores 3ºs |
| Oitavas de Final | `/oitavas` | 8 | 16 vencedores da 2ª fase |
| Quartas de Final | `/quartas` | 4 | 8 vencedores das oitavas |
| Semifinais | `/semifinais` | 2 | 4 vencedores das quartas |
| Terceiro Lugar | `/final` | 1 | 2 perdedores das semifinais |
| Grande Final | `/final` | 1 | 2 vencedores das semifinais |

**Funcionalidades de cada fase:**

- Exibição de bandeiras e nomes das seleções (ou placeholder dinâmico enquanto não há resultado anterior)
- Formulário de placar: Tempo Regulamentar · Prorrogação · Pênaltis
- Validações: prorrogação só disponível quando há empate no regulamentar; pênaltis só quando persiste o empate após a prorrogação; resultado dos pênaltis não pode empatar
- Botões Salvar / Editar / Limpar
- Propagação automática de vencedores para a fase seguinte via FKs auto-referenciadas no modelo `Jogo`

**Painel do Campeão (página Final):**

- Exibido automaticamente quando a Grande Final tem resultado
- Fundo dourado, troféu animado, bandeira ampliada
- Nome da seleção campeã e contagem de títulos mundiais
- Animação de confete

---

## Fluxo do Simulador da Copa

```
Usuário digita placar
        │
        ▼
SimuladorService.SalvarPlacarAsync()
        │  ─── persiste em SimulacaoJogos (banco)
        ▼
ClassificacaoCalculator.Calcular()
        │  ─── pontos → saldo de gols → gols pró
        │       → confronto direto (H2H) → ranking FIFA
        ▼
ClassificacaoItemDto[] com StatusClassificacao
        │  ─── Avanca | Wildcard | Eliminado
        ▼
Tabela atualizada na tela (sem reload de página)
```

**Critérios de desempate implementados (ordem):**

1. Pontos
2. Confronto direto — pontos no H2H
3. Saldo de gols no H2H
4. Gols marcados no H2H
5. Saldo de gols geral
6. Gols marcados geral
7. Posição no Ranking FIFA

---

## Regras de Propagação do Mata-Mata

O mata-mata utiliza **FKs auto-referenciadas** na entidade `Jogo`:

```
Jogo {
    JogoOrigemMandanteId  → FK para o jogo cujo vencedor joga como mandante
    JogoOrigemVisitanteId → FK para o jogo cujo vencedor joga como visitante
    VencedorId            → FK para a Selecao vencedora (calculada e persistida)
}
```

**Fluxo de propagação:**

```
Resultado salvo em Oitava 1
        │
        ▼
FaseEliminatoriaService.SalvarResultadoAsync()
        │  ─── calcula VencedorId:
        │       regulamentar → prorrogação → pênaltis
        ▼
VencedorId gravado no banco
        │
        ▼
GetJogosEliminatoriosAsync("Quartas")
        │  ─── inclui JogoOrigemMandante.Vencedor
        │       e JogoOrigemVisitante.Vencedor
        ▼
Placeholder substituído automaticamente
        (ex: "Venc. Oitavas 1" → "Brasil")
```

**Caso especial — Terceiro Lugar:**

O Terceiro Lugar é disputado pelos **perdedores** das Semifinais. Para evitar atribuir o `VencedorId` incorretamente, o serviço usa `SalvarResultadoTerceiroLugarAsync`, que recebe os IDs explícitos dos perdedores e calcula o vencedor com base nesses times — não nos vencedores das Semifinais.

```
ResolverPerdedor(jogoSemifinal)
    ─── compara VencedorId com mandante e visitante
    ─── retorna o time que NÃO venceu

ResolverParticipantesTerceiroLugar(jogoTerceiro)
    ─── chama ResolverPerdedor para cada jogo de origem
    ─── retorna (perdedor SF1, perdedor SF2)
```

---

## Como Executar o Projeto

### Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- Git

### Passos

```bash
# 1. Clonar o repositório
git clone <url-do-repositorio>
cd copa2026/prd

# 2. Entrar na pasta do projeto
cd src/PortalCopa26

# 3. Restaurar dependências e executar
dotnet run --project PortalCopa26

# 4. Acessar no navegador
# http://localhost:5173
```

O banco de dados SQLite (`copa2026.db`) é criado e populado automaticamente no primeiro startup. Nenhuma configuração adicional é necessária.

### Recriar o banco de dados

Para recriar os dados do zero, apague o arquivo `copa2026.db` e reinicie a aplicação. O seed executará novamente, repovoando todas as tabelas a partir dos arquivos da pasta `fontes/`.

---

## Capturas de Tela Sugeridas

| Tela | Rota | Conteúdo sugerido |
|---|---|---|
| Landing Page | `/` | Hero + gráfico de ranking + painel do simulador |
| Jogos | `/jogos` | Lista de jogos com bandeiras e placares |
| Grupos | `/grupos` | Tabela de classificação com indicadores de avanço |
| Seleções | `/selecoes` | Grid de cards com modal de elenco aberto |
| Ranking FIFA | `/ranking` | Top 3 em destaque + tabela com pesquisa ativa |
| Simulador | `/simulador` | Grupo com placares preenchidos e classificação calculada |
| Oitavas | `/oitavas` | Cards com times propagados |
| Final | `/final` | Painel do campeão com confete e troféu dourado |

---

## Próximas Evoluções

### Funcionalidades previstas

- **Fase de grupos oficial** — exibição de resultados reais separados dos simulados
- **Wildcard automático** — cálculo dos 8 melhores terceiros colocados para popular a Segunda Fase
- **Chaveamento visual** — diagrama interativo do bracket completo do mata-mata
- **Estatísticas avançadas** — artilheiros, assistências, cartões por seleção

### Evoluções técnicas

- **Múltiplas simulações** — salvar e nomear diferentes cenários simulados
- **Migração para arquitetura em camadas** — separar a API do front-end (Blazor WASM)
- **Atualização automática de resultados** — integração com API oficial da FIFA
- **PWA** — instalação como aplicativo no dispositivo móvel

---

## Dados Oficiais

Todos os dados do torneio são carregados a partir dos arquivos da pasta `fontes/`:

| Arquivo | Conteúdo |
|---|---|
| `copa2026_grupos.txt` | 12 grupos com 4 seleções cada |
| `copa2026_cidades_sede_estadios.txt` | 16 estádios e cidades-sede |
| `copa2026_jogos_primeira_fase.txt` | 72 jogos da fase de grupos |
| `copa2026_fases.txt` | Estrutura das 6 fases do torneio |
| `copa2026_cabecas_chave.txt` | Cabeças de chave do sorteio |
| `copa2026_regras_negocio.txt` | Regras oficiais do torneio |
| `copa2026_ranking_fifa.txt` | Ranking FIFA das 48 seleções |
| `copa2026_selecoes_jogadores.txt` | Elencos das seleções |
| `copa2026_pais_tecnicos.txt` | Técnicos das seleções |

Nenhum dado é inventado ou estimado. Datas, horários, estádios e confrontos refletem exclusivamente as fontes oficiais.

---

## Sobre o Mini-Curso

Este repositório foi criado durante o mini-curso **Spec-Driven Development na prática com OpenSpec e Claude Code**, cujo objetivo é demonstrar como utilizar IA e metodologias orientadas por especificações no desenvolvimento de software real.

### O que é Spec-Driven Development (SDD)?

**Spec-Driven Development** é uma abordagem em que funcionalidades são implementadas a partir de especificações formais. Em vez de começar escrevendo código, seguimos o fluxo:

```
Ideia → Specification → Revisão → Implementação → Validação → Archive
```

Benefícios: maior clareza dos requisitos, menos ambiguidades, melhor alinhamento entre intenção e implementação, código mais consistente e fácil de manter.

### Fluxo SDD utilizado neste projeto

```
/opsx:propose   → cria Specification (proposal + design + specs + tasks)
       ↓
sdd-reviewer    → subagente revisa os artefatos antes da implementação
       ↓
/opsx:apply     → implementa as tarefas da Specification
       ↓
/opsx:archive   → arquiva a mudança concluída, sincronizando as specs principais
```

### Estrutura das Specifications

Cada mudança implementada possui sua própria specification em `openspec/changes/`:

```
openspec/
├── specs/                        # Especificações vivas (estado atual do sistema)
└── changes/
    ├── <change-ativa>/           # Change em andamento
    │   ├── proposal.md           # O quê e por quê
    │   ├── design.md             # Como (decisões técnicas)
    │   ├── specs/                # Requisitos por capacidade
    │   └── tasks.md              # Lista de tarefas
    └── archive/                  # Histórico de mudanças concluídas
        └── YYYY-MM-DD-<name>/
```

---

## Autor

**José Carlos Macoratti**

Microsoft MVP · [Canal YouTube @macoratti](https://www.youtube.com/@macoratti)

---

## Licença

Este projeto é disponibilizado para fins de estudo e aprendizado.

---

*Desenvolvido com .NET 10 · Blazor Web App · EF Core · SQLite · Bootstrap 5 · Chart.js · OpenSpec · Claude Code*

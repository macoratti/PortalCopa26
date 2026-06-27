# PortalCopa26 ⚽🏆

Aplicação desenvolvida durante o mini-curso **Spec-Driven Development na prática com OpenSpec e Claude Code**, utilizando Inteligência Artificial para especificar, implementar e evoluir uma aplicação real de forma incremental.

O projeto consiste em um portal dedicado à **Copa do Mundo FIFA 2026**, permitindo acompanhar jogos, grupos, seleções, ranking da FIFA e realizar simulações dos resultados da competição.

---

# Visão Geral

O **PortalCopa26** é uma aplicação desenvolvida com:

* .NET 10
* Blazor Web App
* ASP.NET Core
* Entity Framework Core 10
* SQLite
* Bootstrap 5
* Chart.js
* OpenSpec
* Claude Code

## Funcionalidades

* ✅ Landing Page
* ✅ Estatísticas da Copa
* ✅ Próximos Jogos
* ✅ Grupos e Classificação
* ✅ Simulador de Jogos
* ✅ Seleções Participantes
* ✅ Ranking FIFA
* 🚧 Funcionalidades futuras em evolução

---

# Objetivos do Projeto

O objetivo deste projeto é demonstrar, de forma prática, como utilizar:

* Spec-Driven Development (SDD)
* OpenSpec
* Claude Code
* Subagentes e Skills
* IA aplicada ao desenvolvimento de software

Todo o projeto foi desenvolvido utilizando uma abordagem orientada por especificações, onde a implementação é precedida pela criação e revisão de Specifications.

---

# O que é Spec-Driven Development (SDD)?

**Spec-Driven Development** é uma abordagem de desenvolvimento em que as funcionalidades são implementadas a partir de uma especificação formal.

Em vez de começar escrevendo código, seguimos o fluxo:

```text
Ideia
  ↓
Specification
  ↓
Planejamento
  ↓
Revisão
  ↓
Implementação
  ↓
Validação
```

Essa abordagem oferece diversos benefícios:

* Maior clareza dos requisitos;
* Menos ambiguidades;
* Melhor alinhamento entre intenção e implementação;
* Código mais consistente;
* Facilidade de manutenção e evolução.

---

# Estrutura das Specifications

Cada mudança no sistema possui sua própria specification contendo:

* `SPEC.md` → O que será implementado.
* `PLAN.md` → Estratégia de implementação.
* `TASKS.md` → Lista de tarefas necessárias.

---

# Utilizando o OpenSpec

O projeto utiliza o **OpenSpec** para gerenciar todo o fluxo de desenvolvimento orientado por Specifications.

## Criando uma nova Specification

```bash
/opsx:propose nome-da-mudanca
```

Exemplo:

```bash
/opsx:propose ranking-fifa
```

O comando gera:

* SPEC.md
* PLAN.md
* TASKS.md

Sem alterar o código da aplicação.

---

## Aplicando a Specification

```bash
/opsx:apply
```

Após revisar e aprovar a specification, esse comando implementa as mudanças no projeto.

---

## Arquivando uma mudança concluída

```bash
/opsx:archive
```

Após a funcionalidade ser implementada e validada, a specification é arquivada, preservando o histórico do projeto.

---

# Fluxo utilizado neste projeto

```text
Criar Specification
        ↓
/opsx:propose
        ↓
Revisão da Specification
        ↓
Subagente sdd-reviewer
        ↓
Implementação
        ↓
/opsx:apply
        ↓
Validação
        ↓
/opsx:archive
```

---

# Uso de IA no Projeto

O projeto também demonstra:

* Uso de contexto através de arquivos (`@arquivo`);
* Uso de Skills;
* Uso de Subagentes especializados;
* Integração com Claude Code;
* Desenvolvimento assistido por Inteligência Artificial.

---

# Estrutura do Projeto

```text
src/
└── PortalCopa26/
    ├── Components/
    ├── Pages/
    ├── Services/
    ├── Data/
    ├── Models/
    └── wwwroot/

openspec/
└── specs/
```

---

# Objetivo Educacional

Este repositório tem caráter educacional e foi criado para demonstrar, na prática, como utilizar:

* Spec-Driven Development;
* OpenSpec;
* Claude Code;
* IA aplicada ao desenvolvimento de software moderno.

---

## Autor

**José Carlos Macoratti**

Microsoft MVP
Canal YouTube: Macoratti
https://www.youtube.com/@macoratti

---

## Licença

Este projeto é disponibilizado apenas para fins de estudo e aprendizado.

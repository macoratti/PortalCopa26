## ADDED Requirements

### Requirement: Página Final exibe dois jogos
A página `/final` SHALL exibir dois cards de jogo: Terceiro Lugar (Perd. Semifinal 1 × Perd. Semifinal 2) e Grande Final (Venc. Semifinal 1 × Venc. Semifinal 2), com imagem do estádio, data/hora e participantes. O layout e estilo SHALL seguir o padrão do protótipo `../prototipo/jogos.html`.

#### Scenario: Antes dos resultados das Semifinais
- **WHEN** nenhuma Semifinal tem resultado registrado
- **THEN** ambos os cards exibem placeholders: "Perd. Semifinal 1", "Perd. Semifinal 2", "Venc. Semifinal 1", "Venc. Semifinal 2"

#### Scenario: Um vencedor de Semifinal conhecido
- **WHEN** apenas a Semifinal 1 tem vencedor definido
- **THEN** o card da Final exibe o nome da seleção vencedora como mandante e "Venc. Semifinal 2" como visitante

#### Scenario: Um perdedor de Semifinal conhecido
- **WHEN** apenas a Semifinal 1 tem vencedor definido (logo, perdedor conhecido)
- **THEN** o card do Terceiro Lugar exibe o nome do perdedor da Semifinal 1 como mandante e "Perd. Semifinal 2" como visitante

#### Scenario: Ambos os participantes conhecidos
- **WHEN** ambas as Semifinais têm resultado registrado
- **THEN** ambos os cards exibem bandeiras e nomes das seleções participantes sem placeholders

---

### Requirement: Formulário de placar no Terceiro Lugar e na Final
A página SHALL permitir ao usuário registrar o placar de cada jogo com campos para tempo regulamentar, prorrogação e pênaltis, seguindo as mesmas regras de validação já existentes no `FaseEliminatoriaService`.

#### Scenario: Formulário desabilitado sem participantes definidos
- **WHEN** pelo menos um participante não está definido
- **THEN** os campos do formulário estão desabilitados e o botão "Salvar" não pode ser acionado

#### Scenario: Registro de placar no regulamentar
- **WHEN** o usuário informa placar regulamentar e salva
- **THEN** `VencedorId` é calculado e persistido corretamente; a página atualiza sem recarregar

#### Scenario: Registro com prorrogação e pênaltis
- **WHEN** o regulamentar termina empatado e o usuário informa prorrogação e pênaltis
- **THEN** o vencedor é calculado pelos pênaltis e `VencedorId` é persistido corretamente

#### Scenario: Remoção de resultado
- **WHEN** o usuário clica em "Limpar"
- **THEN** todos os campos de placar são nulos, `VencedorId` volta a `null` e os placeholders do campeão desaparecem

#### Scenario: Alteração de placar
- **WHEN** o usuário altera um resultado já registrado
- **THEN** o vencedor é recalculado e o painel do campeão atualiza automaticamente

---

### Requirement: Resolução correta do VencedorId no Terceiro Lugar
Ao salvar o resultado do Terceiro Lugar, a página SHALL resolver os participantes (perdedores das Semifinais) via `ResolverParticipantesTerceiroLugar` e chamar `SalvarResultadoTerceiroLugarAsync` passando os IDs explícitos. O `VencedorId` SHALL apontar para o time que venceu o jogo do Terceiro Lugar — não para o vencedor da Semifinal de origem.

#### Scenario: Perdedor da Semifinal 1 vence o Terceiro Lugar
- **WHEN** o perdedor da Semifinal 1 marca mais gols que o perdedor da Semifinal 2
- **THEN** `VencedorId` do jogo de Terceiro Lugar aponta para o perdedor da Semifinal 1

#### Scenario: Vencedor resolvido corretamente nos pênaltis
- **WHEN** o Terceiro Lugar é decidido nos pênaltis
- **THEN** `VencedorId` aponta para o time com mais pênaltis convertidos, que é um perdedor de Semifinal

---

### Requirement: Painel do Campeão exibido após a Final
A página SHALL exibir um painel em destaque com fundo dourado, taça, bandeira em tamanho ampliado, nome da seleção campeã com fonte maior, quantidade de títulos mundiais e animação de confete quando a Final tiver vencedor definido. Os títulos mundiais SHALL ser lidos de um dicionário estático na página indexado por `CodigoPais` (sem campo no banco de dados).

#### Scenario: Final sem resultado
- **WHEN** `VencedorId` da Final é `null`
- **THEN** o painel do Campeão não é exibido

#### Scenario: Final com resultado definido
- **WHEN** `VencedorId` da Final está definido
- **THEN** o painel exibe: fundo dourado, taça (🏆), bandeira ampliada, nome da seleção campeã, número de títulos do dicionário estático (ex: BRA=5, GER=4, ITA=4, ARG=3, FRA=2, URU=2, ENG=1, ESP=1), animação de confete

#### Scenario: Resultado da Final alterado
- **WHEN** o usuário altera o resultado da Final
- **THEN** o painel do Campeão atualiza para refletir o novo vencedor

---

### Requirement: Imagens dos estádios no cabeçalho dos cards
A página SHALL exibir imagens fixas dos estádios no topo de cada card, usando as URLs fornecidas nos requisitos do projeto.

URLs:
- Terceiro Lugar: `https://digitalhub.fifa.com/transform/de6d7cbc-3a06-4540-8023-900f9b75c6ed/Saudi-Arabia-v-Uruguay-Group-H-FIFA-World-Cup-2026?&io=transform:fill,width:1024&quality=75`
- Final: `https://digitalhub.fifa.com/transform/931fdcec-f7f8-4301-88c8-74d46568eb6e/FWC-2026-MetLife-Stadium-football-300824?focuspoint=0.5,0.5&io=transform:fill,width:1024&quality=75`

#### Scenario: Imagem carregada com sucesso
- **WHEN** a página é carregada e as URLs estão acessíveis
- **THEN** cada card exibe a imagem do respectivo estádio no cabeçalho

#### Scenario: Imagem indisponível
- **WHEN** a URL da imagem retorna erro
- **THEN** o elemento de imagem é ocultado via `onerror="this.style.display='none'"` e o cabeçalho exibe somente o nome e data do estádio

---

### Requirement: NavMenu com link para a página Final
O componente `NavMenu.razor` SHALL incluir um link "Final" após "Semifinais".

#### Scenario: Navegação para a página Final
- **WHEN** o usuário clica em "Final" no menu
- **THEN** a página `/final` é carregada corretamente

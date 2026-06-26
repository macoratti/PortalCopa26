## ADDED Requirements

### Requirement: Hero section exibe apresentação visual do portal
O componente `HeroSection.razor` SHALL renderizar uma seção hero com fundo escuro gradiente contendo: (1) bloco de texto à esquerda com eyebrow "Copa do Mundo FIFA", título principal, descrição e dois botões de ação; (2) logo FIFA 2026 centralizado; (3) cards dos 3 países-sede à direita.

#### Scenario: Hero renderiza com todos os elementos visuais
- **WHEN** o componente é renderizado na página Home
- **THEN** exibe o título "O Mundo inteiro no seu portal", o logo FIFA via `https://api.fifa.com/api/v3/picture/tournaments-sq-4/285023`, e os 3 host cards (USA, CAN, MEX) com respectivas bandeiras da API FIFA

#### Scenario: Botões de ação redirecionam para as páginas corretas
- **WHEN** o usuário clica em "Abrir Simulador"
- **THEN** é redirecionado para `/simulador`
- **WHEN** o usuário clica em "Ver Jogos"
- **THEN** é redirecionado para `/jogos`

#### Scenario: Fallback visual quando imagens FIFA não carregam
- **WHEN** a API FIFA não responde e as imagens de bandeira/logo falham
- **THEN** o elemento de imagem é ocultado e um fallback (span ou div) é exibido sem quebrar o layout

## ADDED Requirements

### Requirement: Painel CTA encoraja o usuário a usar o simulador
O componente `SimuladorPainel.razor` SHALL exibir um card com fundo escuro (gradiente azul-navy), ícone 🎮, título "Simule a Copa!", texto descritivo e dois botões: "Iniciar Simulação" (dourado, link para `/simulador`) e "Ver Grupos" (outline, link para `/grupos`).

#### Scenario: Card CTA renderiza com visual correto
- **WHEN** o componente é renderizado na Landing Page
- **THEN** exibe o card com fundo `linear-gradient(135deg,#0d1f3c,#0a1628)`, ícone de gamepad, título, descrição e os dois botões de ação

#### Scenario: Botão "Iniciar Simulação" navega para simulador
- **WHEN** o usuário clica em "Iniciar Simulação"
- **THEN** é redirecionado para `/simulador`

#### Scenario: Botão "Ver Grupos" navega para grupos
- **WHEN** o usuário clica em "Ver Grupos"
- **THEN** é redirecionado para `/grupos`

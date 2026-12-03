# Feature Specification: Estrutura base do front-end do Mini-CFP

**Feature Branch**: `001-base-frontend-layout`

**Created**: 2026-12-03

**Status**: Draft

**Input**: User description: "Estrutura base do front-end do Mini-CFP: layout compartilhado com cabeçalho (nome 'Mini-CFP' e links 'Dashboard' e 'Enviar palestra'), duas páginas apenas com título, navegação direta/recarga funcionando, execução via docker compose up em http://localhost:5200. Fora do escopo: dados, chamadas de API, formulários e tabelas."

## User Scenarios & Testing *(mandatory)*

### User Story 1 - Navegar entre as páginas pelo cabeçalho (Priority: P1)

Uma pessoa abre o Mini-CFP e vê, em todas as telas, o mesmo cabeçalho com o nome "Mini-CFP" e os links "Dashboard" e "Enviar palestra". Ao clicar em um link, a página correspondente é exibida mostrando seu título, e o link da página atual aparece destacado.

**Why this priority**: É o esqueleto sobre o qual todas as features futuras serão construídas; sem ele não há onde encaixar conteúdo.

**Independent Test**: Abrir a aplicação, clicar em cada link do cabeçalho e verificar que o título da página muda, o cabeçalho permanece igual e o destaque acompanha a página atual.

**Acceptance Scenarios**:

1. **Given** a aplicação aberta na página inicial, **When** a pessoa observa a tela, **Then** vê o cabeçalho com "Mini-CFP", os links "Dashboard" e "Enviar palestra", o link "Dashboard" destacado e o título da página Dashboard.
2. **Given** a pessoa no Dashboard, **When** clica em "Enviar palestra", **Then** vê o título da página de envio e o destaque passa para "Enviar palestra".
3. **Given** a pessoa em "Enviar palestra", **When** clica em "Dashboard", **Then** retorna ao Dashboard com o destaque nele.
4. **Given** qualquer página, **When** clica no nome "Mini-CFP", **Then** é levada à página inicial (Dashboard).

---

### User Story 2 - Acessar e recarregar qualquer página diretamente (Priority: P1)

Uma pessoa digita o endereço de uma das páginas no navegador, usa um favorito ou recarrega a página, e a página correta é exibida normalmente, sem erro.

**Why this priority**: Sem isso, links compartilhados e recargas quebrariam a aplicação.

**Independent Test**: Abrir diretamente o endereço de cada página em uma aba nova e recarregar; ambas devem exibir o conteúdo esperado.

**Acceptance Scenarios**:

1. **Given** o navegador fechado na aplicação, **When** a pessoa digita o endereço da página "Enviar palestra", **Then** a página é exibida com cabeçalho, título e destaque corretos.
2. **Given** a pessoa em qualquer página, **When** recarrega o navegador, **Then** a mesma página é exibida de novo.
3. **Given** um endereço que não corresponde a nenhuma página, **When** a pessoa o acessa, **Then** vê o cabeçalho e uma mensagem amigável de página não encontrada, com caminho de volta ao Dashboard.

---

### User Story 3 - Executar o front com um único comando (Priority: P2)

Quem desenvolve ou avalia o projeto executa `docker compose up` a partir da pasta raiz do app e, após a inicialização, acessa a aplicação em http://localhost:5200.

**Why this priority**: Permite que qualquer pessoa rode e valide o front sem preparar o ambiente.

**Independent Test**: Em uma máquina com Docker, executar o comando na pasta raiz e abrir o endereço no navegador.

**Acceptance Scenarios**:

1. **Given** Docker instalado e a pasta raiz do app, **When** executa `docker compose up`, **Then** a aplicação fica disponível em http://localhost:5200.
2. **Given** a aplicação em execução, **When** abre http://localhost:5200, **Then** vê o Dashboard.

---

### Edge Cases

- Endereço inexistente: exibe cabeçalho e mensagem de página não encontrada (ver Story 2).
- Endereço com barra final (ex.: `/enviar-palestra/`) deve exibir a mesma página que sem a barra.
- Janelas estreitas: o cabeçalho continua exibindo nome e dois links sem sobreposição.
- Navegação com botões Voltar/Avançar do navegador deve atualizar página e destaque corretamente.

## Requirements *(mandatory)*

### Functional Requirements

- **FR-001**: Todas as páginas MUST compartilhar o mesmo layout, com cabeçalho fixo em conteúdo e posição.
- **FR-002**: O cabeçalho MUST exibir o nome "Mini-CFP" e dois links de navegação: "Dashboard" e "Enviar palestra".
- **FR-003**: O Dashboard MUST ser a página inicial (endereço raiz).
- **FR-004**: O link correspondente à página atual MUST aparecer visualmente destacado e o outro não.
- **FR-005**: Cada uma das duas páginas MUST exibir apenas seu título ("Dashboard" e "Enviar palestra") como conteúdo, por enquanto.
- **FR-006**: Cada página MUST ter endereço próprio e MUST ser exibida corretamente quando acessada diretamente ou recarregada.
- **FR-007**: Endereços desconhecidos MUST exibir o cabeçalho e uma mensagem de página não encontrada com link para o Dashboard.
- **FR-008**: O visual do cabeçalho e dos estilos gerais (cores, tipografia, espaçamentos, destaque do link ativo) MUST seguir exatamente a referência `docs/layout/index.png`: fundo escuro, marcador quadrado amarelo ao lado do nome "Mini-CFP" à esquerda, links em caixa alta à direita, link ativo em branco com sublinhado amarelo e link inativo em cinza.
- **FR-009**: Todos os textos exibidos MUST estar em português do Brasil.
- **FR-010**: O front MUST iniciar com `docker compose up` a partir da pasta raiz do app e ficar acessível em http://localhost:5200.
- **FR-011**: Esta feature MUST NOT incluir dados, chamadas de API, formulários nem tabelas.

### Key Entities

Não se aplica: a feature não envolve dados.

## Success Criteria *(mandatory)*

### Measurable Outcomes

- **SC-001**: Em uma máquina com Docker, a aplicação fica acessível em http://localhost:5200 com um único comando, sem passos manuais adicionais.
- **SC-002**: 100% das navegações entre as duas páginas mantêm o cabeçalho e atualizam título e destaque corretamente.
- **SC-003**: 100% dos acessos diretos e recargas às duas páginas exibem a página correta, sem erro.
- **SC-004**: Comparado lado a lado com `docs/layout/index.png`, o cabeçalho não apresenta diferença visual perceptível em cores, tipografia, posição e destaque do link ativo.
- **SC-005**: Uma pessoa nova identifica em menos de 5 segundos em qual página está, pelo destaque do cabeçalho e pelo título.

## Assumptions

- A porta 5200 é a definida pelo `../docker-compose.yml` (serviço `web`, `5200:80`) e pelo pedido; a constituição cita 5080, que na verdade é a porta da API, e deve ser emendada.
- O endereço da página de envio será `/submit`; o do Dashboard é `/`.
- O nome "Mini-CFP" do cabeçalho leva ao Dashboard (convenção comum).
- A referência `docs/layout/index.png` mostra o Dashboard; apenas cabeçalho e estilos gerais dela são usados nesta feature (a tabela e o conteúdo abaixo do cabeçalho ficam para features futuras).
- O `docker compose up` é executado a partir da pasta raiz do app (pai desta pasta), cujo `docker-compose.yml` já constrói `./web` e publica `5200:80`; esse arquivo não é alterado.
- Não há autenticação, nem dados ou integração com API nesta feature.
- Suporte a dispositivos móveis além de um cabeçalho que não quebre em janelas estreitas está fora do escopo.

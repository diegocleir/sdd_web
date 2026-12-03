# Tasks: Estrutura base do front-end do Mini-CFP

**Input**: Design documents from `/specs/001-base-frontend-layout/`

**Prerequisites**: plan.md, spec.md, research.md, contracts/ui-routes.md, quickstart.md

**Tests**: Não solicitados (sem testes automatizados); validação manual via quickstart.md.

**Formato**: `- [ ] ID [P?] [Story?] Descrição com caminho` — caminhos relativos à pasta `web/`.

**⚠️ Bloqueio conhecido**: `docs/layout/styles.css` e `docs/layout/index.html` não existem (só os PNGs). T004 e T005 dependem de o usuário fornecer esses arquivos ou autorizar recriar o CSS a partir de `docs/layout/index.png` (ver plan.md, Pendências).

## Phase 1: Setup

- [X] T001 Criar o projeto com `dotnet new blazorwasm -n MiniCfp.Web -o MiniCfp.Web` (SDK 10) a partir da pasta `web/`, gerando `MiniCfp.Web/MiniCfp.Web.csproj`
- [X] T002 Remover do template tudo que não é usado: `MiniCfp.Web/wwwroot/lib/` (Bootstrap), `MiniCfp.Web/Pages/Counter.razor`, `MiniCfp.Web/Pages/Weather.razor`, `MiniCfp.Web/Pages/Home.razor`, `MiniCfp.Web/Layout/NavMenu.razor` e seu `.css`, `MiniCfp.Web/Layout/MainLayout.razor.css`, `MiniCfp.Web/wwwroot/sample-data/`, `MiniCfp.Web/wwwroot/css/app.css` do template, `MiniCfp.Web/wwwroot/css/bootstrap/`, ícones e favicon não usados; ajustar `MiniCfp.Web/_Imports.razor` se referenciar algo removido

## Phase 2: Foundational (bloqueia todas as histórias)

- [X] T003 Obter os arquivos de referência de estilo: confirmar com o usuário `docs/layout/styles.css` e `docs/layout/index.html` (ou autorização para recriar a partir de `docs/layout/index.png`); registrar a decisão no `plan.md`
- [X] T004 Copiar o `styles.css` de referência para `MiniCfp.Web/wwwroot/css/app.css` (arquivo único de CSS, sem frameworks)
- [X] T005 Ajustar `MiniCfp.Web/wwwroot/index.html`: `lang="pt-BR"`, título "Mini-CFP", links do Google Fonts copiados do `<head>` da referência, `<link href="css/app.css">`, sem referência a Bootstrap/favicon removido; manter `<div id="app">` e scripts do Blazor
- [X] T006 Em `MiniCfp.Web/Program.cs`, manter apenas `RootComponents` (`#app`, `head::after`) e `HttpClient` removido se não usado (sem chamadas de API)

**Checkpoint**: projeto compila com `dotnet build MiniCfp.Web`.

## Phase 3: User Story 1 - Navegar pelo cabeçalho (P1) 🎯 MVP

**Objetivo**: layout compartilhado com cabeçalho, duas páginas com título, destaque do link ativo.

**Teste independente**: `dotnet run --project MiniCfp.Web`, clicar nos links e ver título e destaque mudarem (quickstart passos 2–3).

- [X] T007 [US1] Criar `MiniCfp.Web/Layout/MainLayout.razor` reproduzindo o header da referência com as classes `header`, `header__inner`, `logo`, `logo__mark`, `nav`; "Mini-CFP" como link para `/`; dois `NavLink class="nav__link" ActiveClass="nav__link--active"` ("Dashboard" com `Match="NavLinkMatch.All"` para `/`, "Enviar palestra" para `/submit`); `@Body` após o header (contrato em `contracts/ui-routes.md`)
- [X] T008 [P] [US1] Criar `MiniCfp.Web/Pages/Dashboard.razor` na rota `@page "/"` com `<main class="main"><h1 class="page-title">Dashboard</h1></main>` e `<PageTitle>`
- [X] T009 [P] [US1] Criar `MiniCfp.Web/Pages/Submit.razor` na rota `@page "/submit"` com `<main class="main"><h1 class="page-title">Enviar palestra</h1></main>` e `<PageTitle>`
- [X] T010 [US1] Em `MiniCfp.Web/App.razor`, configurar `Router` com `RouteView DefaultLayout=MainLayout` e `NotFound` que usa `MainLayout` com `<main class="main">`, mensagem "Página não encontrada" e link para o Dashboard (cobre FR-007)
- [ ] T011 [US1] Comparar visualmente o cabeçalho com `docs/layout/index.png` e corrigir divergências em `MiniCfp.Web/wwwroot/css/app.css` ou `MainLayout.razor`

**Checkpoint**: US1 funcional em `dotnet run`.

## Phase 4: User Story 2 - Acesso direto e recarga (P1)

**Objetivo**: qualquer rota funciona por URL direta e F5 (garantido em produção pelo nginx).

**Teste independente**: com o container no ar, abrir `http://localhost:5200/submit` em aba nova e recarregar (quickstart passos 4–5).

- [X] T012 [US2] Criar `nginx.conf` na raiz `web/`: `server` escutando na porta 80, `root /usr/share/nginx/html`, `location / { try_files $uri $uri/ /index.html; }` e tipo `application/wasm` para `.wasm` (via bloco `types` incluindo `include mime.types`)
- [X] T013 [US2] Verificar `MiniCfp.Web/wwwroot/index.html` com `<base href="/" />` correto para que rotas aninhadas e recarga carreguem os recursos

## Phase 5: User Story 3 - Executar com um comando (P2)

**Objetivo**: `docker compose up` (a partir da pasta pai de `web/`) serve o front em `http://localhost:5200`.

**Teste independente**: quickstart passos 1–2.

- [X] T014 [P] [US3] Criar `.dockerignore` em `web/` ignorando `bin`, `obj`, `**/bin`, `**/obj`, `.specify`, `.claude`, `specs` e `docs`
- [X] T015 [US3] Criar `Dockerfile` multi-stage em `web/`: estágio `mcr.microsoft.com/dotnet/sdk:10.0` copiando o contexto e executando `dotnet publish MiniCfp.Web/MiniCfp.Web.csproj -c Release -o /app/publish`; estágio final `nginx:alpine` copiando `/app/publish/wwwroot` para `/usr/share/nginx/html` e `nginx.conf` para `/etc/nginx/conf.d/default.conf`; `EXPOSE 80`
- [X] T016 [US3] Validar que `../docker-compose.yml` (serviço `web`, `build: ./web`, `5200:80`) não foi alterado, sem editá-lo, e rodar `docker compose build web` na pasta pai

## Phase 6: Polish & Validação

- [ ] T017 Executar todos os passos de `quickstart.md` (`docker compose up --build web`) e anotar o resultado
- [ ] T018 Propor emenda da constituição (`/speckit-constitution`): porta 5080 → 5200 (5080 é a API), Princípios II/V sobre o `../docker-compose.yml`
- [X] T019 Conferir que não restou nenhum arquivo do template sem uso (`dotnet build` sem warnings relevantes; busca por "bootstrap", "Counter", "Weather", "NavMenu")

## Dependências e ordem

- Setup (T001–T002) → Foundational (T003–T006) → histórias.
- T003 bloqueia T004, T005 e T011 (fidelidade visual).
- US1 (T007–T011) não depende de US2/US3; T008 e T009 são paralelos.
- US2: T012 independente do código Razor; T013 depende de T005.
- US3: T015 depende de T012 e T014 (T014 é paralelo); T017 depende de tudo.

## Execução paralela

- Após T006: T008 e T009 juntos; T012 e T014 juntos com qualquer tarefa de US1.

## Estratégia

- **MVP**: Setup + Foundational + US1 (T001–T011), validado com `dotnet run`.
- Depois US2 e US3 (nginx e Docker) e a validação final via quickstart.

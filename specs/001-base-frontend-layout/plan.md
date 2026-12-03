# Implementation Plan: Estrutura base do front-end do Mini-CFP

**Branch**: `001-base-frontend-layout` | **Date**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Input**: Feature specification from `/specs/001-base-frontend-layout/spec.md`

## Summary

Criar o projeto Blazor WebAssembly standalone `MiniCfp.Web` com layout compartilhado (cabeçalho com "Mini-CFP", links Dashboard e Enviar palestra, destaque do link ativo) e duas páginas que só exibem o título, empacotado em imagem Docker (build .NET + nginx) servida em `http://localhost:5200` pelo serviço `web` do compose existente.

## Technical Context

**Language/Version**: C# / .NET 10 (SDK `mcr.microsoft.com/dotnet/sdk:10.0`; SDK local 10.0.400)

**Primary Dependencies**: Blazor WebAssembly (template `dotnet new blazorwasm`), sem bibliotecas adicionais

**Storage**: N/A

**Testing**: Nenhum teste automatizado (decisão do usuário); validação manual via [quickstart.md](quickstart.md)

**Target Platform**: Navegador (WASM), servido por nginx:alpine em container

**Project Type**: web (front-end estático)

**Performance Goals**: N/A além de carregar a página inicial normalmente

**Constraints**: CSS puro em um único arquivo (`wwwroot/css/app.css`); sem Bootstrap; fallback de rotas para `index.html`; MIME `application/wasm`; `../docker-compose.yml` não pode ser alterado

**Scale/Scope**: 2 páginas + 1 layout (+ mensagem de rota não encontrada)

## Constitution Check

| Princípio | Status |
|-----------|--------|
| I. Simplicidade | OK: template enxugado, sem camadas ou libs extras |
| II. Contrato primeiro | OK: nenhum dado/endpoint usado (nenhuma seção de `docs/contrato-api.md` é utilizada) |
| III. Fidelidade ao layout | **Risco**: ver "Pendências" (arquivos de estilo de referência ausentes) |
| IV. CSS puro | OK: um único `app.css` |
| V. Container/nginx, sem alterar compose | OK: Dockerfile na raiz de `web/`; compose já aponta para `./web` |
| VI. Porta / config externa | **Conflito de texto**: constituição diz 5080 (é a porta da API); compose e spec usam 5200. Emendar constituição (PATCH). Config de API não necessária nesta feature |
| VII. Sem autenticação | OK |
| VIII. pt-BR | OK (`lang="pt-BR"`, textos em português) |

Gate: aprovado condicionado às pendências abaixo.

## Pendências (precisam de decisão do usuário)

1. **Arquivos de referência de estilo não existem.** O pedido manda copiar `docs/layouts/styles.css` e reproduzir o header de `docs/layout/index.html`, mas `docs/layout/` contém apenas `index.png` e `submit.png` (sem `styles.css`, sem `index.html`, e a pasta `layouts` não existe). Os nomes de classe (`header`, `header__inner`, `logo`, `logo__mark`, `nav__link`, `nav__link--active`, `main`, `page-title`) vêm do pedido. Opções: adicionar os arquivos em `docs/layout/`, ou autorizar recriar o CSS a partir da imagem (fidelidade aproximada, não exata). Além disso, os links do Google Fonts estão no `index.html` ausente, então a fonte é desconhecida.
2. **Rota do envio**: o pedido define `/submit` (a spec foi ajustada de `/enviar-palestra` para `/submit`).
3. **Constituição**: porta 5080 → 5200 (5080 é a API) e Princípio V/II citam `../docker-compose.yml`; emendar.

## Project Structure

### Documentation (this feature)

```text
specs/001-base-frontend-layout/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/ui-routes.md
└── tasks.md             # /speckit-tasks
```

### Source Code (repository root = pasta `web/`)

```text
web/
├── Dockerfile                  # multi-stage: sdk:10.0 publish -> nginx:alpine
├── nginx.conf                  # copiado para /etc/nginx/conf.d/default.conf
├── .dockerignore               # bin, obj, .specify, .claude, specs, docs
└── MiniCfp.Web/
    ├── MiniCfp.Web.csproj
    ├── Program.cs
    ├── App.razor               # Router + NotFound com cabeçalho e mensagem pt-BR
    ├── _Imports.razor
    ├── Layout/
    │   └── MainLayout.razor    # header + @Body
    ├── Pages/
    │   ├── Dashboard.razor     # "/"
    │   └── Submit.razor        # "/submit"
    └── wwwroot/
        ├── index.html          # lang pt-BR, Google Fonts, css/app.css
        └── css/app.css         # cópia do styles.css de referência
```

**Structure Decision**: Projeto único em subpasta `MiniCfp.Web`; Dockerfile no nível `web/` com contexto nessa pasta. Removidos do template: Bootstrap, `Counter`, `Weather`, `NavMenu`, `MainLayout.razor.css`, `sample-data`, ícones/favicons não usados.

## Complexity Tracking

Sem violações a justificar.

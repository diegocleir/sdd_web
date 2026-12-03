# Plano de Implementação: Tela Dashboard do Mini-CFP

**Branch**: `003-dashboard-talks-list` | **Data**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Entrada**: Especificação em `/specs/003-dashboard-talks-list/spec.md`

**Seções do contrato usadas**: Talk e GET /api/talks (`docs/contrato-api.md`), via `CfpApiClient.GetTalksAsync` (feature 002).

## Resumo

Implementar a página inicial em `Pages/Dashboard.razor`, que injeta `CfpApiClient`, busca as palestras em `OnInitializedAsync` e alterna entre quatro estados exclusivos: carregando, erro, vazio e tabela. O status é desenhado por um novo componente `Components/StatusBadge.razor`. O estilo (tabela, etiquetas, estado vazio, alerta) é acrescentado ao único arquivo `wwwroot/css/app.css`. Sem testes automatizados.

## Contexto Técnico

**Linguagem/Versão**: C# / .NET 10 (Blazor WebAssembly standalone, já existente)

**Dependências Principais**: nenhuma nova; usa `CfpApiClient`, `TalkResponse`, `TalkStatus` e `ApiException` já existentes

**Armazenamento**: N/A

**Testes**: nenhum automatizado (decisão do usuário); validação manual via [quickstart.md](quickstart.md)

**Plataforma Alvo**: navegador (WASM), servido por nginx em container

**Tipo de Projeto**: front-end estático

**Restrições**: CSS puro em arquivo único; textos em pt-BR; sem autenticação; `../docker-compose.yml` intocado; sem paginação

**Escala/Escopo**: 1 página alterada, 1 componente novo, 1 arquivo de CSS estendido

## Verificação da Constituição

| Princípio | Status |
|-----------|--------|
| I. Simplicidade | OK: 1 página + 1 componente pequeno (reutilizável pela futura feature de ações); sem camadas novas |
| II. Contrato primeiro | OK: só campos de Talk e o GET /api/talks |
| III. Fidelidade ao layout | OK com ressalva: `docs/layout/index.html` não existe; referência é `index.png` (ver Pesquisa, decisão 1) |
| IV. CSS puro | OK: tudo em `app.css` |
| V. Container/nginx | OK: nada muda no empacotamento |
| VI. Config externa | OK: endereço da API já vem de `appsettings.json` |
| VII. Sem autenticação | OK |
| VIII. Português do Brasil | OK: etiquetas, carregamento, vazio e erro em pt-BR |

Resultado: aprovado, sem violações. Reavaliado após o design: continua aprovado.

## Estrutura do Projeto

### Documentação

```text
specs/003-dashboard-talks-list/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── dashboard-ui.md
└── tasks.md          # criado por /speckit-tasks
```

### Código-fonte

```text
MiniCfp.Web/
├── Components/
│   └── StatusBadge.razor    # NOVO: recebe TalkStatus, renderiza <span class="badge badge--...">
├── Pages/
│   └── Dashboard.razor      # ALTERADO: lista de palestras e os 4 estados
├── _Imports.razor           # ALTERADO: @using MiniCfp.Web.Components, .Models, .Services
└── wwwroot/css/app.css      # ALTERADO: table-wrapper, table, badge*, empty*, alert*
```

**Decisão de estrutura**: projeto único existente; apenas a pasta `Components/` é nova.

## Controle de Complexidade

Sem violações a justificar.

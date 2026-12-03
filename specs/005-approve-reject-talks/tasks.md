---

description: "Tarefas da feature Ações de Aprovação no Dashboard"
---

# Tarefas: Ações de Aprovação no Dashboard

**Entrada**: documentos em `/specs/005-approve-reject-talks/`

**Pré-requisitos**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/dashboard-actions-ui.md](contracts/dashboard-actions-ui.md)

**Testes**: Não solicitados (sem testes automatizados). A validação é manual, via [quickstart.md](quickstart.md).

**Organização**: tarefas agrupadas por história de usuário. Caminhos relativos à raiz do repositório (`web/`); o projeto é `MiniCfp.Web/`. Quase tudo ocorre em `Pages/Dashboard.razor`, então há pouco paralelismo.

## Formato: `[ID] [P?] [História] Descrição`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependência pendente)
- **[US#]**: história de usuário da spec

## Fase 1: Preparação

- [X] T001 Conferir que `MiniCfp.Web/Services/CfpApiClient.cs` (`UpdateStatusAsync`, `GetTalksAsync`), `Models/TalkResponse.cs`, `Models/TalkStatus.cs` e `Services/ApiException.cs` já atendem ao [data-model.md](data-model.md) (sem criar tipos novos) e que `dotnet build MiniCfp.Web` passa antes de começar.

## Fase 2: Fundação

- [X] T002 [P] Acrescentar em `MiniCfp.Web/wwwroot/css/app.css` os estilos novos, a partir de `docs/layout/index.png` (`index.html` não existe): `.button` (base: sem borda, fonte herdada, caixa alta, cursor pointer), `.button--small` (padding reduzido, fonte ~1.1rem), `.button--primary` (fundo `var(--accent)`, texto preto), `.button--secondary` (fundo escuro, texto claro), `.button:disabled` (opacidade 0.5, cursor `not-allowed`, como `button.btn:disabled`) e `.table_actions` (`display: flex; gap; justify-content: flex-end`). Reutilizar variáveis existentes; sem framework CSS. Conferir que o alerta de ação acima da tabela tem espaçamento inferior (ex.: `margin-bottom` no `.alert` dentro do `main`).

**Ponto de verificação**: build ok; classes disponíveis para as histórias.

## Fase 3: História 1 - Aprovar ou rejeitar uma palestra pendente (P1) 🎯 MVP

**Objetivo**: botões nas linhas pendentes que mudam o status e atualizam a tabela sem recarregar a página.

**Teste independente**: cenários 1, 2 e 3 do [quickstart.md](quickstart.md).

- [X] T003 [US1] Em `MiniCfp.Web/Pages/Dashboard.razor`, substituir o `<td></td>` da coluna Ações: para `talk.Status == TalkStatus.Pending`, renderizar `div.table_actions` com `button.button.button--small.button--primary` "Aprovar" e `button.button.button--small.button--secondary` "Rejeitar" (`type="button"`), conforme [contracts/dashboard-actions-ui.md](contracts/dashboard-actions-ui.md); para `Approved`/`Rejected` manter a célula vazia (FR-001, FR-002). Cada botão chama `Decide(talk.Id, TalkStatus.Approved|Rejected)`.
- [X] T004 [US1] Em `MiniCfp.Web/Pages/Dashboard.razor` (bloco `@code`), implementar `private async Task Decide(int id, TalkStatus status)`: chamar `Api.UpdateStatusAsync(id, status)` (`TalkStatus` conforme [data-model.md](data-model.md); apenas `Approved` ou `Rejected`) e, em caso de sucesso, `talks = await Api.GetTalksAsync()` sem passar antes por `talks = null`, conforme [research.md](research.md) item 1 (FR-003, FR-004).

**Ponto de verificação**: aprovar/rejeitar muda a etiqueta e remove os botões; a aba Rede mostra PATCH 204 + GET, sem navegação.

## Fase 4: História 2 - Feedback enquanto a ação está em andamento (P2)

**Objetivo**: botões da linha desabilitados durante a ação, sem afetar as outras linhas.

**Teste independente**: cenário 4 do [quickstart.md](quickstart.md).

- [X] T005 [US2] Em `MiniCfp.Web/Pages/Dashboard.razor`, adicionar o campo `private readonly HashSet<int> processingIds = new();` ([data-model.md](data-model.md), estado da página; [research.md](research.md) item 2). Em `Decide`, retornar sem fazer nada se o id já estiver no conjunto; adicionar o id antes da chamada e removê-lo em `finally` (FR-005, FR-008).
- [X] T006 [US2] Em `MiniCfp.Web/Pages/Dashboard.razor`, marcar os dois botões da linha com `disabled="@processingIds.Contains(talk.Id)"`, sem afetar botões de outras linhas.

**Ponto de verificação**: com a API lenta, os dois botões da linha ficam desabilitados e as demais linhas seguem habilitadas.

## Fase 5: História 3 - Falha na ação (P2)

**Objetivo**: erro visível acima da tabela, com status e botões intactos.

**Teste independente**: cenários 5, 6, 7 e 8 do [quickstart.md](quickstart.md).

- [X] T007 [US3] Em `MiniCfp.Web/Pages/Dashboard.razor`, adicionar `private string? actionError;` e, no ramo "com palestras" (antes de `div.table-wrapper`), exibir `div.alert.alert--error` com `@actionError` quando não nulo, sem alterar o campo `error` existente de falha de carregamento ([research.md](research.md) item 3; FR-006).
- [X] T008 [US3] Em `Decide` (`MiniCfp.Web/Pages/Dashboard.razor`), limpar `actionError` no início (FR-007) e adicionar `catch (ApiException ex) { actionError = ex.Message; }` envolvendo tanto o `UpdateStatusAsync` quanto o recarregamento, mantendo `talks` inalterado em caso de falha (FR-006, FR-011).

**Ponto de verificação**: falhas de rede, 400 e 404 mostram o alerta acima da tabela; o status exibido não muda; o alerta some ao iniciar nova ação.

## Fase 6: Acabamento

- [ ] T009 Executar `dotnet build MiniCfp.Web` e percorrer os 8 cenários do [quickstart.md](quickstart.md), comparando a coluna Ações com `docs/layout/index.png` (SC-005); registrar divergências visuais.

## Dependências e ordem

- T001 → T002 [P] → T003 → T004 → T005 → T006 → T007 → T008 → T009.
- US1 (T003–T004) é o MVP e funciona sozinha. US2 e US3 dependem de `Decide` (T004) e editam o mesmo arquivo, então são sequenciais.
- Único paralelismo real: T002 (`app.css`) pode ser feita junto com T001.

## Estratégia de implementação

1. MVP: T001–T004 (botões + ação + recarga) e validar cenários 1–3.
2. Incrementar com US2 (T005–T006) e US3 (T007–T008), validando a cada fase.
3. Fechar com T009.

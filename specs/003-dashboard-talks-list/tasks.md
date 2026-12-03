---

description: "Tarefas da feature Tela Dashboard do Mini-CFP"
---

# Tarefas: Tela Dashboard do Mini-CFP

**Entrada**: documentos em `/specs/003-dashboard-talks-list/`

**Pré-requisitos**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/dashboard-ui.md](contracts/dashboard-ui.md)

**Testes**: Não solicitados (sem testes automatizados). A validação é manual, via [quickstart.md](quickstart.md).

**Organização**: tarefas agrupadas por história de usuário. Caminhos relativos à raiz do repositório (`web/`); o projeto é `MiniCfp.Web/`.

## Formato: `[ID] [P?] [História] Descrição`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependência pendente)
- **[US#]**: história de usuário da spec

---

## Fase 1: Configuração

**Objetivo**: preparar namespaces e pasta nova.

- [X] T001 Criar a pasta `MiniCfp.Web/Components/` e acrescentar a `MiniCfp.Web/_Imports.razor` os `@using MiniCfp.Web.Components`, `@using MiniCfp.Web.Models` e `@using MiniCfp.Web.Services`

---

## Fase 2: Fundação (bloqueia as histórias)

**Objetivo**: componente de etiqueta e estilos base compartilhados pelos quatro estados.

- [X] T002 [P] Criar `MiniCfp.Web/Components/StatusBadge.razor` com parâmetro obrigatório `TalkStatus Status` que renderiza `<span class="badge badge--pending|approved|rejected">` com o texto "Pendente", "Aprovada" ou "Rejeitada", conforme o mapeamento em [data-model.md](data-model.md) (`TalkStatus`)
- [X] T003 [P] Acrescentar a `MiniCfp.Web/wwwroot/css/app.css` os estilos `.table-wrapper`, `.table` (cabeçalho em maiúsculas, linhas separadas por borda, coluna Ações alinhada à direita) e `.badge`, `.badge--pending` (laranja), `.badge--approved` (verde), `.badge--rejected` (vermelho), seguindo `docs/layout/index.png` e usando as variáveis de cor existentes

---

## Fase 3: História 1 - Ver todas as palestras enviadas (P1) 🎯 MVP

**Objetivo**: tabela com todas as palestras, etiquetas de status e coluna Ações vazia.

**Teste independente**: com palestras nos três status, abrir `/` e conferir título, subtítulo, colunas, etiquetas distintas e Ações sem botões (cenário 1 do [quickstart.md](quickstart.md)).

- [X] T004 [US1] Reescrever `MiniCfp.Web/Pages/Dashboard.razor`: manter `@page "/"` e `<PageTitle>`; `@inject CfpApiClient Api`; `h1.page-title` "Palestras enviadas" e `p.page-subtitle` "Avalie as palestras pendentes e aprove ou rejeite cada submissão."; campo `IReadOnlyList<TalkResponse>? talks` preenchido em `OnInitializedAsync` com `Api.GetTalksAsync()`
- [X] T005 [US1] Em `MiniCfp.Web/Pages/Dashboard.razor`, renderizar quando houver palestras `div.table-wrapper > table.table` com cabeçalhos Título, Palestrante, Evento, Status, Ações; uma `tr` por palestra (ordem da API) com `Title`, `SpeakerName`, `EventName`, `<StatusBadge Status="t.Status" />` e `<td></td>` vazio em Ações (ver [contracts/dashboard-ui.md](contracts/dashboard-ui.md))

**Ponto de verificação**: a tabela funciona com a API respondendo.

---

## Fase 4: História 2 - Acompanhar o carregamento (P2)

**Objetivo**: mensagem de carregamento exclusiva.

**Teste independente**: limitar a rede e ver "Carregando palestras..." sumir ao chegar os dados (cenário 2).

- [X] T006 [US2] Em `MiniCfp.Web/Pages/Dashboard.razor`, exibir `<p class="page-subtitle">Carregando palestras...</p>` enquanto `talks == null` e não há erro, sem mostrar tabela, vazio ou erro

---

## Fase 5: História 3 - Estado vazio (P2)

**Objetivo**: mensagem e botão quando não há palestras.

**Teste independente**: banco sem palestras; conferir texto e clique levando a `/submit` (cenário 3).

- [X] T007 [P] [US3] Acrescentar a `MiniCfp.Web/wwwroot/css/app.css` os estilos `.empty`, `.empty_text` e `.btn` (botão amarelo com texto preto, em maiúsculas, como "Aprovar" no `docs/layout/index.png`)
- [X] T008 [US3] Em `MiniCfp.Web/Pages/Dashboard.razor`, quando `talks` tiver 0 itens, exibir `div.empty` com `<p class="empty_text">Nenhuma palestra enviada ainda.</p>` e `<a class="btn" href="submit">Enviar palestra</a>`, sem a tabela

---

## Fase 6: História 4 - Falha ao buscar (P2)

**Objetivo**: erro geral no lugar de tabela/vazio.

**Teste independente**: parar a API e recarregar (cenário 4).

- [X] T009 [P] [US4] Acrescentar a `MiniCfp.Web/wwwroot/css/app.css` os estilos `.alert` e `.alert--error` (borda e texto vermelhos sobre fundo escuro)
- [X] T010 [US4] Em `MiniCfp.Web/Pages/Dashboard.razor`, envolver a busca em `try/catch (ApiException)` guardando `ex.Message` em `error`; exibir `<div class="alert alert--error">@error</div>` sem tabela nem estado vazio, garantindo que os quatro estados sejam mutuamente exclusivos

---

## Fase 7: Acabamento

- [X] T011 Garantir que textos longos (título de 160 caracteres) não quebrem o layout, ajustando `.table` em `MiniCfp.Web/wwwroot/css/app.css` (quebra de palavra)
- [ ] T012 Executar `dotnet build` em `MiniCfp.Web/` sem erros e percorrer os cenários do [quickstart.md](quickstart.md), comparando com `docs/layout/index.png`

---

## Dependências e ordem

- Fase 1 → Fase 2 → Fase 3 (MVP) → Fases 4, 5, 6 → Fase 7.
- T002 e T003 são paralelos; T007 e T009 (CSS) são paralelos a quaisquer tarefas em outros arquivos.
- T004–T006, T008 e T010 editam o mesmo arquivo (`Dashboard.razor`): executar em sequência.
- As Fases 4, 5 e 6 dependem só da Fase 3 e são independentes entre si quanto ao comportamento, mas compartilham o arquivo da página.

## Estratégia

- **MVP**: Fases 1–3 (tabela com etiquetas). Depois adicionar carregamento, vazio e erro, validando cada um pelo quickstart.
- Pendência de referência: `docs/layout/index.html` não existe; se aparecer, conferir classes (inclusive `empty_text`) e estilos (ver [research.md](research.md), decisão 1).

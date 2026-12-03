---

description: "Tarefas da feature Tela Enviar palestra do Mini-CFP"
---

# Tarefas: Tela Enviar palestra do Mini-CFP

**Entrada**: documentos em `/specs/004-submit-talk-form/`

**Pré-requisitos**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/submit-ui.md](contracts/submit-ui.md)

**Testes**: Não solicitados (sem testes automatizados). A validação é manual, via [quickstart.md](quickstart.md).

**Organização**: tarefas agrupadas por história de usuário. Caminhos relativos à raiz do repositório (`web/`); o projeto é `MiniCfp.Web/`. Quase tudo ocorre em um único arquivo (`Pages/Submit.razor`), então há pouco paralelismo.

## Formato: `[ID] [P?] [História] Descrição`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependência pendente)
- **[US#]**: história de usuário da spec

## Fase 1: Preparação

- [X] T001 Conferir que `MiniCfp.Web/Models/CreateTalkRequest.cs`, `EventResponse.cs`, `Services/CfpApiClient.cs`, `ApiException.cs` e `ApiValidationException.cs` já atendem ao [data-model.md](data-model.md) (sem criar tipos novos) e que `dotnet build MiniCfp.Web` passa antes de começar.

## Fase 2: Fundação

- [X] T002 [P] Acrescentar em `MiniCfp.Web/wwwroot/css/app.css` os estilos do formulário: `.field` (espaçamento), rótulo em caixa alta, `input`/`select` escuros com largura limitada como em `docs/layout/submit.png`, `.field__help` (texto suave), `.field--invalid` (borda vermelha no controle), `.field_error` (texto vermelho no lugar da ajuda) e `.alert--success` (verde, mesmas cores de `.badge--approved`). Reutilizar as variáveis e cores já existentes; sem framework CSS.

**Ponto de verificação**: build ok; classes disponíveis para as histórias.

## Fase 3: História 1 - Enviar uma palestra válida (P1) 🎯 MVP

**Objetivo**: formulário completo que envia e limpa, com alerta de sucesso.

**Teste independente**: cenários 1 e 2 do [quickstart.md](quickstart.md).

- [X] T003 [US1] Em `MiniCfp.Web/Pages/Submit.razor`, montar a estrutura de [contracts/submit-ui.md](contracts/submit-ui.md): `@inject CfpApiClient Api`, `h1.page-title`, `p.page-subtitle`, `EditForm` com `Model` do tipo `CreateTalkRequest`, três `div.field` (Título, Nome do palestrante, Evento) com rótulo, controle (`InputText`, `InputText`, `InputSelect`) e `p.field__help` com os textos do contrato de UI, e `button.btn` "Enviar palestra". Manter `<main class="main">` e `PageTitle`.
- [X] T004 [US1] Em `MiniCfp.Web/Pages/Submit.razor`, carregar os eventos em `OnInitializedAsync` com `Api.GetEventsAsync()` e preencher o `InputSelect` com a opção "Selecione um evento" (valor 0, conforme `CreateTalkRequest.EventId` em [data-model.md](data-model.md)) e uma `option` por evento no formato `Nome - dd/MM/yyyy` (`EventDate.ToString("dd/MM/yyyy")`, cultura invariante).
- [X] T005 [US1] Em `MiniCfp.Web/Pages/Submit.razor`, adicionar `DataAnnotationsValidator` e o tratamento de `OnValidSubmit`: chamar `Api.SubmitTalkAsync(model)`; em sucesso definir `successMessage` ("Palestra enviada com sucesso!"), exibi-lo em `div.alert.alert--success` acima do formulário e limpar o formulário com `model = new CreateTalkRequest()` recriando `EditContext` (e, depois de T008, o `ValidationMessageStore`) como descrito em [research.md](research.md) item 5. Limpar `successMessage` no início de cada novo envio.

**Ponto de verificação**: envio válido registra a palestra Pendente, mostra o sucesso e limpa os campos.

## Fase 4: História 2 - Corrigir dados inválidos (P1)

**Objetivo**: erros por campo, locais e da API, no lugar do texto de ajuda.

**Teste independente**: cenários 3, 4 e 5 do [quickstart.md](quickstart.md).

- [X] T006 [US2] Em `MiniCfp.Web/Pages/Submit.razor`, para cada campo, renderizar `ValidationMessage` dentro de `span.field_error` quando houver mensagens (`editContext.GetValidationMessages(campo)`), ocultar o `p.field__help` nesse caso e aplicar `field--invalid` no `div.field`. As regras locais vêm das anotações de `CreateTalkRequest.Title`, `CreateTalkRequest.SpeakerName` e `CreateTalkRequest.EventId` em [data-model.md](data-model.md); não duplicar limites no `.razor`.
- [X] T007 [US2] Em `MiniCfp.Web/Pages/Submit.razor`, criar um `ValidationMessageStore` a partir do `EditContext`; no início do envio chamar `Clear()` e, ao capturar `ApiValidationException`, adicionar `ErrorsFor("title")`, `ErrorsFor("speakerName")` e `ErrorsFor("eventId")` aos campos `Title`, `SpeakerName` e `EventId` (mapeamento de [data-model.md](data-model.md), sem diferenciar maiúsculas), e chamar `NotifyValidationStateChanged()`. Manter os valores digitados.
- [X] T008 [US2] Em `MiniCfp.Web/Pages/Submit.razor`, garantir que, após sucesso, `EditContext` e `ValidationMessageStore` sejam recriados junto com o novo `model`, sem erros residuais, e que o `ApiValidationException` com chaves desconhecidas já chegue como `ApiException` (tratado em US3).

**Ponto de verificação**: formulário vazio mostra 3 erros; 161/121 caracteres mostram só o erro do campo; erro 400 da API aparece sob o campo certo.

## Fase 5: História 3 - Falha inesperada (P2)

**Objetivo**: erro geral acima do formulário, valores mantidos.

**Teste independente**: cenário 6 do [quickstart.md](quickstart.md).

- [X] T009 [US3] Em `MiniCfp.Web/Pages/Submit.razor`, capturar `ApiException` (não validação) no envio e na carga de eventos, guardar `ex.Message` em `generalError` e exibi-lo em `div.alert.alert--error` acima do formulário; limpar `generalError` e `successMessage` no início de cada envio, mantendo os valores digitados.

## Fase 6: História 4 - Envio em andamento (P2)

**Objetivo**: evitar envios duplicados.

**Teste independente**: cenário 7 do [quickstart.md](quickstart.md).

- [X] T010 [US4] Em `MiniCfp.Web/Pages/Submit.razor`, adicionar `bool submitting`: ligar antes de chamar a API e desligar em `finally`; aplicar `disabled="@submitting"` ao `button.btn` e ignorar um novo envio se `submitting` já for verdadeiro.

## Fase 7: Acabamento

- [X] T011 Executar `dotnet build MiniCfp.Web` sem erros ou avisos novos e percorrer todos os cenários de [quickstart.md](quickstart.md), comparando com `docs/layout/submit.png`.
- [X] T012 Conferir que todos os textos visíveis estão em português do Brasil e que nenhum arquivo fora de `Pages/Submit.razor` e `wwwroot/css/app.css` foi alterado (nem `../docker-compose.yml`).

## Dependências

- Fase 1 → Fase 2 → Fase 3 (MVP) → Fase 4 → Fases 5 e 6 → Fase 7.
- T002 (CSS) é independente de T003–T005, mas ambos precedem a verificação visual.
- T003 → T004 → T005; T006 e T007 dependem de T005; T008 depende de T007; T009 e T010 dependem de T005.
- Fases 5 e 6 mexem no mesmo arquivo; fazer em sequência.

## Execução em paralelo

Somente T002 (CSS) pode rodar em paralelo com T003 (arquivo `.razor`).

## Estratégia de implementação

1. **MVP**: Fases 1–3 (formulário que envia, limpa e confirma).
2. Acrescentar erros por campo (Fase 4), depois erro geral (Fase 5) e botão desabilitado (Fase 6).
3. Validar manualmente (Fase 7).

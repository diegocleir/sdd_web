# Pesquisa: Tela Enviar palestra

Sem itens "NEEDS CLARIFICATION". Decisões:

## 1. Validação local
- **Decisão**: `EditForm` + `DataAnnotationsValidator`, reaproveitando as anotações de `CreateTalkRequest` (`Required`, `MaxLength`, `Range(1, int.MaxValue)` para o evento).
- **Motivo**: já cobrem obrigatoriedade e limites (160/120) com mensagens em pt-BR; `Required` rejeita só-espaços.
- **Alternativas**: validação manual no `@code` (mais código, sem ganho).

## 2. Erros da API por campo
- **Decisão**: `ValidationMessageStore` criado com o `EditContext`. Ao enviar: `store.Clear()`; ao capturar `ApiValidationException`, para cada campo (`title`→`Title`, `speakerName`→`SpeakerName`, `eventId`→`EventId`) adicionar `ErrorsFor(chave)` com `FieldIdentifier`, depois `NotifyValidationStateChanged()`.
- **Motivo**: `ErrorsFor` já ignora maiúsculas/minúsculas (dicionário `OrdinalIgnoreCase`); o `ValidationMessage` exibe erros locais e da API do mesmo jeito.
- **Alternativas**: dicionário próprio de erros (duplica o mecanismo do `EditForm`).

## 3. Texto de ajuda × erro
- **Decisão**: o texto de ajuda só é renderizado quando `EditContext.GetValidationMessages(campo)` está vazio; caso contrário aparece `ValidationMessage` dentro de `span.field_error`. `div.field` recebe `field--invalid` com o mesmo teste.
- **Motivo**: atende "no lugar do texto de ajuda" sem estado extra.

## 4. Erro geral e sucesso
- **Decisão**: campos `string? successMessage` e `string? generalError`, limpos no início de cada envio; renderizados acima do formulário em `alert alert--success` / `alert alert--error`. `ApiException` (não validação), inclusive na carga de eventos, vai para `generalError`.

## 5. Envio em andamento e limpeza
- **Decisão**: `bool submitting` desabilita o botão (`try/finally`). No sucesso, `model = new CreateTalkRequest()` e novo `EditContext`/store (recriados com o `Model`), o que limpa valores e erros.
- **Nota**: `EditForm` com `Model` recriado reinicia o contexto; o `ValidationMessageStore` precisa ser recriado junto (tratado em `data-model.md`).

## 6. Eventos
- **Decisão**: `GetEventsAsync()` em `OnInitializedAsync`; opções `<option value="id">Nome - dd/MM/yyyy</option>`, formatadas com `ToString("dd/MM/yyyy")` (cultura invariante); primeira opção "Selecione um evento" com valor 0.

## 7. CSS
- **Decisão**: acrescentar a `app.css` estilos de formulário (rótulo em caixa alta, campo escuro, ajuda em cor suave), `field--invalid` (borda vermelha), `field_error` (texto vermelho, mesmo lugar da ajuda) e `alert--success` (verde, como `badge--approved`). Valores de cor reaproveitam os do projeto.

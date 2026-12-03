# Contrato de UI: Enviar palestra (`/submit`)

Referência visual: `docs/layout/submit.png` (`submit.html` inexistente).

## Estrutura
```text
main.main
  h1.page-title        "Enviar palestra"
  p.page-subtitle      "Preencha os dados abaixo. Sua palestra entra como pendente até a avaliação da organização."
  div.alert.alert--success   (opcional)  "Palestra enviada com sucesso!"
  div.alert.alert--error     (opcional)  <mensagem geral da ApiException>
  EditForm
    div.field[.field--invalid]  label "Título"                 input  placeholder "Ex.: Minimal APIs no .NET 10 na prática"
        p.field__help "Obrigatório. Até 160 caracteres."   |  span.field_error <mensagem>
    div.field[.field--invalid]  label "Nome do palestrante"    input  placeholder "Ex.: Ana Souza"
        p.field__help "Obrigatório. Até 120 caracteres."   |  span.field_error <mensagem>
    div.field[.field--invalid]  label "Evento"                 select ("Selecione um evento" + "Nome - dd/MM/yyyy")
        p.field__help "Obrigatório."                        |  span.field_error <mensagem>
    button.btn[type=submit]  "Enviar palestra"  (disabled enquanto envia)
```
`field__help` e `field_error` são mutuamente exclusivos por campo.

## Dados
- `CfpApiClient.GetEventsAsync()` em `OnInitializedAsync`; falha → `alert--error`.
- `CfpApiClient.SubmitTalkAsync(model)`; `ApiValidationException` → erros nos campos; `ApiException` → `alert--error`.
- Contrato: `POST /api/talks` 201 / 400 (chaves `title`, `speakerName`, `eventId`).

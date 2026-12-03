# Modelo de Dados: Tela Enviar palestra

Nenhum tipo novo. Tipos existentes usados:

| Tipo | Uso |
|---|---|
| `CreateTalkRequest` (`Title`, `SpeakerName`, `EventId`) | Modelo do `EditForm`; regras: Title obrigatório ≤160, SpeakerName obrigatório ≤120, EventId ≥ 1 |
| `EventResponse` (`Id`, `Name`, `EventDate`) | Opções da lista de eventos |
| `ApiValidationException` | Erros por chave `title`, `speakerName`, `eventId` |
| `ApiException` | Erro geral com mensagem exibível |

## Estado da página (campos privados em `Submit.razor`)

| Campo | Tipo | Significado |
|---|---|---|
| `model` | `CreateTalkRequest` | Valores do formulário; nova instância após sucesso |
| `editContext` | `EditContext` | Criado a partir de `model`; recriado com ele |
| `messageStore` | `ValidationMessageStore` | Erros vindos da API; recriado com `editContext` |
| `events` | `IReadOnlyList<EventResponse>` | Eventos ativos (vazio até carregar) |
| `submitting` | `bool` | Envio em andamento (botão desabilitado) |
| `successMessage` / `generalError` | `string?` | Alertas acima do formulário |

## Transições
`Inicial → Enviando` (limpa alertas e `messageStore`) `→` {`Sucesso` (alerta de sucesso, modelo novo) | `Erro de campo` (mensagens no store) | `Erro geral` (alerta de erro, valores mantidos)} `→ Inicial`.

## Mapeamento de chaves da API
`title → Title`, `speakerName → SpeakerName`, `eventId → EventId` (sem diferenciar maiúsculas).

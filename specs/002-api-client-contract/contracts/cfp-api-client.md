# Contrato interno: CfpApiClient

Porta única das telas para a API. Espelha `docs/contrato-api.md`.

| Método | Endpoint | Sucesso | Erros |
|---|---|---|---|
| `Task<IReadOnlyList<EventResponse>> GetEventsAsync()` | GET /api/events | 200 → lista | `ApiException` |
| `Task<IReadOnlyList<TalkResponse>> GetTalksAsync()` | GET /api/talks | 200 → lista | `ApiException` |
| `Task<TalkResponse> SubmitTalkAsync(CreateTalkRequest request)` | POST /api/talks | 201 → palestra criada | 400 → `ApiValidationException`; demais → `ApiException` |
| `Task UpdateStatusAsync(int id, TalkStatus status)` | PATCH /api/talks/{id}/status | 204 | 400 e 404 → `ApiException`; `Pending` → `ArgumentException` |

## Regras
- Corpo do PATCH: `{ "status": "Approved" | "Rejected" }`.
- Corpo do POST: `title`, `speakerName`, `eventId`.
- Falha de rede, CORS, API fora do ar ou resposta fora do contrato → `ApiException` ("Não foi possível se comunicar com o servidor. Tente novamente.").
- 400 do POST sem erros por campo → `ApiException`.
- Chaves de `Errors` como entregues pela API (`title`, `speakerName`, `eventId`); a tela consulta sem diferenciar maiúsculas.

## Configuração
`wwwroot/appsettings.json`: `{ "ApiBaseUrl": "http://localhost:5080" }`.

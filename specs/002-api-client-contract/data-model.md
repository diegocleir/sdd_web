# Modelo de Dados: Contrato e Cliente da API no Front-end

Fonte: `docs/contrato-api.md` (seções Event e Talk).

## TalkStatus (enum)
`Pending`, `Approved`, `Rejected`. Trafega como texto.

## EventResponse (record)
| Campo | Tipo | Regra |
|---|---|---|
| Id | int | Identificador |
| Name | string | Até 120 caracteres |
| EventDate | DateOnly | JSON `eventDate`, formato aaaa-MM-dd |

## TalkResponse (record)
| Campo | Tipo | Regra |
|---|---|---|
| Id | int | Identificador |
| Title | string | Até 160 |
| SpeakerName | string | Até 120 |
| Status | TalkStatus | |
| EventId | int | |
| EventName | string | |

## CreateTalkRequest (classe mutável, usada no EditForm)
| Campo | Tipo | Validação (mensagens em português) |
|---|---|---|
| Title | string | `[Required]`, `[MaxLength(160)]` |
| SpeakerName | string | `[Required]`, `[MaxLength(120)]` |
| EventId | int | `[Range(1, int.MaxValue)]` (evento não selecionado = 0) |

Valores iniciais: textos vazios, `EventId = 0`.

## Erros
- **ApiValidationException**: `IReadOnlyDictionary<string, string[]> Errors`, campo → mensagens. Só do 400 do `POST /api/talks`.
- **ApiException**: `Message` em português, para falhas gerais.

## Transição de estado
`Pending` → `Approved` ou `Rejected`. Demais transições recusadas pela API (400).

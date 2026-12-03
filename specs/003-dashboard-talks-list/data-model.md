# Modelo de Dados: Tela Dashboard

Sem novos modelos. Reutiliza os da feature 002 (`docs/contrato-api.md`, seção Talk).

## Estado da página (interno ao Dashboard)
| Campo | Tipo | Significado |
|---|---|---|
| talks | `IReadOnlyList<TalkResponse>?` | `null` enquanto carrega |
| error | `string?` | mensagem geral de `ApiException`; `null` se não houve falha |

## Estados (mutuamente exclusivos)
| Estado | Condição |
|---|---|
| Carregando | `talks == null` e `error == null` |
| Erro | `error != null` |
| Vazio | `talks` com 0 itens |
| Tabela | `talks` com 1+ itens |

## Mapeamento TalkStatus → etiqueta
| TalkStatus | Texto | Classe |
|---|---|---|
| Pending | Pendente | `badge badge--pending` |
| Approved | Aprovada | `badge badge--approved` |
| Rejected | Rejeitada | `badge badge--rejected` |

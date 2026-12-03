# Modelo de Dados: Ações de Aprovação no Dashboard

Nenhum tipo novo. Tipos existentes usados:

| Tipo | Uso |
|---|---|
| `TalkResponse` (`Id`, `Title`, `SpeakerName`, `Status`, `EventId`, `EventName`) | Linhas da tabela |
| `TalkStatus` (`Pending`, `Approved`, `Rejected`) | Decide se a linha mostra botões; valor enviado à API |
| `ApiException` | Erro com mensagem exibível em pt-BR |

## Transições de estado da palestra

`Pending → Approved` e `Pending → Rejected`. Aprovada e Rejeitada são finais (a API devolve 400 para qualquer outra tentativa).

## Estado da página (campos privados em `Dashboard.razor`)

| Campo | Tipo | Significado |
|---|---|---|
| `talks` | `IReadOnlyList<TalkResponse>?` | Lista exibida (existente); substituída após ação bem-sucedida |
| `error` | `string?` | Falha ao carregar (existente); substitui a tabela |
| `actionError` | `string?` | **Novo.** Falha de aprovar/rejeitar; aparece acima da tabela |
| `processingIds` | `HashSet<int>` | **Novo.** Ids de palestras com ação em andamento |

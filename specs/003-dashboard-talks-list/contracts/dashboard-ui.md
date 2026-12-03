# Contrato de UI: Dashboard (`/`)

## Estrutura (todos os estados dentro de `<main class="main">`)
```text
h1.page-title        "Palestras enviadas"
p.page-subtitle      "Avalie as palestras pendentes e aprove ou rejeite cada submissão."
-- um dos quatro blocos abaixo --
Carregando:  p.page-subtitle            "Carregando palestras..."
Erro:        div.alert.alert--error     <mensagem geral da ApiException>
Vazio:       div.empty > p.empty_text "Nenhuma palestra enviada ainda." + a.btn[href="submit"] "Enviar palestra"
Tabela:      div.table-wrapper > table.table
               thead: Título | Palestrante | Evento | Status | Ações
               tbody: tr por palestra → Title, SpeakerName, EventName, <StatusBadge>, td vazio
```

## Componente `StatusBadge`
- Parâmetro: `TalkStatus Status` (obrigatório).
- Saída: `<span class="badge badge--{pending|approved|rejected}">Pendente|Aprovada|Rejeitada</span>`.

## Dados
`CfpApiClient.GetTalksAsync()` — ordem preservada; falhas chegam como `ApiException`.

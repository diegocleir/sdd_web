# Contrato de UI: coluna Ações do Dashboard (`/`)

Referência visual: `docs/layout/index.png` (`index.html` inexistente).

## Estrutura (ramo "com palestras")
```text
main.main
  h1.page-title / p.page-subtitle            (existentes)
  div.alert.alert--error        (opcional)   <mensagem do ApiException da ação>
  div.table-wrapper > table.table
    tr (Status = Pending)
      td  div.table_actions
            button.button.button--small.button--primary    "Aprovar"   [disabled se id em processamento]
            button.button.button--small.button--secondary  "Rejeitar"  [disabled se id em processamento]
    tr (Status = Approved | Rejected)
      td  (vazio)
```
O `div.alert--error` de ação aparece só no ramo da tabela; o erro de carregamento (existente) continua substituindo a tabela.

## Dados
- Aprovar → `CfpApiClient.UpdateStatusAsync(id, TalkStatus.Approved)`; Rejeitar → `TalkStatus.Rejected`.
- Sucesso (204) → `CfpApiClient.GetTalksAsync()` e substituição de `talks`.
- Falha (`ApiException`: 400, 404, rede) → `actionError = ex.Message`; `talks` inalterado.
- Contrato: `PATCH /api/talks/{id}/status` corpo `{ "status": "Approved" | "Rejected" }`; respostas 204 / 400 / 404.

## Fluxo de um clique
1. Limpa `actionError`; adiciona id a `processingIds`.
2. Chama `UpdateStatusAsync`; se ok, chama `GetTalksAsync`.
3. `catch ApiException` → define `actionError`.
4. `finally` remove id de `processingIds`.

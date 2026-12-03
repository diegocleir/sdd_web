# Quickstart: validação manual

Sem testes automatizados. Validação com a API real do compose e uma página temporária (não commitada) ou o console do navegador.

## Pré-requisitos
- `docker compose up --build` na raiz do repositório (db, api em `:5080`, web em `:5200`), ou API em `:5080` e `dotnet run` em `MiniCfp.Web`.
- A API deve permitir a origem do front (CORS).

## Cenários
1. **Eventos e palestras** (RF-003, RF-004): chamar `GetEventsAsync` e `GetTalksAsync`. Esperado: listas nos formatos de [data-model.md](data-model.md); lista vazia sem erro.
2. **Envio válido** (RF-005): título, palestrante e evento ativo. Esperado: palestra com `Status = Pending`.
3. **Envio inválido** (RF-009): título vazio, palestrante com 121 caracteres, `eventId` inexistente. Esperado: `ApiValidationException` com chaves de título, palestrante e evento ao mesmo tempo.
4. **Status** (RF-006, RF-011): aprovar uma Pending (sucesso); repetir (`ApiException`); id inexistente (`ApiException`); `Pending` (`ArgumentException`).
5. **API fora do ar** (RF-010): `docker compose stop api` e chamar qualquer operação. Esperado: `ApiException` com mensagem em português, em até 10 s.
6. **Endereço configurável** (RF-008): alterar `ApiBaseUrl` em `wwwroot/appsettings.json` (ou no container publicado) e recarregar. Esperado: requisições vão ao novo endereço, sem recompilar.

Contrato do cliente: [contracts/cfp-api-client.md](contracts/cfp-api-client.md).

---

description: "Tarefas da feature Contrato e Cliente da API no Front-end"
---

# Tarefas: Contrato e Cliente da API no Front-end

**Entrada**: documentos em `/specs/002-api-client-contract/`

**Pré-requisitos**: [plan.md](plan.md), [spec.md](spec.md), [research.md](research.md), [data-model.md](data-model.md), [contracts/cfp-api-client.md](contracts/cfp-api-client.md)

**Testes**: Não solicitados (sem testes automatizados). A validação é manual, via [quickstart.md](quickstart.md).

**Organização**: tarefas agrupadas por história de usuário. Todos os caminhos são relativos à raiz do repositório (`web/`); o projeto é `MiniCfp.Web/`.

## Formato: `[ID] [P?] [História] Descrição`

- **[P]**: pode rodar em paralelo (arquivos diferentes, sem dependência pendente)
- **[US#]**: história de usuário da spec

---

## Fase 1: Configuração

**Objetivo**: endereço da API configurável e pastas novas.

- [X] T001 [P] Criar `MiniCfp.Web/wwwroot/appsettings.json` com `{ "ApiBaseUrl": "http://localhost:5080" }` (RF-008; ver "Configuração" em [contracts/cfp-api-client.md](contracts/cfp-api-client.md))
- [X] T002 [P] Criar as pastas `MiniCfp.Web/Models/` e `MiniCfp.Web/Services/` (namespaces `MiniCfp.Web.Models` e `MiniCfp.Web.Services`)

---

## Fase 2: Fundação (bloqueia todas as histórias)

**Objetivo**: modelos, exceções e o esqueleto do cliente, compartilhados por todas as operações.

- [X] T003 [P] Criar `MiniCfp.Web/Models/TalkStatus.cs`: enum com os valores de [data-model.md](data-model.md) `TalkStatus` (Pending, Approved, Rejected)
- [X] T004 [P] Criar `MiniCfp.Web/Models/EventResponse.cs`: record conforme [data-model.md](data-model.md) `EventResponse.Id`, `EventResponse.Name` e `EventResponse.EventDate` (DateOnly)
- [X] T005 [P] Criar `MiniCfp.Web/Models/TalkResponse.cs`: record conforme [data-model.md](data-model.md) `TalkResponse.Id`, `TalkResponse.Title`, `TalkResponse.SpeakerName`, `TalkResponse.Status` (TalkStatus), `TalkResponse.EventId` e `TalkResponse.EventName`
- [X] T006 [P] Criar `MiniCfp.Web/Services/ApiException.cs`: exceção de erro geral cuja `Message` é exibível, em português (ver "Erros" em [data-model.md](data-model.md))
- [X] T007 [P] Criar `MiniCfp.Web/Services/ApiValidationException.cs`: exceção com `IReadOnlyDictionary<string, string[]> Errors` (campo → mensagens), derivada de `ApiException` para que a tela possa capturar o geral e o por campo, e com busca de chave sem diferenciar maiúsculas
- [X] T008 Criar `MiniCfp.Web/Services/CfpApiClient.cs` (classe concreta, sem interface) com construtor recebendo `HttpClient`, `JsonSerializerOptions` (`JsonSerializerDefaults.Web` + `JsonStringEnumConverter`), um método privado que executa a requisição e converte `HttpRequestException`/falha de rede/resposta fora do contrato em `ApiException` com a mensagem geral de [contracts/cfp-api-client.md](contracts/cfp-api-client.md), e um record privado mínimo para ler o 400 (`errors`: `Dictionary<string, string[]>`, conforme [research.md](research.md) item 1). Depende de T003-T007
- [X] T009 Atualizar `MiniCfp.Web/Program.cs`: validar que `ApiBaseUrl` não está vazio (falha clara na inicialização), registrar `HttpClient` com `BaseAddress` vindo de `builder.Configuration["ApiBaseUrl"]` e `AddScoped<CfpApiClient>()`. Depende de T001 e T008

**Checkpoint**: `dotnet build MiniCfp.Web` compila e o front inicia lendo o endereço da configuração.

---

## Fase 3: História 1 - Consultar eventos e palestras (P1) 🎯 MVP

**Objetivo**: as telas obtêm eventos ativos e todas as palestras já tipados.

**Teste independente**: com a API no ar, `GetEventsAsync` e `GetTalksAsync` devolvem listas com os campos do contrato; lista vazia não é erro (quickstart cenário 1).

- [X] T010 [US1] Em `MiniCfp.Web/Services/CfpApiClient.cs`, implementar `GetEventsAsync()` (GET `/api/events`, devolve `IReadOnlyList<EventResponse>`; corpo vazio/nulo → lista vazia)
- [X] T011 [US1] Em `MiniCfp.Web/Services/CfpApiClient.cs`, implementar `GetTalksAsync()` (GET `/api/talks`, devolve `IReadOnlyList<TalkResponse>`; corpo vazio/nulo → lista vazia; status chega como `TalkStatus`)

**Checkpoint**: História 1 funcional e verificável sozinha.

---

## Fase 4: História 2 - Enviar palestra com erros por campo (P1)

**Objetivo**: envio com sucesso devolve a palestra criada; 400 vira mensagens por campo.

**Teste independente**: envio válido devolve `Pending`; envio com os três campos inválidos lança `ApiValidationException` com os três campos (quickstart cenários 2 e 3).

- [X] T012 [P] [US2] Criar `MiniCfp.Web/Models/CreateTalkRequest.cs`: classe mutável para `EditForm`, com `[Required]`/`[MaxLength]`/`[Range]` e mensagens em português conforme [data-model.md](data-model.md) `CreateTalkRequest.Title`, `CreateTalkRequest.SpeakerName` e `CreateTalkRequest.EventId`; valores iniciais como em "Valores iniciais" do mesmo arquivo
- [X] T013 [US2] Em `MiniCfp.Web/Services/CfpApiClient.cs`, implementar `SubmitTalkAsync(CreateTalkRequest)` (POST `/api/talks` com `title`, `speakerName`, `eventId`; 201 → `TalkResponse`; corpo inutilizável → `ApiException`). Depende de T012
- [X] T014 [US2] Em `MiniCfp.Web/Services/CfpApiClient.cs`, tratar o 400 de `SubmitTalkAsync`: ler os erros e lançar `ApiValidationException` com todas as mensagens de todos os campos; 400 sem erros ou com só chaves fora de `title`/`speakerName`/`eventId` → `ApiException` geral (casos limite da spec). Depende de T013

**Checkpoint**: Histórias 1 e 2 funcionam de forma independente.

---

## Fase 5: História 3 - Aprovar ou rejeitar palestra (P2)

**Objetivo**: alterar o status de uma palestra Pendente.

**Teste independente**: aprovar Pending dá sucesso; repetir, id inexistente e `Pending` falham como descrito (quickstart cenário 4).

- [X] T015 [US3] Em `MiniCfp.Web/Services/CfpApiClient.cs`, implementar `UpdateStatusAsync(int id, TalkStatus status)`: `Pending` → `ArgumentException` sem chamar a API ([research.md](research.md) item 6); senão PATCH `/api/talks/{id}/status` com `{ "status": ... }`; 204 → sucesso; 400 e 404 → `ApiException` com mensagem em português distinta para "palestra não encontrada" e "não foi possível alterar o status"

**Checkpoint**: Histórias 1 a 3 funcionam.

---

## Fase 6: História 4 - Falhas gerais e endereço configurável (P2)

**Objetivo**: garantir mensagem geral única para API fora do ar/erro inesperado e endereço trocável sem código.

**Teste independente**: com a API parada, qualquer operação lança `ApiException` em português em até 10 s; alterar `ApiBaseUrl` muda o destino sem recompilar (quickstart cenários 5 e 6).

- [X] T016 [US4] Revisar `MiniCfp.Web/Services/CfpApiClient.cs`: confirmar que as quatro operações passam pelo método comum de T008, que respostas 5xx, JSON inválido e falhas de rede/CORS resultam em `ApiException` com a mensagem geral, e que nenhuma exceção crua de `HttpClient`/`System.Text.Json` escapa
- [X] T017 [US4] Em `MiniCfp.Web/Program.cs`, tratar `ApiBaseUrl` com ou sem barra final de modo equivalente (caso limite da spec)

**Checkpoint**: todas as histórias completas.

---

## Fase 7: Acabamento e validação

- [X] T018 Executar `dotnet build MiniCfp.Web` e corrigir avisos/erros
- [ ] T019 Executar os cenários 1 a 6 de [quickstart.md](quickstart.md) com a API real (`docker compose up --build`), registrando o resultado; confirmar CORS liberado para `http://localhost:5200`
- [X] T020 Confirmar que o `Dockerfile`/`nginx.conf` publicam e servem `appsettings.json` (cenário 6) sem alterar `../docker-compose.yml`

---

## Dependências e ordem de execução

- **Fase 1** sem dependências; **Fase 2** depende dela e bloqueia as demais.
- **US1** e **US2** (P1) dependem só da Fase 2; **US3** (P2) idem; **US4** revisa o cliente completo, então vem depois de US1-US3.
- US1, US2 e US3 mexem no mesmo arquivo (`CfpApiClient.cs`): executar em sequência, não em paralelo.
- Dentro da Fase 2: T003-T007 em paralelo, depois T008, depois T009.

## Exemplo de paralelismo

```text
Fase 1: T001 + T002
Fase 2: T003 + T004 + T005 + T006 + T007  → T008 → T009
Fase 4: T012 pode rodar junto com T010/T011 (arquivo diferente)
```

## Estratégia de implementação

1. **MVP**: Fases 1, 2 e 3 (leitura de eventos e palestras) e validar com o quickstart cenário 1.
2. Acrescentar US2 (envio e erros por campo), depois US3 (status).
3. Fechar com US4 e a Fase 7.

## Resumo

- Total: 20 tarefas. Configuração: 2. Fundação: 7. US1: 2. US2: 3. US3: 1. US4: 2. Acabamento: 3.
- Oportunidades de paralelismo: T001/T002, T003-T007, T012.

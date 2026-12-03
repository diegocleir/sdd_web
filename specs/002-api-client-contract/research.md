# Pesquisa: Contrato e Cliente da API no Front-end

Sem itens "NEEDS CLARIFICATION" no contexto técnico. Decisões verificadas:

## 1. Leitura do erro 400 de validação
- **Decisão**: desserializar o corpo com um record privado (`errors`: `Dictionary<string, string[]>`) dentro do `CfpApiClient`.
- **Justificativa**: `Microsoft.AspNetCore.Http.HttpValidationProblemDetails` não está disponível no Blazor WASM (erro de compilação CS0234 verificado). O JSON é o mesmo do ProblemDetails de validação.
- **Alternativas**: referenciar `Microsoft.AspNetCore.Http.Abstractions` (dependência extra para um único tipo, contra o Princípio I); `ProblemDetails` manual por `JsonDocument` (mais código).

## 2. Configuração do endereço
- **Decisão**: `wwwroot/appsettings.json`, lido por `builder.Configuration["ApiBaseUrl"]`.
- **Justificativa**: o Blazor WASM carrega `appsettings.json` automaticamente; é servido como estático pelo nginx e pode ser trocado sem recompilar.
- **Alternativas**: constante no código (proibida pelo Princípio VI); variável de ambiente (não existe no navegador).

## 3. JSON
- **Decisão**: `JsonSerializerOptions(JsonSerializerDefaults.Web)` (camelCase) + `JsonStringEnumConverter`.
- **Justificativa**: contrato usa camelCase e enums como texto. O padrão Web também ignora diferença de maiúsculas na leitura.

## 4. Erros gerais
- **Decisão**: `ApiException` com mensagem em português; `HttpRequestException` (rede/CORS/fora do ar), 404, 400 sem campos e demais status viram `ApiException`.
- **Justificativa**: telas tratam só dois tipos de exceção (`ApiValidationException` por campo; `ApiException` geral).
- **Alternativas**: devolver um tipo `Result<T>` (mais cerimônia); deixar exceções cruas (mensagens em inglês, sem distinção).

## 5. Ciclo de vida
- **Decisão**: `HttpClient` e `CfpApiClient` como Scoped, conforme decisão do usuário. Em WASM, Scoped equivale a um por aplicação.

## 6. Valores do enum
- **Decisão**: `TalkStatus` usado também na resposta; `UpdateStatusAsync` aceita `Pending`? O contrato permite só Approved/Rejected: o cliente lança `ArgumentException` para `Pending` antes de chamar a API.
- **Justificativa**: evita uma chamada que a API sempre recusaria (RF-006).

# Plano de Implementação: Contrato e Cliente da API no Front-end

**Branch**: `002-api-client-contract` | **Data**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Entrada**: Especificação em `/specs/002-api-client-contract/spec.md`

**Seções do contrato usadas**: Event, Talk, GET /api/events, GET /api/talks, POST /api/talks, PATCH /api/talks/{id}/status (`docs/contrato-api.md`).

## Resumo

Adicionar ao projeto Blazor WebAssembly `MiniCfp.Web` uma única classe `CfpApiClient` (sem interface) com as quatro operações do contrato, modelos em `Models/`, uma `ApiValidationException` para erros 400 do envio (dicionário campo → mensagens) e uma `ApiException` para falhas gerais. O endereço da API vem de `wwwroot/appsettings.json` (`ApiBaseUrl`), publicado e servido pelo nginx junto com o front.

## Contexto Técnico

**Linguagem/Versão**: C# / .NET 10 (Blazor WebAssembly standalone, já existente)

**Dependências Principais**: `HttpClient` e `System.Net.Http.Json` (já inclusos no SDK); nenhum pacote novo

**Armazenamento**: N/A

**Testes**: Nenhum teste automatizado (decisão do usuário); validação manual via [quickstart.md](quickstart.md)

**Plataforma Alvo**: Navegador (WASM), nginx em container (`http://localhost:5200`); API em `http://localhost:5080`

**Tipo de Projeto**: front-end estático

**Restrições**: uma única implementação, sem interface nem simulação; sem autenticação; mensagens ao usuário em português do Brasil; `../docker-compose.yml` não é alterado

**Escala/Escopo**: 4 operações, 3 modelos de resposta/enum, 1 modelo de entrada, 2 exceções

## Verificação da Constituição

| Princípio | Status |
|-----------|--------|
| I. Simplicidade | OK: uma classe concreta, sem interface/camadas/bibliotecas. Desvio justificado abaixo (DTO de erro próprio) |
| II. Contrato primeiro | OK: só os endpoints, campos e erros do contrato |
| III. Fidelidade ao layout | N/A: sem telas |
| IV. CSS puro | N/A |
| V. Container/nginx | OK: `appsettings.json` em `wwwroot` é publicado como estático; compose intocado |
| VI. Config externa | OK: `ApiBaseUrl` em arquivo de configuração, não no código |
| VII. Sem autenticação | OK |
| VIII. Português do Brasil | OK: mensagens de validação e de erro geral em pt-BR |

Resultado: aprovado, sem violações. Reavaliado após o design: continua aprovado.

## Estrutura do Projeto

### Documentação

```text
specs/002-api-client-contract/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── cfp-api-client.md
└── tasks.md          # criado por /speckit-tasks
```

### Código-fonte

```text
MiniCfp.Web/
├── Models/
│   ├── EventResponse.cs        # record
│   ├── TalkResponse.cs         # record
│   ├── TalkStatus.cs           # enum Pending, Approved, Rejected
│   └── CreateTalkRequest.cs    # classe mutável com Data Annotations
├── Services/
│   ├── CfpApiClient.cs
│   ├── ApiValidationException.cs
│   └── ApiException.cs
├── wwwroot/appsettings.json    # { "ApiBaseUrl": "http://localhost:5080" }
└── Program.cs                  # registra HttpClient e CfpApiClient (Scoped)
```

**Decisão de estrutura**: projeto único já existente; apenas as pastas `Models` e `Services` são novas.

## Pontos de Atenção

- **`HttpValidationProblemDetails` indisponível no WASM**: o tipo pertence ao framework ASP.NET Core de servidor (verificado: não compila no projeto Blazor WASM). Em vez de adicionar pacote, o cliente lê o 400 com um record privado mínimo (`title`, `errors` como `Dictionary<string, string[]>`), com o mesmo formato JSON do ProblemDetails. É um desvio do texto da decisão técnica, sem mudar o comportamento.
- **`ApiException` (acréscimo)**: a decisão técnica só prevê `ApiValidationException`. Para atender RF-010/RF-011 (erro geral exibível), falhas de rede, 404, 400 de status e respostas inesperadas viram `ApiException` com mensagem em português. É uma classe pequena e necessária.
- **Chaves de erro**: a API devolve `title`, `speakerName`, `eventId` (camelCase); o dicionário preserva as chaves como vierem, e o cliente casa sem diferenciar maiúsculas. Chaves desconhecidas e 400 sem erros viram `ApiException` (casos limite da spec).
- **CORS**: a página em `:5200` chama a API em `:5080`, origem diferente; a API precisa permitir essa origem. Está fora deste projeto; se faltar, será visto como "API fora do ar" no quickstart.
- **`ApiBaseUrl` ausente**: o `Program.cs` do usuário usa `!`; será mantido, mas com falha clara na inicialização se o valor estiver vazio.
- **Constituição Princípio VI** cita 5080 como porta do front; na prática 5080 é a API e o front é 5200 (já registrado na feature 001). Emenda PATCH pendente, sem impacto aqui.

## Rastreamento de Complexidade

Sem violações a justificar.

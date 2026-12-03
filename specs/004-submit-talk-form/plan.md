# Plano de Implementação: Tela Enviar palestra do Mini-CFP

**Branch**: `004-submit-talk-form` | **Data**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Entrada**: Especificação em `/specs/004-submit-talk-form/spec.md`

**Seções do contrato usadas**: Event, Talk, `GET /api/events` e `POST /api/talks` (`docs/contrato-api.md`), via `CfpApiClient.GetEventsAsync` e `CfpApiClient.SubmitTalkAsync` (feature 002).

## Resumo

Implementar a página em `Pages/Submit.razor`, que injeta `CfpApiClient`, carrega os eventos ativos em `OnInitializedAsync` e usa `EditForm` ligado a um `CreateTalkRequest`. A validação local vem das anotações já existentes no modelo (`DataAnnotationsValidator`); os erros de validação da API (`ApiValidationException`) entram num `ValidationMessageStore`, com as chaves do ProblemDetails mapeadas para as propriedades do modelo sem diferenciar maiúsculas de minúsculas. Cada campo mostra o erro num `span.field_error` (via `ValidationMessage`) no lugar do texto de ajuda, e o `div.field` ganha `field--invalid`. Sucesso e erro geral usam `alert alert--success` / `alert alert--error`. Após o sucesso, uma nova instância de `CreateTalkRequest` limpa o formulário. O estilo novo vai para o único `wwwroot/css/app.css`. Sem testes automatizados.

## Contexto Técnico

**Linguagem/Versão**: C# / .NET 10 (Blazor WebAssembly standalone, já existente)

**Dependências Principais**: nenhuma nova; usa `CfpApiClient`, `CreateTalkRequest`, `EventResponse`, `ApiException` e `ApiValidationException` já existentes

**Armazenamento**: N/A

**Testes**: nenhum automatizado (decisão do usuário); validação manual via [quickstart.md](quickstart.md)

**Plataforma Alvo**: navegador (WASM), servido por nginx em container

**Tipo de Projeto**: front-end estático

**Restrições**: CSS puro em arquivo único; textos em pt-BR; sem autenticação; `../docker-compose.yml` intocado

**Escala/Escopo**: 1 página alterada, 1 arquivo de CSS estendido; nenhum modelo/serviço novo

## Verificação da Constituição

| Princípio | Situação |
|---|---|
| I. Simplicidade | OK. Só recursos nativos do Blazor (`EditForm`, `ValidationMessageStore`); sem camadas ou bibliotecas novas. |
| II. Contrato Primeiro | OK. Usa apenas `GET /api/events` e `POST /api/talks`, com as chaves `title`, `speakerName`, `eventId`. |
| III. Fidelidade ao Layout | Atenção. `submit.html` não existe; referência é `submit.png` (só estado inicial). Estados de sucesso/erro seguem o padrão visual de `alert` existente. Divergência registrada na spec. |
| IV. CSS Puro | OK. Estilos acrescentados em `app.css`. |
| V. Container | OK. Nada muda no Dockerfile nem no compose. |
| VI. Configuração externa | OK. URL da API já vem de `appsettings.json`. |
| VII. Sem autenticação | OK. |
| VIII. pt-BR | OK. Mensagens já em português nas anotações do modelo. |

Reavaliação pós-design: sem violações; nada em Acompanhamento de Complexidade.

## Estrutura do Projeto

### Documentação (esta funcionalidade)

```text
specs/004-submit-talk-form/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── submit-ui.md
└── tasks.md        # gerado por /speckit-tasks
```

### Código-fonte

```text
MiniCfp.Web/
├── Pages/Submit.razor        # alterado: formulário completo
└── wwwroot/css/app.css       # alterado: field, field--invalid, field_error, alert--success, formulário
```

**Decisão de Estrutura**: tudo na página, sem componente extra, pois há um único formulário.

## Observação sobre as decisões técnicas informadas

A lista pedida cita classes de tabela, etiquetas e estado vazio (`table-wrapper`, `table`, `badge*`, `empty`, `empty_text`). Elas pertencem ao Dashboard e não existem nesta tela; já estão no CSS e **não são usadas** aqui. Aqui entram apenas `field`, `field--invalid`, `field_error`, `alert`, `alert--success`, `alert--error` e `btn`.

# Plano de Implementação: Ações de Aprovação no Dashboard

**Branch**: `005-approve-reject-talks` | **Data**: 2026-12-03 | **Spec**: [spec.md](spec.md)

**Entrada**: Especificação em `/specs/005-approve-reject-talks/spec.md`

**Seções do contrato usadas**: Talk, `PATCH /api/talks/{id}/status` (204/400/404) e `GET /api/talks` (`docs/contrato-api.md`), via `CfpApiClient.UpdateStatusAsync` e `CfpApiClient.GetTalksAsync` (feature 002).

## Resumo

Alterar apenas `Pages/Dashboard.razor` (mais estilos em `wwwroot/css/app.css`). Na coluna Ações, linhas com `TalkStatus.Pending` ganham `div.table_actions` com dois botões: "Aprovar" (`button button--small button--primary`) e "Rejeitar" (`button button--small button--secondary`). O clique chama `Api.UpdateStatusAsync(id, Approved|Rejected)`; em sucesso, a lista é recarregada com `Api.GetTalksAsync()` e a tabela re-renderiza sem recarregar a página. O id da linha em processamento fica em estado da página e desabilita os botões dela. Falhas (`ApiException`) vão para uma mensagem `alert alert--error` acima da tabela, sem alterar a lista. Sem testes automatizados.

## Contexto Técnico

**Linguagem/Versão**: C# / .NET 10 (Blazor WebAssembly standalone, já existente)

**Dependências Principais**: nenhuma nova; usa `CfpApiClient`, `TalkResponse`, `TalkStatus`, `ApiException`

**Armazenamento**: N/A

**Testes**: nenhum automatizado (decisão do usuário); validação manual via [quickstart.md](quickstart.md)

**Plataforma Alvo**: navegador (WASM), servido por nginx em container

**Tipo de Projeto**: front-end estático

**Restrições**: CSS puro em arquivo único; textos em pt-BR; sem autenticação; `../docker-compose.yml` intocado

**Escala/Escopo**: 1 página alterada, `app.css` estendido; nenhum modelo/serviço novo

## Verificação da Constituição

| Princípio | Situação |
|---|---|
| I. Simplicidade | OK. Só estado local na página e chamadas já existentes; sem camadas ou bibliotecas novas. |
| II. Contrato Primeiro | OK. Usa apenas `PATCH /api/talks/{id}/status` e `GET /api/talks`; 400 e 404 já mapeados em `ApiException` pelo cliente. |
| III. Fidelidade ao Layout | Atenção. `index.html` citado na decisão técnica **não existe** em `docs/layout/` (só `index.png`). As classes `button`, `button--small`, `button--primary`, `button--secondary` e `table_actions` não existem em `app.css` e serão criadas seguindo o PNG (Aprovar em amarelo de destaque, Rejeitar escuro, alinhados à direita). Divergência registrada. |
| IV. CSS Puro | OK. Estilos acrescentados em `app.css`. |
| V. Container | OK. Nada muda no Dockerfile nem no compose. |
| VI. Configuração externa | OK. |
| VII. Sem autenticação | OK. |
| VIII. pt-BR | OK. Rótulos "Aprovar"/"Rejeitar"; erros vêm do `ApiException` já em português. |

Reavaliação pós-design: sem violações; nada em Acompanhamento de Complexidade.

## Estrutura do Projeto

### Documentação (esta funcionalidade)

```text
specs/005-approve-reject-talks/
├── plan.md
├── research.md
├── data-model.md
├── quickstart.md
├── contracts/
│   └── dashboard-actions-ui.md
└── tasks.md        # gerado por /speckit-tasks
```

### Código-fonte

```text
MiniCfp.Web/
├── Pages/Dashboard.razor        # alterado: coluna Ações, estado de ação, erro de ação
└── wwwroot/css/app.css          # alterado: .button*, .table_actions, alert acima da tabela
```

**Decisão de Estrutura**: nenhum arquivo novo de código; a lógica cabe no bloco `@code` da página existente.

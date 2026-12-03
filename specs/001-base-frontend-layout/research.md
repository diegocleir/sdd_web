# Research: Estrutura base do front-end

## Decisões

- **Blazor WASM standalone .NET 10**: imposto pelo usuário; gera arquivos estáticos compatíveis com a constituição (V).
- **Roteamento**: `Router` do Blazor + `NavLink` (`Match=NavLinkMatch.All` no Dashboard para não ficar ativo em `/submit`). Alternativa descartada: JS manual.
- **Fallback de rotas**: nginx `try_files $uri $uri/ /index.html` (o pedido escreve `$url/`, interpretado como `$uri/`). Garante acesso direto e recarga (FR-006).
- **MIME**: `application/wasm` para `.wasm` (o nginx:alpine já inclui no mime.types em versões recentes; mantido explícito por garantia).
- **Rota não encontrada**: `NotFound` do Router renderiza o `MainLayout` com mensagem pt-BR e link ao Dashboard (FR-007).
- **Porta**: compose existente publica `5200:80`; nginx escuta na 80.
- **Sem testes**: decisão do usuário; verificação manual.
- **Estilos/fonte**: dependem de arquivos de referência ausentes (ver Pendências no plan.md).

## Alternativas consideradas

- Servir com `dotnet` em vez de nginx: contraria a constituição (V).
- Manter Bootstrap: proibido (IV).

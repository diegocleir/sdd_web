# Quickstart: validação manual

Sem testes automatizados. Validar no navegador com a API real.

## Pré-requisitos
- `docker compose up --build` na raiz do repositório, ou API em `:5080` e `dotnet run` em `MiniCfp.Web`; CORS liberado para o front.

## Cenários
1. **Tabela** (US1): com palestras nos três status, abrir `/`. Esperado: título, subtítulo, colunas Título/Palestrante/Evento/Status/Ações, etiquetas distintas, coluna Ações sem botões. Comparar com `docs/layout/index.png`.
2. **Carregando** (US2): throttling de rede nas ferramentas do navegador. Esperado: "Carregando palestras..." e depois a tabela.
3. **Vazio** (US3): banco sem palestras. Esperado: "Nenhuma palestra enviada ainda." e botão "Enviar palestra" que leva a `/submit`.
4. **Erro** (US4): `docker compose stop api` e recarregar. Esperado: alerta de erro em português, sem tabela nem estado vazio.
5. **Textos longos**: título de 160 caracteres não quebra o layout.

Contrato de UI: [contracts/dashboard-ui.md](contracts/dashboard-ui.md).

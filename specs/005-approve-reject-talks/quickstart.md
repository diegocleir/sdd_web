# Quickstart: validar as ações de aprovação

**Pré-requisitos**: API do Mini-CFP rodando com ao menos 2 palestras Pendentes, 1 Aprovada e 1 Rejeitada; front em `http://localhost:5080` (ver `../docker-compose.yml`) ou `dotnet run` em `MiniCfp.Web`.

## Cenários (manuais; sem testes automatizados)

1. **Botões**: abrir `/`; linhas Pendentes mostram "Aprovar" (destaque) e "Rejeitar" (escuro) à direita; Aprovada/Rejeitada sem botões. Comparar com `docs/layout/index.png`.
2. **Aprovar**: clicar em "Aprovar"; etiqueta vira "Aprovada", botões somem, sem recarregar a página (aba Rede: PATCH 204 seguido de GET `/api/talks`; sem navegação).
3. **Rejeitar**: idem com "Rejeitar" → "Rejeitada".
4. **Em andamento**: atrasar a API (throttling do DevTools); ao clicar, os dois botões da linha ficam desabilitados e cliques repetidos não geram novo PATCH; botões de outras linhas seguem habilitados.
5. **Falha de rede**: parar a API e clicar; alerta vermelho acima da tabela, status "Pendente" e botões habilitados novamente.
6. **Palestra já avaliada (400)**: aprovar a mesma palestra em outra aba/via API e depois clicar na aba antiga; alerta com a mensagem de 400, status exibido inalterado.
7. **Palestra inexistente (404)**: remover a palestra na API e clicar; alerta "Palestra não encontrada.".
8. **Limpeza do erro**: após uma falha, iniciar nova ação; o alerta anterior some.

Contratos: [dashboard-actions-ui.md](contracts/dashboard-actions-ui.md), [data-model.md](data-model.md).

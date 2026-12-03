# Especificação da Funcionalidade: Ações de Aprovação no Dashboard

**Branch da Funcionalidade**: `005-approve-reject-talks`

**Criada em**: 2026-12-03

**Status**: Rascunho

**Entrada**: "Ações de aprovação no Dashboard do Mini-CFP. Na tabela do Dashboard, cada palestra com status pendente mostra dois botões na coluna Ações: 'Aprovar' e 'Rejeitar'. Palestras aprovadas ou rejeitadas não mostram botões. Ao clicar em um dos botões, o status da palestra muda e a tabela é atualizada sem recarregar a página. Enquanto a ação está em andamento, os botões daquela linha ficam desabilitados. Se a ação falhar, aparece uma mensagem de erro acima da tabela e o status continua como estava. Os botões seguem o layout de referência em docs/layout/index.png."

**Seções do contrato utilizadas** (`docs/contrato-api.md`): Talk e PATCH /api/talks/{id}/status (alteração de status e respostas 204, 400 e 404); Talk e GET /api/talks (lista exibida na tabela). O acesso à API é feito pela porta de acesso a dados da feature `002-api-client-contract`; a tabela vem da feature `003-dashboard-talks-list`, cuja coluna Ações passa a ser preenchida por esta funcionalidade.

## Cenários de Usuário e Testes *(obrigatório)*

### História 1 - Aprovar ou rejeitar uma palestra pendente (Prioridade: P1)

Na tabela do Dashboard, cada palestra com status Pendente mostra, na coluna Ações, os botões "Aprovar" e "Rejeitar". Ao clicar em um deles, a palestra passa a Aprovada ou Rejeitada, e a linha na tabela é atualizada na hora, sem recarregar a página: a etiqueta de status muda e os botões desaparecem.

**Por que esta prioridade**: É o propósito da funcionalidade e o que permite à pessoa organizadora avaliar as submissões, como já anuncia o subtítulo da tela.

**Teste Independente**: Com palestras pendentes na tabela, clicar em "Aprovar" em uma e "Rejeitar" em outra e conferir que cada etiqueta muda, os botões somem e a página não recarrega.

**Cenários de Aceitação**:

1. **Dado** uma palestra Pendente na tabela, **Quando** a tela é exibida, **Então** a coluna Ações dessa linha mostra os botões "Aprovar" e "Rejeitar".
2. **Dado** uma palestra Pendente, **Quando** a pessoa clica em "Aprovar" e a ação é concluída com sucesso, **Então** o status da palestra passa a Aprovada, a etiqueta da linha mostra "Aprovada" e a linha deixa de mostrar botões.
3. **Dado** uma palestra Pendente, **Quando** a pessoa clica em "Rejeitar" e a ação é concluída com sucesso, **Então** o status passa a Rejeitada, a etiqueta mostra "Rejeitada" e a linha deixa de mostrar botões.
4. **Dado** que a ação foi concluída, **Então** a página não foi recarregada e as demais linhas da tabela permanecem como estavam.
5. **Dado** uma palestra Aprovada ou Rejeitada, **Quando** a tabela é exibida, **Então** a coluna Ações dessa linha não mostra nenhum botão.

---

### História 2 - Feedback enquanto a ação está em andamento (Prioridade: P2)

Enquanto a ação de uma palestra está em andamento, os dois botões daquela linha ficam desabilitados, impedindo cliques repetidos ou contraditórios (aprovar e rejeitar ao mesmo tempo). As demais linhas continuam utilizáveis.

**Por que esta prioridade**: Evita envios duplicados e dá segurança de que o clique foi registrado, mas a aprovação em si já funciona sem isso.

**Teste Independente**: Atrasar a resposta da API, clicar em um botão e conferir que os dois botões da linha ficam desabilitados até a resposta chegar, enquanto os botões de outras linhas seguem habilitados.

**Cenários de Aceitação**:

1. **Dado** uma ação em andamento em uma linha, **Quando** a pessoa tenta clicar novamente em "Aprovar" ou "Rejeitar" dessa linha, **Então** o clique não tem efeito, pois ambos os botões estão desabilitados.
2. **Dado** uma ação em andamento em uma linha, **Quando** a pessoa observa as outras linhas pendentes, **Então** os botões delas continuam habilitados.
3. **Dado** que a ação terminou (com sucesso ou falha), **Então** os botões daquela linha deixam de estar desabilitados por causa da ação (em caso de sucesso, a linha já não mostra botões).

---

### História 3 - Falha na ação (Prioridade: P2)

Se a ação falhar (API fora do ar, palestra que não está mais pendente, palestra inexistente ou qualquer outro erro), aparece uma mensagem de erro em português do Brasil acima da tabela, e a palestra continua com o status e os botões que tinha antes do clique.

**Por que esta prioridade**: Impede que a pessoa acredite que a avaliação foi registrada quando não foi, e permite tentar de novo.

**Teste Independente**: Com a API desligada (ou respondendo erro), clicar em "Aprovar" e conferir a mensagem de erro acima da tabela e o status inalterado, com os botões novamente habilitados.

**Cenários de Aceitação**:

1. **Dado** uma palestra Pendente, **Quando** a pessoa clica em um botão e a ação falha, **Então** aparece uma mensagem de erro em português acima da tabela.
2. **Dado** que a ação falhou, **Então** a etiqueta da palestra continua "Pendente" e os botões "Aprovar" e "Rejeitar" voltam a ficar habilitados para nova tentativa.
3. **Dado** uma mensagem de erro visível, **Quando** uma nova ação é iniciada, **Então** a mensagem anterior deixa de ser exibida (e só reaparece se a nova ação também falhar).
4. **Dado** que a ação falhou, **Então** as demais linhas da tabela não são alteradas.

---

### Casos Limite

- Palestra que já foi aprovada ou rejeitada por outra pessoa desde o carregamento da tela: a API recusa a ação (400 no contrato); a tela trata como falha comum, mostra o erro e mantém o status exibido (a tela não recarrega a lista por conta própria).
- Palestra que deixou de existir (404 no contrato): tratada como falha comum, com mensagem de erro.
- Ações em linhas diferentes ao mesmo tempo: cada linha controla seu próprio estado de "em andamento"; uma não bloqueia a outra.
- Falha seguida de sucesso em outra linha: a mensagem de erro anterior some quando a nova ação começa.
- Tabela vazia, carregando ou em erro de carregamento (feature 003): nenhum botão é exibido, pois não há linhas.

## Requisitos *(obrigatório)*

### Requisitos Funcionais

- **FR-001**: Cada linha com palestra de status Pendente MUST mostrar, na coluna Ações, os botões "Aprovar" e "Rejeitar".
- **FR-002**: Linhas com palestra Aprovada ou Rejeitada MUST NOT mostrar nenhum botão na coluna Ações.
- **FR-003**: Ao clicar em "Aprovar", a tela MUST solicitar à API a mudança do status da palestra para Aprovada; ao clicar em "Rejeitar", para Rejeitada (PATCH /api/talks/{id}/status do contrato), usando exclusivamente a porta de acesso a dados da feature `002-api-client-contract`.
- **FR-004**: Em caso de sucesso (204 no contrato), a tela MUST atualizar a linha da palestra (etiqueta de status e ausência de botões) sem recarregar a página e sem alterar as demais linhas.
- **FR-005**: Enquanto a ação de uma palestra estiver em andamento, ambos os botões daquela linha MUST ficar desabilitados; os botões das outras linhas MUST permanecer habilitados.
- **FR-006**: Em caso de falha de qualquer natureza (inclusive 400 e 404 do contrato e API indisponível), a tela MUST exibir uma mensagem de erro em português do Brasil acima da tabela e MUST manter o status e os botões da palestra como estavam antes do clique.
- **FR-007**: Ao iniciar uma nova ação, a mensagem de erro de uma ação anterior MUST deixar de ser exibida.
- **FR-008**: Ao fim de uma ação que falhou, os botões da linha MUST voltar a ficar habilitados.
- **FR-009**: A aparência dos botões (estilo de destaque para "Aprovar" e estilo secundário para "Rejeitar", posição na coluna Ações, alinhada à direita) MUST seguir o layout de referência `docs/layout/index.png`.
- **FR-010**: Todos os textos introduzidos (rótulos dos botões, mensagem de erro) MUST estar em português do Brasil.
- **FR-011**: A mensagem de erro MUST derivar dos erros definidos no contrato/porta de acesso a dados, sem depender de dados fora do contrato.

### Entidades-Chave

- **Palestra**: submissão exibida na tabela; atributos usados: identificador e status (Pendente, Aprovada ou Rejeitada). Transições permitidas: Pendente → Aprovada e Pendente → Rejeitada; não há outras.

## Critérios de Sucesso *(obrigatório)*

### Resultados Mensuráveis

- **SC-001**: A pessoa organizadora aprova ou rejeita uma palestra pendente com um único clique, sem recarregar a página, em 100% dos casos de sucesso.
- **SC-002**: Em 100% das linhas Aprovadas ou Rejeitadas, nenhum botão de ação é exibido; em 100% das linhas Pendentes, os dois botões são exibidos.
- **SC-003**: Durante uma ação em andamento, 0 cliques adicionais na mesma linha geram novas solicitações.
- **SC-004**: Em 100% das falhas simuladas (API fora do ar, 400, 404), a pessoa vê uma mensagem de erro compreensível acima da tabela e o status exibido permanece o anterior.
- **SC-005**: Comparada lado a lado com o layout de referência, a coluna Ações não apresenta divergência visual não justificada.

## Premissas

- Texto exato da mensagem de erro não foi definido; usa-se a mensagem geral em português já fornecida pela porta de acesso a dados, ou uma equivalente curta (por exemplo, "Não foi possível atualizar a palestra. Tente novamente.").
- O contrato não define mensagens específicas para 400 e 404; ambos recebem o mesmo tratamento de falha comum.
- Não há confirmação antes de aprovar/rejeitar nem opção de desfazer; a transição é definitiva conforme o contrato (apenas palestras Pendentes podem ser alteradas).
- Em caso de falha, a tela não recarrega a lista automaticamente; o status exibido permanece o anterior.
- Pode haver uma única mensagem de erro visível por vez, acima da tabela.
- Sem autenticação: qualquer pessoa que abra o Dashboard pode aprovar ou rejeitar.
- Fora de escopo: filtros, paginação, edição de palestras, comentários/justificativa de rejeição, tela de envio.
- Depende das features `001-base-frontend-layout`, `002-api-client-contract` e `003-dashboard-talks-list`.

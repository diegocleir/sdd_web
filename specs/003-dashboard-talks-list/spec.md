# Especificação da Funcionalidade: Tela Dashboard do Mini-CFP

**Branch da Funcionalidade**: `003-dashboard-talks-list`

**Criada em**: 2026-12-03

**Status**: Rascunho

**Entrada**: "Tela Dashboard do Mini-CFP. Na página inicial, a pessoa organizadora vê todas as palestras enviadas em uma tabela com as colunas Título, Palestrante, Evento e Status. O status aparece como etiqueta (Pendente, Aprovada, Rejeitada), cada uma com seu estilo. Mostra mensagem de carregamento enquanto os dados carregam; estado vazio 'Nenhuma palestra enviada ainda.' com botão para a página de envio; mensagem de erro geral se a API não responder. Segue o layout de referência. A coluna Ações existe, porém vazia (aprovar/rejeitar ficam para outra feature). Dados vêm da porta de acesso a dados da feature anterior."

**Seções do contrato utilizadas**: Talk e GET /api/talks (`docs/contrato-api.md`), via porta de acesso a dados da feature `002-api-client-contract`.

## Cenários de Usuário e Testes *(obrigatório)*

### História 1 - Ver todas as palestras enviadas (Prioridade: P1)

Ao abrir a página inicial, a pessoa organizadora vê o título "Palestras enviadas", o subtítulo e uma tabela com uma linha por palestra, contendo Título, Palestrante, Evento e Status, na ordem entregue pela API (mais recentes primeiro). O status aparece como etiqueta: "Pendente", "Aprovada" ou "Rejeitada", cada uma com estilo visual próprio. A tabela tem também a coluna Ações, que nesta funcionalidade fica vazia em todas as linhas.

**Por que esta prioridade**: É o propósito da tela e o único caminho que entrega valor à pessoa organizadora: saber o que foi enviado e em que situação está.

**Teste Independente**: Com a API devolvendo palestras nos três status, abrir a página inicial e conferir título, subtítulo, cabeçalhos, conteúdo das linhas, etiquetas distintas e coluna Ações vazia.

**Cenários de Aceitação**:

1. **Dado** que existem palestras, **Quando** a página inicial é aberta, **Então** a tela exibe o título "Palestras enviadas", o subtítulo de referência e uma tabela com as colunas Título, Palestrante, Evento, Status e Ações.
2. **Dado** uma palestra com status Pendente, Aprovada ou Rejeitada, **Quando** a tabela é exibida, **Então** o status aparece como etiqueta com o texto "Pendente", "Aprovada" ou "Rejeitada", respectivamente, cada uma com estilo próprio.
3. **Dado** que existem palestras, **Quando** a tabela é exibida, **Então** a coluna Ações existe, mas não contém nenhum botão em nenhuma linha.
4. **Dado** que existem palestras, **Quando** a tabela é exibida, **Então** todas as palestras aparecem, na ordem entregue pela API.

---

### História 2 - Acompanhar o carregamento (Prioridade: P2)

Enquanto as palestras são buscadas, a tela mostra uma mensagem de carregamento, em vez de uma tabela vazia ou de um estado vazio enganoso.

**Por que esta prioridade**: Evita que a pessoa interprete a demora como "não há palestras", mas a tela já é útil sem isso.

**Teste Independente**: Atrasar a resposta da API e verificar que a mensagem de carregamento aparece e some quando os dados chegam.

**Cenários de Aceitação**:

1. **Dado** que a busca de palestras está em andamento, **Quando** a tela é exibida, **Então** aparece uma mensagem de carregamento e nem a tabela, nem o estado vazio, nem o erro são mostrados.
2. **Dado** que a busca terminou, **Quando** os dados chegam, **Então** a mensagem de carregamento desaparece.

---

### História 3 - Estado vazio com caminho para enviar (Prioridade: P2)

Quando não há nenhuma palestra, a tela mostra "Nenhuma palestra enviada ainda." e um botão que leva à página de envio de palestra, conforme o estado vazio previsto no layout de referência.

**Por que esta prioridade**: Orienta o primeiro uso da plataforma e evita uma tela em branco.

**Teste Independente**: Com a API devolvendo lista vazia, abrir a página inicial, conferir a mensagem e acionar o botão.

**Cenários de Aceitação**:

1. **Dado** que a API devolve uma lista vazia, **Quando** a página inicial é aberta, **Então** aparece "Nenhuma palestra enviada ainda." e um botão, sem a tabela de palestras.
2. **Dado** o estado vazio, **Quando** a pessoa aciona o botão, **Então** é levada à página de envio de palestra.

---

### História 4 - Falha ao buscar palestras (Prioridade: P2)

Se a API não responder ou responder com erro, a tela mostra uma mensagem de erro geral, em português, em vez da tabela ou do estado vazio.

**Por que esta prioridade**: Impede que uma falha seja confundida com "nenhuma palestra" e dá à pessoa clareza do que houve.

**Teste Independente**: Com a API desligada, abrir a página inicial e conferir a mensagem de erro geral.

**Cenários de Aceitação**:

1. **Dado** que a API está fora do ar ou responde com erro, **Quando** a página inicial é aberta, **Então** aparece uma mensagem de erro geral em português do Brasil.
2. **Dado** o estado de erro, **Então** a tabela e o estado vazio não são exibidos.

---

### Casos Limite

- Título ou nome de evento/palestrante longos: o texto deve permanecer legível sem quebrar o layout da tabela.
- Falha após carregamento anterior bem-sucedido não se aplica: a tela carrega os dados uma vez ao ser aberta; reabrir a página repete a busca.
- Lista com muitas palestras: todas são exibidas (sem paginação nesta funcionalidade).

## Requisitos *(obrigatório)*

### Requisitos Funcionais

- **FR-001**: A página inicial MUST exibir o título "Palestras enviadas" e o subtítulo definido no layout de referência.
- **FR-002**: A tela MUST obter as palestras exclusivamente pela porta de acesso a dados criada na feature `002-api-client-contract`.
- **FR-003**: Havendo palestras, a tela MUST exibir uma tabela com as colunas Título, Palestrante, Evento, Status e Ações, com uma linha por palestra, na ordem entregue pela API.
- **FR-004**: O status de cada palestra MUST ser exibido como etiqueta com o texto "Pendente", "Aprovada" ou "Rejeitada", cada uma com estilo visual distinto conforme o layout de referência.
- **FR-005**: A coluna Ações MUST existir, mas MUST permanecer vazia em todas as linhas (sem botões de aprovar/rejeitar).
- **FR-006**: Enquanto a busca estiver em andamento, a tela MUST exibir uma mensagem de carregamento em português e MUST NOT exibir tabela, estado vazio ou erro.
- **FR-007**: Não havendo palestras, a tela MUST exibir "Nenhuma palestra enviada ainda." e um botão que leva à página de envio de palestra.
- **FR-008**: Se a busca falhar, a tela MUST exibir uma mensagem de erro geral em português, sem tabela nem estado vazio.
- **FR-009**: Os quatro estados (carregando, com palestras, vazio, erro) MUST ser mutuamente exclusivos.
- **FR-010**: A aparência MUST seguir o layout de referência da tela inicial, incluindo o estado vazio nele previsto.
- **FR-011**: Todos os textos da tela MUST estar em português do Brasil.

### Entidades-Chave

- **Palestra**: submissão exibida na tabela; atributos usados: título, nome do palestrante, nome do evento e status (Pendente, Aprovada ou Rejeitada).

## Critérios de Sucesso *(obrigatório)*

### Resultados Mensuráveis

- **SC-001**: Em 100% dos casos de teste (com palestras, vazio, carregando, erro), a tela mostra exatamente um dos quatro estados esperados.
- **SC-002**: A pessoa organizadora identifica o status de qualquer palestra apenas pela etiqueta, sem outra informação, em 100% das linhas exibidas.
- **SC-003**: A partir do estado vazio, a pessoa chega à página de envio com um único clique.
- **SC-004**: Comparada lado a lado com o layout de referência, a tela não apresenta divergência visual não justificada nos quatro estados.
- **SC-005**: Com a API desligada, a pessoa vê uma mensagem de erro compreensível em vez de tela em branco em 100% das tentativas.

## Premissas

- O arquivo `docs/layout/index.html` citado na solicitação **não existe** na pasta do projeto; só há `docs/layout/index.png` (que mostra título, subtítulo "Avalie as palestras pendentes e aprove ou rejeite cada submissão.", tabela e etiquetas, mas não mostra o estado vazio). Premissa: o PNG é a referência visual; o estilo do estado vazio e do botão segue o padrão visual do restante da tela até que o HTML seja fornecido.
- O texto exato da mensagem de carregamento e da mensagem de erro geral não foi definido; usa-se a mensagem geral já fornecida pela porta de acesso a dados para o erro, e uma mensagem curta como "Carregando palestras..." para o carregamento.
- O rótulo do botão do estado vazio é "Enviar palestra", alinhado ao item de navegação existente.
- Não há paginação, filtros, ordenação ou atualização automática; a busca ocorre ao abrir a página.
- O cabeçalho e a navegação do topo (Dashboard / Enviar palestra) já existem na feature `001-base-frontend-layout`.
- Fora de escopo: aprovar/rejeitar palestras (feature futura), tela de envio.
- Sem autenticação: qualquer pessoa que abra a página inicial vê a lista.

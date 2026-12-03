# Especificação da Funcionalidade: Contrato e Cliente da API no Front-end

**Branch da Funcionalidade**: `002-api-client-contract`

**Criada em**: 2026-12-03

**Status**: Rascunho

**Entrada**: "Contrato e cliente da API no front-end. Uma única porta de acesso aos dados da plataforma, com quatro operações que espelham `docs/contrato-api.md`: listar eventos ativos, listar todas as palestras, enviar nova palestra e alterar o status de uma palestra (aprovada ou rejeitada). Endereço da API configurável. Erros de validação organizados por campo; falhas gerais com mensagem de erro geral."

**Seções do contrato utilizadas**: Event, Talk, GET /api/events, GET /api/talks, POST /api/talks, PATCH /api/talks/{id}/status (`docs/contrato-api.md`).

## Cenários de Usuário e Testes *(obrigatório)*

Nesta funcionalidade, o "usuário" imediato é quem constrói as telas do front-end (as telas são os consumidores do cliente da API); o beneficiário final é a pessoa que usa a plataforma no navegador.

### História 1 - Consultar eventos e palestras (Prioridade: P1)

As telas precisam obter a lista de eventos ativos (para escolher o evento ao enviar uma palestra) e a lista de todas as palestras (para exibir e avaliar), cada uma por uma única operação, já nos formatos do contrato.

**Por que esta prioridade**: Sem leitura de dados nenhuma tela pode ser exibida; é a base de todas as demais funcionalidades.

**Teste Independente**: Pedir os eventos e as palestras ao cliente com a API respondendo e verificar que os dados devolvidos têm exatamente os campos e a ordem definidos no contrato.

**Cenários de Aceitação**:

1. **Dado** que a API está no ar, **Quando** as telas pedem os eventos ativos, **Então** recebem a lista de eventos (id, nome, data), na ordem entregue pela API (por data).
2. **Dado** que a API está no ar, **Quando** as telas pedem as palestras, **Então** recebem a lista com título, palestrante, status, evento e nome do evento, das mais recentes para as mais antigas.
3. **Dado** que não há eventos ou palestras, **Quando** as telas pedem a lista, **Então** recebem uma lista vazia (não um erro).

---

### História 2 - Enviar uma nova palestra com erros por campo (Prioridade: P1)

A tela de envio manda título, nome do palestrante e evento escolhido. Se der certo, recebe a palestra criada (sempre Pendente). Se a API recusar os dados, recebe as mensagens de validação organizadas por campo (título, palestrante, evento), para exibir cada uma junto ao campo correspondente.

**Por que esta prioridade**: É o fluxo principal de escrita da plataforma e o que exige o tratamento de erros mais rico.

**Teste Independente**: Enviar uma palestra válida e uma inválida (título vazio, palestrante acima de 120 caracteres, evento inexistente) e verificar o resultado devolvido em cada caso.

**Cenários de Aceitação**:

1. **Dado** dados válidos, **Quando** a palestra é enviada, **Então** as telas recebem a palestra criada, com status Pendente.
2. **Dado** título vazio ou acima de 160 caracteres, **Quando** a palestra é enviada, **Então** as telas recebem uma mensagem associada ao campo título.
3. **Dado** palestrante vazio ou acima de 120 caracteres, **Quando** a palestra é enviada, **Então** as telas recebem uma mensagem associada ao campo palestrante.
4. **Dado** evento inexistente ou inativo, **Quando** a palestra é enviada, **Então** as telas recebem uma mensagem associada ao campo evento.
5. **Dado** vários campos inválidos ao mesmo tempo, **Quando** a palestra é enviada, **Então** as telas recebem as mensagens de todos eles de uma vez, cada uma no seu campo.

---

### História 3 - Aprovar ou rejeitar uma palestra (Prioridade: P2)

A tela de avaliação altera o status de uma palestra Pendente para Aprovada ou Rejeitada e fica sabendo se a operação teve sucesso ou qual foi o problema.

**Por que esta prioridade**: Completa o ciclo de vida da palestra, mas depende de existirem palestras (Histórias 1 e 2).

**Teste Independente**: Aprovar uma palestra pendente; tentar alterar uma já avaliada; tentar alterar uma palestra inexistente; verificar o resultado de cada caso.

**Cenários de Aceitação**:

1. **Dado** uma palestra Pendente, **Quando** é solicitada a aprovação ou rejeição, **Então** as telas recebem a confirmação de sucesso.
2. **Dado** uma palestra que já não está Pendente, **Quando** é solicitada uma alteração, **Então** as telas recebem um erro geral com mensagem compreensível.
3. **Dado** uma palestra inexistente, **Quando** é solicitada uma alteração, **Então** as telas recebem um erro geral informando que a palestra não foi encontrada.
4. **Dado** um status diferente de Aprovada ou Rejeitada, **Quando** a alteração é solicitada, **Então** a operação é recusada com erro geral (a API a recusa; o cliente não envia por conta própria outro valor).

---

### História 4 - Falhas gerais e endereço configurável (Prioridade: P2)

Quando a API está fora do ar, inacessível ou responde com erro inesperado, as telas recebem uma mensagem de erro geral, em português, que possam exibir. O endereço da API vem de configuração externa, não do código.

**Por que esta prioridade**: Garante robustez e permite trocar de ambiente sem alterar o código; as histórias anteriores funcionam sem isso, mas o produto não é confiável sem ele.

**Teste Independente**: Com a API desligada, pedir qualquer operação e verificar a mensagem geral; alterar o endereço na configuração e verificar que as chamadas passam a ir para o novo endereço sem alterar código.

**Cenários de Aceitação**:

1. **Dado** a API fora do ar, **Quando** qualquer operação é pedida, **Então** as telas recebem uma mensagem de erro geral em português do Brasil.
2. **Dado** uma resposta de erro inesperada (não prevista no contrato), **Quando** qualquer operação é pedida, **Então** as telas recebem a mesma forma de mensagem de erro geral.
3. **Dado** que o endereço configurado é `http://localhost:5080`, **Quando** qualquer operação é feita, **Então** a requisição vai para esse endereço.
4. **Dado** que o endereço é alterado na configuração, **Quando** o front é recarregado, **Então** as requisições usam o novo endereço sem nenhuma alteração de código.

---

### Casos Limite

- Resposta de sucesso da API vazia onde se espera lista: tratar como lista vazia.
- Erro de validação (400) sem campos identificáveis: tratado como erro geral.
- Erro de validação com campo fora do contrato (título, palestrante, evento): mensagem tratada como erro geral, sem se perder.
- Um mesmo campo com mais de uma mensagem: todas as mensagens são entregues, não apenas a primeira.
- Palestra criada com sucesso mas resposta sem corpo utilizável: tratado como erro geral.
- Endereço da API ausente ou inválido na configuração: falha clara e visível (mensagem geral), não comportamento silencioso.
- Perda de conexão no meio de uma operação: tratada como API fora do ar.
- Endereço configurado com ou sem barra final: ambos funcionam igualmente.

## Requisitos *(obrigatório)*

### Requisitos Funcionais

- **RF-001**: O front MUST oferecer uma única porta de acesso aos dados da plataforma; nenhuma tela acessa a API por outro caminho.
- **RF-002**: A porta de acesso MUST oferecer exatamente quatro operações: listar eventos ativos, listar todas as palestras, enviar uma nova palestra e alterar o status de uma palestra.
- **RF-003**: Listar eventos ativos MUST devolver a lista de eventos com id, nome e data (formato aaaa-MM-dd), conforme "Event" e "GET /api/events" do contrato.
- **RF-004**: Listar palestras MUST devolver a lista com id, título, nome do palestrante, status, id do evento e nome do evento, conforme "Talk" e "GET /api/talks" do contrato.
- **RF-005**: Enviar palestra MUST aceitar título, nome do palestrante e id do evento, e devolver a palestra criada (status Pendente), conforme "POST /api/talks".
- **RF-006**: Alterar status MUST aceitar o id da palestra e o novo status (somente Aprovada ou Rejeitada, enviados como "Approved" ou "Rejected") e devolver sucesso sem conteúdo, conforme "PATCH /api/talks/{id}/status".
- **RF-007**: O status MUST trafegar e ser entregue às telas como texto: "Pending", "Approved" ou "Rejected".
- **RF-008**: O endereço da API MUST vir de configuração externa ao código; o valor padrão do ambiente é `http://localhost:5080` (o endereço visto pelo navegador).
- **RF-009**: Quando a API devolver erro de validação no envio de palestra (400), o resultado MUST chegar às telas como mensagens organizadas por campo (título, palestrante, evento), com uma ou mais mensagens por campo.
- **RF-010**: Quando a API estiver fora do ar, inacessível ou devolver erro inesperado, o resultado MUST chegar às telas como um erro geral com mensagem exibível, em português do Brasil.
- **RF-011**: Erros 400 e 404 da alteração de status MUST chegar às telas como erro geral com mensagem exibível, pois o contrato não os associa a campos.
- **RF-012**: As telas MUST conseguir distinguir sem ambiguidade entre sucesso, erro de validação por campo e erro geral.
- **RF-013**: A porta de acesso MUST NOT depender de dados, endpoints ou erros que não estejam em `docs/contrato-api.md`, nem exigir autenticação.

### Entidades-Chave

- **Evento**: Ocasião para a qual palestras são propostas. Atributos: identificador, nome (até 120 caracteres), data. Só eventos ativos são listados.
- **Palestra**: Proposta enviada para um evento. Atributos: identificador, título (obrigatório, até 160), nome do palestrante (obrigatório, até 120), status (Pendente, Aprovada ou Rejeitada), evento (identificador e nome). Nasce sempre Pendente; só Pendente pode ser aprovada ou rejeitada.
- **Erro de validação por campo**: Conjunto de mensagens indexado pelo campo (título, palestrante, evento).
- **Erro geral**: Mensagem única, em português, para falhas que não se associam a um campo.

## Critérios de Sucesso *(obrigatório)*

### Resultados Mensuráveis

- **CS-001**: 100% das telas obtêm eventos, palestras, envio e alteração de status exclusivamente pela porta de acesso única.
- **CS-002**: As quatro operações têm resultado verificado para o caso de sucesso e para cada erro descrito no contrato (400 e 404 incluídos), sem exceções não tratadas.
- **CS-003**: Em um envio com os três campos inválidos, as três mensagens aparecem de uma vez, cada uma junto ao seu campo, sem necessidade de reenviar.
- **CS-004**: Com a API desligada, 100% das operações resultam em uma mensagem de erro geral compreensível em até 10 segundos, sem tela quebrada ou travada.
- **CS-005**: Trocar o endereço da API leva no máximo uma alteração de configuração e recarga da página, com zero alterações de código.

## Premissas

- Esta funcionalidade entrega a camada de acesso aos dados, não as telas; o layout é tratado em outra especificação (001-base-frontend-layout).
- O contrato em `docs/contrato-api.md` é a fonte da verdade. No contrato, o exemplo de `GET /api/events` omite o nome do campo da data e há pequenos erros de digitação nos blocos de exemplo; vale a tabela "Event" (`eventDate`, aaaa-MM-dd).
- O formato de erro de validação (400 do POST) é ProblemDetails com mensagens por chave `title`, `speakerName` e `eventId`.
- Não há autenticação, novas tentativas automáticas, cache nem paginação; o contrato não os prevê.
- As mensagens de erro geral são fixas em português do Brasil e não expõem detalhes técnicos ao usuário.
- A API está disponível no endereço visto pelo navegador, `http://localhost:5080`, e aceita requisições do front.
- Seguem valendo os princípios da constituição do projeto (simplicidade, sem dependências externas de runtime, textos em português do Brasil).

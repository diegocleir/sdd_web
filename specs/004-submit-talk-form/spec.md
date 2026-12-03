# Especificação da Funcionalidade: Tela Enviar palestra do Mini-CFP

**Branch da Funcionalidade**: `004-submit-talk-form`

**Criada em**: 2026-12-03

**Status**: Rascunho

**Entrada**: "Tela Enviar palestra do Mini-CFP. Na página /submit, a pessoa palestrante preenche Título (obrigatório, até 160 caracteres), Nome do palestrante (obrigatório, até 120 caracteres) e Evento (obrigatório, escolhido em uma lista com os eventos ativos, mostrando nome e data). Com dados válidos, a palestra é registrada com status pendente, aparece mensagem de sucesso acima do formulário e o formulário é limpo. Com dados inválidos, cada campo com problema mostra sua mensagem de erro logo abaixo, no lugar do texto de ajuda, tanto para erros detectados na tela quanto para erros de validação devolvidos pela API. Em erro inesperado, aparece mensagem de erro geral acima do formulário. Durante o envio, o botão fica desabilitado. A tela segue o layout de referência, incluindo os estados de sucesso, erro geral e erro de campo."

**Seções do contrato utilizadas**: Event, Talk, `GET /api/events` e `POST /api/talks` (`docs/contrato-api.md`), via porta de acesso a dados da feature `002-api-client-contract`.

## Cenários de Usuário e Testes *(obrigatório)*

### História 1 - Enviar uma palestra válida (Prioridade: P1)

Na página `/submit`, a pessoa palestrante vê o título "Enviar palestra", o subtítulo de referência e o formulário com Título, Nome do palestrante e Evento, cada um com seu texto de ajuda ("Obrigatório. Até 160 caracteres.", "Obrigatório. Até 120 caracteres." e "Obrigatório."). O campo Evento é uma lista iniciada em "Selecione um evento", com os eventos ativos exibidos com nome e data. Ao preencher tudo e acionar "Enviar palestra", a palestra é registrada como Pendente, uma mensagem de sucesso aparece acima do formulário e os campos voltam ao estado inicial, prontos para novo envio.

**Por que esta prioridade**: É o propósito da tela e o único caminho pelo qual palestras entram na plataforma.

**Teste Independente**: Com a API devolvendo eventos ativos, preencher os três campos com dados válidos, enviar e conferir mensagem de sucesso, formulário limpo e a nova palestra com status Pendente no Dashboard.

**Cenários de Aceitação**:

1. **Dado** que existem eventos ativos, **Quando** a página `/submit` é aberta, **Então** o formulário mostra os três campos com seus textos de ajuda e a lista de eventos com nome e data de cada um.
2. **Dado** dados válidos nos três campos, **Quando** a pessoa envia, **Então** a palestra é registrada com status Pendente e uma mensagem de sucesso aparece acima do formulário.
3. **Dado** que o envio teve sucesso, **Então** Título e Nome do palestrante ficam vazios e o Evento volta a "Selecione um evento".
4. **Dado** uma mensagem de sucesso exibida, **Quando** a pessoa inicia um novo envio, **Então** a mensagem de sucesso anterior deixa de ser exibida.

---

### História 2 - Corrigir dados inválidos (Prioridade: P1)

Ao tentar enviar com dados inválidos, cada campo com problema mostra sua mensagem de erro logo abaixo dele, no lugar do texto de ajuda, com o estado de erro de campo do layout de referência. Isso vale para erros detectados na própria tela (campo obrigatório vazio, limites de tamanho excedidos) e para erros de validação devolvidos pela API (título, palestrante, evento). Campos sem problema continuam mostrando o texto de ajuda.

**Por que esta prioridade**: Sem feedback claro por campo a pessoa não consegue corrigir e reenviar; é parte central do fluxo de envio.

**Teste Independente**: Enviar o formulário vazio e ver os três erros; enviar título com 161 caracteres e ver só o erro do título; simular a API devolvendo erro de validação por campo e ver as mensagens nos campos correspondentes.

**Cenários de Aceitação**:

1. **Dado** o formulário vazio, **Quando** a pessoa envia, **Então** Título, Nome do palestrante e Evento mostram, cada um, uma mensagem de erro no lugar do texto de ajuda e nenhuma palestra é enviada à API.
2. **Dado** um título com mais de 160 caracteres ou um nome com mais de 120, **Quando** a pessoa envia, **Então** apenas o campo excedido mostra erro de tamanho.
3. **Dado** que a API devolve erro de validação para um ou mais campos, **Quando** o envio é feito, **Então** cada mensagem aparece logo abaixo do campo correspondente, no lugar do texto de ajuda.
4. **Dado** um campo em estado de erro, **Quando** a pessoa corrige e reenvia com sucesso, **Então** os erros desaparecem e os textos de ajuda voltam.
5. **Dado** erros de campo exibidos, **Então** os valores digitados nos campos são mantidos para correção.

---

### História 3 - Falha inesperada no envio (Prioridade: P2)

Se o envio falhar por erro inesperado (API fora do ar, resposta fora do contrato), aparece uma mensagem de erro geral, em português, acima do formulário, conforme o estado de erro geral do layout de referência. Os dados digitados são mantidos para nova tentativa.

**Por que esta prioridade**: Evita que a pessoa fique sem saber o que houve, mas é um caminho menos frequente.

**Teste Independente**: Com a API desligada, enviar dados válidos e conferir a mensagem de erro geral acima do formulário e os dados preservados.

**Cenários de Aceitação**:

1. **Dado** que a API está fora do ar ou responde com erro inesperado, **Quando** a pessoa envia dados válidos, **Então** aparece uma mensagem de erro geral acima do formulário.
2. **Dado** o erro geral exibido, **Então** nenhuma mensagem de sucesso é exibida e os valores digitados permanecem.
3. **Dado** o erro geral exibido, **Quando** um novo envio é iniciado, **Então** a mensagem de erro geral anterior deixa de ser exibida.

---

### História 4 - Envio em andamento (Prioridade: P2)

Enquanto o envio está em andamento, o botão de enviar fica desabilitado, impedindo envios duplicados. Ao terminar (com sucesso ou erro), volta a ficar habilitado.

**Por que esta prioridade**: Evita palestras duplicadas, mas a tela já funciona sem isso.

**Teste Independente**: Atrasar a resposta da API, enviar e verificar que o botão está desabilitado até a resposta chegar; acionar o botão repetidamente e confirmar um único registro.

**Cenários de Aceitação**:

1. **Dado** que um envio está em andamento, **Então** o botão está desabilitado.
2. **Dado** que o envio terminou (sucesso, erro de campo ou erro geral), **Então** o botão volta a ficar habilitado.

---

### Casos Limite

- Título ou nome contendo apenas espaços: tratados como vazios (obrigatório não atendido).
- Título com exatamente 160 caracteres e nome com exatamente 120: aceitos; com um caractere a mais: erro de tamanho.
- Nenhum evento ativo disponível: a lista mostra apenas "Selecione um evento" e a pessoa não consegue concluir o envio (Evento obrigatório).
- Falha ao carregar a lista de eventos: aparece a mensagem de erro geral acima do formulário.
- Evento escolhido deixa de estar ativo antes do envio: a API devolve erro de validação do campo Evento, exibido logo abaixo dele.
- Erro de validação da API para campo fora de título, palestrante e evento: tratado como erro geral, sem se perder.

## Requisitos *(obrigatório)*

### Requisitos Funcionais

- **FR-001**: A página `/submit` MUST exibir o título "Enviar palestra", o subtítulo e o formulário definidos no layout de referência.
- **FR-002**: O formulário MUST ter os campos Título (obrigatório, até 160 caracteres), Nome do palestrante (obrigatório, até 120 caracteres) e Evento (obrigatório), cada um com seu texto de ajuda.
- **FR-003**: O campo Evento MUST ser uma lista de seleção iniciada em "Selecione um evento", preenchida com os eventos ativos, cada um exibido com nome e data.
- **FR-004**: A tela MUST obter eventos e enviar palestras exclusivamente pela porta de acesso a dados da feature `002-api-client-contract`.
- **FR-005**: Antes de enviar, a tela MUST validar obrigatoriedade e limites de tamanho dos campos; havendo erro, MUST NOT enviar à API.
- **FR-006**: Com dados válidos, a palestra MUST ser registrada com status Pendente.
- **FR-007**: Após envio com sucesso, a tela MUST exibir mensagem de sucesso acima do formulário e limpar todos os campos.
- **FR-008**: Cada campo com erro MUST exibir sua mensagem logo abaixo, substituindo o texto de ajuda; campos sem erro MUST manter o texto de ajuda.
- **FR-009**: Erros de validação devolvidos pela API (título, palestrante, evento) MUST ser exibidos do mesmo modo que os erros detectados na tela.
- **FR-010**: Em falha inesperada (inclusive falha ao carregar eventos), a tela MUST exibir mensagem de erro geral acima do formulário, mantendo os valores digitados.
- **FR-011**: Enquanto o envio estiver em andamento, o botão de enviar MUST ficar desabilitado e MUST voltar a ser habilitado ao término.
- **FR-012**: Mensagem de sucesso, erro geral e erros de campo de um envio anterior MUST ser removidos ao iniciar um novo envio.
- **FR-013**: A aparência, incluindo os estados de sucesso, erro geral e erro de campo, MUST seguir o layout de referência da tela de envio.
- **FR-014**: Todos os textos da tela MUST estar em português do Brasil.

### Entidades-Chave

- **Palestra (envio)**: título, nome do palestrante e evento escolhido; nasce com status Pendente.
- **Evento ativo**: opção da lista, com nome e data do evento.
- **Erro de validação por campo / Erro geral**: resultados distintos devolvidos pela porta de acesso a dados, usados para decidir onde a mensagem aparece.

## Critérios de Sucesso *(obrigatório)*

### Resultados Mensuráveis

- **SC-001**: Uma pessoa com dados válidos conclui o envio em menos de 1 minuto, e vê confirmação de sucesso em 100% dos envios aceitos.
- **SC-002**: Em 100% dos envios inválidos, cada campo com problema mostra sua mensagem logo abaixo e nenhum campo válido mostra erro.
- **SC-003**: Acionar o botão repetidamente durante um envio gera no máximo uma palestra registrada.
- **SC-004**: Com a API desligada, a pessoa vê mensagem de erro geral compreensível, e não tela em branco, em 100% das tentativas.
- **SC-005**: Comparada lado a lado com o layout de referência, a tela não apresenta divergência visual não justificada em nenhum dos estados.

## Premissas

- O arquivo `docs/layout/submit.html` citado na solicitação **não existe** na pasta do projeto; só há `docs/layout/submit.png`, que mostra o formulário no estado inicial (título, subtítulo "Preencha os dados abaixo. Sua palestra entra como pendente até a avaliação da organização.", três campos com textos de ajuda e botão "Enviar palestra"). Premissa: o PNG é a referência visual; o estilo dos estados de sucesso, erro geral e erro de campo segue o padrão visual do restante do projeto até que o HTML seja fornecido. Recomenda-se fornecer o HTML antes do plano.
- Os textos exatos das mensagens de sucesso e de erro de campo da tela não foram definidos; usa-se, por exemplo, "Palestra enviada com sucesso!" e "Campo obrigatório." / "Máximo de 160 caracteres.", em português do Brasil. Para erro geral, usa-se a mensagem já fornecida pela porta de acesso a dados.
- O formato de exibição da data do evento na lista é dd/MM/aaaa (ex.: ".NET Community Day - 14/11/2026").
- Espaços em branco nas pontas não contam como conteúdo.
- Após o sucesso, a pessoa permanece na página `/submit`.
- Sem autenticação, sem rascunho e sem edição de palestras enviadas.
- O cabeçalho e a navegação (Dashboard / Enviar palestra) já existem na feature `001-base-frontend-layout`.

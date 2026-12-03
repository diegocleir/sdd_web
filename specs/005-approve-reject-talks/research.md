# Pesquisa: Ações de Aprovação no Dashboard

Sem itens "NEEDS CLARIFICATION". Decisões:

## 1. Recarregar a lista após sucesso (em vez de atualizar a linha localmente)
- **Decisão**: após `UpdateStatusAsync` ok, `talks = await Api.GetTalksAsync()`, sem passar por `talks = null` (evita piscar "Carregando...").
- **Motivo**: decisão do usuário; reflete o estado real do servidor e é simples.
- **Alternativas**: trocar o status só na linha local (menos uma chamada, mas pode divergir do servidor).
- **Falha no recarregamento**: o status já mudou no servidor, mas a tela não sabe. A `ApiException` do recarregamento é mostrada como erro acima da tabela e a lista anterior permanece. Caso raro, aceito.

## 2. Controle de "em andamento"
- **Decisão**: `HashSet<int> processingIds` com os ids das linhas em ação; botões da linha ficam `disabled` se o id está no conjunto; removido em `finally`.
- **Motivo**: a decisão do usuário fala em "o id da linha em processamento"; o conjunto mantém a mesma ideia e cumpre FR-005/caso limite da spec (linhas independentes). Um único `int?` faria o segundo clique em outra linha apagar o controle da primeira.
- **Alternativas**: `int?` único (mais simples, mas bloqueia ou corrompe o estado com ações simultâneas); desabilitar tudo durante qualquer ação (contraria a spec).

## 3. Erro de ação separado do erro de carregamento
- **Decisão**: novo campo `actionError`, exibido dentro do ramo da tabela, acima de `.table-wrapper`. O campo `error` atual (falha ao carregar) continua substituindo a tabela.
- **Motivo**: o erro de ação não pode esconder a tabela (FR-006). Limpo ao iniciar nova ação (FR-007).
- **Mensagens**: as de `UpdateStatusAsync` (404 "Palestra não encontrada."; 400 "Não foi possível alterar o status. Só palestras pendentes podem ser avaliadas."; demais, mensagem geral). Atendem FR-011.

## 4. Classes CSS e layout
- **Decisão**: usar `button button--small button--primary|secondary` e `div.table_actions`, como pedido. `docs/layout/index.html` não existe, então os estilos são escritos em `app.css` a partir de `index.png`: primário com fundo `var(--accent)` e texto preto; secundário com fundo escuro e texto claro; `table_actions` com `display:flex; gap; justify-content:flex-end`. `:disabled` reutiliza o padrão de `button.btn:disabled` (opacidade 0.5, cursor `not-allowed`).
- **Alternativa**: reutilizar `.btn`; descartada por decisão do usuário.

## 5. Testes
- **Decisão**: nenhum automatizado (decisão do usuário); validação manual no quickstart.

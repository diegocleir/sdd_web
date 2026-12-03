# Pesquisa: Tela Dashboard

## 1. Referência de layout ausente
- **Decisão**: usar `docs/layout/index.png` como referência visual e as classes informadas na decisão técnica (`table-wrapper`, `table`, `badge`, `badge--pending|approved|rejected`, `empty`, `empty_text`, `alert alert--error`, `page-subtitle`).
- **Motivo**: `docs/layout/index.html` (e o `styles.css` de referência) não existem no projeto; `app.css` já foi recriado a partir do PNG. Nenhuma dessas classes existe ainda em `app.css`, então serão criadas lá.
- **Alternativas**: aguardar o HTML (bloquearia a feature). Se o HTML surgir, comparar e ajustar classes/estilos.
- **Atenção**: `empty_text` (um sublinhado) foi mantido literalmente como pedido; o restante do CSS usa BEM com `__`. Confirmar com o HTML quando disponível.

## 2. Carregamento e estados
- **Decisão**: campos `List<TalkResponse>? talks` e `string? error`; `talks == null && error == null` = carregando. Busca em `OnInitializedAsync`, com `try/catch (ApiException)` que guarda `ex.Message`.
- **Motivo**: simples, sem biblioteca de estado; garante exclusividade dos 4 estados (FR-009).
- **Alternativas**: enum de estado (mais verboso para 4 estados).

## 3. Etiqueta de status
- **Decisão**: `StatusBadge` com parâmetro `[Parameter, EditorRequired] TalkStatus Status` e `switch` que devolve classe e texto ("Pendente", "Aprovada", "Rejeitada").
- **Motivo**: reaproveitável pela feature de ações e mantém a tabela legível.

## 4. Botão do estado vazio
- **Decisão**: `<a class="btn" href="submit">Enviar palestra</a>` (link com aparência de botão), pois navegar é a função; a classe `btn` segue o estilo amarelo do botão "Aprovar" do PNG.
- **Alternativas**: `<button>` + `NavigationManager` (mais código sem ganho).

## 5. Coluna Ações
- **Decisão**: `<th>Ações</th>` e `<td></td>` vazio por linha, alinhada à direita como no PNG.

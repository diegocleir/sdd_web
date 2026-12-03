# Quickstart: validação

Pré-requisito: Docker. Na pasta raiz do app (pai de `web/`):

1. `docker compose up --build web` (ou `docker compose up`).
2. Abrir http://localhost:5200 → Dashboard com cabeçalho e "Dashboard" destacado.
3. Clicar em "Enviar palestra" → URL `/submit`, título "Enviar palestra", destaque trocado.
4. Recarregar em `/submit` e abrir `http://localhost:5200/submit` em aba nova → página correta.
5. Abrir `/qualquer-coisa` → cabeçalho + "Página não encontrada" com link ao Dashboard.
6. Comparar o cabeçalho com `docs/layout/index.png`.
7. Conferir que `../docker-compose.yml` não foi modificado (`git diff`/checksum).

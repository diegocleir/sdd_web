# Quickstart: validar a tela Enviar palestra

**Pré-requisitos**: API do Mini-CFP rodando com ao menos um evento ativo; front servido em `http://localhost:5080` (ver `../docker-compose.yml`) ou `dotnet run` em `MiniCfp.Web`.

## Cenários (manuais; sem testes automatizados)

1. **Estado inicial**: abrir `/submit`; comparar com `docs/layout/submit.png` (título, subtítulo, 3 campos com ajuda, botão). Lista de eventos mostra "Nome - dd/MM/aaaa".
2. **Sucesso**: preencher dados válidos e enviar; ver alerta verde acima do formulário, campos limpos, e a palestra Pendente no Dashboard (`/`).
3. **Vazio**: enviar sem preencher; os 3 campos mostram erro no lugar da ajuda e nada é enviado (aba Rede do navegador).
4. **Tamanhos**: 161 caracteres no título (ou 121 no nome) → só esse campo com erro; 160/120 → aceito.
5. **Erro da API**: escolher evento que foi desativado após carregar a página (ou forçar 400) → erro sob Evento.
6. **Erro geral**: parar a API e enviar → alerta vermelho acima do formulário, valores mantidos.
7. **Em andamento**: atrasar a API (throttling do DevTools) → botão desabilitado até a resposta; cliques repetidos geram uma só palestra.
8. **Reenvio**: após erro/sucesso, novo envio remove alertas e erros anteriores.

Contratos: [submit-ui.md](contracts/submit-ui.md), [data-model.md](data-model.md).

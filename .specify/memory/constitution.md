<!--
Sync Impact Report
- Version change: (template, unversioned) → 1.0.0
- Modified principles: none renamed (all principles newly defined)
- Added sections: Core Principles I–VIII, Restrições Técnicas, Fluxo de Desenvolvimento, Governance
- Removed sections: none
- Deferred TODOs: none
-->
# MiniCpf.Web Constitution

Front-end da plataforma Mini-CFP (Call for Papers). Projeto didático.

## Core Principles

### I. Simplicidade Acima de Tudo
Este é um projeto didático. Camadas, padrões de projeto e bibliotecas MUST NOT ser
adicionados a menos que sejam estritamente necessários; toda complexidade MUST ser
justificada por escrito. Na dúvida, escolha a solução mais simples que funcione.

### II. Contrato Primeiro
O arquivo `docs/contrato-api.md` é a fonte da verdade para formatos de dados, endpoints e
erros. Nenhuma tela MUST depender de um dado, endpoint ou erro que não esteja no contrato.
Este projeto MUST NOT ler nenhum arquivo fora da sua própria pasta, com a única exceção de
`../docker-compose.yml`, que pode ser consultado (somente leitura).

### III. Fidelidade ao Layout
As telas MUST seguir os arquivos de referência em `docs/layout/` (`index.png` e
`submit.png`). Divergências visuais exigem justificativa explícita.

### IV. CSS Puro
Bootstrap, Tailwind e qualquer outro framework CSS ou biblioteca de componentes são
proibidos. Todo o estilo MUST ficar em um único arquivo de estilos.

### V. Roda em Container
O front MUST ser publicado como arquivos estáticos servidos por nginx, empacotado por um
`Dockerfile` na raiz desta pasta e executado pelo serviço `web` do `../docker-compose.yml`.
Este projeto MUST NOT alterar o `docker-compose.yml`.

### VI. Execução no Navegador e Configuração Externa
O front roda no navegador em `http://localhost:5080`. Valores de ambiente (como a URL da
API) MUST ficar em arquivo de configuração e MUST NOT ser fixados no código.

### VII. Sem Autenticação
Não há login, perfis nem controle de acesso. Qualquer pessoa pode enviar e avaliar
palestras. MUST NOT ser implementada nenhuma forma de autenticação ou autorização.

### VIII. Interface em Português do Brasil
Todos os textos exibidos ao usuário (rótulos, botões, mensagens, erros) MUST estar em
português do Brasil.

## Restrições Técnicas

- Entrega: arquivos estáticos (HTML, CSS, JavaScript) servidos por nginx.
- Porta de acesso no navegador: 5080.
- Dependências externas de runtime: nenhuma, salvo justificativa conforme o Princípio I.
- Mensagens de erro exibidas ao usuário MUST derivar dos erros definidos no contrato.

## Fluxo de Desenvolvimento

- Toda especificação e plano MUST citar as seções do `docs/contrato-api.md` que utilizam.
- Toda tela MUST ser comparada com a imagem de referência correspondente em `docs/layout/`.
- Mudanças que exijam dados fora do contrato MUST aguardar atualização do contrato.

## Governance

Esta constituição prevalece sobre outras práticas do projeto. Emendas exigem registro por
escrito da mudança e atualização da versão. Versionamento semântico: MAJOR para remoção ou
redefinição incompatível de princípios; MINOR para novo princípio ou expansão material;
PATCH para esclarecimentos e correções de redação. Toda revisão de código ou PR MUST
verificar a conformidade com os princípios; complexidade adicional MUST ser justificada.

**Version**: 1.0.0 | **Ratified**: 2026-12-03 | **Last Amended**: 2026-12-03

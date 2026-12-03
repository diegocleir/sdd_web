# Contrato de rotas da interface

| Rota | Componente | Conteúdo | Link ativo |
|------|-----------|----------|-----------|
| `/` | `Pages/Dashboard.razor` | `<main class="main"><h1 class="page-title">Dashboard</h1></main>` | Dashboard |
| `/submit` | `Pages/Submit.razor` | `<main class="main"><h1 class="page-title">Enviar palestra</h1></main>` | Enviar palestra |
| outras | `NotFound` no Router | Cabeçalho + mensagem "Página não encontrada" + link ao Dashboard | nenhum |

Cabeçalho (`MainLayout`): `header` > `header__inner` > `logo` (`logo__mark` + "Mini-CFP", link para `/`) e `nav` com dois `NavLink class="nav__link" ActiveClass="nav__link--active"`; o do Dashboard com `Match="NavLinkMatch.All"`.

Rede: nginx na porta 80 do container, publicada em `localhost:5200` pelo compose.

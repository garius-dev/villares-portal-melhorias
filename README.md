# Portal de Melhorias

Aplicação de **demonstração** de um portal de melhorias: cadastre ideias e controle o fluxo de aprovação.

## Stack

- **ASP.NET Core MVC** (.NET 9.0)
- **Entity Framework Core 9** (Code First)
- **Banco de dados Microsoft Access** (`.accdb`) via [`EntityFrameworkCore.Jet`](https://github.com/CirrusRedOrg/EntityFrameworkCore.Jet) + provider OLE DB
- Autenticação por **cookie**

> ⚠️ **Access + EF Core não tem provider oficial da Microsoft.** Este projeto usa o provider community `EntityFrameworkCore.Jet`, que exige o **Microsoft Access Database Engine (ACE OLEDB)** instalado na máquina (já vem com o Office/Access ou pode ser baixado gratuitamente da Microsoft). Sem ele, o app não consegue abrir/criar o `.accdb`.

## Pré-requisitos

- .NET SDK 9.0
- Microsoft Access Database Engine 2016+ (provider `Microsoft.ACE.OLEDB.12.0`)

## Como rodar

```bash
dotnet run
```

Na primeira execução o banco `App_Data/PortalMelhorias.accdb` é criado automaticamente (via `Database.Migrate()`), incluindo um usuário de demonstração.

Acesse a URL exibida no console (ex.: `https://localhost:xxxx`).

### Login de demonstração

| E-mail             | Senha  |
|--------------------|--------|
| admin@portal.com   | 123456 |

## Estrutura do projeto

```
Controllers/
  AccountController.cs      # Login / logout (cookie auth)
  MelhoriasController.cs    # CRUD de melhorias
Data/
  AppDbContext.cs           # DbContext + seed do usuário demo
Models/
  Melhoria.cs               # Entidade principal
  Usuario.cs                # Usuário do portal
  Enums.cs                  # Status, Categoria, Prioridade
  ViewModels/               # ViewModels (ex.: LoginViewModel)
Helpers/
  PasswordHasher.cs         # Hash de senha (SHA-256 - apenas demo)
  EnumHelper.cs             # Display names de enums
Migrations/                 # Migrations do EF Core
Views/
  Account/Login.cshtml      # Tela de login
  Melhorias/                # Index, Create, Edit, Details, Delete + partials
  Shared/                   # _Layout, _AuthLayout, _StatusBadge
wwwroot/
  css/  auth.css            # Estilos da tela de login
        melhorias.css       # Estilos das telas internas
  js/   login.js            # Mostrar/ocultar senha
        site.js             # Scripts globais
App_Data/                   # Banco Access gerado (ignorado no git)
```

## Fluxo de aprovação

Cada melhoria passa pelos status:

`Rascunho → Em Análise → Aprovada / Rejeitada → Concluída`

## Observações de segurança (demo)

Por ser uma demonstração, algumas escolhas foram simplificadas e **não** devem ir para produção assim:

- Senha com hash SHA-256 simples (use ASP.NET Core Identity / BCrypt / Argon2)
- Connection string em texto puro no `appsettings.json`
- Sem controle de perfis/permissões (todo usuário logado pode tudo)
```

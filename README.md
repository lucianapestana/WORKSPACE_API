# WORKSPACE_API
API REST para gerenciamento de espaços de coworking, salas, usuários e reservas. O projeto usa .NET 8, ASP.NET Core, Entity Framework Core e SQL Server, organizado em camadas de Domain, Application, Infrastructure e API.

Todas as chaves primárias e estrangeiras são `int`; as chaves primárias são geradas pelo SQL Server como `IDENTITY(1,1)`.

## Estrutura

- `src/WorkSpace.Domain`: entidades, estados e regras de domínio.
- `src/WorkSpace.Application`: casos de uso, contratos, DTOs e paginação.
- `src/WorkSpace.Infrastructure`: EF Core, SQL Server, repositórios e serviços de segurança.
- `src/WorkSpace.API`: endpoints, JWT, Swagger e tratamento global de erros.
- `tests/WorkSpace.UnitTests`: projeto de testes xUnit.

## Requisitos

- .NET 8 SDK
- SQL Server 2022 ou Docker Desktop com Docker Compose

## Configurar e executar localmente

Na raiz do repositório, restaure as ferramentas e os pacotes:

```powershell
dotnet tool restore
dotnet restore WorkSpace.sln
dotnet build WorkSpace.sln --no-restore
```

Configure uma chave JWT local com pelo menos 32 bytes. User Secrets guarda esse valor fora do repositório:

```powershell
dotnet user-secrets set "Jwt:SigningKey" "substitua-por-uma-chave-local-aleatoria-com-32-bytes-ou-mais" --project src/WorkSpace.API
```

O `appsettings.json` usa autenticação integrada do Windows para uma instância local do SQL Server. Se necessário, configure a conexão com variável de ambiente `ConnectionStrings__DefaultConnection`.

## Criar e aplicar a migration inicial

As migrations ficam em `src/WorkSpace.Infrastructure/Persistence/Migrations`. A migration inicial `InitialCreate` já está no repositório. Depois de qualquer alteração no modelo, gere uma nova migration e mantenha os arquivos no Git:

```powershell
dotnet ef migrations add InitialCreate --project src/WorkSpace.Infrastructure --startup-project src/WorkSpace.API --output-dir Persistence/Migrations
```

Para aplicar a migration, configure `ConnectionStrings__DefaultConnection` para o SQL Server desejado e execute:

```powershell
dotnet ef database update --project src/WorkSpace.Infrastructure --startup-project src/WorkSpace.API
```

O projeto inclui uma factory de design time do `DbContext`, então a geração da migration não depende de uma chave JWT configurada. A atualização do banco precisa de uma conexão válida.

Com a migration aplicada, inicie a API:

```powershell
dotnet run --project src/WorkSpace.API
```

O perfil local define `Development`; abra `https://localhost:7152/swagger` (ou `http://localhost:5080/swagger`).

## Executar com Docker Compose

Copie `.env.example` para `.env` e substitua os dois valores de desenvolvimento. O arquivo `.env` está ignorado pelo Git.

```powershell
Copy-Item .env.example .env
docker compose up -d sqlserver
```

Para aplicar a migration inicial no SQL Server do Compose pelo host, defina `ConnectionStrings__DefaultConnection` com o mesmo valor de `MSSQL_SA_PASSWORD` configurado em `.env`, por exemplo:

```powershell
$env:ConnectionStrings__DefaultConnection = "Server=localhost,1433;Database=WorkSpaceDb;User Id=sa;Password=<senha-do-sa>;Encrypt=True;TrustServerCertificate=True"
dotnet ef database update --project src/WorkSpace.Infrastructure --startup-project src/WorkSpace.API
Remove-Item Env:ConnectionStrings__DefaultConnection
```

Depois de aplicar a migration:

```powershell
docker compose config
docker compose up --build
```

A API fica em `http://localhost:8080`; no ambiente `Development`, o Swagger fica em `/swagger`. Os dados do SQL Server persistem no volume `sqlserver-data`.

## Endpoints disponíveis

| Método | Rota | Acesso | Descrição |
|---|---|---|---|
| `POST` | `/api/auth/register` | Público | Criar conta de cliente |
| `POST` | `/api/auth/login` | Público | Obter token JWT |
| `GET` | `/api/users/me` | Autenticado | Consultar o próprio perfil |
| `PATCH` | `/api/users/me` | Autenticado | Alterar o próprio nome |
| `GET` | `/api/users` | Administrador | Listar contas com busca, filtro de estado e paginação |
| `PATCH` | `/api/users/{id}/status` | Administrador | Ativar ou desativar conta |
| `GET` | `/api/workspaces` | Público | Listar espaços publicados com busca e paginação |
| `GET` | `/api/workspaces/{id}` | Público | Consultar espaço publicado |
| `POST` | `/api/workspaces` | Administrador | Criar espaço |
| `PUT` | `/api/workspaces/{id}` | Administrador | Atualizar espaço |
| `POST` | `/api/workspaces/{id}/publish` | Administrador | Publicar espaço |
| `GET` | `/api/workspaces/{workspaceId}/rooms` | Público | Listar salas com filtros e paginação |
| `GET` | `/api/rooms/{id}` | Público | Consultar sala de espaço publicado |
| `POST` | `/api/workspaces/{workspaceId}/rooms` | Administrador | Criar sala |
| `PUT` | `/api/rooms/{id}` | Administrador | Atualizar sala |
| `PATCH` | `/api/rooms/{id}/availability` | Administrador | Alterar disponibilidade |
| `POST` | `/api/reservations` | Autenticado | Criar reserva para o usuário do token |
| `GET` | `/api/reservations` | Autenticado | Listar reservas próprias; administradores podem filtrar todas |
| `DELETE` | `/api/reservations/{id}` | Autenticado | Cancelar a própria reserva; administrador pode cancelar qualquer uma |

`GET /api/reservations` aceita `roomId`, `status`, `startsAtOrAfter`, `startsBefore`, `page` e `pageSize`. O filtro `userId` só é aplicado para administradores; para clientes, a consulta sempre é limitada ao usuário autenticado.

O registro público cria usuários com papel `Customer`. Para desenvolvimento, um administrador inicial pode ser promovido diretamente no SQL Server depois de registrar a conta: `UPDATE dbo.Users SET Role = 'Administrator' WHERE Email = '<email>';`. Faça login novamente para receber um token com o papel atualizado.

Na criação de reservas, a Infrastructure serializa operações da mesma sala com uma transação `Serializable` e locks SQL Server `UPDLOCK`/`HOLDLOCK`; a verificação de disponibilidade e de sobreposição ocorre dentro da transação que insere a reserva. Isso impede que duas requisições concorrentes confirmem horários conflitantes.

## Testes

Execute a suíte xUnit com:

```powershell
dotnet test WorkSpace.sln
```

Os testes unitários cobrem regras de períodos e o fluxo de criação/cancelamento da reserva. A garantia de concorrência depende do SQL Server e requer validação de integração com banco em execução.
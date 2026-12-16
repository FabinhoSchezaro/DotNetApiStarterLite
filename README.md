# DotNetApiStarter Lite — Starter de API .NET 10 (versão gratuita)

Versão **gratuita e limitada** do DotNetApiStarter: uma API REST em **.NET 10** com Clean Architecture, autenticação JWT, CQRS com dispatcher próprio (sem biblioteca externa de mediator, sem dependência paga nem chave de licença), Dapper + PostgreSQL e um CRUD de exemplo paginado.

Ela existe para você rodar, ler o código e sentir a organização do projeto antes de decidir pela versão completa. A base é a mesma; os recursos avançados de produção ficam na completa — veja a comparação abaixo.

> **O que esta versão NÃO inclui:** Outbox Pattern, pipeline de behaviors (logging, validação, retry, transação), auditoria, soft delete, testes unitários, frontend Angular, dashboard, cadastro de usuário via API e migrations/scripts SQL prontos.

## Lite x Completa

| Recurso | Lite (gratuita) | Completa |
| --- | :---: | :---: |
| Clean Architecture (Api/Application/Domain/Infrastructure/Shared) | ✅ | ✅ |
| Login JWT validado (emissor, audiência, expiração, assinatura) | ✅ | ✅ |
| CRUD de Products com paginação | ✅ | ✅ |
| Validação de entrada (FluentValidation) | ✅ | ✅ |
| Padrão de erro (`400` por campo, `404`, `500` sem vazar detalhe) | ✅ | ✅ |
| Swagger com Bearer + CORS configurável para o frontend | ✅ | ✅ |
| Outbox transacional (evento salvo junto com a escrita, com retry) | ❌ | ✅ |
| Pipeline de behaviors: logging, validação, retry próprio que entende Postgres só em consultas (sem dependência paga), transação | ❌ | ✅ |
| Auditoria quem/quando (`CreatedBy`/`UpdatedBy`/`DeletedBy`) | ❌ | ✅ |
| Soft delete (exclusão lógica recuperável) | ❌ | ✅ |
| Suíte de testes unitários da regra de negócio | ❌ | ✅ |

Na lite, a exclusão de produto é definitiva (DELETE físico) e não há registro de quem criou/alterou. Se o seu projeto precisa de eventos que não podem sumir, retry inteligente de banco, auditoria ou testes prontos, é a versão completa que resolve.

**Quer a versão completa?** Entre na lista de espera: https://muse.ai/s/lista-de-espera-template-backend-net-axd6xhhhkkxfxgk/bmMYnJf7T9w5-UBRMAyBylguADYSMPT3CsYAPVowW_0

## Stack

| Camada | Tecnologia |
| --- | --- |
| API | ASP.NET Core 10, Controllers, Swagger (Swashbuckle) |
| Aplicação | Dispatcher próprio (CQRS), FluentValidation 11 |
| Domínio | Entidades simples (`Product`, `User`) |
| Infraestrutura | Dapper 2, Npgsql 8 (PostgreSQL), BCrypt.Net-Next, Serilog, JWT Bearer |
| Padrões | Clean Architecture, Result Pattern, Paginação |

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- PostgreSQL 14+ rodando localmente (ou via Docker)

## Como rodar

### 1. Configure as variáveis

Copie o arquivo de exemplo e preencha com os seus valores:

```bash
cp src/Api/appsettings.example.json src/Api/appsettings.json
```

Edite `src/Api/appsettings.json`:

| Chave | O que colocar |
| --- | --- |
| `Jwt:Key` | Uma chave secreta com **no mínimo 32 caracteres**. Gere uma aleatória — nunca use a de exemplo em produção |
| `Jwt:Issuer` / `Jwt:Audience` | O nome do seu projeto/serviço |
| `Cors:AllowedOrigins` | Origens do frontend liberadas no CORS (padrão: `http://localhost:4200`, o Angular em desenvolvimento) |
| `ConnectionStrings:DefaultConnection` | Sua connection string do PostgreSQL |

> **Nunca commite senhas ou chaves reais.** O arquivo `appsettings.Development.json` já está no `.gitignore`.

### 2. Banco de dados

Este template não traz migrations nem script SQL pronto. Crie o banco e as 2 tabelas que o código espera (os nomes entre aspas são case-sensitive no PostgreSQL):

- Tabela `"Products"`: `"Id"` uuid PK, `"Name"` varchar(150), `"Price"` numeric
- Tabela `"Users"`: `"Id"` uuid PK, `"Name"` varchar, `"Email"` varchar, `"PasswordHash"` varchar, `"Role"` varchar

### 3. Rode a API

```bash
dotnet run --project src/Api
```

Abra `http://localhost:5112` — você será redirecionado para o **Swagger** (`/swagger`).

## CORS (frontend Angular)

A API já vem com a política de CORS **`Frontend`** configurada. As origens liberadas ficam em `Cors:AllowedOrigins` no `appsettings.json` (padrão `http://localhost:4200`). Em produção, troque pela origem real do seu frontend; nunca use `*` com autenticação. Também dá para configurar por variável de ambiente: `Cors__AllowedOrigins__0="https://app.seudominio.com"`.

## Usuários e login

Não existe endpoint de cadastro (`POST /api/auth/register`) neste template. Para testar o login, crie um usuário **direto no banco**, com a senha em hash BCrypt gerado localmente (nunca use geradores online com senhas reais).

Depois, faça login e use o token retornado:

```http
POST /api/auth/login
Content-Type: application/json

{ "email": "admin@exemplo.com", "password": "SuaSenha123!" }
```

Resposta: `{ "accessToken": "...", "expiresAt": "..." }`. Use o token como `Authorization: Bearer <token>` nas demais rotas.

## Endpoints

Todos os endpoints (exceto o login) exigem autenticação JWT.

| Método | Rota | Descrição |
| --- | --- | --- |
| `POST` | `/api/auth/login` | Login, retorna JWT (válido por `Jwt:ExpirationInMinutes`, padrão 120) |
| `GET` | `/api/auth` | Endpoint autenticado de teste — retorna `"Authorized"` |
| `POST` | `/api/products` | Criar produto (`201 Created`) |
| `GET` | `/api/products?page=1&pageSize=10` | Listar produtos paginados |
| `GET` | `/api/products/{id}` | Buscar produto por id (`404` se não existir) |
| `PUT` | `/api/products` | Atualizar produto (`404` se não existir) |
| `DELETE` | `/api/products` | Excluir produto definitivamente (`404` se não existir) |

Exemplos prontos de requisição estão no arquivo `src/Api/Api.http`.

## Estrutura de pastas

```
src/
├── Api/             # Controllers, Middlewares, Swagger, Program.cs
├── Application/     # CQRS (Commands/Queries/Handlers), Validators
├── Domain/          # Entidades (Product, User)
├── Infrastructure/  # Dapper Repositories, JWT, BCrypt, Serilog
└── Shared/          # Result Pattern, Paginação, Responses de erro
```

## O que NÃO está incluído

- Outbox Pattern, pipeline de behaviors, auditoria, soft delete e testes unitários (recursos da versão completa)
- Frontend Angular ou qualquer dashboard
- Cadastro de usuário via API (registro)
- Sistema de papéis/permissões por rota (o campo `Role` existe no usuário e vai para o token JWT, mas nenhuma rota usa `[Authorize(Roles = ...)]`)
- Migrations / scripts SQL, health checks, Dockerfile

## Licença de uso

- Você pode usar esta versão lite em seus projetos, inclusive comerciais, e modificar o código livremente.
- **Não pode** revender ou redistribuir o template em si como produto concorrente.
- Sem suporte garantido: é uma versão gratuita de avaliação.

# 🎟️ TicketDesk — Flow & "Parts Involved" Guide

> This document explains **how the project is put together** and **what happens when a request comes in**.
> It is a companion to `TicketDesk-Learning-Guide.md` (which is a list of topics to study).
> Read this one to understand the *actual* code in this repository.

---

## 1. What is TicketDesk?

TicketDesk is a **help-desk / ticketing REST API**. Users register and log in, create support tickets, assign them to agents, change their status, add comments, and manage categories and users.

- **Backend:** C# on **.NET 10** (`net10.0`), **ASP.NET Core** Web API.
- **Database:** SQL Server, schema `TicketDesk`, accessed with **EF Core 10**.
- **Architecture:** **Clean / Onion Architecture** + **CQRS with MediatR**.
- **Auth:** **JWT Bearer** tokens with three roles: `Customer`, `Agent`, `Admin`.
- **Frontend (external):** Angular at `http://localhost:4200` (configured CORS origin). The Angular app is **not in this repository** — it consumes this API.

Solution file: `TicketDesk.slnx` (lists the four projects under `/src/`).

---

## 2. The big picture — layers and dependency direction

```
┌───────────────────────────────────────────────────────────────┐
│  TicketDesk.Api          (Web entry point)                    │
│  Controllers, Middleware, Program.cs, JWT, Swagger            │
└───────────────┬───────────────────────────┬───────────────────┘
                │ references                 │ references
                ▼                           ▼
┌───────────────────────────────┐  ┌────────────────────────────────┐
│  TicketDesk.Application       │  │  TicketDesk.Infrastructure     │
│  DTOs, Interfaces, Commands,  │◄─┤  DbContext, Migrations,        │
│  Queries, Handlers,           │  │  Services (implementations),   │
│  Validators, MediatR pipeline │  │  TokenService, SeedData, DI    │
└───────────────┬───────────────┘  └────────────────────────────────┘
                │ references
                ▼
┌───────────────────────────────────────────────────────────────┐
│  TicketDesk.Domain        (innermost — no dependencies)       │
│  Entities, Enums, Guards, Domain exceptions, business rules   │
└───────────────────────────────────────────────────────────────┘
```

**The golden rule:** dependencies point **inward only**.
`Api → Application/Infrastructure → Application → Domain`. The Domain layer knows nothing about EF Core, HTTP, or MediatR — it is pure C# objects and business rules.

### Why the layers are split this way

| Layer | Job | The "parts" it contains |
|---|---|---|
| **Domain** | The heart. Business rules that must be true no matter how data is stored or delivered. | Entities (`User`, `Ticket`, `Comment`, `TicketHistory`, `Category`), enums, `BaseEntity`, `Guard`, exceptions |
| **Application** | The use cases. Defines *what* the app can do, without knowing *how* it is persisted or served. | DTOs, service **interfaces**, MediatR Commands/Queries + Handlers, Validators, `ValidationBehavior`, `Result`/`Error`, `PasswordHasher`, `JwtSettings` |
| **Infrastructure** | The plumbing. Implements the Application interfaces using real technologies. | `AppDbContext`, EF migrations, `SeedData`, the five services, `TokenService`, DI registration |
| **Api** | The outside world. HTTP, security, serialization, error mapping, logging. | `Program.cs`, four controllers, two middleware classes, `appsettings*.json` |

**Key idea:** Controllers never touch the database. They send a MediatR **Command/Query**; a **Handler** forwards it to a **service interface**; the concrete **service** (in Infrastructure) does the EF Core work and returns a **DTO**.

---

## 3. The request lifecycle (what every request passes through)

```
HTTP request
    │
    ▼
┌──────────────────────────────────────────────┐
│ ExceptionHandlingMiddleware  (outermost)     │  ← catches everything, maps to HTTP status
│  ┌────────────────────────────────────────┐  │
│  │ RequestLoggingMiddleware               │  │  ← correlation id + user id + timing logs
│  │  ┌──────────────────────────────────┐  │  │
│  │  │ Routing → Controller ([Authorize])│ │  │  ← JWT validated, roles checked
│  │  │  ┌────────────────────────────┐  │  │  │
│  │  │  │ IMediator.Send(Command)   │  │  │  │
│  │  │  │  → ValidationBehavior     │  │  │  │  ← FluentValidation runs first
│  │  │  │  → Handler                │  │  │  │  ← thin delegation
│  │  │  │  → Service (Infrastructure)│ │  │  │  ← EF Core + domain rules
│  │  │  │  → MapToDto               │  │  │  │
│  │  │  └────────────────────────────┘  │  │  │
│  │  └──────────────────────────────────┘  │  │
│  └────────────────────────────────────────┘  │
└──────────────────────────────────────────────┘
    │
    ▼
HTTP response (JSON / 204 / error body with traceId)
```

### Middleware details

- **`ExceptionHandlingMiddleware`** — the safety net. It translates exceptions into HTTP responses:

  | Exception thrown | HTTP status | Response body |
  |---|---|---|
  | `FluentValidation.ValidationException` | **400** | `{ message: "Validation failed.", errors: { field: [messages] }, traceId }` — strips the `request.` prefix from command property names |
  | `DomainException` | **400** | `{ message, traceId }` |
  | `InvalidOperationException`, `ArgumentException` | **400** | `{ message, traceId }` |
  | `UnauthorizedAccessException` | **401** | `{ message, traceId }` |
  | `ForbiddenException` | **403** | `{ message, traceId }` |
  | `KeyNotFoundException` | **404** | `{ message, traceId }` |
  | `ConflictException` | **409** | `{ message, traceId }` |
  | anything else | **500** | `{ message: "An unexpected error occurred.", traceId }` |

  `traceId` comes from `Activity.Current?.Id ?? context.TraceIdentifier`.

- **`RequestLoggingMiddleware`** — starts a stopwatch, takes `X-Correlation-Id` from the request (or generates a Guid), writes it on the response, reads `ClaimTypes.NameIdentifier`, and logs start + completion with status code and elapsed ms in a scope containing `CorrelationId` and `UserId`.

### Startup (`Program.cs`) in order

1. `AddOpenApi()`, `AddControllers()`.
2. `AddInfrastructure(builder.Configuration)` — all DI registrations (see below).
3. Bind `JwtSettings` from config; read the secret and derive the signing key.
4. CORS policy **`AllowAngular`** → `http://localhost:4200`, any header/method, credentials allowed.
5. `AddAuthentication(JwtBearer)` with issuer/audience/lifetime/signature validation + `AddAuthorization()`.
6. `builder.Build()`.
7. Middleware: `UseMiddleware<ExceptionHandlingMiddleware>()`, `UseMiddleware<RequestLoggingMiddleware>()`, `MapOpenApi()` **only in Development**.
8. Startup DB work inside a try/catch (non-fatal): `Database.MigrateAsync()` → `SeedData.SeedAsync()` → `SaveChangesAsync()`.
9. `UseHttpsRedirection()`, `UseCors("AllowAngular")`, `UseAuthentication()`, `UseAuthorization()`, `MapControllers()`, `Run()`.

Local URLs (`Properties/launchSettings.json`): **http://localhost:5277**, **https://localhost:7272** (Development environment).

---

## 4. The "cast of characters" — key classes and what each does

### Domain (`src/TicketDesk.Domain`)

| Class / file | What it is | Why it matters |
|---|---|---|
| `BaseEntity` | `abstract`; `Guid Id` (protected set, **left uninitialized on purpose**) + `CreatedAt = DateTime.UtcNow` | Leaving `Id` empty makes EF generate Guid keys on `Add`. Setting it would make EF think the entity exists and issue an UPDATE instead of INSERT. |
| `Guard.AgainstNullOrWhiteSpace(value, fieldName, maxLength)` | static helper | Throws `DomainException` on empty; trims; enforces max length. Used by entity constructors. |
| `User` | `name`, `email` (lower-cased), `passwordHash`, `role`, `isActive` | Methods: `Update` (admin), `UpdateProfile` (never touches role/isActive), `SetActive`, `ChangePassword`. |
| `Category` | `Name`, `Description?`, `IsActive` | `Update`, `SetActive`. |
| `Ticket` | `Title`, `Description`, `Status`, `Priority`, `UpdatedAt?`, `ResolvedAt?`, FKs to Category/CreatedBy/AssignedTo, `Comments`, `History` | The **state machine** (see §5). All workflow changes go through its methods. |
| `Comment` | `AuthorId`, `Body`; owned by a Ticket | Created/removed only through `Ticket.AddComment` / `Ticket.RemoveComment`. |
| `TicketHistory` | `TicketId`, `ChangedById`, `FromStatus`, `ToStatus`, `Note?` | Append-only audit trail written on every status change and detail update. |
| Enums | `UserRole` (Customer=1, Agent=2, Admin=3), `TicketStatus` (Open, Assigned, Resolved, Closed), `TicketPriority` (Low, Medium, High, Critical) | Stringified with `.ToString()` into DTOs — those exact strings are also used in JWT role claims and `[Authorize(Roles=...)]`. |
| Exceptions | `DomainException`, `ForbiddenException`, `ConflictException` | Domain/business errors; mapped to HTTP by the middleware. |

### Application (`src/TicketDesk.Application`)

| Part | What it is |
|---|---|
| `DTOs/AuthDto.cs` | `RegisterRequest`, `LoginRequest`, `AuthResponse`, `UserDto`, `UpdateUserRequest`, `UpdateProfileRequest` |
| `DTOs/TicketDto.cs` | `TicketDto`, `CommentDto`, `CommentRequest`, `TicketHistoryDto`, `CategoryDto`, and all ticket request records |
| `Interfaces/` | `IAuthService`, `ITokenService`, `ITicketService`, `ICategoryService`, `IUserService` — the contracts Infrastructure implements |
| `Data/IAppDbContext.cs` | The **active** DbContext abstraction injected into all services: 4 `DbSet`s + `SaveChangesAsync` |
| `Common/Behaviors/ValidationBehavior.cs` | MediatR pipeline behavior: runs all `IValidator<TRequest>` in parallel, throws `ValidationException` on failure |
| `Security/PasswordHasher.cs` | PBKDF2-SHA256 (16-byte salt, 32-byte key, 100,000 iterations); `Hash` → Base64(salt+key), `Verify` uses fixed-time comparison |
| `Models/JwtSettings.cs` | `Secret`, `ExpiryMinutes` (600), `Issuer` / `Audience` ("TicketDesk") |
| `Features/...` | One **Command/Query record + one Handler** per use case. Handlers are one-liners: `await _service.X(request...)`. |
| `Validators/` | FluentValidation rules per request (see §8) |

### Infrastructure (`src/TicketDesk.Infrastructure`)

| Part | What it does |
|---|---|
| `Data/AppDbContext.cs` | `DbContext, IAppDbContext`; `DbSets`: Users, Tickets, Categories, TicketHistories (**Comments are owned, so no DbSet**). `OnModelCreating`: default schema `TicketDesk`, Guid key generation, unique index on `User.email`, PascalCase column names for camelCase C# members, `OwnsMany(Comments)`, delete behavior (Cascade only Ticket→Comments/History, everything else Restrict). |
| `Data/SeedData.cs` | If **no** categories exist, seeds 4: **Technical Support, Billing, Feature Request, General Inquiry**. No users are seeded in code. |
| `Data/InfrastructureServiceCollectionExtensions.cs` | Reads connection string, registers `AppDbContext` (SQL Server) + `IAppDbContext`, all 5 services, FluentValidation validators, MediatR (handlers from both Application and Infrastructure assemblies + `ValidationBehavior`). |
| `Services/AuthService.cs` | Register + Login (see §6). |
| `Services/TokenService.cs` | Builds HMAC-SHA256 JWT with claims `NameIdentifier`, `Email`, `Name`, `Role`. |
| `Services/TicketService.cs` | All ticket operations, authorization rules, EF includes, `MapToDto`. |
| `Services/CategoryService.cs` | Category CRUD (soft delete via `IsActive=false`), active-only reads. |
| `Services/UserService.cs` | User queries, admin update, self-service profile update (password verify), soft delete. |
| `Migrations/` | `InitialCreate`, `RenameUserFullNameToName`, `CommentsOwnedByTicket`, `AppDbContextModelSnapshot`. Schema is defined here, not in the SQL reset script. |

### API (`src/TicketDesk.Api`)

Controllers all have `[ApiController]`, class-level `[Authorize]`, inject `IMediator`, and send Commands/Queries. They read the current user from JWT claims (`UserId` = `ClaimTypes.NameIdentifier`, `UserRole` = `ClaimTypes.Role`).

`Program.cs` boots everything; the two middleware classes were described in §3.

---

## 5. The Ticket state machine (core business flow)

```
                      ┌──────────┐
        create ───────►│   Open   │
                      └────┬─────┘
                           │ Assign(agent)  [agent must be active + role Agent]
                           ▼
                      ┌──────────┐
        Reopen ───────│ Assigned │◄──────┐ (Reopen exists in the domain but
        (not wired)   └────┬─────┘       │  is NOT exposed by any endpoint)
                           │ Resolve()  │
                           ▼            │
                      ┌──────────┐       │
                      │ Resolved │───────┘
                      └────┬─────┘
                           │ Close()
                           ▼
                      ┌──────────┐
                      │  Closed  │  (terminal — no edits/comments allowed)
                      └──────────┘
```

- `Assign` allowed only from **Open** or **Assigned**; requires an **active user with role Agent**; writes a `TicketHistory` ("Assigned to …"), sets `AssignedToId`, updates `UpdatedAt`.
- `Resolve` only from **Assigned**; sets `ResolvedAt`.
- `Close` only from **Resolved**.
- `Update` / `AddComment` / `RemoveComment` are **blocked when Closed**.
- Every status change and detail update appends a `TicketHistory` row.

`PATCH /status` only accepts **Resolved** and **Closed** — **Open/Assigned cannot be set through it** (assignment is the only path to Assigned; Open is the creation default).

---

## 6. End-to-end flows (representative requests)

### A. Login — `POST /api/auth/login` (anonymous)

1. Request passes `ExceptionHandlingMiddleware` → `RequestLoggingMiddleware` → routing. `[AllowAnonymous]` overrides the class-level `[Authorize]`.
2. Model binding → `LoginRequest`. Controller calls `IMediator.Send(new LoginCommand(request))`.
3. `ValidationBehavior` runs `LoginCommandValidator` → `LoginRequestValidator` (email format, password non-empty). Invalid → `ValidationException` → **400** with field errors.
4. `LoginCommandHandler` → `IAuthService.LoginAsync(request)`.
5. `AuthService` lowercases/trims email, `FirstOrDefaultAsync` on `Users`; missing / inactive / bad PBKDF2 password → `UnauthorizedAccessException` → **401**.
6. `TokenService.GenerateToken` signs an HMAC-SHA256 JWT (claims: NameIdentifier, Email, Name, Role; issuer/audience `TicketDesk`; 600-min expiry).
7. Controller returns **200** `AuthResponse(token, email, name, role)`.
8. Client sends `Authorization: Bearer <token>` on later requests; `Program.cs` JWT middleware validates it and populates `User` claims used by controllers.

### B. Create ticket — `POST /api/tickets` (any authenticated user)

1. `[Authorize]` validates JWT; controller extracts `UserId` + `UserRole` from claims.
2. `CreateTicketCommandValidator` → `CreateTicketRequestValidator`: title ≤ 200, description ≤ 4000, `CategoryId` non-empty, priority parses as `TicketPriority`, each comment body ≤ 2000.
3. Handler → `ITicketService.CreateAsync(request, userId, role)`.
4. `TicketService`: parses role; **Admin is forbidden from adding comments at creation** (`ForbiddenException` → 403); parses priority; `new Ticket(...)` (status defaults to **Open**); `AddComment(userId, body)` for each supplied comment (author always comes from the token, never the body); `Tickets.Add`; **one** `SaveChangesAsync` inserts ticket + owned comments transactionally.
5. Reloads with all includes; `MapToDto` produces the full `TicketDto`.
6. Controller returns **201 Created** with `Location` → `GetById`.

### C. Assign ticket — `POST /api/tickets/{id}/assign` (Admin/Agent)

1. `[Authorize(Roles = "Admin,Agent")]`; body `AssignTicketRequest(Guid AgentId)` must be non-empty.
2. `AssignTicketCommand(id, request, UserId)` → handler → `ITicketService.AssignAsync`.
3. Service loads ticket (missing → `false` → **404**), loads agent from `Users` (missing → `InvalidOperationException` → **400**).
4. `Ticket.Assign(agent, changedById)` enforces the state machine (Open/Assigned only, active Agent only), appends history, sets AssignedToId.
5. `SaveChangesAsync`; controller returns **204 No Content**.

### D. Change status — `PATCH /api/tickets/{id}/status` (any authenticated user)

1. Validation: `Status` must parse as `TicketStatus`; optional `Note` ≤ 500.
2. Service: `"Resolved"` → `ticket.Resolve(...)`, `"Closed"` → `ticket.Close(...)`; `"Open"`/`"Assigned"` → `InvalidOperationException` → **400** ("Use the assign endpoint…").
3. Illegal transition (e.g. resolving an Open ticket) → `DomainException` → **400**. Missing ticket → **404**. Success → **204**.

### E. Update comments — `PATCH /api/tickets/{id}` (any authenticated user, service enforces rules)

- At least one of `commentsToAdd` / `commentIdsToRemove` is required (validator).
- **Agent → 403** (not allowed to modify comments at all).
- **Customer** must own the ticket (else 403) and may only delete **their own** comments (else 403).
- **Admin** may delete any comment but **cannot add** comments (403).
- Missing comment id → `KeyNotFoundException` → **404**. All changes save in one `SaveChangesAsync`, then full ticket returned with **200**.

### F. Other flows at a glance

| Flow | Path | What happens |
|---|---|---|
| Register | `POST /api/auth/register` | Duplicate email → `ConflictException` (409). Invalid role string defaults to **Customer**. Password hashed with PBKDF2. Returns JWT. |
| My profile | `PATCH /api/users/me` | Optional name/email/password; password change requires correct `currentPassword`. Role/isActive never touched. |
| List tickets | `GET /api/tickets` | Customers filtered to `CreatedById == self`; Agents/Admins see all. Sorted newest first. |
| Category delete | `DELETE /api/categories/{id}` | **Soft delete** (`IsActive=false`) so tickets keep their category. |
| User delete | `DELETE /api/users/{id}` | **Soft delete** (`isActive=false`) to preserve ticket/comment history. |
| Ticket delete | `DELETE /api/tickets/{id}` | **Hard delete**, Admin only; cascades to comments/history. |

---

## 7. Authentication & authorization summary

- **JWT** signed with HMAC-SHA256; secret/issuer/audience from `JwtSettings` in `appsettings.json`; `ExpiryMinutes = 600`.
- Controllers read `ClaimTypes.NameIdentifier` (user id) and `ClaimTypes.Role` (one of `Customer`, `Agent`, `Admin`).
- Two layers of authorization:
  1. **Controller attributes** (`[Authorize]`, `[Authorize(Roles = "Admin")]`, etc.) — coarse gate.
  2. **Service logic** — fine-grained ownership rules (e.g. customers only see/edit their own tickets, only own comments); violations throw `ForbiddenException` → 403.

### Endpoint reference

**Auth** — `api/auth`

| Verb | Route | Auth | MediatR request → result |
|---|---|---|---|
| POST | `/register` | `[AllowAnonymous]` | `RegisterCommand` → `AuthResponse` (200) |
| POST | `/login` | `[AllowAnonymous]` | `LoginCommand` → `AuthResponse` (200) |
| GET | `/me` | any authenticated | no MediatR — reads claims → `{ userId, userRole, email, name }` |

**Tickets** — `api/tickets`

| Verb | Route | Auth | MediatR request → result |
|---|---|---|---|
| GET | `` / `` | any | `GetTicketsQuery(UserId, UserRole)` → list |
| GET | `/{id:guid}` | any | `GetTicketQuery` → ticket / 404 |
| POST | `` / `` | any | `CreateTicketCommand` → 201 + `TicketDto` |
| PUT | `/{id:guid}` | **Admin, Agent** | `UpdateTicketCommand` → 200 / 404 |
| DELETE | `/{id:guid}` | **Admin** | `DeleteTicketCommand` → 204 / 404 |
| PATCH | `/{id:guid}/status` | any | `UpdateTicketStatusCommand` → 204 / 404 |
| POST | `/{id:guid}/assign` | **Admin, Agent** | `AssignTicketCommand` → 204 / 404 |
| PATCH | `/{id:guid}` | any (service rules) | `UpdateTicketCommentsCommand` → 200 / 404 |
| GET | `/categories` | any | `GetCategoriesQuery` → list |
| GET | `/agents` | any | `GetAgentsQuery` → active agents |

**Categories** — `api/categories`

| Verb | Route | Auth | MediatR request |
|---|---|---|---|
| GET | `` / `` / `/{id:guid}` | any | `GetCategoriesQuery` / `GetCategoryQuery` |
| POST | `` / `` | **Admin** | `CreateCategoryCommand` → 201 |
| PUT | `/{id:guid}` | **Admin** | `UpdateCategoryCommand` → 200 / 404 |
| DELETE | `/{id:guid}` | **Admin** | `DeleteCategoryCommand` → 204 / 404 |

**Users** — `api/users`

| Verb | Route | Auth | MediatR request |
|---|---|---|---|
| PATCH | `/me` | any (self) | `UpdateProfileCommand` → 200 / 404 |
| GET | `` / `` / `/role/{role}` / `/{id:guid}` | any | `GetUsersQuery` / `GetUsersByRoleQuery` / `GetUserQuery` |
| PUT | `/{id:guid}` | **Admin** | `UpdateUserCommand` → 200 / 404 |
| DELETE | `/{id:guid}` | **Admin** | `DeleteUserCommand` → 204 / 404 |

Sample HTTP calls live in `src/TicketDesk.Api/TicketDesk.Api.http` (host `http://localhost:5277`, tokens in variables).

---

## 8. Validation rules (what gets rejected before the handler runs)

Validation runs in the **MediatR pipeline** before any handler/service code.

| Request | Main rules |
|---|---|
| Register | name ≤ 200; valid email ≤ 200; password 8–200 chars; role empty (→ Customer) or `Customer/Agent/Admin` |
| Login | valid email; non-empty password |
| CreateTicket | title ≤ 200; description ≤ 4000; CategoryId required; priority `Low/Medium/High/Critical`; each comment body ≤ 2000 |
| UpdateTicket | same field rules as CreateTicket |
| UpdateTicketStatus | status parses as `TicketStatus`; note ≤ 500 |
| AssignTicket | AgentId required |
| UpdateTicketComments | ≥ 1 add or remove; each added body ≤ 2000 |
| Create/UpdateCategory | name ≤ 100; description ≤ 500 if present |
| UpdateUser | name/email rules; role must parse |
| UpdateProfile | ≥ 1 of name/email/password; password change (min 6) requires `currentPassword` |

Delete commands and all queries have **no validators**.

---

## 9. Database & EF Core mapping (`docs/Reset-TicketDesk-Schema.sql` + `Migrations/`)

- `Reset-TicketDesk-Schema.sql` is a **reset script** (drops the six `TicketDesk` tables), used once because primary keys were migrated from `int` to `Guid`. It contains **no seed rows**.
- Real schema lives in EF Core migrations under `Migrations/`. Tables (schema `TicketDesk`, Guid PKs, `CreatedAt datetime2`):

```
Users         Id, Name(200), Email(200) [UNIQUE], PasswordHash(500), Role(int), IsActive, CreatedAt
Categories    Id, Name(100), Description(500)?, IsActive, CreatedAt
Tickets       Id, Title(200), Description(4000), Status, Priority, UpdatedAt?, ResolvedAt?,
              CategoryId, CreatedById, AssignedToId?, CreatedAt
Comments      Id, TicketId, AuthorId, Body(2000), CreatedAt        (owned by Ticket)
TicketHistories Id, TicketId, ChangedById, FromStatus, ToStatus, Note?, CreatedAt
```

- FK delete behavior: **Cascade** only `Tickets → Comments` and `Tickets → TicketHistories`; **Restrict** everywhere else (no accidental deletion of users/categories that are referenced).
- On startup: `MigrateAsync()` applies pending migrations, then `SeedData.SeedAsync()` inserts the four categories.
- SQL Server connection string lives in `appsettings.Development.json` (shared dev database).
- `MapToDto` uses `AsUtc(...)` to normalize SQL Server `datetime2` (`Kind=Unspecified`) into UTC for consistent JSON output.

---

## 10. How to trace any request yourself (reading order)

1. **Controller** — `src/TicketDesk.Api/Controllers/<X>Controller.cs` → find the verb/route, read which `IRequest` it sends and which claims it passes.
2. **Command/Query + Validator** — `src/TicketDesk.Application/Features/<Area>/Commands|Queries/<UseCase>/` → read the request record and its validator in `Validators/`.
3. **Handler** — same folder, `*Handler.cs` → see which service method it calls.
4. **Service implementation** — `src/TicketDesk.Infrastructure/Services/<X>Service.cs` → the real logic: role checks, EF queries, domain calls, `SaveChangesAsync`, `MapToDto`.
5. **Domain entity** — `src/TicketDesk.Domain/Entities/<Entity>.cs` → the business rules / state transitions the service invokes.
6. **EF mapping** — `src/TicketDesk.Infrastructure/Data/AppDbContext.cs` and `Migrations/` → how it is stored.
7. **Error mapping** — `src/TicketDesk.Api/Middleware/ExceptionHandlingMiddleware.cs` → what HTTP status an exception becomes.

---

## 11. Gotchas / "defined but not actually used" notes

- `IApplicationDbContext` (`Application/Common/Interfaces/`) is **not registered or used** — the active abstraction is `IAppDbContext` (`Application/Data/`).
- `Result` / `Error` / `ErrorType` (`Application/Common/Results/`) are **dead code** — services return DTOs / `bool` / nullable directly and throw exceptions for errors.
- `Ticket.Reopen()` exists in the domain but is **not exposed** through any service or endpoint.
- `Login`/`Register` commands physically live under `Features/Tickets/Commands/` even though they are auth operations; `GetCategories`/`GetAgents` live under `Features/Tickets/Queries/` but are used by other controllers too.
- No users are seeded in code — the sample account `agent@ticketdesk.com` / `Agent@123` in the `.http` file must already exist in the shared dev database.
- Role strings must match exactly (`Customer`, `Agent`, `Admin`) because they come from `UserRole.ToString()` and are compared to `[Authorize(Roles = "...")]`.

---

## 12. Quick mental model

> **Controller** receives HTTP + JWT → sends a **Command/Query** through **MediatR** (validated first) → a thin **Handler** calls a **Service interface** → the concrete **Infrastructure service** talks to **EF Core** and enforces ownership/role rules → calls **Domain** entity methods for business rules → returns a **DTO** → the controller returns HTTP. Errors become status codes in the outermost middleware, and every request gets a correlation id + timing log.

That is the whole flow. Everything else in the repository is a variation of this path.

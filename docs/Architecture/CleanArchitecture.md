# Project24 — Clean Architecture

**Architecture reference | Product microservice | .NET 10**

## 1. Purpose and implementation status

Project24 is an AI-enabled e-commerce system designed as independently deployable microservices. Each service can use Clean Architecture internally. The Product service is our first implementation. The four projects form one service, not four independently running services.

**Verified on 8 December 2026:** Kestrel on localhost:5001; GET /health returns 200 Healthy; GET /api/products returns 200 with a service status JSON object. The REST Client editor link remains unverified; curl works. Project reference verification and solution registration should be checked locally. Domain entities, CQRS handlers, EF Core, database, messaging and AI integrations below are planned, not implemented or tested.

## 2. The four layers

| Layer | Responsibility | Examples (planned unless noted) |
|---|---|---|
| Domain | Business concepts, invariants and rules | Product, Money, domain events |
| Application | Use cases and contracts | CreateProductCommand, GetProductQuery, IProductRepository |
| Infrastructure | Technical implementations | ProductDbContext, ProductRepository, SQLite, outbox |
| API | HTTP transport and composition root | Program.cs, ProductsController (existing), request contracts, middleware |

The dependency rule is that business policy must not depend on external implementation details. Domain must not know about HTTP, EF Core, SQLite or Azure. Application defines what it needs; Infrastructure implements those contracts. API assembles the application at startup.

## 3. Compile-time project references

```mermaid
flowchart TD
    API["API · Presentation / Composition root"] --> APP["Application · Use cases / CQRS"]
    API --> INF["Infrastructure · Technical adapters"]
    INF --> APP
    INF --> DOM["Domain · Business rules"]
    APP --> DOM
    classDef api fill:#dbeafe,stroke:#2563eb,color:#172554
    classDef app fill:#ede9fe,stroke:#7c3aed,color:#2e1065
    classDef inf fill:#ffedd5,stroke:#ea580c,color:#431407
    classDef dom fill:#dcfce7,stroke:#16a34a,color:#052e16
    class API api
    class APP app
    class INF inf
    class DOM dom
```

Arrows mean **references at compile time**, not HTTP requests or runtime call direction.

| Referencing project | Direct references | Why |
|---|---|---|
| Domain | None | Business rules remain independent |
| Application | Domain | Use cases manipulate business entities |
| Infrastructure | Application, Domain | Implements application interfaces and maps domain entities |
| API | Application, Infrastructure | Invokes use cases and registers implementations in the composition root |

Infrastructure can normally see Domain through the transitive Application reference. We nevertheless declare a direct Domain reference because Infrastructure directly uses Domain types. This is a project convention, not a compiler requirement. API can also see transitive types, but should avoid bypassing use cases.

### Actual intended project files

All four are under `src/Services/Product/`.

**Project24.Product.Domain.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
</Project>
```

**Project24.Product.Application.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../Project24.Product.Domain/Project24.Product.Domain.csproj" />
  </ItemGroup>
</Project>
```

**Project24.Product.Infrastructure.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <ProjectReference Include="../Project24.Product.Application/Project24.Product.Application.csproj" />
    <ProjectReference Include="../Project24.Product.Domain/Project24.Product.Domain.csproj" />
  </ItemGroup>
</Project>
```

**Project24.Product.Api.csproj**

```xml
<Project Sdk="Microsoft.NET.Sdk.Web">
  <ItemGroup>
    <ProjectReference Include="../Project24.Product.Application/Project24.Product.Application.csproj" />
    <ProjectReference Include="../Project24.Product.Infrastructure/Project24.Product.Infrastructure.csproj" />
  </ItemGroup>
</Project>
```

`Sdk` selects MSBuild conventions. The Web SDK supplies ASP.NET Core framework integration. `ItemGroup` groups build items. `ProjectReference` identifies another source project; `Include` specifies its relative path; `../` moves to the parent directory. MSBuild resolves the dependency graph and builds prerequisites before dependents. These are baseline examples; preserve any additional legitimate settings in your local files.

`Directory.Build.props` supplies net10.0, nullable reference types, implicit usings and warnings-as-errors. `Directory.Packages.props` centrally manages NuGet versions. A `PackageReference` consumes a NuGet package; a `ProjectReference` consumes another project. `global.json` selects SDK 10.0.403 with latestPatch roll-forward. `Project24.slnx` groups projects for solution-level operations; it does not replace project references.

## 4. Current working request flow

```mermaid
sequenceDiagram
    participant C as curl / HTTP client
    participant K as Kestrel
    participant M as Middleware and routing
    participant P as ProductsController
    C->>K: GET /api/products
    K->>M: HttpContext
    M->>P: GetProducts()
    P-->>M: Ok(status object)
    M-->>K: JSON serialization / response
    K-->>C: HTTP 200 + JSON
```

The current controller returns a temporary status object. It does not call Application or Infrastructure yet. GET /health is handled by the health-check endpoint and currently checks basic application availability, not database connectivity. GET / returns 404 unless a root endpoint is explicitly mapped.

## 5. Planned folder structure

```text
src/Services/Product/
├── Project24.Product.Domain/
│   ├── Entities/Product.cs
│   ├── ValueObjects/
│   ├── Events/
│   ├── Exceptions/
│   └── Enums/
├── Project24.Product.Application/
│   ├── Abstractions/Messaging/
│   ├── Interfaces/IProductRepository.cs
│   ├── Interfaces/IUnitOfWork.cs
│   ├── Features/Products/
│   │   ├── Commands/CreateProduct/
│   │   ├── Commands/UpdateProduct/
│   │   ├── Commands/DeleteProduct/
│   │   ├── Queries/GetProduct/
│   │   ├── Queries/GetProducts/
│   │   └── Queries/SearchProducts/
│   ├── DTOs/ProductDto.cs
│   ├── Common/
│   └── DependencyInjection.cs
├── Project24.Product.Infrastructure/
│   ├── Persistence/ProductDbContext.cs
│   ├── Persistence/Configurations/
│   ├── Persistence/Migrations/
│   ├── Repositories/ProductRepository.cs
│   ├── Caching/
│   ├── Messaging/Outbox/
│   ├── Messaging/Inbox/
│   └── DependencyInjection.cs
└── Project24.Product.Api/
    ├── Controllers/ProductsController.cs
    ├── Contracts/Requests/
    ├── Contracts/Responses/
    ├── Middleware/
    ├── Program.cs
    ├── appsettings.json
    └── Project24.Product.Api.http
```

This is the target structure; empty directories may not appear in Git.

## 6. Domain: business rules

Illustrative future code (not a file to install now):

```csharp
public sealed class Product
{
    public int Id { get; private set; }
    public string Name { get; private set; }
    public decimal Price { get; private set; }

    public Product(string name, decimal price)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        if (price <= 0)
            throw new ArgumentOutOfRangeException(nameof(price));
        Name = name;
        Price = price;
    }
}
```

Private setters protect invariants. Decimal represents monetary amounts without binary floating-point rounding. The positive-price rule is illustrative and must be agreed before implementing free products or discounts. Domain rules apply regardless of whether a request originates from React, an AI agent or another service.

## 7. Application: CQRS and ports

Command Query Responsibility Segregation separates operations that change state from operations that read state. Initially both use the same SQLite database; CQRS does not require separate databases, event sourcing or a mediator library. We plan lightweight C# interfaces first.

```csharp
public interface IQuery<TResult> { }
public interface ICommand<TResult> { }

public interface IQueryHandler<TQuery, TResult>
    where TQuery : IQuery<TResult>
{
    Task<TResult> HandleAsync(TQuery query, CancellationToken cancellationToken);
}
```

A generic result type provides compile-time type safety. The constraint ensures the query declares its result type. Task enables asynchronous I/O; CancellationToken propagates request cancellation.

```csharp
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken);
}
```

Application owns this contract. The nullable result represents a missing product. It does not specify SQL, EF Core or a connection string.

## 8. Infrastructure and dependency inversion

```csharp
// Illustrative future implementation; requires EF Core and ProductDbContext.
public sealed class ProductRepository(ProductDbContext context)
    : IProductRepository
{
    public Task<Product?> GetByIdAsync(int id, CancellationToken cancellationToken)
        => context.Products.FirstOrDefaultAsync(p => p.Id == id, cancellationToken);
}
```

EF Core translates the LINQ expression into a provider-specific parameterized query and materializes a Product or null. Infrastructure owns the persistence implementation. Domain does not reference EF Core.

```csharp
// Future composition-root registration in API startup.
builder.Services.AddScoped<IProductRepository, ProductRepository>();
```

Dependency inversion is the design principle: high-level use cases depend on contracts, not concrete adapters. Dependency injection is the mechanism: the container supplies an implementation. Scoped means one instance per DI scope (normally an HTTP request); DbContext is also normally scoped. A singleton must not directly capture scoped dependencies.

## 9. Planned query workflow — GET /api/products/1

```mermaid
sequenceDiagram
    participant R as React / HTTP client
    participant A as API controller
    participant H as Application query handler
    participant I as Infrastructure repository
    participant D as SQLite
    R->>A: GET /api/products/1
    A->>H: GetProductQuery(1)
    H->>I: IProductRepository.GetByIdAsync(1)
    I->>D: Parameterized SELECT
    D-->>I: Row or no row
    I-->>H: Product or null
    H-->>A: ProductDto or not-found result
    A-->>R: 200 JSON or 404
```

The handler invokes the interface; DI resolves the Infrastructure implementation. This runtime call does not create an Application-to-Infrastructure project reference. The controller maps the result to HTTP status; Application remains independent of HTTP.

## 10. Planned command workflow — POST /api/products

```mermaid
flowchart TD
    R[React / authorized client] --> A[API: bind and validate request]
    A --> H[Application: CreateProductCommandHandler]
    H --> V{Domain invariants valid?}
    V -->|No| E[Return validation failure]
    V -->|Yes| P[Create Product entity]
    P --> I[Infrastructure: repository and unit of work]
    I --> DB[(SQLite transaction)]
    DB --> S[Commit succeeds]
    S --> O[API: 201 Created + Location]
    DB -->|Failure| F[Rollback and error handling]
```

Input validation checks request shape; domain validation protects business invariants. Application coordinates the use case. Infrastructure persists changes. API maps failures to appropriate HTTP responses. Later, an outbox record and Product changes can be committed atomically in the same database transaction; a background publisher sends events to Azure Service Bus. Consumers use idempotency/inbox patterns. Messaging is not part of the initial implementation.

## 11. System boundaries and future integrations

```mermaid
flowchart LR
    R[React] --> G[YARP Gateway]
    R -. OAuth / OIDC .-> K[Keycloak]
    G --> P[Product API]
    G --> O[Order API]
    G --> AI[AI Agent API]
    P --> DB[(Product database)]
    O --> OD[(Order database)]
    P -. planned events .-> B[Azure Service Bus]
    B -. events .-> O
    AI --> L[Ollama]
    AI --> M[MCP Server]
    M --> P
```

Each service owns its data. MCP tools call authorized service APIs, not databases directly. Authentication, gateway, messaging, AI and external dependencies are future phases. Local Azure Service Bus emulator compatibility with Apple Silicon must be verified before adoption. Production security, resilience and deployment are not yet implemented.

## 12. Testing and architecture enforcement

| Test | Purpose |
|---|---|
| Domain unit test | Reject invalid product state without a database |
| Application unit test | Verify use case with fake repository |
| Infrastructure integration test | Verify EF mappings and transactions against SQLite |
| API integration test | Verify routing, serialization and HTTP status |
| Architecture test | Detect forbidden project or namespace dependencies |

Avoid circular references, business rules in controllers, EF Core types in Application contracts, shared databases across services, and unnecessary abstractions. Use cancellation, explicit transactions where required, and DTOs at service boundaries.

## 13. Local verification commands

Run from the repository root:

```bash
cd ~/project/Project24
find src/Services/Product -type f -name '*.csproj' | sort
dotnet list src/Services/Product/Project24.Product.Domain reference
dotnet list src/Services/Product/Project24.Product.Application reference
dotnet list src/Services/Product/Project24.Product.Infrastructure reference
dotnet list src/Services/Product/Project24.Product.Api reference
dotnet sln Project24.slnx list
```

Start the API in one terminal (only if not already running):

```bash
dotnet run --project src/Services/Product/Project24.Product.Api/Project24.Product.Api.csproj --launch-profile http
```

In another terminal:

```bash
curl -i http://localhost:5001/health
curl -i http://localhost:5001/api/products
```

Solution registration and full solution build are next steps. Do not interpret the successful smoke tests as completed CRUD, security or production readiness.

## 14. Architectural decisions

- Clean Architecture per independently deployable microservice.
- CQRS with a shared local database initially; no mandatory MediatR dependency.
- SQLite for initial local persistence; SQL Server integration later.
- API is the composition root; explicit direct project references for directly used layers.
- Add dependencies only when a feature needs them. Keep local development lightweight.

Update this document whenever a dependency, workflow or architectural decision changes. Mermaid diagrams are rendered by GitHub Markdown; VS Code preview support depends on the installed version/extensions.

# Product microservice

## Architecture
ASP.NET Core API -> Application CQRS -> Domain; Infrastructure implements Application persistence contracts using EF Core and SQLite.

## Endpoints
- GET /health
- GET /swagger/v1/swagger.json (Development)
- GET /api/products
- GET /api/products/{id}
- GET /api/products/search?keyword=phone
- POST /api/products
- PUT /api/products/{id}
- DELETE /api/products/{id}

## Local development
Port 5001. Swagger UI: http://localhost:5001/swagger.
Product price uses Money; SKU has a unique database index.

## Testing
Run `dotnet test Project24.slnx`. Target suite: 73 domain, 30 application, 10 infrastructure and 10 API tests. Review actual test results and coverage before release.

## Limitations
Local SQLite is not production SQL Server. Authentication, distributed messaging, inventory coordination and production deployment are future milestones. Review hard deletion before integrating orders and inventory.

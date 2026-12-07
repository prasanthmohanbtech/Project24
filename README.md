# Project24

## AI-Powered Enterprise E-Commerce Platform

Project24 is a local-first, AI-powered e-commerce platform designed to demonstrate modern enterprise software architecture using .NET, React, distributed microservices, event-driven communication and agentic AI.

The project follows an incremental development approach, beginning with local development and progressing towards production deployment planning.

## 1. Project Objectives

- Build independently deployable .NET microservices.
- Implement Clean Architecture and SOLID principles.
- Develop a modern React frontend.
- Implement secure OAuth 2.0 and OpenID Connect authentication.
- Enable asynchronous communication using Azure Service Bus.
- Implement real-time communication using SignalR and WebSockets.
- Integrate locally hosted large language models using Ollama.
- Build intelligent AI agents with lifecycle hooks.
- Implement Model Context Protocol (MCP) servers and clients.
- Implement Retrieval-Augmented Generation (RAG).
- Apply enterprise security, observability, testing and performance practices.
- Minimize local infrastructure costs and resource consumption.

## 2. Development Strategy

Project24 follows a local-first development strategy.

- Local development before cloud deployment.
- Introduce technologies incrementally.
- Start only the services required for the current feature.
- Prefer lightweight local databases during initial development.
- Run AI models on demand.
- Avoid unnecessary background processes.
- Introduce Docker when infrastructure dependencies are required.
- Plan production deployment after local integration is complete.

The initial development environment targets an Apple Silicon MacBook with 16 GB unified memory.

## 3. Planned Technology Stack

### Frontend

- React
- JavaScript
- Vite
- Material UI
- React Router
- Redux Toolkit
- RTK Query
- Axios
- ESLint
- Prettier

### Backend

- .NET 10
- ASP.NET Core Web API
- C#
- Entity Framework Core
- LINQ
- Dependency Injection
- Background Services
- Channels
- REST APIs
- gRPC

### Software Architecture

- Microservices Architecture
- Clean Architecture
- Domain-Driven Design
- SOLID Principles
- CQRS
- Repository Pattern
- Unit of Work
- Dependency Inversion
- Saga Pattern
- Transactional Outbox Pattern
- Inbox Pattern
- Idempotency
- Circuit Breaker
- Cache-Aside Pattern
- Eventual Consistency

### API Gateway

- YARP Reverse Proxy
- Request Routing
- Authentication and Authorization
- Rate Limiting
- Request Transformation

### Authentication and Authorization

- Keycloak
- OAuth 2.0
- OpenID Connect
- Authorization Code Flow with PKCE
- JWT Bearer Authentication
- Role-Based Access Control
- Policy-Based Authorization
- Service-to-Service Authentication

### Databases and Caching

- SQLite for initial local development
- SQL Server for future relational database integration
- MongoDB for document-oriented use cases
- Valkey for distributed caching
- Qdrant for vector storage

Each microservice owns its data and controls access through its application interfaces.

### Messaging

- Azure Service Bus
- Azure Service Bus Local Emulator
- Queues
- Topics
- Subscriptions
- Dead-Letter Queues
- Message Retry
- Correlation IDs
- Message Idempotency
- Event-Driven Architecture

Local emulator compatibility with Apple Silicon must be verified before infrastructure installation.

### Real-Time Communication

- SignalR
- Native WebSockets
- Server-Sent Events
- Real-Time Notifications
- Live Order Tracking
- AI Response Streaming

### Artificial Intelligence

- Ollama
- Qwen3 1.7B as the initial candidate local model
- Large Language Models
- Small Language Models
- Microsoft Agent Framework, subject to compatibility
- Function Calling
- Structured Outputs
- Prompt Engineering
- AI Agent Lifecycle Hooks
- Multi-Agent Workflows
- Human-in-the-Loop Approval
- Model Context Protocol
- Retrieval-Augmented Generation
- Embeddings
- Vector Search
- AI Evaluation

### Observability

- Serilog
- OpenTelemetry
- Structured Logging
- Distributed Tracing
- Health Checks
- Application Metrics
- Correlation IDs

### Testing

- xUnit
- Unit Testing
- Integration Testing
- Architecture Testing
- Contract Testing
- Testcontainers
- Playwright
- End-to-End Testing
- AI Agent Evaluation

### Infrastructure and DevOps

- Git
- GitHub
- Docker
- Docker Compose
- GitHub Actions
- Azure Cloud for future deployment planning
- Kubernetes for future production evaluation

## 4. Planned Microservices

| Service | Responsibility |
|---|---|
| Product | Product catalogue, categories and pricing |
| Inventory | Stock management and reservation |
| Cart | Shopping cart management |
| Order | Order creation and lifecycle management |
| Payment | Simulated payment processing |
| Notification | Real-time notifications |
| Review | Product ratings and reviews |
| AI Agent | Intelligent shopping assistance and agent orchestration |
| MCP Server | Controlled access to application capabilities |
| API Gateway | Central API routing and cross-cutting concerns |
| Keycloak | Identity and access management |

## 5. Clean Architecture

Each business microservice follows Clean Architecture where appropriate.

### API Layer

Handles HTTP requests, authentication, authorization, controllers and response mapping.

### Application Layer

Contains application use cases, commands, queries, handlers, DTOs and application interfaces.

### Domain Layer

Contains business entities, value objects, domain rules and domain events.

### Infrastructure Layer

Contains database implementations, repositories, external integrations and messaging implementations.

### Project Dependencies

- API depends on Application and Infrastructure.
- Application depends on Domain.
- Infrastructure depends on Application and Domain.
- Domain has no dependency on the other application layers.

## 6. Communication Strategy

| Communication | Technology |
|---|---|
| Client to backend | REST API |
| API routing | YARP |
| Synchronous service communication | REST and gRPC |
| Asynchronous service communication | Azure Service Bus |
| In-process background processing | Channels and BackgroundService |
| Real-time notifications | SignalR |
| Bidirectional communication | WebSockets |
| AI response streaming | Server-Sent Events |
| AI tool communication | MCP |

## 7. AI Agent Capabilities

The planned AI assistant will support:

- Natural-language product search.
- Product recommendations.
- Product comparisons.
- Inventory availability checks.
- Shopping cart assistance.
- Order status tracking.
- Customer support.
- Administrative reporting for authorized users.

AI agents will access application capabilities through controlled tools and authorized APIs rather than directly accessing business databases.

Sensitive operations require appropriate authorization and, where applicable, explicit user approval.

## 8. AI Agent Lifecycle Hooks

The planned agent lifecycle includes:

- BeforeAgent
- BeforeModel
- AfterModel
- BeforeTool
- Approval
- AfterTool
- OnError
- AfterAgent

These represent proposed application-level extension points for validation, authorization, logging, performance monitoring, tool execution and cleanup.

Actual implementation will depend on the selected agent framework.

## 9. Repository Structure

| Directory | Responsibility |
|---|---|
| src/Gateway | API Gateway |
| src/Services | Business microservices |
| src/AI | AI agents, MCP and RAG |
| src/BuildingBlocks | Shared technical components |
| src/Frontend | React application |
| tests | Automated testing projects |
| infrastructure | Local infrastructure configuration |
| scripts | Development automation scripts |
| docs | Architecture and technical documentation |

## 10. Enterprise Configuration Files

| File | Responsibility |
|---|---|
| global.json | .NET SDK selection |
| Project24.slnx | Solution and project organization |
| Directory.Build.props | Shared .NET build configuration |
| Directory.Packages.props | Central NuGet package management |
| .editorconfig | Shared coding conventions |
| .gitignore | Exclusion of unnecessary untracked files |
| .gitattributes | Git file content and line-ending handling |
| README.md | Project documentation |

## 11. Development Prerequisites

Initial workspace requirements:

- macOS with Apple Silicon or a compatible development environment
- .NET 10 SDK
- Node.js 24 LTS
- npm
- Git
- Visual Studio Code

Additional infrastructure will be introduced during the relevant development phases.

## 12. Getting Started

Verify the installed .NET SDK using `dotnet --version`.

Verify Node.js using `node --version`.

Verify npm using `npm --version`.

Verify Git using `git --version`.

List registered .NET projects using `dotnet sln Project24.slnx list`.

Application build and startup instructions will be added after the first microservice is implemented.

## 13. Security Guidelines

- Never commit passwords, tokens or API keys.
- Use .NET User Secrets for appropriate local backend credentials.
- Use secure identity providers for authentication.
- Validate access tokens and enforce authorization policies.
- Apply resource ownership validation.
- Use parameterized database operations.
- Validate AI tool inputs.
- Protect against prompt injection.
- Restrict AI tools according to user permissions.
- Avoid exposing sensitive information in logs.
- Require approval for applicable sensitive AI actions.
- Plan Azure Key Vault and Managed Identity integration for production.

## 14. Performance Guidelines

- Use asynchronous I/O.
- Propagate cancellation tokens.
- Avoid unnecessary database queries.
- Apply pagination for large datasets.
- Use caching where appropriate.
- Limit concurrent AI inference requests.
- Use lightweight local AI models.
- Start infrastructure services only when needed.
- Monitor CPU, memory and application latency.
- Measure performance before introducing optimizations.

## 15. Development Roadmap

- [ ] Phase 1 — Development environment and enterprise workspace
- [ ] Phase 2 — Microservice architecture and solution structure
- [ ] Phase 3 — Product Microservice
- [ ] Phase 4 — React application fundamentals
- [ ] Phase 5 — E-commerce frontend and UI
- [ ] Phase 6 — Keycloak authentication and authorization
- [ ] Phase 7 — YARP API Gateway
- [ ] Phase 8 — Cart and Inventory Microservices
- [ ] Phase 9 — Azure Service Bus integration
- [ ] Phase 10 — Order and Payment Microservices
- [ ] Phase 11 — Saga, Outbox and Inbox patterns
- [ ] Phase 12 — SignalR and WebSockets
- [ ] Phase 13 — Ollama and local LLM integration
- [ ] Phase 14 — MCP server and client
- [ ] Phase 15 — AI agents and lifecycle hooks
- [ ] Phase 16 — RAG and vector databases
- [ ] Phase 17 — Automated testing
- [ ] Phase 18 — Security, observability and performance
- [ ] Phase 19 — Complete local integration
- [ ] Phase 20 — Production deployment planning

## 16. Development Cost

Project24 aims to use free local development tools and open-source components wherever practical.

Cloud services, hardware, electricity and internet costs are excluded from this objective.

Third-party licensing and infrastructure compatibility will be verified before integration.

## 17. Project Status

Current phase: Enterprise workspace configuration.

Development status: In progress.

Deployment status: Local development only.

The technology stack, microservices and architectural patterns described in this document represent planned capabilities unless explicitly marked as implemented.

---

Project24 — Building an intelligent enterprise e-commerce platform, one development phase at a time.

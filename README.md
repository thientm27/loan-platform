# Loan Platform

Event-driven microservices for consumer lending, built with **.NET 10**, **SQL Server**, **RabbitMQ**, **Redis** and **Kubernetes**.

See [docs/architecture.md](docs/architecture.md) for the design and roadmap.

## Repository layout

```
loan-platform/
├── src/          # Service source code
├── tests/        # Unit & integration tests
├── deploy/       # Docker Compose, Kubernetes manifests, Helm charts
├── docs/         # Architecture & design notes
├── Directory.Build.props   # Shared build settings for all projects
├── global.json             # Pins the .NET SDK version
└── LoanPlatform.slnx       # Solution file
```

## Status

🚧 Phase 2 – Loan Application Service (Clean Architecture). Domain layer done.

```powershell
dotnet test
```

# FatturaFacile API

FatturaFacile API is the backend REST service for the FatturaFacile ERP platform. It provides authentication and identity management, multi-tenant and role-based access control, ERP business workflows, fiscal and tax integrations, document and export services, realtime events, and the shared application and infrastructure layers used by the web API and desktop integrations.

## Key Features

- Cookie-based SPA authentication and bearer access/refresh tokens for desktop and API clients
- Two-factor authentication, passkeys, trusted devices, password recovery, SSO, SAML, and SCIM provisioning
- Multi-company and multi-branch tenancy, tenant membership, hybrid RBAC, delegated access, and module authorization
- ERP capabilities spanning sales, purchasing, invoicing, inventory, warehousing, accounting, ledger, budgeting, payroll, treasury, CRM, procurement, projects, and statutory reporting
- Italian, Swiss, and multi-country fiscal/tax workflows, including SDI/e-invoicing, VAT, customs, PagoPA/e-bill, and electronic signature support
- Document management, OCR, retention, digital preservation, privacy governance, audit ledger, and workflow automation
- SignalR realtime notifications and tenant-scoped change events
- Versioned REST endpoints, grid pagination/filtering, idempotency, RFC 9457 problem responses, health checks, rate limiting, and OpenAPI documentation

## Architecture and Tech Stack

- **Platform:** .NET 11 / ASP.NET Core targeting `net11.0`
- **Architecture:** Clean Architecture with `Domain`, `Application`, `Infrastructure`, and API host layers
- **Application patterns:** MediatR CQRS, FluentValidation, AutoMapper, behavioral request pipelines, and repository/unit-of-work abstractions
- **Persistence:** Entity Framework Core; SQLite for local development and integration tests, PostgreSQL for production and staging
- **Identity and security:** ASP.NET Core Identity, ASP.NET Core Data Protection, cookie and bearer authentication, Fido2 passkeys, BCrypt, CSRF antiforgery, OIDC/SAML integration
- **API infrastructure:** ASP.NET API versioning, Microsoft OpenAPI, Serilog, health checks, forwarded headers, CORS, rate limiting, and SignalR
- **Desktop-only infrastructure:** `FatturaFacile.Infrastructure.Desktop` contains Windows/WPF-oriented dependencies such as Syncfusion and QR/PDF support
- **Quality:** Centralized NuGet package versions, strict compiler/analyzer enforcement, xUnit, Moq, and Coverlet
- **Solution:** `FatturaFacile.Api.slnx`

The committed OpenAPI specification is at [`docs/api/openapi.json`](docs/api/openapi.json). Seeded UI dictionaries are maintained under [`docs/i18n`](docs/i18n).

## Prerequisites

- **.NET SDK 11.0.101** or a compatible SDK allowed by `global.json` (`rollForward: latestFeature`)
- **Git**
- **PostgreSQL** for production/staging PostgreSQL configuration
- **Docker** and Docker Compose only for the container-based workflows or the PostgreSQL development helper
- Optional **MediatR** and **AutoMapper** commercial license keys for deployments that require them

The API uses SQLite by default in the Development environment, so PostgreSQL is not required for the basic local setup.

## Getting Started

1. Clone the repository and enter it:

   ```bash
   git clone https://github.com/FatturaFacile/web-api.git
   cd web-api
   ```

2. Restore the solution dependencies:

   ```bash
   dotnet restore FatturaFacile.Api.slnx
   ```

3. Development configuration is in `src/FatturaFacile.Api/appsettings.Development.json`. It uses:

   - SQLite: `Data Source=fatturafacile.dev.db`
   - `EnsureCreated` database initialization
   - Development data seeding
   - A development-only administrator account
   - Registration enabled

   The non-secret defaults are suitable for local development. Do not copy development credentials into production.

4. Run the API:

   ```bash
   dotnet run --project src/FatturaFacile.Api --launch-profile http
   ```

   The HTTP profile listens on `http://localhost:5120`. The HTTPS profile listens on `https://localhost:7158` and `http://localhost:5120`.

5. Verify the process:

   ```bash
   curl http://localhost:5120/health/live
   curl http://localhost:5120/health/ready
   ```

### Configuration

ASP.NET Core configuration can be supplied through `appsettings*.json`, environment variables, or user secrets.

- Use `Persistence__Provider=Sqlite` or `Persistence__Provider=PostgreSql`.
- Use `Persistence__ConnectionString` for the provider connection string.
- Use `Persistence__Initialization=EnsureCreated` only for development; production should use `Persistence__Initialization=Migrate`.
- Set `ASPNETCORE_ENVIRONMENT=Development` for local SQLite development or `Production` for production settings.
- Deployment-specific environment templates are available at [`deploy/dev/env.example`](deploy/dev/env.example) and [`deploy/prod/env.example`](deploy/prod/env.example). Copy these templates outside the repository on a deployment host, fill them locally, and keep real secrets out of source control.

### Mail

One SMTP server serves every mail of the installation. It is configured in the `Mail` section (environment variables use `Mail__`):

| Setting | Default | Meaning |
|---|---|---|
| `Mail:Host` | empty | SMTP host. Empty means no mail is sent: messages are only noted in the log, and operations that exist to send a mail answer that it is unavailable. |
| `Mail:Port` | `587` | Port. |
| `Mail:Security` | `StartTls` | `StartTls` (required), `SslOnConnect` (port 465), `Auto` (STARTTLS when offered) or `None` (local relay only). |
| `Mail:Username`, `Mail:Password` | empty | Credentials; without a user name no authentication is attempted. Keep the password in user secrets or the host environment, never in Git. It is never logged. |
| `Mail:FromAddress`, `Mail:FromName` | empty, `Fattura Facile` | Sender. The address is required with a host; startup fails without it. |
| `Mail:TimeoutSeconds` | `15` | Limit of one delivery. |
| `Mail:FrontendUrl` | `App:FrontendUrl`, then `Reports:FrontendUrl` | Web application the links point to. |

Messages are sent once, after the operation is saved, and are not retried: they carry one-time links and codes, which are deliberately not stored in the outbox. The texts are seeded translations (group `mail`). For local development:

```bash
dotnet user-secrets set Mail:Host smtp.example.com --project src/FatturaFacile.Api
dotnet user-secrets set Mail:FromAddress noreply@example.com --project src/FatturaFacile.Api
```

### Docker

Build the API image from the repository root:

```bash
docker build -f src/FatturaFacile.Api/Dockerfile -t fatturafacile-api .
docker run --rm -p 8080:8080 fatturafacile-api
```

The container image exposes ports `8080` and `8081`. Compose definitions for deployment environments are in [`deploy/dev`](deploy/dev) and [`deploy/prod`](deploy/prod); [`tools/docker-compose.yml`](tools/docker-compose.yml) provides a local PostgreSQL helper.

## Testing and CI

Run all unit and integration tests:

```bash
dotnet test FatturaFacile.Api.slnx --configuration Release
```

Run one test project directly:

```bash
dotnet test tests/FatturaFacile.UnitTests --configuration Release
dotnet test tests/FatturaFacile.IntegrationTests --configuration Release
```

- Unit tests use xUnit, Moq, and Coverlet.
- Integration tests use `WebApplicationFactory` and SQLite.
- The test configuration applies a 90% line-and-branch coverage gate.

GitHub Actions includes:

- `erp-ci.yml`: formatting, Release build, OpenAPI/i18n freshness checks, unit tests, sharded integration tests, and merged coverage
- `ci-quality.yml`: NuGet vulnerability audits
- `qodana.yml`: Qodana static analysis after successful CI
- `dast-zap.yml`: weekly OWASP ZAP baseline scanning of a configured development target
- `docs-api.yml`: publishes the generated OpenAPI document
- `deploy-dev.yml` / `deploy.yml`: development and production deployment pipelines

## Project Structure

```text
src/
  FatturaFacile.Domain/                 # Entities, value objects, domain contracts and exceptions
  FatturaFacile.Application/            # CQRS handlers, validators, DTOs, mappings and application ports
  FatturaFacile.Infrastructure/         # EF Core, Identity, persistence, seeders and external implementations
  FatturaFacile.Infrastructure.Desktop/ # Windows/WPF-oriented infrastructure dependencies
  FatturaFacile.Api/                    # ASP.NET Core host, controllers, middleware and realtime hub
tests/
  FatturaFacile.UnitTests/              # Domain and application unit tests
  FatturaFacile.IntegrationTests/       # SQLite persistence and end-to-end HTTP host tests
docs/
  api/                                  # Committed OpenAPI specification
  i18n/                                 # Exported UI dictionaries
deploy/
  dev/                                  # Development Compose and environment templates
  prod/                                 # Production Compose and environment templates
.github/workflows/                      # Build, test, security, documentation and deployment automation
```

## License and Contributing

This repository is licensed under the MIT License. See [`LICENSE`](LICENSE).

Contribution guidelines, architecture rules, development environment setup, and pull request requirements are documented in [`CONTRIBUTING.md`](CONTRIBUTING.md).

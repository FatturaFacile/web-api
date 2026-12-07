# GEMINI.md
@C:\dev\fattura-facile\web-api\AGENTS.md
- Follow [AGENTS.md](AGENTS.md) as the single source of truth for architecture, coding, localization (`it`, `de`, `fr`, `en`), quality gates, and `dev`-only git workflow.
- **Workspace paths**:
  - Active .NET 11 API repository: `C:\dev\fattura-facile\web-api` (`FatturaFacile.Api.slnx`, `src/`, `tests/`)
  - Legacy PHP/Laravel reference (read-only): `C:\dev\fattura-facile\_web-api_laravel`
  - Angular 22 frontend: `C:\dev\fattura-facile\web-frontend`
- Gemini override: verify every change with `dotnet build FatturaFacile.Api.slnx --no-incremental` (or `dotnet build --configuration Release && dotnet test --configuration Release --no-build` when tests are requested) before pushing `origin dev`.

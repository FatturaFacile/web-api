# CLAUDE.md
@AGENTS.md
- Follow [AGENTS.md](AGENTS.md) as the single source of truth for architecture, coding, localization (`it`, `de`, `fr`, `en`), quality gates, and `dev`-only git workflow.
- **Mandatory startup rule**: ALWAYS read `docs/migration-specs/PROGRESS.md` at session startup or after a `/clear` before taking any action.
- **Workspace paths**:
  - Active .NET 11 API repository: `C:\dev\fattura-facile\web-api` (`FatturaFacile.Api.slnx`, `src/`, `tests/`)
  - Legacy PHP/Laravel reference (read-only): `C:\dev\fattura-facile\_web-api_laravel`
  - Angular 22 frontend: `C:\dev\fattura-facile\web-frontend`
- Claude override: if executing in a linked worktree, commit and test there, then merge into `dev` from the primary root and remove the worktree + feature branch after pushing `origin dev`.

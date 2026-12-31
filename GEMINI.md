@AGENTS.md

# GEMINI.md — FatturaFacile Backend (`web-api`)

Shared engineering and workflow rules for **Gemini (Antigravity CLI)** on **FatturaFacile** (`web-api` and `web-frontend`). Follow [AGENTS.md](AGENTS.md) for repository-specific `.NET` conventions, StyleCop headers, seeders, and multi-tenancy details.

## 1. Architecture & Patterns (`web-api` — .NET latest)
- **Principles:** Clean Architecture (`Domain <- Application <- Infrastructure / Api`), Clean Code, SOLID principles.
- **Core Stack:** CQRS with MediatR, Repository pattern, FluentValidation, AutoMapper, Serilog, RFC `ProblemDetails`, `HealthChecks`, API Versioning, Entity Framework Core.
- **No DDD:** Never introduce Aggregates (`AggregateRoot`), `ValueObject` base classes, event collections on entities, or DDD boilerplate. Keep entities as clean POCOs.
- **Event platform (`#721`):** the transactional outbox and versioned domain events are part of the architecture. Use `IDomainEventCollector` and the contracts in [schemas/events](schemas/events/README.md); do not add a second outbox, relay or dispatcher.
- **Database:** **SQLite** for local offline development and tests; **PostgreSQL** for CI, Docker, and production. Keep all EF Core queries and migrations provider-agnostic.

## 2. Paired Frontend (`web-frontend` — Angular latest)
- **Stack & Hosting:** Angular latest (standalone, default `OnPush`) with **NG-ZORRO-AntD** and **Signals** (`@ngrx/signals`), managed exclusively with **`pnpm`** (never `npm`), deployed on **GitHub Pages**.
- **Strict i18n Rule:** Zero static frontend `i18n` JSON files. All UI and domain texts come exclusively from **backend API database seeders** across the 5 supported locales: `it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`.

## 3. Language & Code Quality
- **100% English:** Mandatory for all source code, identifiers, XML documentation comments (`/// <summary>`), inline comments, technical docs, branch names, and commit messages.
- **Static Analysis Gates (Zero Warnings):** `dotnet build FatturaFacile.Api.slnx -c Release` (`TreatWarningsAsErrors=true`), `dotnet format --verify-no-changes`, ESLint (`web-frontend`), and **Qodana Community**.
- **Code Coverage Target:** **>= 90% (targeting 100%)** across unit, integration, and E2E tests.

## 4. Git, Worktrees & CI Workflow (Parallel Multi-Agent Safety)
- **Worktree Isolation:** Always work in an isolated **`git worktree`** branched from **`dev`** (`git worktree add ../wt-<slice> -b feat/<slice> dev`). Never work directly on `main` or `dev`.
- **Local Merge, Zero PRs:** Never open Pull Requests; merge locally back into **`dev`** (`git merge --no-ff <branch>`), then remove the worktree and local feature branch.
- **Never Run `git push`:** Never push automatically; the developer reviews and pushes manually.
- **Never Execute Tests Locally:** Write thorough, compile-verified tests, but **never run `dotnet test`, `pnpm test`, `vitest`, or `playwright` locally** — delegate all test execution to **GitHub Actions CI**.
- **Issue Closure:** Close completed GitHub issues via `gh issue close <number>`.

## 5. Parallel Execution Protocol (Claude Code & Gemini CLI)
- Operate in a dedicated `git worktree` and modify only the assigned vertical slice/module.
- Follow existing reference implementations in the repository rather than inventing new patterns or folder structures.
- Keep diffs minimal and strictly scoped to the assigned task.
- Update `.claude/session-state.md` or `AI_HANDOFF.md` **only if explicitly asked**, noting ready contracts, DTOs, and translation seeders for downstream agents.

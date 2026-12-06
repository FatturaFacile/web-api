# CLAUDE.md
@AGENTS.md
- Follow [AGENTS.md](AGENTS.md) as the single source of truth for all .NET Clean Architecture, CQRS/MediatR, coding, i18n (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`), DB, git, and quality-gate rules.
- Use dedicated git worktrees for complex features/refactors; finish commits and tests on the branch, then merge into `dev` from the primary repo root.
- Verify changes with `dotnet format --verify-no-changes`, `dotnet build -c Release -p:TreatWarningsAsErrors=true`, and `dotnet test -c Release --collect:"XPlat Code Coverage"` (>= 90% coverage).
- Delete merged branches/worktrees (`git worktree remove --force <path> && git worktree prune`) and temp files before finishing.

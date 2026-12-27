// <copyright file="GovernanceSod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Governance;

namespace FatturaFacile.Application.Governance;

/// <summary>
/// Segregation of duties: finds the conflicts of a membership, refuses blocking ones at assignment time and keeps the
/// register of violations. Every read names the company, because memberships are also assigned from outside it.
/// </summary>
/// <param name="store">The records of segregation of duties.</param>
/// <param name="tenant">The active tenant.</param>
/// <param name="currentUser">The acting user.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="clock">The clock.</param>
public sealed class GovernanceSod(GovernanceSodStore store, ITenantProvider tenant, ICurrentUserService currentUser, GovernanceLedger ledger, GovernanceClock clock)
{
    /// <summary>
    /// Finds the conflicts a role with permissions would have under the active rules, whether or not an exception covers
    /// them. Owners and administrators are never checked.
    /// </summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="role">The role.</param>
    /// <param name="permissions">The permissions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The conflicts, by rule code.</returns>
    public Task<IReadOnlyList<SodConflict>> ConflictsAsync(Guid tenantId, string role, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(permissions);
        return ConflictsCoreAsync(tenantId, role, permissions, cancellationToken);
    }

    /// <summary>Gets the rules covered for a member by an exception that is valid today.</summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The member.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The exception by rule, the latest expiry first.</returns>
    public async Task<IReadOnlyDictionary<Guid, Guid>> ActiveExceptionsAsync(Guid tenantId, Guid userId, CancellationToken cancellationToken)
    {
        var rows = await store.Exceptions.ListAsync(w => w.TenantId == tenantId && w.UserId == userId && w.RevokedAt == null, cancellationToken).ConfigureAwait(false);
        var today = clock.Today;
        return rows.Where(w => w.IsActiveOn(today))
            .GroupBy(w => w.RuleId)
            .ToDictionary(g => g.Key, g => g.OrderByDescending(w => w.ExpiresAt).First().Id);
    }

    /// <summary>
    /// Refuses a role assignment that breaks a blocking rule no active exception covers, and brings the register of the
    /// member in line with the assignment. The caller saves.
    /// </summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The member.</param>
    /// <param name="role">The new role.</param>
    /// <param name="permissions">The new permissions.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">A blocking conflict exists.</exception>
    public Task ReviewAssignmentAsync(Guid tenantId, Guid userId, string role, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(role);
        ArgumentNullException.ThrowIfNull(permissions);
        return ReviewCoreAsync(tenantId, userId, role, permissions, cancellationToken);
    }

    /// <summary>
    /// Updates the register of one member: new conflicts open a violation, covered ones are excepted, gone ones resolved.
    /// </summary>
    /// <param name="tenantId">The company.</param>
    /// <param name="userId">The member.</param>
    /// <param name="conflicts">The current conflicts.</param>
    /// <param name="existing">The violations of the member that are not resolved.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task SyncRegisterAsync(Guid tenantId, Guid userId, IReadOnlyList<SodConflict> conflicts, IReadOnlyList<GovSodViolation> existing, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(conflicts);
        ArgumentNullException.ThrowIfNull(existing);
        return SyncCoreAsync(tenantId, userId, conflicts, existing, cancellationToken);
    }

    /// <summary>Marks a violation as gone.</summary>
    /// <param name="violation">The violation.</param>
    public void Resolve(GovSodViolation violation)
    {
        ArgumentNullException.ThrowIfNull(violation);
        violation.Status = GovSodViolationStatuses.Resolved;
        violation.ResolvedAt = clock.UtcNow;
        violation.ExceptionId = null;
        store.Violations.Update(violation);
    }

    private async Task<IReadOnlyList<SodConflict>> ConflictsCoreAsync(Guid tenantId, string role, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        if (SodDuties.IsExempt(role))
        {
            return [];
        }

        var active = await store.Rules.ListAsync(r => r.TenantId == tenantId && r.IsActive, cancellationToken).ConfigureAwait(false);
        if (active.Count == 0)
        {
            return [];
        }

        var access = await store.Modules.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var held = SodDuties.Of(role, permissions, access);
        List<SodConflict> conflicts = [];
        foreach (var rule in active.OrderBy(r => r.Code, StringComparer.Ordinal))
        {
            var first = rule.DutiesA.FirstOrDefault(held.Holds);
            var second = first is null ? null : rule.DutiesB.FirstOrDefault(d => !string.Equals(d, first, StringComparison.Ordinal) && held.Holds(d));
            if (first is not null && second is not null)
            {
                conflicts.Add(new SodConflict(rule, first, second));
            }
        }

        return conflicts;
    }

    private async Task ReviewCoreAsync(Guid tenantId, Guid userId, string role, IReadOnlyCollection<string> permissions, CancellationToken cancellationToken)
    {
        var conflicts = await ConflictsCoreAsync(tenantId, role, permissions, cancellationToken).ConfigureAwait(false);
        if (conflicts.Count > 0)
        {
            var covered = await ActiveExceptionsAsync(tenantId, userId, cancellationToken).ConfigureAwait(false);
            var blocking = conflicts.Where(c => string.Equals(c.Rule.Severity, GovSodSeverities.Block, StringComparison.Ordinal) && !covered.ContainsKey(c.Rule.Id))
                .Select(c => c.Rule.Code)
                .ToList();
            if (blocking.Count > 0)
            {
                throw GovernanceErrors.SodConflict(blocking);
            }
        }

        // A caller working in another company cannot write here; the next scan of the company records the conflicts.
        if (tenant.TenantId is { } active && active != tenantId && !currentUser.IsPlatformAdmin)
        {
            return;
        }

        var existing = await store.ViolationReader.ListAsync(v => v.TenantId == tenantId && v.UserId == userId && v.Status != GovSodViolationStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        await SyncCoreAsync(tenantId, userId, conflicts, existing, cancellationToken).ConfigureAwait(false);
    }

    private async Task SyncCoreAsync(Guid tenantId, Guid userId, IReadOnlyList<SodConflict> conflicts, IReadOnlyList<GovSodViolation> existing, CancellationToken cancellationToken)
    {
        var covered = conflicts.Count == 0
            ? new Dictionary<Guid, Guid>()
            : await ActiveExceptionsAsync(tenantId, userId, cancellationToken).ConfigureAwait(false);
        HashSet<Guid> seen = [];
        foreach (var conflict in conflicts)
        {
            _ = seen.Add(conflict.Rule.Id);
            Guid? exceptionId = covered.TryGetValue(conflict.Rule.Id, out var found) ? found : null;
            var status = exceptionId is null ? GovSodViolationStatuses.Open : GovSodViolationStatuses.Excepted;
            var violation = existing.FirstOrDefault(v => v.RuleId == conflict.Rule.Id);
            if (violation is null)
            {
                await OpenAsync(tenantId, userId, conflict, status, exceptionId, cancellationToken).ConfigureAwait(false);
            }
            else if (!string.Equals(violation.Status, status, StringComparison.Ordinal) || violation.ExceptionId != exceptionId)
            {
                violation.Status = status;
                violation.ExceptionId = exceptionId;
                violation.DutyA = conflict.DutyA;
                violation.DutyB = conflict.DutyB;
                store.Violations.Update(violation);
            }
        }

        foreach (var gone in existing.Where(v => !seen.Contains(v.RuleId)))
        {
            Resolve(gone);
        }
    }

    private async Task OpenAsync(Guid tenantId, Guid userId, SodConflict conflict, string status, Guid? exceptionId, CancellationToken cancellationToken)
    {
        var violation = new GovSodViolation
        {
            RuleId = conflict.Rule.Id,
            UserId = userId,
            DutyA = conflict.DutyA,
            DutyB = conflict.DutyB,
            Status = status,
            DetectedAt = clock.UtcNow,
            ExceptionId = exceptionId,
        };
        violation.AssignTenant(tenantId);
        await store.Violations.AddAsync(violation, cancellationToken).ConfigureAwait(false);

        // The ledger chain belongs to the active company.
        if (tenant.TenantId == tenantId)
        {
            await ledger.RecordAsync(
                "GOV_SOD_VIOLATION_DETECTED",
                nameof(GovSodViolation),
                violation.Id,
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["rule_id"] = violation.RuleId, ["user_id"] = userId, ["status"] = status },
                cancellationToken).ConfigureAwait(false);
        }
    }
}

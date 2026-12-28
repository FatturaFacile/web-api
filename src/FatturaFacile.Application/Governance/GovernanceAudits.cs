// <copyright file="GovernanceAudits.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The lookups, plan rules and presentation of internal audits.</summary>
/// <param name="audits">The audits.</param>
/// <param name="plans">The plans.</param>
/// <param name="findings">The findings.</param>
/// <param name="directory">The member names.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceAudits(
    IRepository<GovAudit> audits,
    IRepository<GovAuditPlan> plans,
    IRepository<GovFinding> findings,
    GovernanceDirectory directory,
    GovernanceClock clock,
    IMapper mapper)
{
    /// <summary>Gets an audit of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The audit.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The audit does not exist.</exception>
    public async Task<GovAudit> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var audit = await audits.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return audit is { IsDeleted: false } ? audit : throw GovernanceErrors.AuditNotFound();
    }

    /// <summary>Refuses a plan that does not exist or is closed, and a start outside its year.</summary>
    /// <param name="planId">The plan, or null for none.</param>
    /// <param name="plannedStart">The planned start of the audit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The plan does not accept the audit.</exception>
    public async Task EnsurePlanAcceptsAsync(Guid? planId, DateOnly plannedStart, CancellationToken cancellationToken)
    {
        if (planId is not { } id)
        {
            return;
        }

        var plan = await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        if (plan is not { IsDeleted: false })
        {
            throw GovernanceErrors.UnknownAuditPlan();
        }

        if (string.Equals(plan.Status, GovAuditPlanStatuses.Closed, StringComparison.Ordinal))
        {
            throw GovernanceErrors.AuditPlanTakesNoAudits();
        }

        if (plannedStart.Year != plan.Year)
        {
            throw GovernanceErrors.AuditOutsidePlanYear(plan.Year);
        }
    }

    /// <summary>Refuses a lead auditor or a team member who is not an active member of the company.</summary>
    /// <param name="leadAuditorId">The lead auditor, or null when unchanged.</param>
    /// <param name="teamMemberIds">The team, or null when unchanged.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public async Task EnsurePeopleAsync(Guid? leadAuditorId, IReadOnlyList<Guid>? teamMemberIds, CancellationToken cancellationToken)
    {
        await directory.EnsureMemberAsync(leadAuditorId, "lead_auditor_id", cancellationToken).ConfigureAwait(false);
        foreach (var member in teamMemberIds ?? [])
        {
            await directory.EnsureMemberAsync(member, "team_member_ids", cancellationToken).ConfigureAwait(false);
        }
    }

    /// <summary>Presents audits with their lead auditor, lateness and number of findings.</summary>
    /// <param name="rows">The audits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovAuditDto>> PresentAsync(IReadOnlyList<GovAudit> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one audit.</summary>
    /// <param name="audit">The audit.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovAuditDto> PresentAsync(GovAudit audit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(audit);
        return PresentOneAsync(audit, cancellationToken);
    }

    private async Task<GovAuditDto> PresentOneAsync(GovAudit audit, CancellationToken cancellationToken) =>
        (await PresentAsync([audit], cancellationToken).ConfigureAwait(false))[0];

    private async Task<IReadOnlyList<GovAuditDto>> PresentManyAsync(IReadOnlyList<GovAudit> rows, CancellationToken cancellationToken)
    {
        var leads = await directory.ReferencesAsync(rows.Select(a => (Guid?)a.LeadAuditorId), cancellationToken).ConfigureAwait(false);
        List<Guid?> ids = [.. rows.Select(a => (Guid?)a.Id)];
        var raised = await findings.ListAsync(f => ids.Contains(f.AuditId), cancellationToken).ConfigureAwait(false);
        var counts = raised.GroupBy(f => f.AuditId!.Value).ToDictionary(g => g.Key, g => g.Count());
        var today = clock.Today;
        return
        [
            .. rows.Select(a => mapper.Map<GovAuditDto>(a) with
            {
                LeadAuditor = leads[a.LeadAuditorId],
                FindingsCount = counts.GetValueOrDefault(a.Id),
                IsLateToStart = string.Equals(a.Status, GovAuditStatuses.Planned, StringComparison.Ordinal) && a.PlannedStart < today,
            }),
        ];
    }
}

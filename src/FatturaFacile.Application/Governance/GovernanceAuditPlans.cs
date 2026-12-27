// <copyright file="GovernanceAuditPlans.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Governance;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Governance;

/// <summary>The shared rules of the annual audit plans.</summary>
/// <param name="plans">The plans.</param>
/// <param name="audits">The audits.</param>
/// <param name="directory">The members.</param>
/// <param name="auditViews">The audit presenter.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GovernanceAuditPlans(
    IRepository<GovAuditPlan> plans,
    IRepository<GovAudit> audits,
    GovernanceDirectory directory,
    GovernanceAudits auditViews,
    IMapper mapper)
{
    /// <summary>Gets a plan of the company or refuses with 404.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The plan.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The plan does not exist.</exception>
    public async Task<GovAuditPlan> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var plan = await plans.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return plan is { IsDeleted: false } ? plan : throw GovernanceErrors.AuditPlanNotFound();
    }

    /// <summary>Refuses a second plan for the same year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="exceptId">The plan being changed, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">The year already has a plan.</exception>
    public async Task EnsureYearFreeAsync(int year, Guid? exceptId, CancellationToken cancellationToken)
    {
        if (await plans.AnyAsync(p => p.Year == year && p.Id != exceptId, cancellationToken).ConfigureAwait(false))
        {
            throw GovernanceErrors.PlanYearTaken(year);
        }
    }

    /// <summary>Presents plans with their approvers and audit counts.</summary>
    /// <param name="rows">The plans.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views.</returns>
    public Task<IReadOnlyList<GovAuditPlanDto>> PresentAsync(IReadOnlyList<GovAuditPlan> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentManyAsync(rows, cancellationToken);
    }

    /// <summary>Presents one plan.</summary>
    /// <param name="plan">The plan.</param>
    /// <param name="withAudits">Whether to add the audits.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    public Task<GovAuditPlanDto> PresentAsync(GovAuditPlan plan, bool withAudits, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(plan);
        return PresentOneAsync(plan, withAudits, cancellationToken);
    }

    private async Task<IReadOnlyList<GovAuditPlanDto>> PresentManyAsync(IReadOnlyList<GovAuditPlan> rows, CancellationToken cancellationToken)
    {
        var approvers = await directory.ReferencesAsync(rows.Select(r => r.ApprovedBy), cancellationToken).ConfigureAwait(false);
        List<Guid?> ids = [.. rows.Select(r => (Guid?)r.Id)];
        var linked = await audits.ListAsync(a => ids.Contains(a.AuditPlanId), cancellationToken).ConfigureAwait(false);
        var counts = linked.GroupBy(a => a.AuditPlanId!.Value).ToDictionary(g => g.Key, g => g.Count());
        return
        [
            .. rows.Select(p => mapper.Map<GovAuditPlanDto>(p) with
            {
                ApprovedBy = p.ApprovedBy is { } approver ? approvers[approver] : null,
                AuditsCount = counts.GetValueOrDefault(p.Id),
            }),
        ];
    }

    private async Task<GovAuditPlanDto> PresentOneAsync(GovAuditPlan plan, bool withAudits, CancellationToken cancellationToken)
    {
        var view = (await PresentAsync([plan], cancellationToken).ConfigureAwait(false))[0];
        return withAudits ? view with { Audits = await PresentAuditsAsync(plan.Id, cancellationToken).ConfigureAwait(false) } : view;
    }

    private async Task<IReadOnlyList<GovAuditDto>> PresentAuditsAsync(Guid planId, CancellationToken cancellationToken)
    {
        var rows = await audits.ListAsync(a => a.AuditPlanId == planId, cancellationToken).ConfigureAwait(false);
        return await auditViews.PresentAsync([.. rows.OrderBy(a => a.PlannedStart).ThenBy(a => a.Code, StringComparer.Ordinal)], cancellationToken).ConfigureAwait(false);
    }
}

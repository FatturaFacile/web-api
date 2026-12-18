// <copyright file="BillingQueueReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.ProjectManagement.Costing;
using FatturaFacile.Application.ProjectManagement.Retainer;
using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProjectManagement.Billing;

/// <summary>
/// Reads what still waits for invoicing on a project: the hours of the billing queue (the ones the prepaid retainer burned are covered
/// by the bank and left out), the approved billable costs other than labour and the completed milestones not billed.
/// </summary>
/// <param name="entries">The time entries.</param>
/// <param name="costs">The cost entries.</param>
/// <param name="milestones">The milestones.</param>
/// <param name="retainer">The retainer.</param>
[SuppressMessage("Major Code Smell", "S1067:Expressions should not be too complex", Justification = "Query predicates translated to SQL.")]
public sealed class BillingQueueReader(
    IRepository<PrjTimeEntry> entries,
    IRepository<PrjCostEntry> costs,
    IRepository<PrjMilestone> milestones,
    RetainerBook retainer)
{
    /// <summary>Gets the value of the hours and costs waiting for invoicing.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="contract">The billing contract, if the project has one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The unbilled time and materials.</returns>
    public async Task<decimal> UnbilledValueAsync(Guid projectId, PrjBillingContract? contract, CancellationToken cancellationToken)
    {
        var covered = await retainer.CoveredEntryIdsAsync(contract, cancellationToken).ConfigureAwait(false);
        var hours = (await entries
            .ListAsync(e => e.ProjectId == projectId && e.BillingStatus == PrjTimesheetVocabulary.ReadyToBill && e.IsBillable && e.InvoiceId == null, cancellationToken)
            .ConfigureAwait(false)).Where(e => !covered.Contains(e.Id)).Sum(e => e.TotalCharge);
        var recharges = (await costs
            .ListAsync(
                c => c.ProjectId == projectId && c.ApprovalStatus == PrjCostVocabulary.Approved && c.IsBillable && c.CostSourceType != PrjCostVocabulary.TimesheetSource && c.InvoiceId == null,
                cancellationToken).ConfigureAwait(false)).Sum(c => c.TotalCost);
        return CostFigures.Amount(hours + recharges);
    }

    /// <summary>Counts the completed milestones with an amount that were not billed.</summary>
    /// <param name="projectId">The project.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number of milestones.</returns>
    public Task<int> UnbilledMilestonesAsync(Guid projectId, CancellationToken cancellationToken) =>
        milestones.CountAsync(m => m.ProjectId == projectId && m.IsCompleted && !m.IsBilled && (m.BillingAmount > 0m || m.BillingPercentage > 0m), cancellationToken);
}

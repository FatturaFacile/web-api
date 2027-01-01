// <copyright file="CrmOpportunityWorkflowOutcome.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>Records the decision of an approval workflow on its deal.</summary>
/// <param name="opportunities">The opportunities.</param>
public sealed class CrmOpportunityWorkflowOutcome(IRepository<CrmOpportunity> opportunities) : IWorkflowOutcomeHandler
{
    /// <inheritdoc/>
    public string SubjectType => CrmApprovalTrigger.Subject;

    /// <inheritdoc/>
    public Task<bool> ApplyAsync(WorkflowInstance instance, Guid? actorId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(instance);
        return ApplyCoreAsync(instance, cancellationToken);
    }

    private async Task<bool> ApplyCoreAsync(WorkflowInstance instance, CancellationToken cancellationToken)
    {
        var deal = await opportunities.GetByIdAsync(instance.ApprovableId, cancellationToken).ConfigureAwait(false);
        if (deal is null || deal.WorkflowInstanceId != instance.Id)
        {
            return false;
        }

        deal.ApprovalStatus = instance.Status switch
        {
            WorkflowInstanceStatuses.Approved => "approved",
            WorkflowInstanceStatuses.Rejected => "rejected",
            _ => "not_required",
        };
        opportunities.Update(deal);
        return false;
    }
}

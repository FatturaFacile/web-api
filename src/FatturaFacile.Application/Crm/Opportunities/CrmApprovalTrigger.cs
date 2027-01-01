// <copyright file="CrmApprovalTrigger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Workflows.Engine;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Workflows;

namespace FatturaFacile.Application.Crm.Opportunities;

/// <summary>
/// Starts the approval workflow of a large, discounted, strategic or expensively lost deal, when the tenant has
/// published a definition with the matching code for the "crm_opportunity" subject.
/// </summary>
/// <param name="definitions">The definitions.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="starter">The starter.</param>
/// <param name="references">The references.</param>
public sealed class CrmApprovalTrigger(
    IRepository<WorkflowDefinition> definitions,
    IRepository<CrmAccount> accounts,
    WorkflowStarter starter,
    CrmReferences references)
{
    /// <summary>The subject type of the workflow definitions.</summary>
    public const string Subject = "crm_opportunity";

    /// <summary>Starts the workflow when the deal needs one; saved by the caller.</summary>
    /// <param name="deal">The tracked deal.</param>
    /// <param name="stageCode">The stage the deal is entering.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task StartAsync(CrmOpportunity deal, string stageCode, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(deal);
        return StartCoreAsync(deal, stageCode, cancellationToken);
    }

    private static string? ClosureException(CrmOpportunity deal, string stageCode) =>
        stageCode.EndsWith("closed_lost", StringComparison.Ordinal) && deal.Amount >= 25000m
            ? "OPPORTUNITY_CLOSURE_EXCEPTION_APPROVAL"
            : null;

    private async Task<string?> RequiredAsync(CrmOpportunity deal, string stageCode, CancellationToken cancellationToken)
    {
        if (deal.Amount >= 50000m)
        {
            return "HIGH_VALUE_OPPORTUNITY_APPROVAL";
        }

        if (deal.DiscountPercentage >= 20m)
        {
            return "LARGE_DISCOUNT_APPROVAL";
        }

        var accountId = deal.AccountId;
        return await accounts.AnyAsync(a => a.Id == accountId && a.Tier == CrmAccountTiers.Strategic, cancellationToken).ConfigureAwait(false)
            ? "STRATEGIC_ACCOUNT_APPROVAL"
            : ClosureException(deal, stageCode);
    }


    private async Task StartCoreAsync(CrmOpportunity deal, string stageCode, CancellationToken cancellationToken)
    {
        if (string.Equals(deal.ApprovalStatus, "approved", StringComparison.Ordinal)
            || string.Equals(deal.ApprovalStatus, "pending_approval", StringComparison.Ordinal) || references.ActorId is not { } actor)
        {
            return;
        }

        var code = await RequiredAsync(deal, stageCode, cancellationToken).ConfigureAwait(false);
        if (code is null)
        {
            return;
        }

        var found = await definitions.ListAsync(d => d.Code == code && d.IsActive && d.TargetEntityType == Subject, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return;
        }

        var context = new JsonObject
        {
            ["opportunity_number"] = deal.OpportunityNumber,
            ["name"] = deal.Name,
            ["amount"] = deal.Amount,
            ["currency"] = deal.Currency,
            ["discount_percentage"] = deal.DiscountPercentage,
            ["target_stage"] = stageCode,
        };
        deal.ApprovalStatus = "pending_approval";
        _ = await starter.StartAsync(
            found.OrderByDescending(d => d.Version).First(),
            deal.Id,
            actor,
            context,
            id => deal.WorkflowInstanceId = id,
            cancellationToken).ConfigureAwait(false);
    }
}
